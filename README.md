# Chaty Realtime

A full-stack real-time chat application built with **ASP.NET Core 10, Angular 22, SignalR, and SQL Server**.

Chaty Realtime enables users to communicate through real-time direct messaging, with features such as online/offline presence, typing indicators, message notifications, user search, and cursor-based message pagination.

The application follows a layered backend architecture and uses Angular for a responsive, modern frontend. Docker Compose and Nginx are used for the local containerized environment, while the application is deployed to MonsterASP.NET.

## Live Demo

**[Chaty Realtime – Live Application](https://chatyrealtime.doasp.net/auth/login)**

> The live application is provided as a portfolio demonstration and may experience downtime or availability limitations depending on the hosting provider.

## Tech Stack

### Backend
- **Framework:** ASP.NET Core 10 Web API
- **Language:** C# / .NET 10
- **ORM:** Entity Framework Core 10
- **Authentication:** ASP.NET Core Identity & JWT
- **Database:** SQL Server 2022
- **Real-Time Communication:** SignalR

### Frontend
- **Framework:** Angular 22
- **Language:** TypeScript
- **Styling:** SCSS
- **Forms:** Angular Reactive Forms
- **PWA:** Angular Service Worker

### Development & DevOps
- Docker & Docker Compose
- Nginx
- Git & GitHub

## Architecture

The backend follows a layered architecture that separates business logic, application workflows, infrastructure concerns, and API endpoints.

### Project Structure

```text
backend/
├── chatyRealtime.Domain/
├── chatyRealtime.Application/
├── chatyRealtime.Infrastructure/
└── chatyRealtime.API/

frontend/
└── chaty-realtime/
```

### Layer Responsibilities

| Layer | Responsibility |
|---|---|
| Domain | Core business entities and domain logic. |
| Application | Application use cases, DTOs, interfaces, and business workflows. |
| Infrastructure | Database access, EF Core configurations, Identity, and external integrations. |
| API | HTTP endpoints, middleware, dependency injection, and application entry point. |
| Frontend | Angular components, services, routing, and client-side application logic. |

## Database Design

The application uses SQL Server with Entity Framework Core and ASP.NET Core Identity.

Key database components include:
- Customized `AppUser` entity extending `IdentityUser`.
- `Message` entity containing sender, receiver, content, timestamp, and read status.
- Entity relationships and constraints configured using Fluent API.
- Dedicated entity configurations implementing `IEntityTypeConfiguration<T>`.
- Configuration discovery using `ApplyConfigurationsFromAssembly`.
- EF Core migrations for database schema management.

The current messaging implementation focuses on direct one-to-one conversations between users.

## Features

### Implemented Features

#### 1. Authentication & User Management
- User registration using ASP.NET Core Identity.
- User login using email and password.
- JWT access token generation and validation.
- Password validation with minimum length and complexity requirements.
- Optional profile image upload during registration.
- Server-side profile image validation with a maximum size of 5 MB.
- Profile image storage under `wwwroot/uploads`.
- JWT-protected user profile endpoint.
- Automatic JWT attachment to authenticated Angular HTTP requests.
- Angular authentication service and route guards.
- Profile retrieval after successful authentication.
- Session cleanup when profile retrieval fails.

#### 2. Real-Time Messaging
- Direct one-to-one messaging between users.
- Real-time message delivery using SignalR.
- Real-time typing indicators.
- Online/offline user presence tracking.
- Support for multiple concurrent SignalR connections per user, including multiple tabs and browsers.
- Accurate presence management when individual connections are established or disconnected.
- New message notifications with sound.
- Message history retrieval.
- Cursor-based pagination for loading older messages.
- Message read-status handling.

#### 3. User Experience & Interface
- User search functionality.
- Light and dark theme support with a theme toggle.
- Persistent theme preferences using local storage.
- Responsive user interface for desktop and mobile devices.
- Progressive Web App (PWA) support using Angular Service Worker.
- Application installation support on compatible devices.

#### 4. Security & Rate Limiting
- JWT-based authentication and protected endpoints.
- Rate limiting to reduce automated requests and abuse.
- Registration limited to 5 requests per 10 minutes per IP address.
- Login limited to 5 requests per 5 minutes per IP address.
- SignalR message sending limited to 8 messages per minute per authenticated user.

#### 5. Error Handling
- Consistent API error response structure.
- Appropriate HTTP status codes for failed requests.
- Centralized HTTP error handling using Angular HTTP Interceptors.
- Automatic extraction and display of API error messages.
- Handling of HTTP status codes and validation errors.
- Separation of HTTP error handling from component-specific business logic.

#### 6. Database & Persistence
- ASP.NET Core Identity integration with Entity Framework Core.
- Database schema management using EF Core migrations.
- Organized entity configurations using `ApplyConfigurationsFromAssembly`.
- Database connectivity health-check endpoint.

#### 7. Docker & Local Infrastructure
- Containerized backend, frontend, and SQL Server services for local development.
- Dedicated Dockerfiles for backend and frontend.
- Multi-service orchestration using Docker Compose.
- Nginx configuration for serving the Angular application and reverse proxying API and SignalR requests.
- Persistent SQL Server data using Docker volumes.
- Persistent uploaded profile images using Docker volumes.
- Verified database and uploaded image persistence after container recreation.

## Planned Features
- Group chat support.
- Unit tests.
- Integration tests.
- GitHub Actions CI pipeline.

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js](https://nodejs.org/) and npm
- [Angular CLI 22](https://angular.dev/tools/cli)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [Git](https://git-scm.com/)

### 1. Clone the Repository

```bash
git clone https://github.com/Ahmed-MSanad/chaty-realtime.git
cd chaty-realtime
```

### 2. Configure Environment Variables

Create a `.env` file in the repository root using `.env.example` as a template.

Configure the required variables:

```env
MSSQL_SA_PASSWORD=Your_Strong_Password_Here
JWT_SECRET=Your_Strong_JWT_Secret_Here
```

Never commit `.env` files or expose database credentials and JWT signing secrets in source control.

### 3. Run the Local Environment with Docker Compose

```bash
docker compose up -d --build
docker compose ps
docker compose logs -f
```

### 4. Access the Local Application

| Service | Address |
|---|---|
| Angular Frontend | http://localhost:4200 |
| Backend API (through Nginx) | http://localhost:4200/api |
| SignalR Hub | http://localhost:4200/hub/chat |
| Backend API (Local Development) | http://localhost:5267 |
| SQL Server (Host) | localhost,1435 |

The Angular frontend communicates with the backend through Nginx, which acts as a reverse proxy for API and SignalR requests.

Within the Docker network, the API connects to SQL Server using:

```text
db,1433
```

### 5. Run the Backend Locally

When running the backend outside Docker, use the host database address:

```text
Server=localhost,1435;Database=ChatyDb;...
```

Use .NET User Secrets for local development secrets rather than storing credentials in `appsettings.json`.

## Database Migrations

Create a migration:

```bash
dotnet ef migrations add MigrationName --project backend/chatyRealtime.Infrastructure --startup-project backend/chatyRealtime.API --output-dir Persistence/Migrations
```

Apply migrations:

```bash
dotnet ef database update --project backend/chatyRealtime.Infrastructure --startup-project backend/chatyRealtime.API
```

When executing EF Core commands from the host machine, use `localhost,1435` rather than the internal Docker hostname `db,1433`.

## Docker Management

Stop containers:

```bash
docker compose stop
```

Start existing containers:

```bash
docker compose start
```

Remove containers and networks:

```bash
docker compose down
```

This removes containers and networks while preserving persistent database and uploaded image data.

**Warning:** Avoid `docker compose down -v` unless you intentionally want to remove persistent volumes, including SQL Server data and uploaded profile images.

## Deployment

The application has been successfully deployed to **MonsterASP.NET**.

- Production application hosting on MonsterASP.NET.
- SQL Server database hosted on MonsterASP.NET.
- Production environment configuration.
- Live application: [Chaty Realtime](https://chatyrealtime.doasp.net/auth/login).

**Note:** Docker Compose and Nginx are used for the local containerized environment. The production deployment is hosted separately on MonsterASP.NET and does not rely on the local Docker Compose setup.

## License

No license has been specified yet.