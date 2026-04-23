# GameStore

GameStore is a production-like ASP.NET Core Web API for a digital game store.

This project was built to simulate a real-world backend system and demonstrate key aspects of modern .NET development: clean architecture, hybrid data storage (SQL + NoSQL), background processing, and integration with cloud services (Azure Service Bus, Blob Storage).
For local development, the project runs with Dockerized infrastructure and can be started with just two commands.

## Overview

This project was built to simulate a real-world backend system, covering core aspects of modern .NET development:
- scalable architecture
- asynchronous processing
- multi-database integration
- cloud service usage
- best practices for validation, error handling, and logging
- API documentation

## Tech Stack

**Backend**
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core

**Databases**
- SQL Server
- MongoDB

**Cloud & Messaging**
- Azure Service Bus
- Azure Blob Storage

**Cross-cutting concerns**
- FluentValidation
- Serilog

**Dev & Tooling**
- Docker
- Swagger

## Architecture

The solution follows a layered structure:

- **WebApi** — controllers, middleware, API configuration
- **Application** — use cases, business logic, abstractions
- **Infrastructure** — database access, repositories, external integrations
- **Domain** — entities and core domain rules


## Main Features

### Core functionality
- Game catalog management (CRUD)
- Filtering, sorting, pagination
- Orders and order history

### User & Security
- JWT authentication
- Role-based authorization

### System capabilities
- Validation (FluentValidation)
- Global error handling
- Structured logging (Serilog)
- API versioning
- Swagger documentation

### Integrations
- MongoDB for comments
- Azure Service Bus for notifications
- Azure Blob Storage for media

## Data Storage

The project uses a hybrid persistence approach:

- **SQL Server** stores the main relational data:
    - games
    - genres
    - platforms
    - publishers
    - orders
    - users
    - roles and access rights

- **MongoDB** stores comments:
    - nested comment structure
    - comment-related indexing for retrieval performance


## Local Development

### Prerequisites

- .NET 8 SDK
- Docker Desktop

### Run the project

From the project root:

```bash
docker compose up -d
dotnet run --project Gamestore/Gamestore.WebApi
```
API will be available at: http://localhost:5024/swagger
