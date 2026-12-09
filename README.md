\# Shop Microservices



A complete eCommerce backend built with \*\*.NET 8\*\*, following \*\*Domain-Driven Design (DDD)\*\* and \*\*CQRS\*\* principles. The project demonstrates a production-ready microservices architecture using \*\*Docker\*\*, \*\*gRPC\*\*, \*\*RabbitMQ\*\*, and \*\*SQL Server/PostgreSQL\*\*.



\## 🏗 Architecture Overview



The system consists of two independent microservices:



\- \*\*Catalog.API\*\*: Manages products and categories. Uses \*\*DDD\*\* (Aggregates, Value Objects, Domain Events) and \*\*CQRS\*\* (MediatR) with \*\*SQL Server\*\*.

\- \*\*Discount.API\*\*: Manages product discounts. Uses \*\*gRPC\*\* for synchronous communication and \*\*PostgreSQL\*\* with Dapper.



\*\*Communication Patterns:\*\*

\- \*\*Synchronous\*\*: gRPC between Catalog and Discount.

\- \*\*Asynchronous\*\*: RabbitMQ (MassTransit) for event-driven updates (e.g., `DiscountCreatedEvent`).

\- \*\*API Gateway\*\*: (Coming soon) Ocelot/Envoy for routing.



\## 🛠 Technologies Used



\- \*\*Backend\*\*: .NET 8, ASP.NET Core Web API, MediatR, FluentValidation, Dapper, EF Core.

\- \*\*Databases\*\*: SQL Server (Catalog), PostgreSQL (Discount).

\- \*\*Messaging\*\*: RabbitMQ, MassTransit.

\- \*\*Communication\*\*: gRPC (Protocol Buffers).

\- \*\*Containerization\*\*: Docker, Docker Compose.

\- \*\*Testing\*\*: xUnit, Moq.

\- \*\*Resilience\*\*: Polly (Retry, Circuit Breaker).

\- \*\*Security\*\*: API Key Authentication.



\## 🚀 Getting Started



\### Prerequisites

\- Docker Desktop

\- .NET 8 SDK (for local development)



\### Running the Application

1\. Clone the repository:

&#x20;  ```bash

&#x20;  git clone https://github.com/FatemehTaghipoor/Shop-Microservices.git

&#x20;  cd Shop-Microservices

