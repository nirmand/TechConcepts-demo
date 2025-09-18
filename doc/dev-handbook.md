# TechConcepts - Developer Handbook

## Table of Contents
1. [Architecture Overview](#architecture-overview)
2. [Project Structure](#project-structure)
3. [Adding New Independent Entity](#adding-new-independent-entity)
4. [Adding Related Entities](#adding-related-entities)
5. [Development Guidelines](#development-guidelines)

## Architecture Overview

This application follows **Clean Architecture** principles with **Domain-Driven Design (DDD)** patterns, implementing **CQRS** (Command Query Responsibility Segregation) and **Event-Driven Architecture**.

### Architecture Diagram

```mermaid
graph TD
    subgraph "Presentation Layer"
        API[ProductCatalog.API<br/>Controllers, Middleware, Authentication]
    end
    
    subgraph "Application Layer"
        APP[ProductCatalog.Application<br/>Commands, Queries, Handlers, DTOs, Validators]
    end
    
    subgraph "Domain Layer"
        DOMAIN[ProductCatalog.Domain<br/>Entities, Value Objects, Events, Services]
        SHARED[SharedKernel<br/>Base Classes, Interfaces, Exceptions]
    end
    
    subgraph "Infrastructure Layer"
        INFRA[ProductCatalog.Infrastructure<br/>Repositories, DbContext, Services]
        DB[(Database<br/>SQLite/SQL Server)]
    end
    
    API --> APP
    APP --> DOMAIN
    APP --> SHARED
    APP --> INFRA
    INFRA --> DOMAIN
    INFRA --> SHARED
    INFRA --> DB    
```

### Dependency Flow

```mermaid
graph LR
    A[Presentation] --> B[Application]
    B --> C[Domain]
    B --> D[Infrastructure]
    D --> C
    C --> E[SharedKernel]
    D --> E
    B --> E
```

## Project Structure

```
src/
├── ProductCatalog.API/              # 🌐 Web API (Controllers, Middleware)
├── ProductCatalog.Application/      # 📋 Use Cases (Commands, Queries, Handlers)
├── ProductCatalog.Domain/          # 🏛️ Business Logic (Entities, Value Objects)
├── ProductCatalog.Infrastructure/  # 🔧 Data Access (Repositories, DbContext)
├── SharedKernel/                   # 🔗 Common Components
```

### Key Components

| Component | Responsibility | Example |
|-----------|---------------|---------|
| **Entities** | Business objects with identity | [`ProductCategory`](src/ProductCatalog.Domain/Entities/ProductCategory.cs), [`Product`](src/ProductCatalog.Domain/Entities/Product.cs) |
| **Value Objects** | Immutable objects without identity | [`ProductName`](src/ProductCatalog.Domain/ValueObjects/ProductName.cs) |
| **Aggregates** | Consistency boundaries | [`ProductCategory`](src/ProductCatalog.Domain/Entities/ProductCategory.cs) (root) |
| **Commands** | Write operations | [`CreateProductCategoryCommand`](src/ProductCatalog.Application/Commands/ProductCategoryCommands.cs) |
| **Queries** | Read operations | [`GetAllProductCategoriesQuery`](src/ProductCatalog.Application/Queries/ProductCategoryQueries.cs) |
| **Handlers** | Command/Query processors | [`CreateProductCategoryCommandHandler`](src/ProductCatalog.Application/Handlers/ProductCategoryCommandHandlers.cs) |
| **Repositories** | Data access abstractions | [`IProductCategoryRepository`](src/ProductCatalog.Domain/Repositories/IProductCategoryRepository.cs) |

## Adding New Independent Entity

Let's walk through adding a **Customer** entity as an example.

### Step 1: Domain Layer

#### 1.1 Create Value Objects
```csharp
// src/ProductCatalog.Domain/ValueObjects/CustomerName.cs
public class CustomerName : ValueObject
{
    public string Value { get; private set; }

    private CustomerName(string value)
    {
        Value = value;
    }

    public static CustomerName Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainValidationException("Customer name cannot be empty");
        
        if (value.Length > 100)
            throw new DomainValidationException("Customer name cannot exceed 100 characters");

        return new CustomerName(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
```

#### 1.2 Create Domain Events
```csharp
// src/ProductCatalog.Domain/Events/CustomerEvents.cs
public class CustomerCreatedEvent : BaseDomainEvent
{
    public int CustomerId { get; }
    public string CustomerName { get; }
    public string Email { get; }

    public CustomerCreatedEvent(int customerId, string customerName, string email)
    {
        CustomerId = customerId;
        CustomerName = customerName;
        Email = email;
    }
}
```

#### 1.3 Create Entity
```csharp
// src/ProductCatalog.Domain/Entities/Customer.cs
public class Customer : AuditableEntity
{
    public CustomerName CustomerName { get; private set; } = CustomerName.Create("Default");
    public string Email { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;

    // Private constructor for EF Core
    private Customer() { }

    public Customer(string customerName, string email, string phoneNumber = "")
    {
        CustomerName = CustomerName.Create(customerName);
        Email = email;
        PhoneNumber = phoneNumber;
        AddDomainEvent(new CustomerCreatedEvent(Id, CustomerName.Value, email));
    }

    public void UpdateCustomerName(string customerName)
    {
        CustomerName = CustomerName.Create(customerName);
        AddDomainEvent(new CustomerUpdatedEvent(Id, CustomerName.Value));
    }

    public void UpdateEmail(string email)
    {
        Email = email;
        AddDomainEvent(new CustomerUpdatedEvent(Id, CustomerName.Value));
    }
}
```

#### 1.4 Create Repository Interface
```csharp
// src/ProductCatalog.Domain/Repositories/ICustomerRepository.cs
public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IEnumerable<Customer>> GetByNameAsync(string name, CancellationToken cancellationToken = default);
}
```

### Step 2: Infrastructure Layer

#### 2.1 Create Repository Implementation
```csharp
// src/ProductCatalog.Infrastructure/Repositories/CustomerRepository.cs
public class CustomerRepository : BaseRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(ContentDbContext context) : base(context) { }

    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(c => c.Email == email, cancellationToken);
    }

    public async Task<IEnumerable<Customer>> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await DbSet.Where(c => c.CustomerName.Value.Contains(name))
                         .ToListAsync(cancellationToken);
    }
}
```

#### 2.2 Create EF Configuration
```csharp
// src/ProductCatalog.Infrastructure/Data/Configurations/CustomerConfiguration.cs
public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("ID")
            .ValueGeneratedOnAdd();

        builder.Property(c => c.CustomerName)
            .IsRequired()
            .HasMaxLength(100)
            .HasConversion(
                v => v.Value,
                v => CustomerName.Create(v));

        builder.Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(c => c.PhoneNumber)
            .HasMaxLength(20);

        // Unique constraints
        builder.HasIndex(c => c.Email).IsUnique();
        builder.HasIndex(c => c.CustomerName).IsUnique();

        // Ignore domain events
        builder.Ignore(c => c.DomainEvents);
    }
}
```

#### 2.3 Update DbContext
```csharp
// Update src/ProductCatalog.Infrastructure/Data/ContentDbContext.cs
public class ContentDbContext : DbContext, IUnitOfWork
{
    public DbSet<ProductCategory> ProductCategories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Customer> Customers { get; set; } // Add this line

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new ProductCategoryConfiguration());
        modelBuilder.ApplyConfiguration(new ProductConfiguration());
        modelBuilder.ApplyConfiguration(new CustomerConfiguration()); // Add this line
    }
}
```

### Step 3: Application Layer

#### 3.1 Create DTOs
```csharp
// src/ProductCatalog.Application/DTOs/CustomerDtos.cs
public class AddCustomerRequest
{
    public string CustomerName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
}

public class GetCustomerResponse
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public string? CreatedBy { get; set; }
}
```

#### 3.2 Create Commands and Queries
```csharp
// src/ProductCatalog.Application/Commands/CustomerCommands.cs
public class CreateCustomerCommand : ICommand<GetCustomerResponse>
{
    public string CustomerName { get; }
    public string Email { get; }
    public string PhoneNumber { get; }
    public string CreatedBy { get; }

    public CreateCustomerCommand(string customerName, string email, string phoneNumber, string userId)
    {
        CustomerName = customerName;
        Email = email;
        PhoneNumber = phoneNumber;
        CreatedBy = userId;
    }
}
```

#### 3.3 Create Handlers
```csharp
// src/ProductCatalog.Application/Handlers/CustomerCommandHandlers.cs
public class CreateCustomerCommandHandler : ICommandHandler<CreateCustomerCommand, GetCustomerResponse>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILoggingService _logger;

    public CreateCustomerCommandHandler(
        ICustomerRepository customerRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILoggingService logger)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<GetCustomerResponse> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var logContext = LogContext.Create("CreateCustomer");
        
        try
        {
            // Check if customer with email already exists
            var existingCustomer = await _customerRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (existingCustomer != null)
            {
                throw new DuplicateEntityException(nameof(Customer), nameof(Customer.Email), request.Email);
            }

            // Create domain entity
            var customer = new Customer(request.CustomerName, request.Email, request.PhoneNumber);
            customer.CreatedBy = request.CreatedBy;

            // Save to repository
            var createdCustomer = await _customerRepository.AddAsync(customer, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogOperationSuccess<Customer>(logContext, "Successfully created customer with ID: {CustomerId}", createdCustomer.Id);

            return _mapper.Map<GetCustomerResponse>(createdCustomer);
        }
        catch (Exception ex)
        {
            _logger.LogOperationError<Customer>(logContext, ex, "Error creating customer");
            throw;
        }
    }
}
```

#### 3.4 Create Validators
```csharp
// src/ProductCatalog.Application/Validators/CustomerValidators.cs
public class AddCustomerRequestValidator : AbstractValidator<AddCustomerRequest>
{
    public AddCustomerRequestValidator()
    {
        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("Customer name is required")
            .MaximumLength(100).WithMessage("Customer name cannot exceed 100 characters");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format")
            .MaximumLength(255).WithMessage("Email cannot exceed 255 characters");

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(20).WithMessage("Phone number cannot exceed 20 characters");
    }
}
```

#### 3.5 Update AutoMapper Profile
```csharp
// Update src/ProductCatalog.Application/Mappings/ContentMappingProfile.cs
public class ContentMappingProfile : Profile
{
    public ContentMappingProfile()
    {
        // Existing mappings...
        
        // Customer mappings
        CreateMap<Customer, GetCustomerResponse>();
        CreateMap<AddCustomerRequest, Customer>()
            .ConstructUsing(src => new Customer(src.CustomerName, src.Email, src.PhoneNumber));
    }
}
```

### Step 4: API Layer

#### 4.1 Create Controller
```csharp
// src/ProductCatalog.API/Controllers/CustomersController.cs
[ApiController]
[Route("api/catalog/customers")]
public class CustomersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IValidator<AddCustomerRequest> _addCustomerValidator;
    private readonly string _userId = String.Empty;

    public CustomersController(
        IHttpContextAccessor httpContextAccessor,
        IMediator mediator,
        IValidator<AddCustomerRequest> addCustomerValidator)
    {
        _mediator = mediator;
        _addCustomerValidator = addCustomerValidator;
        
        var user = httpContextAccessor.HttpContext?.User;
        _userId = user?.FindFirst("sub")?.Value ?? 
                  user?.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value ?? 
                  "system";
    }

    [HttpPost]
    public async Task<ActionResult<GetCustomerResponse>> CreateCustomer([FromBody] AddCustomerRequest request)
    {
        var validationResult = await _addCustomerValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var command = new CreateCustomerCommand(request.CustomerName, request.Email, request.PhoneNumber, _userId);
        var result = await _mediator.Send(command);
        
        return CreatedAtAction(nameof(GetCustomer), new { id = result.Id }, result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetCustomerResponse>> GetCustomer(int id)
    {
        var query = new GetCustomerByIdQuery(id);
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
```

### Step 5: Register Dependencies

```csharp
// Update src/ProductCatalog.API/Program.cs
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IValidator<AddCustomerRequest>, AddCustomerRequestValidator>();
```

### Step 6: Create Migration

```bash
dotnet ef migrations add AddCustomerEntity \
  --project ProductCatalog.Infrastructure \
  --startup-project ProductCatalog.API \
  --output-dir Data\SQLServer-Migrations
```

## Adding Related Entities

Now let's add **CustomerOrder** and **CustomerOrderItem** entities that relate to our existing Customer and Product entities.

### Step 1: Domain Layer - Create Related Entities

#### 1.1 Create CustomerOrder Aggregate Root
```csharp
// src/ProductCatalog.Domain/Entities/CustomerOrder.cs
public class CustomerOrder : AuditableEntity
{
    private readonly List<CustomerOrderItem> _orderItems = new();

    public int CustomerId { get; private set; }
    public string OrderNumber { get; private set; } = string.Empty;
    public DateTime OrderDate { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }

    // Navigation properties
    public Customer Customer { get; private set; } = null!;
    public IReadOnlyCollection<CustomerOrderItem> OrderItems => _orderItems.AsReadOnly();

    private CustomerOrder() { }

    public CustomerOrder(int customerId, string orderNumber)
    {
        CustomerId = customerId;
        OrderNumber = orderNumber;
        OrderDate = DateTime.UtcNow;
        Status = OrderStatus.Pending;
        TotalAmount = 0;
        AddDomainEvent(new CustomerOrderCreatedEvent(Id, customerId, orderNumber));
    }

    public CustomerOrderItem AddOrderItem(int productId, string productName, int quantity, decimal unitPrice)
    {
        if (_orderItems.Any(item => item.ProductId == productId))
        {
            throw new BusinessRuleViolationException("Product already exists in order");
        }

        var orderItem = new CustomerOrderItem(Id, productId, productName, quantity, unitPrice);
        _orderItems.Add(orderItem);
        
        RecalculateTotalAmount();
        AddDomainEvent(new OrderItemAddedEvent(Id, productId, quantity, unitPrice));
        
        return orderItem;
    }

    public void RemoveOrderItem(int productId)
    {
        var item = _orderItems.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
        {
            throw new EntityNotFoundException(nameof(CustomerOrderItem), productId);
        }

        _orderItems.Remove(item);
        RecalculateTotalAmount();
        AddDomainEvent(new OrderItemRemovedEvent(Id, productId));
    }

    public void UpdateOrderStatus(OrderStatus status)
    {
        var oldStatus = Status;
        Status = status;
        AddDomainEvent(new OrderStatusChangedEvent(Id, oldStatus, status));
    }

    private void RecalculateTotalAmount()
    {
        TotalAmount = _orderItems.Sum(item => item.TotalPrice);
    }
}

public enum OrderStatus
{
    Pending = 1,
    Confirmed = 2,
    Shipped = 3,
    Delivered = 4,
    Cancelled = 5
}
```

#### 1.2 Create CustomerOrderItem Entity
```csharp
// src/ProductCatalog.Domain/Entities/CustomerOrderItem.cs
public class CustomerOrderItem : BaseEntity
{
    public int CustomerOrderId { get; private set; }
    public int ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TotalPrice => Quantity * UnitPrice;

    // Navigation properties
    public CustomerOrder CustomerOrder { get; private set; } = null!;
    public Product Product { get; private set; } = null!;

    private CustomerOrderItem() { }

    public CustomerOrderItem(int customerOrderId, int productId, string productName, int quantity, decimal unitPrice)
    {
        if (quantity <= 0)
            throw new DomainValidationException("Quantity must be greater than zero");
        
        if (unitPrice < 0)
            throw new DomainValidationException("Unit price cannot be negative");

        CustomerOrderId = customerOrderId;
        ProductId = productId;
        ProductName = productName;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public void UpdateQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new DomainValidationException("Quantity must be greater than zero");
        
        Quantity = quantity;
    }
}
```

### Step 2: Create Domain Events
```csharp
// src/ProductCatalog.Domain/Events/CustomerOrderEvents.cs
public class CustomerOrderCreatedEvent : BaseDomainEvent
{
    public int OrderId { get; }
    public int CustomerId { get; }
    public string OrderNumber { get; }

    public CustomerOrderCreatedEvent(int orderId, int customerId, string orderNumber)
    {
        OrderId = orderId;
        CustomerId = customerId;
        OrderNumber = orderNumber;
    }
}

public class OrderItemAddedEvent : BaseDomainEvent
{
    public int OrderId { get; }
    public int ProductId { get; }
    public int Quantity { get; }
    public decimal UnitPrice { get; }

    public OrderItemAddedEvent(int orderId, int productId, int quantity, decimal unitPrice)
    {
        OrderId = orderId;
        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }
}

public class OrderStatusChangedEvent : BaseDomainEvent
{
    public int OrderId { get; }
    public OrderStatus OldStatus { get; }
    public OrderStatus NewStatus { get; }

    public OrderStatusChangedEvent(int orderId, OrderStatus oldStatus, OrderStatus newStatus)
    {
        OrderId = orderId;
        OldStatus = oldStatus;
        NewStatus = newStatus;
    }
}
```

### Step 3: Infrastructure Layer

#### 3.1 Create Repository Interfaces
```csharp
// src/ProductCatalog.Domain/Repositories/ICustomerOrderRepository.cs
public interface ICustomerOrderRepository : IRepository<CustomerOrder>
{
    Task<IEnumerable<CustomerOrder>> GetByCustomerIdAsync(int customerId, CancellationToken cancellationToken = default);
    Task<CustomerOrder?> GetByOrderNumberAsync(string orderNumber, CancellationToken cancellationToken = default);
    Task<CustomerOrder?> GetWithItemsAsync(int orderId, CancellationToken cancellationToken = default);
}
```

#### 3.2 Create Repository Implementation
```csharp
// src/ProductCatalog.Infrastructure/Repositories/CustomerOrderRepository.cs
public class CustomerOrderRepository : BaseRepository<CustomerOrder>, ICustomerOrderRepository
{
    public CustomerOrderRepository(ContentDbContext context) : base(context) { }

    public async Task<IEnumerable<CustomerOrder>> GetByCustomerIdAsync(int customerId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(o => o.CustomerId == customerId)
            .Include(o => o.OrderItems)
            .Include(o => o.Customer)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<CustomerOrder?> GetByOrderNumberAsync(string orderNumber, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(o => o.OrderItems)
            .Include(o => o.Customer)
            .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber, cancellationToken);
    }

    public async Task<CustomerOrder?> GetWithItemsAsync(int orderId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.Customer)
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
    }
}
```

#### 3.3 Create EF Configurations
```csharp
// src/ProductCatalog.Infrastructure/Data/Configurations/CustomerOrderConfiguration.cs
public class CustomerOrderConfiguration : IEntityTypeConfiguration<CustomerOrder>
{
    public void Configure(EntityTypeBuilder<CustomerOrder> builder)
    {
        builder.ToTable("CustomerOrders");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id)
            .HasColumnName("ID")
            .ValueGeneratedOnAdd();

        builder.Property(o => o.OrderNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(o => o.OrderDate)
            .IsRequired();

        builder.Property(o => o.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(o => o.TotalAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        // Relationships
        builder.HasOne(o => o.Customer)
            .WithMany()
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(o => o.OrderItems)
            .WithOne(oi => oi.CustomerOrder)
            .HasForeignKey(oi => oi.CustomerOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(o => o.OrderNumber).IsUnique();
        builder.HasIndex(o => o.CustomerId);

        // Ignore domain events
        builder.Ignore(o => o.DomainEvents);
    }
}

// src/ProductCatalog.Infrastructure/Data/Configurations/CustomerOrderItemConfiguration.cs
public class CustomerOrderItemConfiguration : IEntityTypeConfiguration<CustomerOrderItem>
{
    public void Configure(EntityTypeBuilder<CustomerOrderItem> builder)
    {
        builder.ToTable("CustomerOrderItems");

        builder.HasKey(oi => oi.Id);

        builder.Property(oi => oi.Id)
            .HasColumnName("ID")
            .ValueGeneratedOnAdd();

        builder.Property(oi => oi.ProductName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(oi => oi.Quantity)
            .IsRequired();

        builder.Property(oi => oi.UnitPrice)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        // Relationships
        builder.HasOne(oi => oi.Product)
            .WithMany()
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // Computed column for TotalPrice (read-only)
        builder.Property(oi => oi.TotalPrice)
            .HasComputedColumnSql("[Quantity] * [UnitPrice]");

        // Ignore domain events
        builder.Ignore(oi => oi.DomainEvents);
    }
}
```

### Step 4: Update DbContext and Relationships

```csharp
// Update src/ProductCatalog.Infrastructure/Data/ContentDbContext.cs
public class ContentDbContext : DbContext, IUnitOfWork
{
    public DbSet<ProductCategory> ProductCategories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<CustomerOrder> CustomerOrders { get; set; }
    public DbSet<CustomerOrderItem> CustomerOrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new ProductCategoryConfiguration());
        modelBuilder.ApplyConfiguration(new ProductConfiguration());
        modelBuilder.ApplyConfiguration(new CustomerConfiguration());
        modelBuilder.ApplyConfiguration(new CustomerOrderConfiguration());
        modelBuilder.ApplyConfiguration(new CustomerOrderItemConfiguration());
    }
}
```

### Step 5: Application Layer for Related Entities

#### 5.1 Create DTOs
```csharp
// src/ProductCatalog.Application/DTOs/CustomerOrderDtos.cs
public class CreateCustomerOrderRequest
{
    public int CustomerId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public List<CreateOrderItemRequest> OrderItems { get; set; } = new();
}

public class CreateOrderItemRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class GetCustomerOrderResponse
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public List<GetOrderItemResponse> OrderItems { get; set; } = new();
}

public class GetOrderItemResponse
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}
```

#### 5.2 Create Commands and Handlers
```csharp
// src/ProductCatalog.Application/Commands/CustomerOrderCommands.cs
public class CreateCustomerOrderCommand : ICommand<GetCustomerOrderResponse>
{
    public int CustomerId { get; }
    public string OrderNumber { get; }
    public List<CreateOrderItemRequest> OrderItems { get; }
    public string CreatedBy { get; }

    public CreateCustomerOrderCommand(int customerId, string orderNumber, List<CreateOrderItemRequest> orderItems, string userId)
    {
        CustomerId = customerId;
        OrderNumber = orderNumber;
        OrderItems = orderItems ?? new List<CreateOrderItemRequest>();
        CreatedBy = userId;
    }
}

// Handler
public class CreateCustomerOrderCommandHandler : ICommandHandler<CreateCustomerOrderCommand, GetCustomerOrderResponse>
{
    private readonly ICustomerOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILoggingService _logger;

    public async Task<GetCustomerOrderResponse> Handle(CreateCustomerOrderCommand request, CancellationToken cancellationToken)
    {
        var logContext = LogContext.Create("CreateCustomerOrder");
        
        try
        {
            // Validate customer exists
            var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);
            if (customer == null)
            {
                throw new EntityNotFoundException(nameof(Customer), request.CustomerId);
            }

            // Create order
            var order = new CustomerOrder(request.CustomerId, request.OrderNumber);
            order.CreatedBy = request.CreatedBy;

            // Add order items
            foreach (var itemRequest in request.OrderItems)
            {
                var product = await _productRepository.GetByIdAsync(itemRequest.ProductId, cancellationToken);
                if (product == null)
                {
                    throw new EntityNotFoundException(nameof(Product), itemRequest.ProductId);
                }

                order.AddOrderItem(itemRequest.ProductId, product.ProductName.Value, itemRequest.Quantity, itemRequest.UnitPrice);
            }

            // Save order
            var createdOrder = await _orderRepository.AddAsync(order, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogOperationSuccess<CustomerOrder>(logContext, "Successfully created order with ID: {OrderId}", createdOrder.Id);

            return _mapper.Map<GetCustomerOrderResponse>(createdOrder);
        }
        catch (Exception ex)
        {
            _logger.LogOperationError<CustomerOrder>(logContext, ex, "Error creating customer order");
            throw;
        }
    }
}
```

## Development Guidelines

### 1. **Follow Domain-Driven Design Principles**
- Keep business logic in the Domain layer
- Use Aggregates to enforce consistency boundaries
- Implement Value Objects for complex data types
- Raise Domain Events for side effects

### 2. **CQRS Pattern**
- Separate Commands (writes) from Queries (reads)
- Use dedicated DTOs for requests and responses
- Implement validation at the Application layer

### 3. **Repository Pattern**
- Define interfaces in Domain layer
- Implement in Infrastructure layer
- Use specific methods for common queries

### 4. **Exception Handling**
- Use domain-specific exceptions from [`SharedKernel.Exceptions`](src/SharedKernel/Exceptions/)
- Handle exceptions in the [`GlobalExceptionMiddleware`](src/ProductCatalog.API/Middleware/GlobalExceptionMiddleware.cs)

### 5. **Database Migrations**
```bash
# Add new migration
dotnet ef migrations add [MigrationName] \
  --project ProductCatalog.Infrastructure \
  --startup-project ProductCatalog.API \
  --output-dir Data\SQLServer-Migrations

# Update database
dotnet ef database update \
  --project ProductCatalog.Infrastructure \
  --startup-project ProductCatalog.API
```

### 6. **Testing Strategy**
- Unit tests for Domain entities and Value Objects
- Integration tests for Repositories and Handlers
- API tests for Controllers
- Use the test-friendly architecture with dependency injection

### 7. **Logging and Monitoring**
- Use [`ILoggingService`](src/SharedKernel/Infrastructure/Logging/) for structured logging
- Include correlation IDs for request tracing
- Log business events and exceptions appropriately

This handbook provides a solid foundation for extending the TechConcepts application with new entities while maintaining architectural consistency and best practices.
