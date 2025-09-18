using Microsoft.Identity.Web;
using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using ProductCatalog.Infrastructure.Data;
using ProductCatalog.Domain.Repositories;
using ProductCatalog.Infrastructure.Repositories;
using ProductCatalog.Application.Mappings;
using ProductCatalog.Application.Validators;
using ProductCatalog.Application.Commands;
using ProductCatalog.Application.Handlers;
using ProductCatalog.API.Middleware;
using ProductCatalog.Domain.Services;
using ProductCatalog.Infrastructure.Services;
using Serilog;
using SharedKernel.Application;
using SharedKernel.Application.Behaviors;
using SharedKernel.Infrastructure.Logging;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

var azureADConfig = builder.Configuration.GetSection("AzureAD");

// Add an authentication scheme
//builder.Services.AddMicrosoftIdentityWebApiAuthentication(builder.Configuration, "AzureAD");

#region "Logging Configurations"
var logsPath = builder.Configuration["LogsPath"] ?? "../../../logs";
var fullLogsPath = Path.GetFullPath(logsPath);

// Ensure logs directory exists
if (!Directory.Exists(fullLogsPath))
{
    Directory.CreateDirectory(fullLogsPath);
}

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.WithCorrelationId()
    .Enrich.FromLogContext()
    .Enrich.WithEnvironmentName()
    .Enrich.WithThreadId()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{CorrelationId}] {Message:lj} {Properties:j}{NewLine}{Exception}")
    .WriteTo.File(
        path: Path.Combine(fullLogsPath, "wisgenix-.txt"),
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7,
        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} {Level:u3}] [{CorrelationId}] {Message:lj} {Properties:j}{NewLine}{Exception}")
    .CreateLogger();

builder.Host.UseSerilog();
// Add logging service
builder.Services.AddScoped<ILoggingService, SerilogLoggingService>();
builder.Services.AddSingleton(Log.Logger);

#endregion

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(options =>
    {
        builder.Configuration.Bind("AzureAD", options);
        options.TokenValidationParameters.ValidAudience = azureADConfig["Audience"];
        options.TokenValidationParameters.NameClaimType = "name";
    },
    options => { builder.Configuration.Bind("AzureAD", options); });

builder.Services.AddAuthorization();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1",
    new() { Title = "Products Catalog API", Version = "v1" });

    var baseUrl = $"{azureADConfig["Instance"]}{azureADConfig["Domain"]}/oauth2/v2.0";

    // Build authority and scopes (support either Azure AD or Azure AD B2C via Authority config)
    //var authority = azureADConfig["Authority"];
    // Read API scope and SPA client id (SPA is used by Swagger UI)
    var apiScope = azureADConfig["ApiScope"] ?? String.Empty;
    //var swaggerClientId = azureADConfig["SwaggerClientId"] ?? String.Empty;

    var scopesDict = new Dictionary<string, string>
    {
        { apiScope, "Access the API as signed-in user" }
    };
    // string authenticationFlow = azureADConfig["AuthenticationFlow"] ?? String.Empty;

    // Add OAuth2 / OpenID Connect security definition (Authorization Code flow)
    c.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.OAuth2,
        Flows = new OpenApiOAuthFlows
        {
            AuthorizationCode = new OpenApiOAuthFlow
            {
                AuthorizationUrl = new Uri($"{baseUrl}/authorize?p={azureADConfig["UserFlow"]}"),
                TokenUrl = new Uri($"{baseUrl}/token?p={azureADConfig["UserFlow"]}"),
                Scopes = scopesDict
            }
        }
    });

    // Add security requirement to all operations
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "oauth2"
                }
            },
            new[] { apiScope }
        }
    });
});


// Add CORS
var corsOrigins = builder.Configuration.GetSection("CORS:Origins").Get<string[]>() ?? new[] { "http://localhost:3000" };
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(corsOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

#region "Database Context"
var databaseProvider = builder.Configuration["DatabaseProvider"] ?? "";
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (String.IsNullOrEmpty(databaseProvider))
{
    throw new Exception("Missing Configurations - Database connnection provider not found!");
}
if (String.IsNullOrEmpty(connectionString))
{
    throw new Exception("Missing Configurations - Connection String not found!");
}
// Add DbContext
if (databaseProvider == "SqlServer")
{
    builder.Services.AddDbContext<ContentDbContext>(options =>
        options.UseSqlServer(connectionString,
        sqlServerOptionsAction: sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5, // Maximum number of retries
                    maxRetryDelay: TimeSpan.FromSeconds(30), // Maximum delay between retries
                    errorNumbersToAdd: null); // Optional: add specific error numbers to consider transient
            }
        ));
}
else
{
    builder.Services.AddDbContext<ContentDbContext>(options =>
        options.UseSqlite(connectionString));
}
#endregion
// Add Unit of Work
builder.Services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<ContentDbContext>());

// Add repositories
builder.Services.AddScoped<IProductCategoryRepository, ProductCategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// Add domain services
builder.Services.AddScoped<IProductCatalogDomainService, ProductCatalogDomainService>();

// Add MediatR
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(CreateProductCategoryCommand).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(CreateProductCategoryCommandHandler).Assembly);
});

// Add validation behavior
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// Add AutoMapper
builder.Services.AddAutoMapper(typeof(ContentMappingProfile));

// Add validators
builder.Services.AddScoped<IAddProductCategoryRequestValidator, AddProductCategoryRequestValidator>();
builder.Services.AddScoped<IUpdateProductCategoryRequestValidator, UpdateProductCategoryRequestValidator>();
builder.Services.AddScoped<IAddProductRequestValidator, AddProductRequestValidator>();
builder.Services.AddScoped<IUpdateProductRequestValidator, UpdateProductRequestValidator>();

var app = builder.Build();

// Configure the HTTP request pipeline
// if (app.Environment.IsDevelopment()) //TODO: Uncomment this later on.
// {
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API v1");
        var swaggerClientId = builder.Configuration["AzureAD:SwaggerClientId"] ?? builder.Configuration["AzureAD:ClientId"];
        c.OAuthClientId(swaggerClientId);
        c.OAuthUsePkce(); // Recommended for public clients like Swagger UI
        c.OAuthUseBasicAuthenticationWithAccessCodeGrant();
        c.OAuthScopes(builder.Configuration["AzureAD:ApiScope"]);
        c.OAuthScopeSeparator(" ");
        c.OAuthAdditionalQueryStringParams(new Dictionary<string, string> { { "prompt", "consent" } }); // Forces consent
    });
// }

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
        diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
        diagnosticContext.Set("RequestScheme", httpContext.Request.Scheme);
        diagnosticContext.Set("UserAgent", httpContext.Request.Headers["User-Agent"].FirstOrDefault() ?? "Unknown");
        diagnosticContext.Set("RemoteIP", httpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown");
    };
});

// Add global exception handling middleware
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

#region "Database initialization"
// Ensure database directory and database are created (skip for testing environment)
var skipDbInit = Environment.GetEnvironmentVariable("SKIP_DB_INIT") == "true" ||
                 app.Environment.IsEnvironment("Testing");

if (!skipDbInit)
{
    try
    {
        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ContentDbContext>();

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

            context.Database.EnsureCreated();
            Console.WriteLine($"Database initialized successfully.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Database initialization skipped due to error: {ex.Message}");
    }
}
#endregion

app.Run();

// Make the Program class accessible for testing
public partial class Program { }
