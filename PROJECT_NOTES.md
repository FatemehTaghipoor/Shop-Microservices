# eShop-devsharp Project Notes

## General Architecture
- Architecture Pattern: Microservices
- Language: C# / .NET 8
- Databases: SQL Server (Catalog), PostgreSQL (Discount), Redis (Basket)
- Communication: gRPC (Synchronous), RabbitMQ (Asynchronous)

## Folder Structure
- `src/BuildingBlocks`: Shared code
- `src/Services/Catalog`: Catalog service (DDD + CQRS)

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