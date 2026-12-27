<h1 align="center">RFQ Management API</h1>

<p align="center">
  Request for Quotation Management System
</p>

<p align="center">
  <img src="https://img.shields.io/badge/C%23-800B24?style=flat-square" alt="C#"/>
  <img src="https://img.shields.io/badge/.NET-10-510E20?style=flat-square" alt=".NET 10"/>
  <img src="https://img.shields.io/badge/ASP.NET_Core-800B24?style=flat-square" alt="ASP.NET Core"/>
  <img src="https://img.shields.io/badge/EF_Core-510E20?style=flat-square" alt="EF Core"/>
  <img src="https://img.shields.io/badge/SQL_Server-800B24?style=flat-square" alt="SQL Server"/>
  <img src="https://img.shields.io/badge/Swagger-510E20?style=flat-square" alt="Swagger"/>
</p>

<p align="center">
  Backend Learning Project
</p>

---

## Overview

RFQ Management API is a RESTful Web API designed
to manage Requests for Quotation (RFQs).

The project was developed as part of my backend
development learning journey, focusing on REST APIs,
database integration, asynchronous programming,
and practical C# development.

## Features

- Create new quotation requests
- Retrieve all RFQs
- Retrieve individual RFQs by ID
- Update existing RFQs
- Delete RFQs
- Store quotation status
- Persist data using SQL Server
- Asynchronous database operations
- Interactive API documentation using Swagger

## Tech Stack

| Technology | Purpose |
| --- | --- |
| C# | Programming language |
| .NET 10 | Application platform |
| ASP.NET Core | REST API development |
| Entity Framework Core 10 | Database access |
| SQL Server | Relational database |
| Swagger | API documentation |
| Git & GitHub | Version control |

## Architecture Overview

```mermaid
flowchart TD
    A[HTTP Client / Swagger] --> B[RFQs Controller]
    B --> C[Entity Framework Core]
    C --> D[(SQL Server)]

    classDef brand fill:#800B24,stroke:#D15B76,color:#FAF3F0
    class A,B,C,D brand
```

## Project Structure

```text
RFQ/
├── AppDbContext/
├── Controllers/
│   └── RFQController.cs
├── Entities/
│   ├── RFQ.cs
│   ├── RFQStatus.cs
│   └── Supplier.cs
├── Migrations/
├── Properties/
├── Program.cs
├── appsettings.json
└── RFQ.csproj
```

## API Endpoints

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/api/RFQs` | Retrieve all RFQs |
| GET | `/api/RFQs/{id}` | Retrieve an RFQ |
| POST | `/api/RFQs` | Create an RFQ |
| PUT | `/api/RFQs/{id}` | Update an RFQ |
| DELETE | `/api/RFQs/{id}` | Delete an RFQ |

## RFQ Status

The data model defines the following statuses:

- New
- InInquiry
- PriceReceived
- ReadyForProposal
- ProposalSent
- Won
- Lost

These statuses represent possible stages of a
quotation request. Status transitions are not
currently enforced by a dedicated workflow.

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server
- Git
- Visual Studio or VS Code

### 1. Clone the repository

```bash
git clone https://github.com/tarashafieyan/RFQ.git
cd RFQ/RFQ
```

### 2. Configure the database

Update the `DefaultConnection` connection string
in `appsettings.json` to match your local
SQL Server instance.

Use a local development database.
Do not commit production credentials.

### 3. Restore dependencies

```bash
dotnet restore
```

### 4. Apply database migrations

Install the EF Core CLI tool if needed:

```bash
dotnet tool install --global dotnet-ef --version 10.0.11
```

Ensure Microsoft.EntityFrameworkCore.Design
version 10.0.11 is available to the project.

Apply the existing migrations:

```bash
dotnet ef database update
```

### 5. Run the application

```bash
dotnet run --launch-profile https
```

Open Swagger in your browser:

https://localhost:7039/swagger

## Learning Objectives

This project focuses on:

- REST API design
- CRUD operations
- Dependency injection
- Entity Framework Core
- Database migrations
- Asynchronous programming
- HTTP methods and status codes
- Relational database integration

## Future Improvements

- [ ] Introduce DTOs
- [ ] Improve input validation
- [ ] Add centralized exception handling
- [ ] Implement authentication and authorization
- [ ] Add filtering and pagination
- [ ] Implement supplier management endpoints
- [ ] Enforce RFQ status transitions
- [ ] Add automated tests

## Project Status

This is an educational backend project under
development, not a production-ready system.

## Author

**Tara Shafieyan**

Junior Software Developer

[GitHub](https://github.com/tarashafieyan) |
[LinkedIn](https://www.linkedin.com/in/tara-shafieyan/)

---

<p align="center">
  <i>Dream · Build · Lead</i>
</p>
