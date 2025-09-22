# TechConcepts - Architecture FAQ Guide

## Table of Contents
1. [Architecture Patterns and Design Patterns](#1-architecture-patterns-and-design-patterns)
2. [Domain Driven Design (DDD) Implementation](#2-domain-driven-design-ddd-implementation)
3. [Clean Architecture Implementation](#3-clean-architecture-implementation)
4. [Adding New Entities - Bounded Context Strategy](#4-adding-new-entities---bounded-context-strategy)
5. [Event-Driven Programming - Email Notifications](#5-event-driven-programming---email-notifications)
6. [Saga Pattern, DLQ, and Circuit Breaker Support](#6-saga-pattern-dlq-and-circuit-breaker-support)
7. [Additional Common Questions](#7-additional-common-questions)

---

## 1. Architecture Patterns and Design Patterns

### Architecture Patterns

| Pattern | Implementation | Example |
|---------|---------------|---------|
| **Clean Architecture** | Layers with dependency inversion | `ProductCatalog.Domain` → `ProductCatalog.Application` → `ProductCatalog.Infrastructure` → `ProductCatalog.API` |
| **CQRS (Command Query Responsibility Segregation)** | Separate commands and queries | `CreateProductCommand` vs `GetProductByIdQuery` |
| **Event-Driven Architecture** | Domain events with MediatR | `ProductCreatedEvent` published when product is created |
| **Repository Pattern** | Data access abstraction | `IProductRepository` interface with `ProductRepository` implementation |
| **Unit of Work Pattern** | Transaction management | `IUnitOfWork` in `ContentDbContext.SaveChangesAsync()` |

### Design Patterns

| Pattern | Implementation | Example |
|---------|---------------|---------|
| **Factory Pattern** | Entity creation with validation | `Product.TryCreate(productName, categoryId)` |
| **Result Pattern** | Error handling without exceptions | `Result<ProductName> TryCreate(string value)` |
| **Value Object Pattern** | Immutable domain concepts | `ProductName`, `ProductCategoryName` |
| **Domain Events Pattern** | Business event notifications | `ProductCreatedEvent`, `ProductUpdatedEvent` |
| **Specification Pattern** | Business rule encapsulation | Located in `SharedKernel.Domain.Specifications` |
| **Mediator Pattern** | Decoupled communication | MediatR for command/query handling |
| **Builder Pattern** | Complex object construction | Used in AutoMapper configurations |

### Architectural Styles

| Style | Implementation | Example |
|-------|---------------|---------|
| **Layered Architecture** | Clear separation of concerns | API → Application → Domain → Infrastructure |
| **Domain-Centric Architecture** | Business logic in domain layer | Domain entities contain business rules |
| **Microservices-Ready** | Bounded context design | ProductCatalog as independent bounded context |

---

## 2. Domain Driven Design (DDD) Implementation

### Core DDD Building Blocks

#### **Entities**
```csharp
// src/ProductCatalog.Domain/Entities/Product.cs
public class Product : AuditableEntity
{
    public ProductName ProductName { get; private set; }
    public int ProductCategoryId { get; private set; }
    
    // Rich domain behavior
    public void UpdateProductName(string productName)
    {
        var productNameResult = ProductName.TryCreate(productName);
        if (productNameResult.IsFailure)
            throw new DomainValidationException(productNameResult.Error);
            
        var oldName = ProductName.Value;
        ProductName = productNameResult.Value!;
        AddDomainEvent(new ProductUpdatedEvent(Id, oldName, ProductName.Value));
    }
}
```

#### **Value Objects**
```csharp
// src/ProductCatalog.Domain/ValueObjects/ProductName.cs
public class ProductName : ValueObject
{
    public string Value { get; private set; }
    
    // Immutability and validation
    public static ProductName Create(string value)
    {
        ValidateProductName(value);
        return new ProductName(value.Trim());
    }
    
    // Result pattern for better error handling
    public static Result<ProductName> TryCreate(string value)
    {
        try
        {
            var productName = Create(value);
            return Result<ProductName>.Success(productName);
        }
        catch (DomainValidationException ex)
        {
            return Result<ProductName>.Failure(ex.Message);
        }
    }
}
```

#### **Aggregates**
- **ProductCategory** serves as aggregate root
- Controls access to **Product** entities
- Maintains consistency boundaries
- Encapsulates business invariants

#### **Domain Services**
```csharp
// src/ProductCatalog.Domain/Services/IProductCatalogDomainService.cs
public interface IProductCatalogDomainService
{
    Task<Result<bool>> CanDeleteProductCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<Result<Product>> TransferProductToCategoryAsync(int productId, int newCategoryId, CancellationToken cancellationToken = default);
}
```

#### **Domain Events**
```csharp
// src/ProductCatalog.Domain/Events/ProductEvents.cs
public class ProductCreatedEvent : BaseDomainEvent
{
    public int ProductId { get; }
    public string ProductName { get; }
    public int ProductCategoryId { get; }
}
```

#### **Repositories**
```csharp
// Domain interface - src/ProductCatalog.Domain/Repositories/IProductRepository.cs
public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetByProductCategoryIdAsync(int productCategoryId, CancellationToken cancellationToken = default);
    Task<Product?> GetByNameAndProductCategoryAsync(string productName, int productCategoryId, CancellationToken cancellationToken = default);
}
```

### Bounded Context Implementation

The project implements **Content Bounded Context** with clear boundaries:
- **Language**: Product, ProductCategory, ProductName
- **Responsibilities**: Product catalog management
- **Boundaries**: No external dependencies in domain layer

---

## 3. Clean Architecture Implementation

### Dependency Flow
```
API (Controllers) → Application (Commands/Queries) → Domain (Entities/Services) ← Infrastructure (Repositories)
```

### Layer Responsibilities

#### **Domain Layer** (`ProductCatalog.Domain`)
```xml
<ItemGroup>
  <ProjectReference Include="..\SharedKernel\SharedKernel.csproj" />
</ItemGroup>
```
- **Zero external dependencies** (except SharedKernel)
- Contains business logic and rules
- Defines contracts (interfaces)

#### **Application Layer** (`ProductCatalog.Application`)
```xml
<ItemGroup>
  <ProjectReference Include="..\SharedKernel\SharedKernel.csproj" />
  <ProjectReference Include="..\ProductCatalog.Domain\ProductCatalog.Domain.csproj" />
</ItemGroup>
```
- Orchestrates domain operations
- Implements use cases (Commands/Queries)
- Handles cross-cutting concerns (validation, mapping)

#### **Infrastructure Layer** (`ProductCatalog.Infrastructure`)
- Implements domain contracts
- Data access, external services
- Framework-specific implementations

#### **Presentation Layer** (`ProductCatalog.API`)
- HTTP controllers
- Authentication/Authorization
- API-specific concerns

### Dependency Inversion Examples

```csharp
// Domain defines contract
public interface IProductRepository : IRepository<Product>

// Infrastructure implements
public class ProductRepository : BaseRepository<Product>, IProductRepository

// Application uses abstraction
public class CreateProductCommandHandler
{
    private readonly IProductRepository _productRepository; // Uses interface, not implementation
}
```

---

## 4. Adding New Entities - Bounded Context Strategy

### Scenario: Adding Customers, CustomerOrders, and OrderItems

#### **Recommended Approach: New Bounded Context**

Create a separate **Sales Bounded Context** because:
- Different domain language (Customer, Order vs Product, Category)
- Different business rules and lifecycles
- Independent data consistency requirements
- Potential for different scaling needs

### Solution Structure

```
src/
├── ProductCatalog.API/              # Existing - Product Catalog BC
├── ProductCatalog.Application/
├── ProductCatalog.Domain/
├── ProductCatalog.Infrastructure/
├── Sales.API/                       # New - Sales BC
├── Sales.Application/
├── Sales.Domain/
├── Sales.Infrastructure/
├── SharedKernel/                    # Common components
└── IntegrationEvents/               # Cross-BC communication
```

### Naming Strategy

#### **Projects**
```
{BoundedContext}.{Layer}
Examples:
- Sales.Domain
- Sales.Application  
- Sales.Infrastructure
- Sales.API
```

#### **Folders & Classes**
```csharp
// Sales.Domain/
├── Entities/
│   ├── Customer.cs
│   ├── CustomerOrder.cs (not just "Order" - context matters)
│   └── OrderItem.cs
├── ValueObjects/
│   ├── CustomerName.cs
│   ├── EmailAddress.cs
│   ├── OrderNumber.cs
│   └── Money.cs
├── Events/
│   ├── CustomerEvents.cs
│   ├── OrderEvents.cs
│   └── OrderItemEvents.cs
├── Repositories/
│   ├── ICustomerRepository.cs
│   └── ICustomerOrderRepository.cs
└── Services/
    └── ISalesOrderDomainService.cs
```

### Implementation Steps

#### **Step 1: Create Domain Entities**
```csharp
// Sales.Domain/Entities/Customer.cs
public class Customer : AuditableEntity
{
    public CustomerName CustomerName { get; private set; }
    public EmailAddress Email { get; private set; }
    
    private readonly List<CustomerOrder> _orders = new();
    public IReadOnlyCollection<CustomerOrder> Orders => _orders.AsReadOnly();
    
    public static Result<Customer> TryCreate(string customerName, string email)
    {
        // Validation and creation logic
    }
    
    public void PlaceOrder(CustomerOrder order)
    {
        _orders.Add(order);
        AddDomainEvent(new OrderPlacedEvent(Id, order.Id));
    }
}
```

#### **Step 2: Create Application Layer**
```csharp
// Sales.Application/Commands/CustomerCommands.cs
public class CreateCustomerCommand : ICommand<CustomerResponse>
{
    public string CustomerName { get; }
    public string Email { get; }
}

// Sales.Application/Handlers/CustomerCommandHandlers.cs
public class CreateCustomerCommandHandler : ICommandHandler<CreateCustomerCommand, CustomerResponse>
{
    // Implementation
}
```

#### **Step 3: Cross-Context Communication**
```csharp
// IntegrationEvents/ProductCatalogEvents.cs
public class ProductCreatedIntegrationEvent : IIntegrationEvent
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public int CategoryId { get; set; }
}

// Sales.Application/EventHandlers/ProductCreatedEventHandler.cs
public class ProductCreatedEventHandler : INotificationHandler<ProductCreatedIntegrationEvent>
{
    public async Task Handle(ProductCreatedIntegrationEvent notification, CancellationToken cancellationToken)
    {
        // Update sales catalog or trigger business processes
    }
}
```

### Alternative: Single Bounded Context

**When to use**: If Customer/Order are tightly coupled with ProductCatalog and share same business rules.

```
src/
├── ProductCatalog.Domain/
│   ├── Entities/
│   │   ├── Product.cs
│   │   ├── ProductCategory.cs
│   │   ├── Customer.cs           # Add here
│   │   ├── CustomerOrder.cs      # Add here
│   │   └── OrderItem.cs          # Add here
```

---

## 5. Event-Driven Programming - Email Notifications

### Current State
The project has **domain events infrastructure** but **missing event handlers**.

### Implementation Steps

#### **Step 1: Create Email Service**
```csharp
// SharedKernel/Application/IEmailService.cs
public interface IEmailService
{
    Task SendProductCreatedNotificationAsync(int productId, string productName, CancellationToken cancellationToken = default);
}

// ProductCatalog.Infrastructure/Services/EmailService.cs
public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly IConfiguration _configuration;
    
    public async Task SendProductCreatedNotificationAsync(int productId, string productName, CancellationToken cancellationToken = default)
    {
        // Send email logic (SMTP, SendGrid, etc.)
        _logger.LogInformation("Sending product created notification for {ProductName}", productName);
        
        // Email implementation
        var emailContent = $"New product '{productName}' has been added to the catalog.";
        await SendEmailAsync("admin@company.com", "New Product Added", emailContent);
    }
}
```

#### **Step 2: Create Event Handler**
```csharp
// ProductCatalog.Application/EventHandlers/ProductEventHandlers.cs
public class ProductCreatedEventHandler : INotificationHandler<ProductCreatedEvent>
{
    private readonly IEmailService _emailService;
    private readonly ILoggingService _logger;
    
    public ProductCreatedEventHandler(IEmailService emailService, ILoggingService logger)
    {
        _emailService = emailService;
        _logger = logger;
    }
    
    public async Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Handling ProductCreatedEvent for Product ID: {ProductId}", notification.ProductId);
            
            await _emailService.SendProductCreatedNotificationAsync(
                notification.ProductId, 
                notification.ProductName, 
                cancellationToken);
                
            _logger.LogInformation("Successfully sent email notification for Product ID: {ProductId}", notification.ProductId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email notification for Product ID: {ProductId}", notification.ProductId);
            // Don't rethrow - email failure shouldn't break product creation
        }
    }
}
```

#### **Step 3: Register Services**
```csharp
// ProductCatalog.API/Extensions/ServiceCollectionExtensions.cs
public static IServiceCollection AddApplicationServices(this IServiceCollection services)
{
    services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateProductCommand).Assembly));
    services.AddScoped<IEmailService, EmailService>();
    
    return services;
}
```

#### **Step 4: Configuration**
```json
// appsettings.json
{
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "FromEmail": "noreply@company.com",
    "FromName": "Product Catalog System"
  }
}
```

### Event Flow
```
1. Product.TryCreate() → AddDomainEvent(new ProductCreatedEvent())
2. ContentDbContext.SaveChangesAsync() → Publishes events via MediatR
3. ProductCreatedEventHandler.Handle() → IEmailService.SendEmail()
```

---

## 6. Saga Pattern, DLQ, and Circuit Breaker Support

### Current State Analysis

| Pattern | Current Support | Implementation Status |
|---------|-----------------|----------------------|
| **Saga Pattern** | ❌ Not Implemented | Infrastructure present, needs implementation |
| **Dead Letter Queue (DLQ)** | ❌ Not Implemented | Requires message broker integration |
| **Circuit Breaker** | ❌ Not Implemented | Needs resilience framework |

### Implementation Strategy

#### **Saga Pattern Implementation**

**Use Case**: Customer Order Processing
```csharp
// Sales.Application/Sagas/OrderProcessingSaga.cs
public class OrderProcessingSaga : INotificationHandler<OrderCreatedEvent>,
                                   INotificationHandler<PaymentProcessedEvent>,
                                   INotificationHandler<InventoryReservedEvent>
{
    private readonly ISagaRepository _sagaRepository;
    private readonly IMediator _mediator;
    
    public async Task Handle(OrderCreatedEvent notification, CancellationToken cancellationToken)
    {
        var saga = new OrderProcessingSagaState
        {
            OrderId = notification.OrderId,
            Status = SagaStatus.Started,
            Steps = new List<SagaStep>
            {
                new SagaStep { Name = "ProcessPayment", Status = StepStatus.Pending },
                new SagaStep { Name = "ReserveInventory", Status = StepStatus.Pending },
                new SagaStep { Name = "SendConfirmation", Status = StepStatus.Pending }
            }
        };
        
        await _sagaRepository.SaveAsync(saga);
        
        // Start first step
        await _mediator.Publish(new ProcessPaymentCommand(notification.OrderId, notification.Amount));
    }
    
    public async Task Handle(PaymentProcessedEvent notification, CancellationToken cancellationToken)
    {
        var saga = await _sagaRepository.GetByOrderIdAsync(notification.OrderId);
        saga.CompleteStep("ProcessPayment");
        
        if (notification.Success)
        {
            await _mediator.Publish(new ReserveInventoryCommand(notification.OrderId));
        }
        else
        {
            // Compensate - cancel order
            await _mediator.Publish(new CancelOrderCommand(notification.OrderId));
        }
        
        await _sagaRepository.SaveAsync(saga);
    }
}
```

#### **Dead Letter Queue (DLQ) Implementation**

**Option 1: Using MassTransit + RabbitMQ**
```csharp
// Program.cs
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.ConfigureEndpoints(context);
        
        // DLQ Configuration
        cfg.ReceiveEndpoint("product-events", e =>
        {
            e.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));
            e.UseInMemoryOutbox();
            
            // Dead letter configuration
            e.ConfigureDeadLetterQueueDeadLetterTransport();
        });
    });
});
```

**Option 2: Custom DLQ with Entity Framework**
```csharp
// SharedKernel/Infrastructure/DeadLetterQueue/DeadLetterMessage.cs
public class DeadLetterMessage : BaseEntity
{
    public string MessageType { get; set; }
    public string MessageBody { get; set; }
    public string ErrorMessage { get; set; }
    public int RetryCount { get; set; }
    public DateTime FirstAttemptAt { get; set; }
    public DateTime LastAttemptAt { get; set; }
}

// SharedKernel/Infrastructure/DeadLetterQueue/IDeadLetterQueueService.cs
public interface IDeadLetterQueueService
{
    Task AddToDeadLetterQueueAsync<T>(T message, string errorMessage, CancellationToken cancellationToken = default);
    Task<IEnumerable<DeadLetterMessage>> GetDeadLetterMessagesAsync(CancellationToken cancellationToken = default);
    Task RetryDeadLetterMessageAsync(int messageId, CancellationToken cancellationToken = default);
}
```

#### **Circuit Breaker Implementation**

**Using Polly Framework**
```csharp
// SharedKernel/Infrastructure/Resilience/CircuitBreakerService.cs
public class CircuitBreakerService
{
    private readonly IAsyncPolicy _circuitBreakerPolicy;
    
    public CircuitBreakerService()
    {
        _circuitBreakerPolicy = Policy
            .Handle<HttpRequestException>()
            .Or<TaskCanceledException>()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 3,
                durationOfBreak: TimeSpan.FromSeconds(30),
                onBreak: (exception, duration) =>
                {
                    // Log circuit breaker opened
                },
                onReset: () =>
                {
                    // Log circuit breaker closed
                });
    }
    
    public async Task<T> ExecuteWithCircuitBreakerAsync<T>(Func<Task<T>> operation)
    {
        return await _circuitBreakerPolicy.ExecuteAsync(operation);
    }
}

// Example usage in EmailService
public class EmailService : IEmailService
{
    private readonly CircuitBreakerService _circuitBreaker;
    
    public async Task SendProductCreatedNotificationAsync(int productId, string productName, CancellationToken cancellationToken = default)
    {
        await _circuitBreaker.ExecuteWithCircuitBreakerAsync(async () =>
        {
            // Email sending logic
            await SendEmailAsync("admin@company.com", "New Product Added", $"Product {productName} added");
        });
    }
}
```

### Required NuGet Packages
```xml
<!-- For Saga Pattern -->
<PackageReference Include="MassTransit" Version="8.1.0" />
<PackageReference Include="MassTransit.RabbitMQ" Version="8.1.0" />

<!-- For Circuit Breaker -->
<PackageReference Include="Polly" Version="7.2.4" />
<PackageReference Include="Microsoft.Extensions.Http.Polly" Version="7.0.0" />

<!-- For DLQ (if using Azure Service Bus) -->
<PackageReference Include="Azure.Messaging.ServiceBus" Version="7.15.0" />
```

---

## 7. Additional Common Questions

### Q7.1: How to implement caching in this architecture?

**Answer**: Implement at Application layer
```csharp
// ProductCatalog.Application/Services/ICacheService.cs
public interface ICacheService
{
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);
    Task SetAsync<T>(string key, T value, TimeSpan expiration, CancellationToken cancellationToken = default);
}

// Usage in Query Handler
public class GetProductByIdQueryHandler : IQueryHandler<GetProductByIdQuery, GetProductResponse>
{
    private readonly ICacheService _cacheService;
    private readonly IProductRepository _repository;
    
    public async Task<GetProductResponse> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"product:{request.Id}";
        var cachedProduct = await _cacheService.GetAsync<GetProductResponse>(cacheKey, cancellationToken);
        
        if (cachedProduct != null)
            return cachedProduct;
            
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken);
        var response = _mapper.Map<GetProductResponse>(product);
        
        await _cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(10), cancellationToken);
        return response;
    }
}
```

### Q7.2: How to implement authentication and authorization?

**Answer**: Already scaffolded in API layer
```csharp
// ProductCatalog.API/Controllers/ProductsController.cs
[ApiController]
[Route("api/catalog/products")]
[Authorize] // Uncomment this line
public class ProductsController : ControllerBase
{
    private readonly string _userId;
    
    public ProductsController(IHttpContextAccessor httpContextAccessor, ...)
    {
        _userId = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown";
    }
}
```

### Q7.3: How to implement database migrations?

**Answer**: Using Entity Framework migrations
```bash
# From ProductCatalog.Infrastructure directory
dotnet ef migrations add AddNewEntity --startup-project ../ProductCatalog.API
dotnet ef database update --startup-project ../ProductCatalog.API
```

### Q7.4: How to implement integration testing?

**Answer**: Create test projects with proper setup
```csharp
// Tests/ProductCatalog.IntegrationTests/ProductControllerTests.cs
public class ProductControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    
    [Fact]
    public async Task CreateProduct_ShouldReturnCreatedProduct()
    {
        // Arrange
        var client = _factory.CreateClient();
        var command = new CreateProductCommand("Test Product", 1, "test-user");
        
        // Act
        var response = await client.PostAsJsonAsync("/api/catalog/products", command);
        
        // Assert
        response.EnsureSuccessStatusCode();
        var product = await response.Content.ReadFromJsonAsync<GetProductResponse>();
        Assert.Equal("Test Product", product.ProductName);
    }
}
```

### Q7.5: How to implement logging and monitoring?

**Answer**: Already implemented with structured logging
```csharp
// Example usage
public class CreateProductCommandHandler
{
    private readonly ILoggingService _logger;
    
    public async Task<GetProductResponse> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var logContext = LogContext.Create("CreateProduct");
        
        _logger.LogOperationStart<Product>(logContext, 
            "Creating product with name: {ProductName} for category: {CategoryId}", 
            request.ProductName, request.ProductCategoryId);
            
        // Business logic...
        
        _logger.LogOperationSuccess<Product>(logContext, 
            "Successfully created product with ID: {ProductId}", 
            createdProduct.Id);
    }
}
```

### Q7.6: How to implement API versioning?

**Answer**: Add versioning support
```csharp
// Program.cs
builder.Services.AddApiVersioning(opt =>
{
    opt.DefaultApiVersion = new ApiVersion(1, 0);
    opt.AssumeDefaultVersionWhenUnspecified = true;
    opt.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new QueryStringApiVersionReader("version"),
        new HeaderApiVersionReader("X-Version")
    );
});

// Controller
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/catalog/products")]
public class ProductsController : ControllerBase
```

---

## Summary

This architecture provides:
- ✅ **Solid DDD Foundation** with proper entities, value objects, and domain services
- ✅ **Clean Architecture** with clear layer separation and dependency inversion
- ✅ **CQRS Implementation** with separate commands and queries
- ✅ **Event Infrastructure** ready for event-driven programming
- ✅ **Microservices Readiness** with bounded context design
- ⚠️ **Extensibility Points** for Saga, DLQ, and Circuit Breaker patterns

The codebase is **production-ready** and follows industry best practices. The missing pieces (event handlers, resilience patterns) can be added incrementally without architectural changes.