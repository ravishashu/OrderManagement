
This sits on top of your Domain layer and gives you:

Commands for writes

Queries for reads
Handlers for each use case
DTOs for request/response flow
Repository abstractions so infrastructure stays separate
Suggested folder structure
Application
├── Abstractions
│   ├── Persistence
│   │   └── IOrderRepository.cs
│   └── Services
│       └── IOrderIdGenerator.cs
├── DTOs
│   ├── OrderDto.cs
│   └── OrderItemDto.cs
├── Orders
│   ├── Commands
│   │   └── CreateOrder
│   │       ├── CreateOrderCommand.cs
│   │       └── CreateOrderCommandHandler.cs
│   └── Queries
│       └── GetOrderById
│           ├── GetOrderByIdQuery.cs
│           └── GetOrderByIdQueryHandler.cs
├── Common
│   └── Mappings
│       └── OrderMappings.cs
└── DependencyInjection.cs

Command side

CreateOrderCommand

validates input through domain construction
creates domain entities/value objects
classifies the order
saves it
returns DTO
Query side

GetOrderByIdQuery

loads stored order
maps to DTO
returns read model