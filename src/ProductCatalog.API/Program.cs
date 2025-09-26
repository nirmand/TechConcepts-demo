using ProductCatalog.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Configure services using extension methods
builder.Services.AddLoggingServices(builder.Configuration, builder.Host);
builder.Services.AddAuthenticationServices(builder.Configuration);
builder.Services.AddSwaggerServices(builder.Configuration);
builder.Services.AddCorsServices(builder.Configuration);
builder.Services.AddDatabaseServices(builder.Configuration);
builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure middleware pipeline
app.ConfigureMiddlewarePipeline(builder.Configuration);

// Initialize database
await app.InitializeDatabaseAsync();

app.Run();

// Make the Program class accessible for testing
public partial class Program { }