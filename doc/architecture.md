```mermaid
graph TD
    subgraph Presentation
        A[ProductCatalog.API]
    end
    subgraph Application
        B[ProductCatalog.Application]
    end
    subgraph Domain
        C[ProductCatalog.Domain]
        D[SharedKernel]
    end
    subgraph Infrastructure
        E[ProductCatalog.Infrastructure]
    end

    A --> B
    B --> C
    B --> D
    B --> E
    E --> C
    E --> D
```

# Layer Descriptions & Interactions

## Presentation (API) - ProductCatalog.API
Exposes HTTP endpoints, handles HTTP requests/responses, and interacts with the Application layer.

## Application - ProductCatalog.Application
Contains use cases/business logic orchestration (but not domain logic). Calls Domain services/entities and repositories (via interfaces), and uses the Infrastructure layer for actual data access.

## Domain - ProductCatalog.Domain & SharedKernel
Contains core business entities, value objects, aggregates, domain services, and interfaces. SharedKernel holds reusable components/value objects shared across domains.

## Infrastructure - ProductCatalog.Infrastructure
Implements repository/data access, external integrations, and persistence, based on interfaces defined in the Domain.

> # Adding a New Independent Entity (Region)
> - Add Region entity (with properties: RegionName, Latitude, Longitude) to ProductCatalog.Domain.
> - If Region has specific logic, add a domain service or value object as needed.
> - Add a repository interface for Region in Domain and its implementation in Infrastructure.
> - Expose Region-related operations in the Application layer (e.g., RegionService, RegionUseCases).
> - Add API endpoints in ProductCatalog.API for Region.

># Adding Related Entities (Order, OrderDetail):
> - Define Order aggregate and OrderDetail entity in Domain.
> - Wire up Order repository interface in Domain; implement in Infrastructure.
> - Add Application services/use cases for Order workflows.
> - Expose Order APIs in Presentation layer.

## Summary Table:
