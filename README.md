# Inventory Management API

## Description

REST API built with .NET 8 for managing products, categories, and inventory, implementing Clean Architecture, CQRS, Entity Framework Core, and SQL Server.

---

# Prerequisites

Before running the application, make sure you have the following installed:

- .NET SDK 8
- .NET CLI
- SQL Server 2022 or higher
- SQL Server Management Studio (SSMS)
- Visual Studio 2022
- Git
- Docker Desktop (Optional)

---

# Verify .NET Installation

Open a terminal and run:

```bash
dotnet --version
```

The command should return a version compatible with .NET 8.

Verify the Entity Framework CLI:

```bash
dotnet ef --version
```

If the tool is not installed, run:

```bash
dotnet tool install --global dotnet-ef
```

---

# Clone the Repository

Open Git Bash or a terminal and run:

```bash
git clone <REPOSITORY_URL>
cd InventoryManagement
```

---

# Solution Structure

```text
InventoryManagement
│
├── docker-compose.yml
├── Dockerfile
│
├── InventoryManagement.Domain          (01_InventoryManagement.Domain.csproj)
├── InventoryManagement.Application     (02_InventoryManagement.Application.csproj)
├── InventoryManagement.Api             (03_InventoryManagement.Api.csproj)
├── InventoryManagement.Infrastructure  (04_InventoryManagement.Infrastructure.csproj)
│
├── InventoryManagement.UnitTests
└── InventoryManagement.IntegrationTests
```

---

# Local Execution

## Create the Database

From SQL Server Management Studio, run:

```sql
CREATE DATABASE InventarioDB;
```

---

## Configure the Connection String

Edit the following file in the solution:

```text
InventoryManagement.Api/appsettings.json
```

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=InventarioDB;User Id=sa;Password=<PASSWORD>;TrustServerCertificate=True"
  }
}
```

Replace `<PASSWORD>` with the password configured on your local SQL Server instance.

---

## Restore Dependencies

From the root of the solution, run:

```bash
dotnet restore
```

---

## Apply Migrations

The application is configured to run pending migrations automatically on startup.

If you want to run them manually:

```bash
dotnet ef database update --project InventoryManagement.Infrastructure/04_InventoryManagement.Infrastructure.csproj --startup-project InventoryManagement.Api/03_InventoryManagement.Api.csproj
```

---

## Run the Application

```bash
dotnet run --project InventoryManagement.Api/03_InventoryManagement.Api.csproj
```

You can also run the application directly from Visual Studio 2022 by setting `03_InventoryManagement.Api` as the startup project and pressing **F5**.

---

## Access Swagger

Once the application is running, open the URL shown in the ASP.NET Core console.

For example:

```text
https://localhost:7110/swagger/index.html
```

Use the authentication credentials when clicking the **Authorize** button:

- Test credentials are in `InventoryManagement.Api/.env.example` (`AUTH_USERNAME` and `AUTH_PASSWORD`).

---

# Run Unit and Integration Tests

Navigate to each test project:

- `InventoryManagement.UnitTests`
- `InventoryManagement.IntegrationTests`

Run:

```bash
dotnet test
```

---

# Running with Docker

## Requirements

Before running the application in containers, make sure you have installed:

- Docker Desktop
- Docker Compose

Verify the installation:

```bash
docker --version
docker compose version
```

---

## Start the Containers

Navigate to the root of the solution:

```bash
cd InventoryManagement
```

Run:

```bash
docker compose up -d --build
```

This command:

- Builds the API image.
- Creates the SQL Server container.
- Creates the API container.
- Automatically runs pending migrations.

---

## Verify Containers

```bash
docker ps
```

The following containers should be listed:

```text
inventory-api
sqlserver-inventory
```

---

## Access Swagger

Open your browser and go to:

```text
http://localhost:5000/swagger
```

Use the authentication credentials when clicking the **Authorize** button:

- Test credentials are in `InventoryManagement.Api/.env.example` (`AUTH_USERNAME` and `AUTH_PASSWORD`).

---

## View Logs

API logs:

```bash
docker logs inventory-api
```

SQL Server logs:

```bash
docker logs sqlserver-inventory
```

---

## Stop Containers

Stop the containers without removing them:

```bash
docker compose stop
```

Resume the containers:

```bash
docker compose start
```

---

# Technologies Used

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- SQLite (Integration Tests)
- MediatR
- CQRS
- FluentValidation
- Swagger / OpenAPI
- xUnit
- Moq
- Docker
- Docker Compose

---

# Author

José Luis Fuentes Albarez.  
Project developed as part of a technical evaluation for inventory management using Clean Architecture and .NET 8 best practices.
