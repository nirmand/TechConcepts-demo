using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using Microsoft.OpenApi.Models;
using ProductCatalog.Application.Commands;
using ProductCatalog.Application.Handlers;
using ProductCatalog.Application.Mappings;
using ProductCatalog.Application.Validators;
using ProductCatalog.Domain.Repositories;
using ProductCatalog.Domain.Services;
using ProductCatalog.Infrastructure.Data;
using ProductCatalog.Infrastructure.Repositories;
using ProductCatalog.Infrastructure.Services;
using ProductCatalog.API.Configuration;
using Serilog;
using SharedKernel.Application;
using SharedKernel.Application.Behaviors;
using SharedKernel.Infrastructure.Logging;
using MediatR;

namespace ProductCatalog.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddLoggingServices(this IServiceCollection services, IConfiguration configuration, IHostBuilder hostBuilder)
    {
        var logsPath = configuration["LogsPath"] ?? "../../../logs";
        var fullLogsPath = Path.GetFullPath(logsPath);

        // Ensure logs directory exists
        if (!Directory.Exists(fullLogsPath))
        {
            Directory.CreateDirectory(fullLogsPath);
        }

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .Enrich.WithCorrelationId()
            .Enrich.FromLogContext()
            .Enrich.WithEnvironmentName()
            .Enrich.WithThreadId()
            .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{CorrelationId}] {Message:lj} {Properties:j}{NewLine}{Exception}")
            .WriteTo.File(
                path: Path.Combine(fullLogsPath, "mystore-.txt"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7,
                outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} {Level:u3}] [{CorrelationId}] {Message:lj} {Properties:j}{NewLine}{Exception}")
            .CreateLogger();

        hostBuilder.UseSerilog();
        services.AddScoped<ILoggingService, SerilogLoggingService>();
        services.AddSingleton(Log.Logger);

        return services;
    }

    public static IServiceCollection AddAuthenticationServices(this IServiceCollection services, IConfiguration configuration)
    {
        var azureADConfig = configuration.GetSection("AzureAD");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddMicrosoftIdentityWebApi(options =>
            {
                configuration.Bind("AzureAD", options);
                options.TokenValidationParameters.ValidAudience = azureADConfig["Audience"];
                options.TokenValidationParameters.NameClaimType = "name";
            },
            options => { configuration.Bind("AzureAD", options); });

        services.AddAuthorization();

        return services;
    }

    public static IServiceCollection AddSwaggerServices(this IServiceCollection services, IConfiguration configuration)
    {
        var azureADConfig = configuration.GetSection("AzureAD");

        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new() { Title = "Products Catalog API", Version = "v1" });

            var baseUrl = $"{azureADConfig["Instance"]}{azureADConfig["Domain"]}/oauth2/v2.0";
            var apiScope = azureADConfig["ApiScope"] ?? string.Empty;

            var scopesDict = new Dictionary<string, string>
            {
                { apiScope, "Access the API as signed-in user" }
            };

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

        return services;
    }

    public static IServiceCollection AddCorsServices(this IServiceCollection services, IConfiguration configuration)
    {
        var corsOrigins = configuration.GetSection("CORS:Origins").Get<string[]>() ?? new[] { "https://localhost:4500" };

        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.WithOrigins(corsOrigins)
                      .AllowAnyMethod()
                      .AllowAnyHeader()
                      .AllowCredentials();
            });
        });

        return services;
    }

    public static IServiceCollection AddDatabaseServices(this IServiceCollection services, IConfiguration configuration)
    {
        var databaseProvider = configuration["DatabaseProvider"] ?? "";
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(databaseProvider))
        {
            throw new InvalidOperationException("Missing Configurations - Database connection provider not found!");
        }
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Missing Configurations - Connection String not found!");
        }

        if (databaseProvider == "SqlServer")
        {
            services.AddDbContext<ContentDbContext>(options =>
                options.UseSqlServer(connectionString,
                sqlServerOptionsAction: sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null);
                }));
        }
        else
        {
            services.AddDbContext<ContentDbContext>(options =>
                options.UseSqlite(connectionString));
        }

        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<ContentDbContext>());

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Add configuration options
        services.Configure<PaginationOptions>(configuration.GetSection(PaginationOptions.SectionName));
        
        // Add repositories
        services.AddScoped<IProductCategoryRepository, ProductCategoryRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();

        // Add domain services
        services.AddScoped<IProductCatalogDomainService, ProductCatalogDomainService>();

        // Add MediatR
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(CreateProductCategoryCommand).Assembly);
            cfg.RegisterServicesFromAssembly(typeof(CreateProductCategoryCommandHandler).Assembly);
        });

        // Add validation behavior
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        // Add AutoMapper
        services.AddAutoMapper(typeof(ContentMappingProfile));

        // Add validators
        services.AddScoped<IAddProductCategoryRequestValidator, AddProductCategoryRequestValidator>();
        services.AddScoped<IUpdateProductCategoryRequestValidator, UpdateProductCategoryRequestValidator>();
        services.AddScoped<IAddProductRequestValidator, AddProductRequestValidator>();
        services.AddScoped<IUpdateProductRequestValidator, UpdateProductRequestValidator>();

        return services;
    }
}