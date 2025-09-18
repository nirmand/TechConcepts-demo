using ProductCatalog.API.Middleware;
using ProductCatalog.Infrastructure.Data;
using Serilog;

namespace ProductCatalog.API.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication ConfigureMiddlewarePipeline(this WebApplication app, IConfiguration configuration)
    {
        // Configure Swagger
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API v1");
            var swaggerClientId = configuration["AzureAD:SwaggerClientId"] ?? configuration["AzureAD:ClientId"];
            c.OAuthClientId(swaggerClientId);
            c.OAuthUsePkce();
            c.OAuthUseBasicAuthenticationWithAccessCodeGrant();
            c.OAuthScopes(configuration["AzureAD:ApiScope"]);
            c.OAuthScopeSeparator(" ");
            c.OAuthAdditionalQueryStringParams(new Dictionary<string, string> { { "prompt", "consent" } });
        });

        // Add Serilog request logging middleware
        app.UseSerilogRequestLogging(options =>
        {
            options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
            options.GetLevel = (httpContext, elapsed, ex) => ex != null
                ? Serilog.Events.LogEventLevel.Error
                : elapsed > 1000
                    ? Serilog.Events.LogEventLevel.Warning
                    : Serilog.Events.LogEventLevel.Information;
            options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
            {
                diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value ?? "Unknown");
                diagnosticContext.Set("RequestScheme", httpContext.Request.Scheme);
                diagnosticContext.Set("UserAgent", httpContext.Request.Headers["User-Agent"].FirstOrDefault() ?? "Unknown");
                diagnosticContext.Set("RemoteIP", httpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown");
            };
        });

        // Configure middleware pipeline
        app.UseMiddleware<GlobalExceptionMiddleware>();
        app.UseHttpsRedirection();
        app.UseCors();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        return app;
    }

    public static async Task<WebApplication> InitializeDatabaseAsync(this WebApplication app)
    {
        var skipDbInit = Environment.GetEnvironmentVariable("SKIP_DB_INIT") == "true" ||
                        app.Environment.IsEnvironment("Testing");

        if (!skipDbInit)
        {
            try
            {
                using var scope = app.Services.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ContentDbContext>();
                var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
                var connectionString = configuration.GetConnectionString("DefaultConnection");

                // Extract the database file path from connection string
                if (connectionString != null && connectionString.Contains("Data Source="))
                {
                    var dataSourceStart = connectionString.IndexOf("Data Source=") + "Data Source=".Length;
                    var dataSourceEnd = connectionString.IndexOf(';', dataSourceStart);
                    if (dataSourceEnd == -1) dataSourceEnd = connectionString.Length;

                    var dbPath = connectionString[dataSourceStart..dataSourceEnd].Trim();
                    var dbDirectory = Path.GetDirectoryName(Path.GetFullPath(dbPath));

                    // Create directory if it doesn't exist
                    if (!string.IsNullOrEmpty(dbDirectory) && !Directory.Exists(dbDirectory))
                    {
                        Directory.CreateDirectory(dbDirectory);
                        Console.WriteLine($"Created database directory: {dbDirectory}");
                    }
                }

                await context.Database.EnsureCreatedAsync();
                Console.WriteLine("Database initialized successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database initialization skipped due to error: {ex.Message}");
            }
        }

        return app;
    }
}