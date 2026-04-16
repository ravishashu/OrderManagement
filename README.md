# Order Management Tech Test

## Overview

This project is a small backend service built with **C# / .NET 8** that exposes REST endpoints for:

- creating an order
- retrieving an order by id
- automatically classifying the order as **Low**, **Medium**, or **High**

The solution is designed to demonstrate:

- clean architecture
- Domain-Driven Design principles
- CQRS with MediatR
- extensible business rules
- testability
- in-memory persistence for simplicity

The implementation intentionally keeps the codebase small and easy to explain while still showing clear separation of concerns.

---

## Functional Requirements

The service supports the following operations:

### Create an order

`POST /orders`

Example request:

```json
{
  "customerId": "C123",
  "items": [
    {
      "sku": "A1",
      "quantity": 2,
      "price": 10.0
    },
    {
      "sku": "B2",
      "quantity": 1,
      "price": 25.0
    }
  ]
}
```

Example response:

```json
{
  "orderId": "O001",
  "customerId": "C123",
  "items": [
    {
      "sku": "A1",
      "quantity": 2,
      "price": 10.0,
      "lineTotal": 20.0
    },
    {
      "sku": "B2",
      "quantity": 1,
      "price": 25.0,
      "lineTotal": 25.0
    }
  ],
  "total": 45.0,
  "classification": "Low"
}
```

### Retrieve an order

`GET /orders/{orderId}`

Returns the stored order including:

- customer id
- items
- total
- classification

---

## Classification Rules

The order classification is based on total order value:

- **High** if total > 100
- **Medium** if total is between 50 and 100 inclusive
- **Low** if total < 50

The rules are implemented using separate rule classes so that new rules can be added with minimal changes to existing code.

---

## Solution Structure

The solution is split into four layers:

```text
OrderManagement.sln
├── OrderManagement.Api
├── OrderManagement.Application
├── OrderManagement.Domain
├── OrderManagement.Infrastructure
└── OrderManagement.Tests / OrderManagement.Api.Tests
```

### 1. Domain Layer

The **Domain** layer contains the core business model and rules.

#### Main responsibilities

- entities
- value objects
- enums
- domain exceptions
- classification rule abstractions and implementations

#### Key classes

- `Order`
- `OrderItem`
- `OrderId`
- `CustomerId`
- `Sku`
- `Money`
- `OrderClassification`
- `IOrderClassificationRule`
- `HighOrderClassificationRule`
- `MediumOrderClassificationRule`
- `LowOrderClassificationRule`
- `OrderClassifier`

#### Design notes

- `Order` is the aggregate root.
- `OrderItem` belongs to the `Order` aggregate.
- Value objects are used for strongly typed domain concepts such as money, ids, and sku.
- Validation lives in the domain so invalid objects cannot be created.
- Classification logic is separated from the entity and encapsulated in rule classes.

---

### 2. Application Layer

The **Application** layer coordinates use cases using **CQRS** and **MediatR**.

#### Main responsibilities

- commands and queries
- handlers
- DTOs
- repository/service abstractions
- mapping from domain models to DTOs

#### CQRS design

**Commands**
- `CreateOrderCommand`
- `CreateOrderCommandHandler`

**Queries**
- `GetOrderByIdQuery`
- `GetOrderByIdQueryHandler`

#### Why MediatR

MediatR helps keep controllers thin and moves use-case logic into handlers.  
This makes the application easier to test and keeps responsibilities clear.

#### Example flow

**Create order**
1. API receives request
2. Controller sends `CreateOrderCommand`
3. Handler builds domain objects
4. Handler classifies the order
5. Handler saves the order through the repository abstraction
6. Handler returns a DTO

**Get order**
1. API receives request
2. Controller sends `GetOrderByIdQuery`
3. Handler loads the order through the repository abstraction
4. Handler maps the result to DTO
5. DTO is returned to the API response

---

### 3. Infrastructure Layer

The **Infrastructure** layer provides implementations for application abstractions.

#### Main responsibilities

- in-memory data storage
- repository implementation
- order id generation
- dependency injection registration

#### Key classes

- `InMemoryDbContext`
- `InMemoryOrderRepository`
- `SequentialOrderIdGenerator`
- `DependencyInjection`

#### Why in-memory storage

The brief asked for in-memory persistence for simplicity.  
For that reason, this project uses a lightweight in-memory store instead of a real database.

This keeps the implementation simple while still following proper architecture.  
If needed, the repository can later be replaced with EF Core or SQL persistence without changing the application or domain layers.

---

### 4. API Layer

The **API** layer is the entry point of the application.

#### Main responsibilities

- expose REST endpoints
- accept and return JSON
- wire up dependency injection
- map HTTP requests to MediatR commands and queries
- handle exceptions consistently

#### Key classes

- `OrdersController`
- `ExceptionHandlingMiddleware`
- `Program`

#### Endpoints

- `POST /orders`
- `GET /orders/{orderId}`

#### Exception handling

A custom middleware translates domain/application exceptions into meaningful HTTP responses:

- `400 Bad Request` for invalid domain input
- `404 Not Found` when an order does not exist
- `500 Internal Server Error` for unexpected errors

---

## Architecture Decisions

### Why Clean Architecture

The project uses a layered approach to keep business rules independent of frameworks and persistence details.

Benefits:

- easier to test
- easier to maintain
- easier to replace infrastructure later
- better separation of concerns

---

### Why DDD-style Domain Modeling

The domain was modeled explicitly because the problem is business-rule driven.

Using entities, value objects, and domain exceptions makes the model:

- expressive
- safer
- easier to reason about
- easier to validate

---

### Why CQRS

CQRS was used to separate reads and writes clearly.

Benefits:

- each use case is isolated
- handlers are small and focused
- easier to evolve the read/write sides independently
- very interview-friendly because the responsibilities are obvious

This project uses a simple CQRS implementation without adding unnecessary complexity.

---

### Why Rule Objects for Classification

The requirement asked for a solution where new rules can be added with minimal changes.

To support that, classification is implemented with:

- `IOrderClassificationRule`
- one class per rule
- an `OrderClassifier` that evaluates rules in sequence

This follows the **Open/Closed Principle**:
- open for extension
- closed for modification

If new rules are introduced later, they can be added by creating a new rule class and registering it in DI.

---

## Validation Approach

Validation is mostly enforced in the **Domain layer**.

Examples:
- `CustomerId` cannot be empty
- `Sku` cannot be empty
- `Quantity` must be greater than zero
- `Price` cannot be negative
- an order must contain at least one item

This ensures invalid business objects cannot exist in the system.

---

## Testing Strategy

The solution includes multiple levels of tests.

### Domain tests

These cover:
- entity validation
- value object behavior
- total calculation
- classification rule boundaries
- classifier behavior

Examples:
- `OrderTests`
- `OrderItemTests`
- `MoneyTests`
- `ClassificationRuleTests`
- `OrderClassifierTests`

---

### Application tests

These cover:
- command handlers
- query handlers
- repository abstraction interaction
- id generation behavior
- cancellation token propagation

Examples:
- `CreateOrderCommandHandlerTests`
- `GetOrderByIdQueryHandlerTests`

Mocks are used for:
- `IOrderRepository`
- `IOrderIdGenerator`

Real classification rules are used in handler tests to verify actual business behavior.

---

### API integration tests

These cover:
- full HTTP request/response flow
- controller routing
- middleware behavior
- MediatR wiring
- in-memory persistence
- serialization

Examples:
- create order returns `201 Created`
- get existing order returns `200 OK`
- get missing order returns `404 Not Found`
- invalid input returns `400 Bad Request`

---

## How to Run the Project

### Prerequisites

- .NET 8 SDK
- Visual Studio 2022 / VS Code / Rider

### Run the API

```bash
dotnet build
dotnet run --project OrderManagement.Api
```

---

## How to Test the API

This project uses a `.http` file instead of Swagger.

Example requests:

```http
POST https://localhost:xxxx/orders
Content-Type: application/json

{
  "customerId": "C123",
  "items": [
    {
      "sku": "A1",
      "quantity": 2,
      "price": 10.0
    },
    {
      "sku": "B2",
      "quantity": 1,
      "price": 25.0
    }
  ]
}
```

```http
GET https://localhost:xxxx/orders/O001
Accept: application/json
```

Replace `xxxx` with the port configured for your API.

---

## How to Run Tests

```bash
dotnet test
```

---

## Trade-offs and Alternatives

### Why not use a real database?

For a small tech test, a real database would add setup and boilerplate without improving the core demonstration.  
Using an in-memory repository keeps the focus on architecture and business rules.

### Why not use EF Core InMemory?

That was an option, but a custom in-memory repository is even simpler and avoids unnecessary ORM setup.

### Why not over-engineer the classification engine?

The rule strategy used here is enough to demonstrate extensibility without making the design overly abstract.

### Why not use FluentValidation?

FluentValidation could be added later, but for this test it was more important to keep domain validation explicit and close to the business rules.

---

## Future Improvements

If this were extended further, the next improvements would likely be:

- add FluentValidation for request validation
- add logging and request tracing
- add OpenAPI/Swagger if needed
- replace in-memory storage with EF Core / SQL
- add persistence models and mappings
- add pagination or order listing endpoints
- add authentication/authorization
- add pipeline behaviors in MediatR for validation/logging
- add problem details standardization for error responses

---

## Interview Talking Points

If asked to explain the project, I would summarize it like this:

- I separated the solution into **Domain, Application, Infrastructure, and API** layers.
- I used **DDD concepts** so the core business rules live in the domain and are protected by validation.
- I used **CQRS with MediatR** so each use case is handled by a focused command or query handler.
- I used an **in-memory repository** because the requirement explicitly asked for in-memory persistence and I wanted to keep the solution lightweight.
- I implemented classification using **rule objects** so new rules can be added with minimal changes.
- I added **unit tests and API integration tests** to show that the design is testable end to end.

A key design goal was to keep the solution small enough for a tech test, but structured enough to demonstrate good engineering practices.

---

## Summary

This project demonstrates a small but clean backend service with:

- .NET 8 Web API
- DDD-inspired domain modeling
- CQRS with MediatR
- extensible rule-based classification
- in-memory persistence
- MSTest unit and integration tests

It is intentionally simple in scope, but designed in a way that can grow cleanly if the application becomes larger.
