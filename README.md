# Garage Management System

A full-stack garage management system built with .NET 10 and React.

The application manages everyday garage operations, including customer and vehicle records, mechanic management, appointment bookings, service kits, parts usage, and mechanic task workflows.

This project was built to practise and demonstrate backend development, REST API design, database management, authentication, business logic, asynchronous messaging, real-time communication, frontend integration, automated testing, and continuous integration.

## Features

- Authentication and authorization.

- JWT-based authentication.

- Role-based access for Admin, Staff, and Mechanic.

- Role-based frontend navigation and access.

- Admin can create user accounts and assign roles.

- Mechanic accounts are linked to their mechanic records.

## Customer management

- Create and manage customer records.

- View individual customer details.

- Update customer information.

- View vehicles associated with each customer.

## Vehicle management

- Register vehicles against customer records.

- Store vehicle registration, make, and model.

- View and update vehicle information.

- View booking history for individual vehicles.

## Booking management

- Create and manage service and repair bookings.

- Assign bookings to mechanics.

- Validate booking availability.

- Prevent overlapping mechanic appointments.

- Enforce weekday booking rules.

- Restrict appointments to working hours (08:00–17:00).

- Support different booking durations for services and repairs.

- View weekly booking schedules.

- Track booking statuses.

## Mechanic management

- Create and manage mechanic records.

- Assign mechanics to bookings.

- Send mechanic tasks from bookings.

- Track mechanic task statuses.

- Dedicated mechanic portal with restricted access.

- Mechanics can view and manage their assigned tasks.

## Parts and service kits

- Create and manage parts.

- Track product numbers and stock quantities.

- Create service kits for specific vehicle makes and models.

- Define the parts and quantities required for each service kit.

- Associate parts with bookings.

- Deduct stock when parts are used.

- Handle stock updates transactionally.

## Mechanic task notifications

- RabbitMQ and MassTransit for asynchronous messaging.

- Transactional Outbox pattern for reliable event publishing.

- Store business changes and corresponding outbox messages in the same database transaction.

- Background processing of pending outbox messages.

- SignalR for real-time mechanic task notifications.

- Mechanics receive notifications when new tasks are assigned.

- Task completion events are handled through message consumers.

## Dashboard

- View total customer records.

- View total registered vehicles.

- View upcoming confirmed bookings.

- View pending mechanic tasks.

- Dashboard statistics retrieved through the API.

## Technology Stack

### Backend

- C#

- .NET 10

- ASP.NET Core Web API

- Entity Framework Core

- SQL Server

- ASP.NET Core Identity

- JWT authentication

- AutoMapper

- SignalR

### Frontend

- React

- TypeScript

- Vite

- React Router

### Messaging

- RabbitMQ

- MassTransit

### Testing

- xUnit

- Moq

- Shouldly

- WebApplicationFactory

- SQLite in-memory database

- MassTransit Test Harness

### Development and Infrastructure

- Visual Studio

- Visual Studio Code

- Git and GitHub

- Docker Desktop

- Docker Compose

- GitHub Actions

## Project Structure

```text
GarageManagementSystem/
│
├── .github/
├── garage-management-client/
├── GarageManagementSystem.Api/
├── GarageManagementSystem.Application/
├── GarageManagementSystem.Domain/
├── GarageManagementSystem.Infrastructure/
├── GarageManagementSystem.Tests/
│
├── docker-compose.yml
├── GarageManagementSystem.slnx
└── README.md
```

## Local Setup

### Prerequisites

- .NET 10 SDK

- Node.js and npm

- SQL Server (local installation or Docker)

- Docker Desktop

RabbitMQ is used for asynchronous messaging and can be run through Docker.

### 1. Clone the repository

```powershell
git clone https://github.com/DonaldBryce95/GarageManagementSystem.git
cd GarageManagementSystem
```

### 2. Configure User Secrets

The API uses .NET User Secrets to store sensitive configuration during local development.

From the solution root, configure your SQL Server connection string:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your-sql-server-connection-string>" --project GarageManagementSystem.Api
```

Configure JWT authentication:

```powershell
dotnet user-secrets set "Jwt:Secret" "<your-strong-signing-key>" --project GarageManagementSystem.Api
```

```powershell
dotnet user-secrets set "Jwt:Issuer" "GarageManagementSystem" --project GarageManagementSystem.Api
```

```powershell
dotnet user-secrets set "Jwt:Audience" "GarageManagementSystemClient" --project GarageManagementSystem.Api
```

Configure RabbitMQ connection details:

```powershell
dotnet user-secrets set "RabbitMQ:Host" "localhost" --project GarageManagementSystem.Api
```

```powershell
dotnet user-secrets set "RabbitMQ:Port" "5673" --project GarageManagementSystem.Api
```

```powershell
dotnet user-secrets set "RabbitMQ:Username" "<your-rabbitmq-username>" --project GarageManagementSystem.Api
```

```powershell
dotnet user-secrets set "RabbitMQ:Password" "<your-rabbitmq-password>" --project GarageManagementSystem.Api
```

Configure the allowed frontend origin using the Cors:AllowedOrigins configuration section.

Replace placeholder values with your own configuration.

### 3. Apply database migrations

From the solution root:

```powershell
dotnet ef database update --project GarageManagementSystem.Infrastructure --startup-project GarageManagementSystem.Api
```

### 4. Start RabbitMQ

Start RabbitMQ using Docker.

The application expects RabbitMQ to be available locally on:

AMQP: localhost:5673

Management dashboard: http://localhost:15673

### 5. Run the API

From the solution root:

```powershell
dotnet run --project GarageManagementSystem.Api
```

The API uses the configured launch settings for its local address.

### 6. Run the frontend

Open a separate terminal:

```powershell
cd garage-management-client
npm install
npm run dev
```

The frontend runs using the Vite development server.

### Frontend commands

Run these from the garage-management-client directory:

```powershell
npm run build
npm run lint
npm run preview
```

## Docker

The application can be run using Docker Compose.

This starts the application stack:

- ASP.NET Core API

- SQL Server

- RabbitMQ

- React frontend

### Prerequisites

- Docker Desktop installed and running.

### 1. Configure environment variables

Create a .env file in the repository root, alongside the Docker Compose file.

Use the repository's environment variable configuration as a reference and provide your own database, RabbitMQ, and JWT credentials.

Do not commit your .env file to Git.

### 2. Build and start the application

From the repository root:

```powershell
docker compose up --build -d
```

This builds the API and frontend images and starts the application containers.

### 3. Access the application

Once the containers are healthy, the application is available at:

- React frontend: http://localhost:5174

- API: http://localhost:5057

- API health check: http://localhost:5057/health

- RabbitMQ management: http://localhost:15673

### 4. Check container status

```powershell
docker compose ps
```

To view application logs:

```powershell
docker compose logs -f
```

### 5. Stop the application

```powershell
docker compose down
```

To start the application again without rebuilding:

```powershell
docker compose up -d
```

## Testing

The solution includes unit and integration tests.

- Unit tests: Test application services and business logic using xUnit, Moq, and Shouldly.

- Integration tests: Test API endpoints using WebApplicationFactory and an SQLite in-memory database.

- Messaging tests: Test message-driven workflows using the MassTransit Test Harness.

The tests cover key application functionality, including customer management, vehicle management, booking validation, mechanic tasks, authentication, parts, service kits, and dashboard statistics.

### Running the tests

From the solution root:

```powershell
dotnet test GarageManagementSystem.slnx --configuration Release
```

The test suite currently contains 60 passing tests.

## Continuous Integration

GitHub Actions is used to automate the build and test process.

The CI pipeline runs when changes are pushed to configured branches or pull requests are opened against main.

The workflow:

- Checks out the repository.

- Sets up the .NET 10 SDK.

- Restores NuGet dependencies.

- Builds the solution in Release configuration.

- Runs the automated test suite.

This helps ensure that changes compile successfully and that existing functionality continues to pass automated tests.

## Future Improvements

- Cloud deployment: Explore deploying the application to Azure.

- Continuous Delivery: Extend the existing GitHub Actions workflow to support automated deployment.

- Testing: Continue expanding automated test coverage for additional business scenarios.