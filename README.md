# Logistics Management System

A backend-focused Logistics Management System built with **ASP.NET Core 10 Web API** and **Entity Framework Core**. The project is designed to manage logistics operations through a RESTful API using a layered architecture.

## Overview

The system provides backend functionality for managing customers, drivers, vehicles, shipments, and delivery assignments.

It demonstrates practical backend development concepts, including REST API design, database relationships, authentication, authorization, dependency injection, and separation of concerns.

## Features

- **Customer Management** – Manage customer information.
- **Driver Management** – Manage driver records.
- **Vehicle Management** – Manage vehicles used for deliveries.
- **Shipment Management** – Create and manage shipments.
- **Delivery Assignments** – Assign shipments to drivers and vehicles.
- **Authentication & Authorization** – Identity-based user management and JWT authentication.
- **API Documentation** – Explore and test endpoints using Swagger / OpenAPI.
- **Global Error Handling** – Centralized exception handling middleware.

## Tech Stack

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| ASP.NET Core 10 Web API | REST API development |
| Entity Framework Core | ORM and database operations |
| SQL Server | Relational database |
| ASP.NET Core Identity | User management and authentication |
| JWT | Token-based authentication |
| Swagger / OpenAPI | API documentation |

## Architecture

The solution follows a layered architecture to separate responsibilities and improve maintainability.

```text
LogisticsSystem1/
│
├── Logistics.API/
│   ├── Controllers/
│   ├── Middleware/
│   └── Program.cs
│
├── Logistics.Application/
│   ├── DTOs/
│   ├── Interfaces/
│   └── Services/
│
├── Logistics.Domain/
│   ├── Entities/
│   ├── Enums/
│   └── Interfaces/
│
├── Logistics.Infrastructure/
│   ├── Data/
│   ├── Repositories/
│   └── Configurations/
│
└── LogisticsSystem1.slnx
```

### Layer Responsibilities

- **API:** Handles HTTP requests, controllers, dependency injection, and middleware.
- **Application:** Contains business logic, services, DTOs, and application interfaces.
- **Domain:** Contains core entities, enums, and domain abstractions.
- **Infrastructure:** Handles database access, Entity Framework Core, and repository implementations.

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server LocalDB or SQL Server
- Visual Studio 2022 or later

### 1. Clone the Repository

```bash
git clone https://github.com/darkyl12/LogisticsSystem.git
cd LogisticsSystem
```

### 2. Configure the Database

Configure the connection string using .NET User Secrets:

```bash
dotnet user-secrets init --project Logistics.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_CONNECTION_STRING" --project Logistics.API
```

Configure your JWT settings using User Secrets as well. Never commit secret keys or passwords to source control.

### 3. Apply Database Migrations

Open the Package Manager Console in Visual Studio and run:

```powershell
Update-Database -Project Logistics.Infrastructure -StartupProject Logistics.API
```

### 4. Run the Application

Set `Logistics.API` as the startup project and run the application.

Swagger UI:

```text
http://localhost:5179/swagger
```

The actual URL may vary depending on your launch settings.

## Project Goals

This project was developed to strengthen practical backend development skills and apply software engineering principles in a real-world logistics management scenario.

Key learning areas include:

- Layered architecture and separation of concerns.
- Repository Pattern.
- DTO-based API communication.
- Entity Framework Core relationships and migrations.
- Authentication and authorization.
- Asynchronous programming.
- Middleware and centralized error handling.

---

**Author:** Yousef Salah Lotfy

**GitHub:** [darkyl12](https://github.com/darkyl12)
