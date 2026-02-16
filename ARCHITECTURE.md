# Project Layer Documentation

## Overview

This project is organized following **Clean Architecture** principles, which promotes:
- Independence from frameworks
- Testability
- Independence from the UI
- Independence from the database
- Independence from any external agency

## Architecture Layers

### 1. Domain Layer (`YourApp.Domain`)

**Purpose:** Core business logic and entities

**Contents:**
- Domain entities (Order, Customer, Product)
- Value objects (Money, Address)
- Domain exceptions
- Business rules and invariants

**Key Points:**
- ✅ Contains business logic
- ✅ No external dependencies
- ✅ No database references
- ✅ No framework dependencies
- ❌ Never references other layers

**Example:**
```csharp
public class Order
{
    public void Cancel()
    {
        // Business rule: Can only cancel within 24 hours
        if ((DateTime.UtcNow - CreatedAt).TotalHours > 24)
            throw new InvalidOperationException("Order too old to cancel");
        
        Status = OrderStatus.Canceled;
    }
}
```

### 2. Application Layer (`YourApp.Application`)

**Purpose:** Application-specific business rules and workflows

**Contents:**
- Service interfaces and implementations
- DTOs (Data Transfer Objects)
- Use case implementations
- Application exceptions
- Validation logic

**Key Points:**
- ✅ Orchestrates use cases
- ✅ Maps between DTOs and domain entities
- ✅ Handles business workflows
- ✅ Depends on domain layer
- ❌ No database logic
- ❌ No UI concerns

**Example:**
```csharp
public class OrderService : IOrderService
{
    public async Task<ServiceResult<OrderDto>> CreateOrderAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        // Validate request
        // Map to domain entity
        // Call domain methods
        // Use repository to persist
        // Map back to DTO
        // Return result
    }
}
```

### 3. Infrastructure Layer (`YourApp.Infrastructure`)

**Purpose:** External concerns and implementation details

**Contents:**
- Repository implementations
- Database context (Entity Framework)
- External service clients
- Logging implementations
- Caching implementations

**Key Points:**
- ✅ Implements repository interfaces
- ✅ Contains database access code
- ✅ Handles external service calls
- ✅ Depends on application and domain layers
- ❌ Never depended on by other layers (dependency inversion)

**Example:**
```csharp
public class OrderRepository : IOrderRepository
{
    private readonly OrderDbContext _context;
    
    public async Task<OrderEntity?> GetByIdAsync(int orderId)
    {
        return await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId);
    }
}
```

### 4. API Layer / Presentation Layer (`YourApp.Api`)

**Purpose:** HTTP API and user interface

**Contents:**
- Controllers
- Middleware
- Request/response models
- Program.cs / Startup configuration
- API documentation

**Key Points:**
- ✅ Handles HTTP requests/responses
- ✅ Routes requests to services
- ✅ Converts DTOs to/from JSON
- ✅ Handles authentication/authorization
- ✅ Depends on application layer
- ❌ No business logic
- ❌ No database access

**Example:**
```csharp
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    
    [HttpPost]
    public async Task<IActionResult> CreateOrderAsync(
        CreateOrderRequest request)
    {
        var result = await _orderService.CreateOrderAsync(request);
        return Ok(result);
    }
}
```

## Dependency Flow

The dependency flow should ALWAYS be one direction:

```
┌─────────────────────────────────────────┐
│ Presentation Layer (API)                │
│ - Controllers                           │
│ - Middleware                            │
└────────────────┬────────────────────────┘
                 │ depends on
                 ▼
┌─────────────────────────────────────────┐
│ Application Layer                       │
│ - Services                              │
│ - DTOs                                  │
│ - Validation                            │
└────────────────┬────────────────────────┘
                 │ depends on
                 ▼
┌─────────────────────────────────────────┐
│ Domain Layer                            │
│ - Entities                              │
│ - Business Rules                        │
│ - Value Objects                         │
└────────────────┬────────────────────────┘
                 │ depends on
                 ▼
┌─────────────────────────────────────────┐
│ Infrastructure Layer                    │
│ - Repositories                          │
│ - Database                              │
│ - External Services                     │
└─────────────────────────────────────────┘
```

**Important:** The Infrastructure layer depends on the Domain and Application layers through interfaces (Dependency Inversion). The Presentation layer should NEVER directly access the Infrastructure or Domain layers.

## File Organization Example

```
src/
├── YourApp.Api/
│   ├── Controllers/
│   │   └── OrdersController.cs      # HTTP endpoints
│   ├── Middleware/
│   │   └── ExceptionHandlingMiddleware.cs
│   ├── Program.cs                    # Dependency injection setup
│   └── appsettings.json
│
├── YourApp.Application/
│   ├── Services/
│   │   ├── IOrderService.cs         # Service interface
│   │   └── OrderService.cs          # Service implementation
│   ├── DTOs/
│   │   └── OrderDto.cs
│   └── Validators/
│       └── CreateOrderValidator.cs
│
├── YourApp.Domain/
│   ├── Entities/
│   │   └── Order.cs                 # Business logic
│   ├── ValueObjects/
│   │   └── Money.cs
│   └── Exceptions/
│       └── OrderNotFoundException.cs
│
└── YourApp.Infrastructure/
    ├── Persistence/
    │   ├── OrderDbContext.cs        # Database context
    │   ├── IOrderRepository.cs      # Interface
    │   └── OrderRepository.cs       # Implementation
    └── ExternalServices/
        └── PaymentGatewayClient.cs
```

## Best Practices by Layer

### Domain Layer Best Practices
- ✅ Make entities rich with behavior
- ✅ Encapsulate business rules
- ✅ Use value objects for concepts
- ✅ Throw domain exceptions
- ✅ Keep entities independent
- ❌ Don't use anemic models
- ❌ Don't reference frameworks

### Application Layer Best Practices
- ✅ Use dependency injection
- ✅ Implement use cases clearly
- ✅ Map between entities and DTOs
- ✅ Handle cross-cutting concerns
- ✅ Log important operations
- ❌ Don't put business logic here
- ❌ Don't access database directly

### Infrastructure Layer Best Practices
- ✅ Implement repository interfaces
- ✅ Handle database transactions
- ✅ Use async/await for I/O
- ✅ Log technical concerns
- ✅ Map database models to domain entities
- ❌ Don't leak database logic to application layer
- ❌ Don't use ORM features extensively

### API Layer Best Practices
- ✅ Use dependency injection
- ✅ Implement proper validation
- ✅ Add comprehensive logging
- ✅ Handle exceptions centrally
- ✅ Return appropriate HTTP status codes
- ✅ Document endpoints with XML comments
- ❌ Don't put business logic in controllers
- ❌ Don't return domain entities directly

## Testing Strategy by Layer

```
Domain Layer Tests
├── Entity behavior tests
├── Value object tests
└── Business rule tests

Application Layer Tests
├── Service tests (with mocked repositories)
├── DTO mapping tests
└── Use case flow tests

Infrastructure Layer Tests
├── Repository tests (with test database)
├── External service integration tests
└── Database migration tests

API Layer Tests
├── Controller tests (with mocked services)
├── Request validation tests
└── Response formatting tests
```

## Dependency Injection Setup

```csharp
// In Program.cs
var builder = WebApplication.CreateBuilder(args);

// Register services (Application layer)
builder.Services.AddScoped<IOrderService, OrderService>();

// Register repositories (Infrastructure layer)
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Register database
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Note: Domain layer services don't need registration
// They're typically used within entity methods
```

## Cross-Cutting Concerns

These are concerns that span multiple layers:

- **Logging:** Use dependency injection to log at each layer
- **Error Handling:** Central middleware in API layer catches exceptions from all layers
- **Validation:** Validate at API layer (input), Application layer (business rules), and Domain layer (invariants)
- **Authentication/Authorization:** Handled at API layer, consumed in Application layer
- **Caching:** Can be implemented at Application or Infrastructure layer

---

For more detailed examples, see [README.md](README.md) and the example files in the `src/` directory.
