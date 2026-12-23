# Chaty Realtime

A real-time chat application built with **ASP.NET Core 10 Web API, Angular 22, SignalR, and SQL Server**.

The application provides real-time direct messaging, user search, typing indicators, message notifications, and a responsive interface with persistent light and dark themes.

The backend follows a clean, layered architecture, while Docker Compose provides a consistent containerized environment.

## Tech Stack

### Backend
- ASP.NET Core 10 Web API
- C# / .NET 10
- Entity Framework Core 10
- ASP.NET Core Identity
- JWT Authentication
- SQL Server 2022
- SignalR

### Frontend
- Angular 22
- TypeScript
- SCSS
- Angular Reactive Forms
- Angular Service Worker
- Progressive Web App (PWA)

### Development & DevOps
- Docker
- Docker Compose
- Nginx
- Git & GitHub

## Architecture

The backend follows a layered architecture:

```text
backend/
├── chatyRealtime.Domain/
├── chatyRealtime.Application/
├── chatyRealtime.Infrastructure/
└── chatyRealtime.API/

frontend/
└── chaty-realtime/
```

### Project Responsibilities

- **Domain:** Core business entities and domain logic.
- **Application:** Application use cases and business workflows.
- **Infrastructure:** Database access, Entity Framework Core, Identity, and external integrations.
- **API:** HTTP endpoints and application entry point.
- **Frontend:** Angular user interface and client-side application logic.

## Database Design

The database design includes:

- ASP.NET Core Identity with a customized `AppUser`.
- Messages entity containing sender, receiver, content, timestamp, and read status.
- SQL Server database managed through Entity Framework Core.
- Fluent API entity configurations using `IEntityTypeConfiguration<T>`.
- Database relationships, constraints, and indexes.

The current messaging implementation focuses on direct messaging between users.

## Features

### Implemented

#### Authentication & User Management
- User registration using ASP.NET Core Identity.
- User login using email and password.
- JWT access token generation and validation.
- Password validation with minimum length and complexity requirements.
- Optional profile image upload during registration.
- Server-side profile image size validation (maximum 5 MB).
- Profile image storage under `wwwroot/uploads`.
- User profile endpoint protected by JWT authentication.
- Automatic JWT attachment to authenticated Angular HTTP requests.
- Angular authentication and route guards.
- Profile information retrieval after successful login.
- Session cleanup when profile retrieval fails.
- Rate limiting for user registration (5 requests per 10 minutes per IP).
- Rate limiting for user login (5 requests per 5 minutes per IP).

#### Real-Time Messaging
- Direct one-to-one messaging between users.
- Real-time message delivery using SignalR.
- Real-time typing indicators.
- Online/offline user presence tracking.
- Multiple concurrent SignalR connections per user, supporting multiple tabs and browsers.
- Accurate online/offline status handling when users connect or disconnect from individual sessions.
- New message notifications with sound.
- Message history loading.
- Cursor-based pagination for loading older messages.
- Message read-status handling.
- Rate limiting for message sending (8 messages per minute per authenticated user).

#### User Experience & Interface
- User search functionality.
- Light and dark theme support.
- Persistent theme preference across page refreshes using local storage.
- Responsive interface for desktop and mobile devices.
- Progressive Web App (PWA) support using Angular Service Worker.
- App installation support on compatible devices.

#### Security & Rate Limiting
- Rate limiting for registration and login endpoints to reduce automated requests and brute-force attempts.
- Registration limited to 5 requests per 10 minutes per IP address.
- Login limited to 5 requests per 5 minutes per IP address.
- SignalR message sending limited to 8 messages per minute per authenticated user.

#### Project Setup & Infrastructure
- Backend solution with a layered project structure.
- Angular frontend project setup.
- Dockerfiles for backend and frontend.
- Docker Compose environment.
- SQL Server container setup with persistent storage.
- Persistent Docker volume for uploaded profile images.
- Nginx configuration for serving Angular and reverse proxying API and SignalR requests.

#### Database
- ASP.NET Core Identity DbContext.
- Entity Framework Core migrations.
- Entity configuration organization using `ApplyConfigurationsFromAssembly`.
- Database connectivity health-check endpoint.

#### Docker & Persistence
- Containerized backend, frontend, and SQL Server.
- Persistent SQL Server data using Docker volumes.
- Persistent uploaded images using Docker volumes.
- Verified data and image persistence after container recreation.

### Planned
- Group chat support.
- Unit tests.
- Integration tests.
- Global exception handling and structured logging.
- GitHub Actions CI pipeline.

## Getting Started

### Prerequisites

- .NET 10 SDK
- Node.js and npm
- Angular CLI 22
- Docker Desktop
- Git

### Clone the Repository

```bash
git clone https://github.com/Ahmed-MSanad/chaty-realtime.git
cd chaty-realtime
```

### Configure Environment Variables

Create a `.env` file in the repository root using `.env.example` as a template.

Configure the required environment variables:

```env
MSSQL_SA_PASSWORD=Your_Strong_Password_Here
JWT_SECRET=Your_Strong_JWT_Secret_Here
```

Never commit `.env` or expose database credentials or JWT signing secrets.

### Run with Docker Compose

Build and start all services:

```bash
docker compose up -d --build
```

Check running containers:

```bash
docker compose ps
```

View application logs:

```bash
docker compose logs -f
```

### Access the Application

| Service | Address |
|---|---|
| Angular Frontend | http://localhost:4200 |
| Backend API (through Nginx) | http://localhost:4200/api |
| SignalR Hub | http://localhost:4200/hub/chat |
| Backend API (Local Development) | http://localhost:5267 |
| SQL Server (host) | localhost,1435 |

The frontend communicates with the backend through Nginx. Nginx forwards API and SignalR requests to the API container over the internal Docker network.

The API connects to SQL Server internally through the Docker Compose service name:

```text
db,1433
```

### Run the Backend Locally

When running the API directly from your machine instead of Docker, configure the database connection string to use:

```text
Server=localhost,1435;Database=ChatyDb;...
```

Use .NET User Secrets for local development secrets rather than committing credentials to `appsettings.json`.

### Stop the Services

Stop containers without removing them:

```bash
docker compose stop
```

Restart existing containers:

```bash
docker compose start
```

Remove containers and networks while preserving database and uploaded image data:

```bash
docker compose down
```

> **Warning:** Running `docker compose down -v` removes the Docker volumes, including the database and uploaded profile images.

## Database Migrations

Create a new migration:

```bash
dotnet ef migrations add MigrationName --project backend/chatyRealtime.Infrastructure --startup-project backend/chatyRealtime.API --output-dir Persistence/Migrations
```

Apply migrations:

```bash
dotnet ef database update --project backend/chatyRealtime.Infrastructure --startup-project backend/chatyRealtime.API
```

When running EF Core commands from the host machine, configure the connection string to use `localhost,1435` instead of the internal Docker hostname `db,1433`.

## Deployment

The application is planned to be deployed on **MonsterASP.NET**, using its ASP.NET Core hosting and SQL Server database services.

## License

Not specified yet.