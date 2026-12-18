# Shop Microservices

A complete eCommerce backend built with **.NET 8**, following **Domain-Driven Design (DDD)** and **CQRS** principles. The project demonstrates a production-ready microservices architecture using **Docker**, **gRPC**, **RabbitMQ**, and **SQL Server/PostgreSQL**.

## 🏗 Architecture Overview

The system consists of three independent microservices:

- **Catalog.API**: Manages products and categories. Uses **DDD** (Aggregates, Value Objects, Domain Events) and **CQRS** (MediatR) with **SQL Server**.
- **Discount.API**: Manages product discounts. Uses **gRPC** for synchronous communication and **PostgreSQL** with Dapper.
- **Order.API**: Handles order processing with **Saga Orchestration** pattern. Uses **SQL Server** and communicates with Catalog and Discount via gRPC.

**Communication Patterns:**
- **Synchronous**: gRPC between Catalog ↔ Discount, Order ↔ Catalog, Order ↔ Discount.
- **Asynchronous**: RabbitMQ (MassTransit) for event-driven updates (e.g., `DiscountCreatedEvent`).
- **API Gateway**: (Coming soon) Ocelot/Envoy for routing.

## 🔄 Order Saga (Orchestration Pattern)

`Order.API` implements a **Saga Orchestrator** to handle distributed transactions:

### Saga Steps
1. **CreateOrder** — Persist order in `ShopOrderDb`
2. **ReserveInventory** — gRPC call to `Catalog.API` (decrements stock + stores `StockReservation`)
3. **ApplyDiscount** — gRPC call to `Discount.API` (fetches/applies discount)
4. **ProcessPayment** — Simulated payment (fails for amounts > 1000 for demo)

### Compensation (Reverse Order)
If any step fails:
- `PaymentProcessed` → `Refund`
- `DiscountApplied` → `RevertDiscount`
- `InventoryReserved` → `ReleaseInventory` (restores stock from `StockReservation`)

### Saga State
- Stored in `OrderSagaState` table with explicit flags:
  `InventoryReserved`, `DiscountApplied`, `PaymentProcessed`
- Final statuses: `Completed`, `Failed`, `Compensating`

## 🛠 Technologies Used

- **Backend**: .NET 8, ASP.NET Core Web API, MediatR, FluentValidation, Dapper, EF Core.
- **Databases**: SQL Server (Catalog, Order), PostgreSQL (Discount).
- **Messaging**: RabbitMQ, MassTransit.
- **Communication**: gRPC (Protocol Buffers).
- **Containerization**: Docker, Docker Compose.
- **Testing**: xUnit, Moq.
- **Resilience**: Polly (Retry, Circuit Breaker).
- **Security**: API Key Authentication.

## 🚀 Getting Started

### Prerequisites
- Docker Desktop
- .NET 8 SDK (for local development)

### Running the Application

1. Clone the repository:
   ```bash
   git clone https://github.com/FatemehTaghipoor/Shop-Microservices.git
   cd Shop-Microservices