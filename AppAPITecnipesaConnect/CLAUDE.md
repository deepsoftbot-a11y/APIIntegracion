# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build Commands

```bash
# Restore NuGet packages
nuget restore AppAPITecnipesaConnect.sln

# Build the solution
msbuild AppAPITecnipesaConnect.sln /p:Configuration=Debug
msbuild AppAPITecnipesaConnect.sln /p:Configuration=Release

# Or using dotnet CLI (if available)
dotnet build AppAPITecnipesaConnect.sln
```

The project targets **.NET Framework 4.7.2** and uses MSBuild. Open in Visual Studio 2017+ for full IDE support.

## Architecture Overview

This is an **ASP.NET Web API** application for RFID product tracking (Tecnipesa Connect). It follows Clean Architecture with CQRS pattern.

### Layer Structure

```
AppAPITecnipesaConnect/
├── Controllers/        → API endpoints (JWT protected)
├── Application/        → MediatR handlers (Commands/Queries)
├── Domain/            → Entities, DTOs, Interfaces, Validators
├── Infrastructure/    → Repositories, Auth, MQTT services, EF DbContext
└── App_Start/         → Autofac DI, WebApi config, Swagger, Serilog
```

### Key Patterns

- **CQRS with MediatR**: Commands modify state, Queries read data. Handlers in `Application/` folder
- **Repository Pattern**: All data access through `I*Repository` interfaces in `Domain/*/Interfaces/`
- **Dependency Injection**: Autofac container configured in `App_Start/AutofacConfig.cs`
- **FluentValidation**: Validators in `Domain/*/Validators/` - injected into handlers

### Data Flow Example

```
Controller → MediatR.Send(Command/Query) → Handler → Repository → EF DbContext → SQL Server
```

## Key Configuration Files

- **Web.config**: JWT settings, MQTT broker config, connection strings
- **App_Start/AutofacConfig.cs**: All DI registrations
- **App_Start/SwaggerConfig.cs**: API documentation setup
- **App_Start/SerilogConfig.cs**: Logging configuration

## Database

- **ORM**: Entity Framework 6 (Database First)
- **Context**: `Infrastructure/BBDD/BD_TCEntities.cs`
- **Tables**: RFID_* (products, readings, zones) and SEG_* (users, roles, permissions)

## External Integrations

### MQTT
Real-time notifications to RFID readers. Services in `Infrastructure/Services/`:
- `MqttPublisherService` (Singleton) - Core publishing
- `MqttCircuitBreaker` - Resilience pattern
- `MqttClientPool` - Connection pooling

Topic pattern: `{readerMAC}/InfoProcess`

### Authentication
JWT-based auth with `[JwtAuthorizationFilter]` on all controllers. Token generation in `Infrastructure/Auth/JwtService.cs`.

## API Endpoints

Base pattern: `api/{controller}/{action}`

Main controllers:
- `ProductoController` - Product CRUD + bulk operations
- `ProcesoLecturaController` - Reading process management
- `EsperadosController` - Expected items
- `UsuarioController` - Authentication (POST `/api/usuario/Autentificacion`)

Swagger UI available at `/swagger` when running.

## Logging

Serilog configured with file, console, and debug sinks. Logs written to `Logs/log-{date}.txt`. Use `Log.ForContext<T>()` for contextual logging.

## Adding New Features

1. **New endpoint**: Add method to existing controller or create new controller with `[JwtAuthorizationFilter]`
2. **New command/query**: Create in `Application/` with corresponding Handler implementing `IRequestHandler<T, TResponse>`
3. **New repository**: Define interface in `Domain/*/Interfaces/`, implement in `Infrastructure/`, register in `AutofacConfig.cs`
4. **New validation**: Create validator in `Domain/*/Validators/` implementing `AbstractValidator<T>`
