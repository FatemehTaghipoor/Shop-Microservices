## General Architecture
- Architecture Pattern: Microservices
- Language: C# / .NET 8
- Databases: SQL Server (Catalog, Order), PostgreSQL (Discount), Redis (Basket - planned)
- Communication: gRPC (Synchronous), RabbitMQ (Asynchronous)
- Patterns: DDD, CQRS, Saga Orchestration, Resilience (Polly)

## Folder Structure
- `src/BuildingBlocks`: Shared code
- `src/Services/Catalog`: Catalog service (DDD + CQRS)
- `src/Services/Discount`: Discount service (gRPC + PostgreSQL)
- `src/Services/Order`: Order service (Saga Orchestration + SQL Server)
---

## Day 1 (Date: 2026/11/06)
### Completed Tasks:
- Created the Solution and the `Catalog.API` project.
- Implemented modern `Program.cs` (CORS, Swagger, Controllers).
- Successfully tested the app and viewed Swagger.

### Learnings:
- In .NET 6 and later, `Startup.cs` is removed and all configuration is in `Program.cs`.
- `UseHttpsRedirection` causes issues in local environments, so I removed it.
- CORS must be both Registered and Used.

---

## Day 2 (Date: 2026/11/07)
### Completed Tasks:
- Organized the Solution structure (folders `src` and `Services`).
- Installed Entity Framework Core packages (8.0.0).
- Created `CatalogContext.cs` and connected to the database.
- Configured the Connection String in `appsettings.Development.json`.
- Created the first Migration named `InitialCreate` and ran `Update-Database`.
- Successfully created the `CatalogDb` database.

### Learnings:
- To run `Add-Migration` commands, the `Microsoft.EntityFrameworkCore.Tools` package must be installed.
- After installing the Tools package, Visual Studio must be restarted for PMC to recognize the commands.
- A Migration is a bridge between the code model and the actual database.

### Issues & Solutions:
- Issue: The `Add-Migration` command was not recognized. Solution: Installed the Tools package and restarted VS.

---

## Day 3 (Date: 2026/11/08)
### Completed Tasks:
- Created the Domain Layer structure (`SeedWork`, `AggregatesModel`, `Exceptions`).
- Implemented base classes `Entity` and `IAggregateRoot`.
- Created `CatalogDomainException` for business rule violations.
- Implemented the `CatalogItem` Aggregate Root with encapsulated business rules (Invariants).
- Connected `CatalogContext` to the `CatalogItem` DbSet and ran the second Migration (`AddCatalogItemTable`) to create the products table in the database.

### Learnings:
- In DDD, business rules (like stock not being negative) must be inside the Domain Entity, not in the Application layer.
- Properties should have `private set` to prevent direct modification from outside.
- `IAggregateRoot` is a marker interface to identify the root of an aggregate.

### Issues & Solutions:
- (None for Day 3)

---

## Day 4 & 5 (Date: 2026/11/10)
### Completed Tasks:
- Installed and configured `MediatR` and `FluentValidation.AspNetCore` packages.
- Implemented CQRS using `MediatR` (created `CreateCatalogCommand`, `Handler`, and `Validator`).
- Implemented `TransactionBehavior` for automatic database transaction management.
- Created `CatalogController` and successfully tested creating the first product via Swagger.
- Tested the full flow: HTTP Request -> MediatR -> Handler -> Database.

### Learnings:
- `MediatR` is an implementation of the Mediator pattern that decouples the Presentation layer (Controller) from business logic (Handler) and is great for CQRS.
- `AbstractValidator` in FluentValidation allows separating validation rules from DTOs.
- `TransactionBehavior` ensures all Commands run in a transaction without repeating `BeginTransaction` code in every Handler.

### Issues & Solutions:
- Issue: Error `The attribute "Include" in element <PackageReference> is unrecognized`. Solution: The `.csproj` file structure was messed up (packages were inside the wrong tag). I rewrote the file.

---

## Day 6 (Date: 2026/11/12)
### Completed Tasks:
- Implemented the Query side of CQRS (created `GetCatalogItemsQuery` and `Handler`).
- Used `DTO` to separate the read model from domain entities.
- Added the `GET /api/Catalog` endpoint to the controller and successfully tested retrieving the product list from the database.

### Learnings:
- In CQRS, reading data doesn't require the constraints of an Aggregate, and you can directly use a `DTO`.
- `CancellationToken` in Queries is used to cancel operations if the user request is aborted, preventing resource waste.

---

## Day 7 (Date: 2026/11/12)
### Completed Tasks:
- Implemented `GlobalExceptionHandler` using `IExceptionHandler`.
- Handled `CatalogDomainException` (400) and general exceptions (500).
- Successfully tested negative price error with standard `ProblemDetails` response (400 instead of 500).

### Learnings:
- Using `IExceptionHandler` in .NET 8 replaces old `try-catch` approaches in Middleware.
- `ProblemDetails` is a standard for returning errors in APIs, improving readability for the frontend.
- Returning `true` from `TryHandleAsync` tells ASP.NET Core "I handled the error, don't do anything else."

---

## Day 8 (Date: 2026/11/12)
### Completed Tasks:
- Created the `Catalog.API.Tests` project with xUnit.
- Wrote tests for `CatalogItem` (negative price and negative stock).
- Wrote tests for `CreateCatalogCommandHandler` using `UseInMemoryDatabase`.
- Successfully ran all tests.

### Learnings:
- `[Fact]` defines a test method in xUnit.
- `Assert.Throws` verifies if the expected exception is thrown.
- `UseInMemoryDatabase` allows testing EF Core code without a real SQL Server.
- Unit testing prevents breaking previous features when changing code (Regression).

---

## Day 9 (Date: 2026/11/12)
### Completed Tasks:
- Installed `Dapper` and `Microsoft.Data.SqlClient` packages.
- Configured `IDbConnection` in `Program.cs` for Dapper database connection.
- Refactored `GetCatalogItemsQueryHandler` to use Dapper (raw SQL query) instead of EF Core.

### Learnings:
- Dapper is a Micro-ORM that provides very high performance for reading data (Read).
- In CQRS architecture, Dapper is typically used for the Read side, while EF Core is used for the Write side (Command).
- `QueryAsync<T>` in Dapper maps SQL query results directly to DTOs.

---
## Day 10 (Date: 2026/11/12)
### Completed Tasks:
- Added `UpdatePrice` method to `CatalogItem` to enforce domain rules.
- Implemented `UpdateCatalogCommand` and `Handler` for updating price and stock.
- Implemented `DeleteCatalogCommand` and `Handler` for deleting a product.
- Added `PUT` and `DELETE` endpoints to `CatalogController` and successfully tested them with Swagger.

### Learnings:
- In DDD, to change a property, we must use entity methods (like `UpdatePrice`) instead of directly setting the property.
- `PUT` is used for full updates and `DELETE` for deleting resources in REST APIs.
- The `Id mismatch` error occurs when the Id in the URL doesn't match the Id in the request body.


---
## Day 11 (Date: 2026/11/19)
### Completed Tasks:
- Wrote a `Dockerfile` using Multi-stage Build for `Catalog.API`.
- Wrote a `docker-compose.yml` file to run both the API and SQL Server together.
- Solved the SQL Server image download issue using an internal Mirror.
- Solved port 1433 conflict (changed to 1434 on the host).
- Solved the SQL Server password issue (used a stronger password `ShopProject!123`).
- Successfully ran the project with `docker compose up --build -d` and tested Swagger on port 8080.
- Successfully ran migrations on the Docker database.

### Learnings:
- Multi-stage Build reduces the final image size.
- `docker-compose` creates an internal network where services can connect using their service names (e.g., `sqldata`).
- To bypass sanctions, internal mirrors (like `kargadan.ir` or `mcr-mirror.liara.ir`) can be used for downloading images.
- If port 1433 is occupied on Windows, it can be changed to 1434.
- SQL Server rejects simple passwords (like `ShopProject`) and requires a stronger one (at least 8 characters with uppercase, lowercase, numbers, and symbols).

---
## Day 12 (Date: 2026/11/20)
### Completed Tasks:
- Created the `Discount.API` project with a PostgreSQL database (for discounts).
- Defined the `discount.proto` file (communication contract).
- Implemented the gRPC server in Discount (`DiscountGrpcService`).
- Configured the gRPC client in Catalog (`AddGrpcClient`).
- Fixed the `AddGrpcClient` error by installing the `Grpc.Net.ClientFactory` package.
- Fixed the gRPC client generation error by removing the duplicate `Protobuf` tag in the `.csproj` file.

### Learnings:
- gRPC is a contract-based communication using a `.proto` file that must be copied and configured for both server and client.
- `GrpcServices="Server"` is for the project providing the service, and `GrpcServices="Client"` is for the project consuming it.
- The `Grpc.Net.ClientFactory` package is required for using `AddGrpcClient` in DI.

---
## Day 13 (Date: 2026/11/20)
### Completed Tasks:
- Added the `Discount.API` service and PostgreSQL database to `docker-compose.yml`.
- Created the `Discounts` table and seed data using `init.sql`.
- Modified `GetCatalogItemsQueryHandler` to fetch each product's discount via gRPC.
- Successfully tested the product list with discounts (`DiscountAmount` field) in Swagger.

### Learnings:
- To communicate between microservices in Docker, use the service name (e.g., `discount-api`) instead of `localhost`.
- Using `init.sql` to create tables and seed data in PostgreSQL.
- In Queries, we can connect to other services and aggregate information (Aggregator pattern).

---
## Day 14 (Date: 2026/12/04)
### Completed Tasks:
- Installed and configured `MassTransit` and `RabbitMQ` in Catalog and Discount services.
- Implemented Publisher in `Discount.API` (publishing `DiscountCreatedEvent` on discount creation).
- Implemented Consumer in `Catalog.API` (receiving the Event and logging it).
- Created `DiscountController` to allow discount creation via Swagger.
- Successfully tested asynchronous communication (created discount in Discount, checked RabbitMQ queue, and saw the log in Catalog).

### Learnings:
- `MassTransit` simplifies the communication layer between the code and RabbitMQ.
- `IPublishEndpoint` is used to publish messages, and `IConsumer<T>` is used to consume them.
- RabbitMQ Management UI (port 15672) is very useful for monitoring queues.

---
## Day 15 (Date: 2026/12/04)
### Completed Tasks:
- Installed and configured the `Polly` library in the Catalog service.
- Implemented the `Retry` policy for gRPC communication with the Discount service.
- Implemented the `Circuit Breaker` policy to prevent useless requests when the service is down.
- Successfully tested the Discount service outage scenario (received product list with zero discounts instead of crashing).

### Learnings:
- Polly is one of the main tools for implementing Resilience patterns in microservices.
- `WaitAndRetryAsync` is used for retrying with a time delay (Exponential Backoff).
- `CircuitBreakerAsync` cuts the circuit after a certain number of failures to give the service time to recover.
- We should always have a Fallback (like `try-catch`) so the application doesn't crash on ultimate failure.

---
## Day 16 (Date: 2026/12/09)
### Completed Tasks:
- Solved the `Discounts` table creation issue using `DatabaseInitializer`.
- Solved the container startup issue (re-ran `docker compose up -d`).
- Successfully tested creating a discount and receiving it in Catalog via Swagger.

### Learnings:
- Always use `docker ps` to check that all containers (with the `shop-` prefix) are running.
- Creating tables in code (using `DatabaseInitializer`) is more reliable than `init.sql`.

---
## Day 17 (Date: 2026/12/09)
### Completed Tasks:
- Implemented API Key authentication.
- Solved the SQL Server database connection issue and created `CatalogDb`.
- Automatically ran migrations using `dbContext.Database.Migrate()`.
- Successfully tested `GET /api/Catalog` with API Key (received 200 OK and an empty list).

### Learnings:
- API Key is a simpler method for authentication between services.
- `dbContext.Database.Migrate()` eliminates the need for manual `dotnet ef` commands.

---
## Day 18 (Date: 2026/12/18)
### Completed Tasks:
- Created the `Order.API` project with ASP.NET Core Web API (.NET 8).
- Installed and configured required NuGet packages (MediatR, EF Core SQL Server, gRPC Client/Factory/Tools, Google.Protobuf, FluentValidation).
- Created Clean Architecture folder structure (`Application`, `Controllers`, `Domain`, `Infrastructure`, `Sagas`).
- Implemented Domain Layer base classes (`Entity`, `AggregateRoot`, `IDomainEvent`).
- Implemented `Order` Aggregate Root with encapsulated business rules and status transitions.
- Created `OrderItem`, `OrderStatus`, and `OrderDomainException`.
- Designed Saga state models (`OrderSagaState`, `SagaStatus`) with explicit flags for compensation logic.
- Created `OrderContext` with `Orders`, `OrderItems`, and `SagaStates` DbSets (with alias to avoid namespace conflict).
- Configured initial `Program.cs` and `appsettings.json` (connection string for future Docker setup).

### Learnings:
- The `Order` class name conflicts with the `Order.API` namespace; using a type alias (`OrderEntity`) solves this in `OrderContext`.
- EF Core's `OwnsMany` is used to map `OrderItem` as part of the `Order` aggregate without a separate DbSet key.
- Saga models should have explicit boolean flags (`InventoryReserved`, `DiscountApplied`, `PaymentProcessed`) instead of relying only on enum status, to make compensation logic precise.
- In DDD, changing entity state (e.g., status transitions) should happen through domain methods, not direct property assignment.

### Issues & Solutions:
- Issue: `'Order' is a namespace but is used like a type` in `OrderContext`.
  Solution: Added `using OrderEntity = Order.API.Domain.AggregatesModel.OrderAggregate.Order;` alias.
- Issue: `Cannot convert lambda expression to type 'string'` in `OwnsMany`.
  Solution: Added `using Microsoft.EntityFrameworkCore.Metadata;` and ensured consistent EF Core package versions (8.0.34).
- Issue: `Npgsql 8.0.2` had a known high severity vulnerability (CVE-2024-32655).
  Solution: Updated Npgsql to version `8.0.3` in the relevant `.csproj`.

  ---

  ## Day 19 (Date: 2026/12/18)
### Completed Tasks:
- Created Application contracts (`IInventoryService`, `IDiscountService`, `IPaymentService`).
- Implemented gRPC clients (`InventoryGrpcClient`, `DiscountGrpcClient`) with simulated behavior.
- Implemented `PaymentSimulator` (simulated payment failure for amounts > 1000).
- Implemented `OrderSagaOrchestrator` with compensation logic based on explicit flags.
- Registered all services in `Program.cs` DI container.

### Learnings:
- Separating service contracts (interfaces) from implementations allows easy mocking in unit tests.
- Saga Orchestrator must compensate in reverse order of execution (Payment → Discount → Inventory).
- Explicit boolean flags in Saga state (`InventoryReserved`, `DiscountApplied`, `PaymentProcessed`) are more reliable than enum status alone for compensation decisions.
- `Task.Delay` in simulated clients mimics real network latency for testing async flows.

### Issues & Solutions:
- (No issues for Day 19)

---

## Day 20 (Date: 2026/12/18)
### Completed Tasks:
- Copied `discount.proto` from Discount.API to Order.API (GrpcServices=Client).
- Created `catalog.proto` for inventory reservation/release contract.
- Implemented real gRPC clients (`InventoryGrpcClient`, `DiscountGrpcClient`).
- Implemented MediatR Command (`CreateOrderCommand`, `Validator`, `Handler`).
- Created `OrdersController` with `POST /api/Orders` endpoint.
- Registered MediatR and gRPC clients in `Program.cs`.

### Learnings:
- gRPC clients in Order are registered with `AddGrpcClient<T>` pointing to service addresses.
- MediatR Command Handler can orchestrate Saga execution after persisting the Order.
- FluentValidation's `RuleForEach` + `ChildRules` validates nested collection items cleanly.
- `CancellationToken` should be passed through the entire chain (Controller → Handler → Saga → gRPC).
- The `discount.proto` namespace is `Discount.Grpc` and the service class is `DiscountService` (not `DiscountGrpc`).

### Issues & Solutions:
- Issue: `DiscountGrpc` type not found in Order.API.
  Solution: Matched `using` to `option csharp_namespace = "Discount.Grpc"` and used `DiscountService.DiscountServiceClient`.

  ---

  ## Day 21 (Date: 2026/12/18)
### Completed Tasks:
- Added `StockReservation` entity to Catalog domain for tracking reserved stock per order.
- Updated `CatalogContext` with `StockReservations` DbSet and model configuration.
- Implemented full `CatalogGrpcService` (ReserveInventory + ReleaseInventory with real DB persistence).
- Added migration for `StockReservations` table.
- Verified compensation logic in `OrderSagaOrchestrator` (reverse order: Payment → Discount → Inventory).

### Learnings:
- To support real inventory release, we must persist reservations (not just decrement stock).
- `StockReservation` acts as a ledger between order and product, enabling idempotent release.
- Migrations should be created but applied only in Docker environment (Day 27).
- Compensation must follow reverse order of the saga steps to maintain consistency.

### Issues & Solutions:
- (No issues for Day 21)

---

## Day 22 (Date: 2026/12/18)
### Completed Tasks:
- Created `Order.API.Tests` project (xUnit) and referenced `Order.API`.
- Installed Moq and EF Core InMemory packages.
- Created `InMemoryContextFactory` helper for isolated DB tests.
- Wrote 3 unit tests for `OrderSagaOrchestrator`:
  - Happy path (all steps succeed → Completed).
  - Payment failure (compensation triggers → Failed).
  - Inventory failure (no compensation → Failed).
- Successfully ran all tests (3 Order tests + 4 Catalog tests = 7 green).

### Learnings:
- Moq's `Setup(...).ReturnsAsync(...)` allows mocking gRPC service interfaces cleanly.
- `UseInMemoryDatabase` with unique DB name per test ensures isolation.
- `Times.Once` / `Times.Never` in `Verify` confirms compensation was (or wasn't) called.
- Testing both success and failure paths is essential for Saga correctness.
- `NullLogger<T>.Instance` is a cleaner alternative to mocking `ILogger<T>` with Moq.
- Computed properties (e.g., `OrderItem.Total => UnitPrice * Quantity`) must NOT be mapped in EF Core `OwnsMany` because they have no setter/backing field.

### Issues & Solutions:
- Issue: `No backing field could be found for property 'OrderItem.Total'`.
  Solution: Removed `ib.Property(i => i.Total);` from `OwnsMany` configuration. `Total` is computed at read time, not persisted.
- Issue: `OrderItem.Id` in Owned Type caused InMemory tracking conflicts.
  Solution: Added `ib.Property(i => i.Id).ValueGeneratedNever();` inside `OwnsMany`.

  ---

  ## Day 23 (Date: 2026/12/18)
### Completed Tasks:
- Installed Polly and Microsoft.Extensions.Http.Polly packages in Order.API.
- Created `ResiliencePolicies` class with Retry (exponential backoff) and CircuitBreaker policies.
- Applied policies to both gRPC clients (Catalog and Discount) via `AddPolicyHandler`.
- Confirmed fallback behavior in gRPC clients (return false / 0m on failure).
- Added a resilience test ensuring Orchestrator fails gracefully when a service throws `RpcException`.

### Learnings:
- gRPC errors are thrown as `Grpc.Core.RpcException`, not `HttpRequestException`; Polly policies must handle that type.
- `AddPolicyHandler` chains policies on the `HttpClient` used by gRPC channels.
- Retry + CircuitBreaker combination prevents cascading failures in microservices.
- Fallback (try-catch returning default) inside the client ensures the Saga receives a boolean/zero instead of an exception.

### Issues & Solutions:
- (No issues for Day 23)

---

## Day 24 (Date: 2026/12/18)
### Completed Tasks:
- Added API Key authentication via custom `ApiKeyMiddleware` (checks `X-Api-Key` header).
- Excluded `/swagger` path from API Key requirement.
- Implemented `GlobalExceptionHandler` using `IExceptionHandler` (like Catalog Day 7).
- Mapped `OrderDomainException` → 400 ProblemDetails, other exceptions → 500.
- Updated `Program.cs` to register exception handler and middleware.

### Learnings:
- `IExceptionHandler` in .NET 8 is the modern replacement for custom middleware try-catch.
- `ProblemDetails` standardizes error responses across microservices (consistent with Catalog).
- API Key middleware should run after `UseAuthorization()` and before `MapControllers()`.
- Swagger path must be excluded from API Key check to allow local testing.

### Issues & Solutions:
- (No issues for Day 24)

---

## Day 25 (Date: 2026/12/18)
### Completed Tasks:
- Created `Dockerfile` for Order.API (multi-stage build, like Catalog).
- Added `order-api` service to `docker-compose.yml` (port 8082, shared `sqldata`).
- Verified `appsettings.json` (ConnectionString, Services, ApiKey).
- Confirmed `init.sql` doesn't need changes (EF Core Migrate handles DB creation).
- **Did NOT run Docker** (scheduled for Day 27).

### Learnings:
- Shared SQL Server instance can host multiple databases (`CatalogDb`, `ShopOrderDb`) — no need for separate container.
- Environment variables in `docker-compose.yml` override `appsettings.json` (e.g., `Services__Catalog`).
- Multi-stage Dockerfile keeps final image small by separating build from runtime.
- `db.Database.Migrate()` in Program.cs eliminates need for manual `init.sql` for Order.

### Issues & Solutions:
- (No issues for Day 25)

---

## Day 26 (Date: 2026/12/18)
### Completed Tasks:
- Updated `README.md` with 3-service architecture and Saga documentation.
- Updated `PROJECT-NOTES.md` and `PROJECT_NOTES_FA.md` (General Architecture, Folder Structure, Days 18-26).

### Learnings:
- Clear documentation of Saga compensation logic is critical for portfolio.
- Keeping English and Persian notes in sync helps consistency.

### Issues & Solutions:
- (No issues for Day 26)

---

## Day 27 (Date: 2026/12/18)
### Completed Tasks:
- All code for Catalog, Discount, and Order services is complete.
- All 7 unit tests pass.
- Migration files are generated for all services.
- Docker Compose configuration is ready (3 APIs + SQL Server + PostgreSQL + RabbitMQ).
- README and PROJECT-NOTES updated through Day 26.

### Pending (moved to Day 28):
- Docker end-to-end verification is blocked by unstable MCR mirror
  (`docker-mcr-mirror.kargadan.ir` returns `unexpected EOF`).
- Will retry when mirror/network is stable.

---

## Day 28 (Date: 2026/12/19)
### Completed Tasks:
- Created `OrderDto` and `OrderItemDto` for read model separation.
- Implemented `GetOrderByIdQuery` + Handler (uses `Include` for Items).
- Implemented `GetOrdersQuery` + Handler (ordered by CreatedAt desc).
- Updated `OrdersController` with `GET /api/Orders/{id}` and `GET /api/Orders`.
- Added unit tests for `GetOrderByIdQueryHandler` (found / not found).
- **Did NOT run Docker** (per plan: finish code first, Docker at the end).

### Learnings:
- In CQRS, Query side uses DTOs (not Domain Entities) for read operations.
- `Include(o => o.Items)` works with `OwnsMany` owned types.
- Computed properties like `Total` may not be translatable in EF Core `Select`; compute manually if needed.

### Issues & Solutions:
- (No issues for Day 28)

---


## Day 29 (Date: 2026/12/24)
### Completed Tasks:
- Implemented Outbox Pattern (`OutboxMessage`, `IOutboxWriter`, `OutboxPublisherService`).
- Added `OrderCompletedEvent` / `OrderFailedEvent`.
- Integrated Outbox into `OrderSagaOrchestrator`.

### Learnings:
- Outbox ensures events are not lost if RabbitMQ is down.

## Day 30 (Date: 2026/12/24)
### Completed Tasks:
- Added Idempotency Key support (`IdempotencyRecord`, `IIdempotencyService`).
- Updated `OrdersController` to check `Idempotency-Key` header.

## Day 31 (Date: 2026/12/24)
### Completed Tasks:
- Created `Basket.API` with Redis.
- Implemented `CustomerBasket`, `BasketItem`, `IBasketRepository`, `RedisBasketRepository`.
- Added gRPC client to Catalog for product price lookup.
- Created `BasketController` with GET/POST/DELETE endpoints.

## Day 32 (Date: 2026/12/24)
### Completed Tasks:
- Created `ApiGateway` with Ocelot.
- Configured `ocelot.json` for routing to Catalog, Order, Basket.

## Day 33 (Date: 2026/12/24)
### Completed Tasks:
- Added Health Checks (`/health`, `/health/ready`, `/health/live`) to all services.
- `AddDbContextCheck` (Catalog, Order), `AddNpgSql` (Discount), `AddRedis` (Basket).

## Day 34 (Date: 2026/12/24)
### Completed Tasks:
- Added Serilog to all services (Console + File sinks).
- Configured structured logging with `Enrich.WithMachineName()`.

## Day 35 (Date: 2026/12/24)
### Completed Tasks:
- Added OpenTelemetry (Distributed Tracing) to all services.
- Configured Console Exporter + AspNetCore/HttpClient/gRPC instrumentation.

## Day 36 (Date: 2026/12/24)
### Completed Tasks:
- Implemented `OrderCreatedEvent` published via Outbox.
- Created `OrderCreatedConsumer` in `Basket.API` to clear basket after order.

## Day 37 (Date: 2026/12/24)
### Completed Tasks:
- Added Integration Tests with `WebApplicationFactory`.
- Created `CustomWebApplicationFactory` with InMemory DB and MassTransit InMemory.
- Wrote 3 integration tests for `OrdersController`.
- All 17 tests green (11 Order + 4 Catalog + 2 Basket).

## Day 38 (Date: 2026/12/24)
### Completed Tasks:
- Added Rate Limiting to Order, Catalog, Discount, and Basket.
- Configured Fixed Window, Sliding Window, and Token Bucket limiters.

## Day 39 (Date: 2026/12/24)
### Completed Tasks:
- Created GitHub Actions CI pipeline (`.github/workflows/ci.yml`).
- Pipeline runs Restore → Build → Test on push/PR.
- Verified CI passes on GitHub.

## Day 40 (Date: 2026/12/24)
### Completed Tasks:
- Documented Days 28-39 in PROJECT-NOTES and PROJECT_NOTES_FA.
- Final review of all services and configurations.
- Ready for Docker end-to-end verification.

### Learnings:
- Comprehensive documentation is essential for portfolio projects.
- CI/CD pipeline ensures code quality on every push.