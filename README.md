# Bitácora de Soporte

API interna de Grupo Detecno para registrar y consultar solicitudes de soporte.
Proyecto de capacitación (Ejercicio 1, Nivel 1) — alcance deliberadamente pequeño:
una sola entidad (`SupportRequest`), 4 endpoints de negocio + salud, sin
autenticación, sin frontend, sin paginación avanzada ni borrado.

## Stack

- .NET 10 / ASP.NET Core (Minimal APIs)
- EF Core 10 con SQLite (archivo local `bitacora.db` — solo para este ejercicio;
  en producción sería SQL Server)
- xUnit + `WebApplicationFactory` (SQLite in-memory) para tests de integración
- Swagger UI (Swashbuckle) sobre el documento OpenAPI generado por
  `Microsoft.AspNetCore.OpenApi`

## Arquitectura

Clean Architecture, dependencias apuntando siempre hacia el dominio:

```
Api (Minimal APIs, Swagger, DI, /health)
 └─> Application (casos de uso, DTOs, ISupportRequestRepository)
      └─> Domain (entidad, enums, regla de status, folio)
 └─> Infrastructure (EF Core + SQLite, implementa ISupportRequestRepository)
      └─> Application
```

`Domain` no depende de EF Core ni de ASP.NET Core. `Application` es agnóstica a
persistencia: solo conoce el contrato `ISupportRequestRepository`. EF Core solo
aparece en `Infrastructure` (y el paquete `Design` en `Api`, necesario para las
herramientas de migración).

## Estructura de carpetas

```
BitacoraSoporte.sln
src/
├─ Detecno.Bitacora.Domain/
│  ├─ Entities/SupportRequest.cs          Entidad + regla de transición de status
│  ├─ Enums/                              SupportCategory, SupportStatus
│  ├─ ValueObjects/Folio.cs               Formato BS-{año}-{secuencia:0000}
│  └─ Exceptions/InvalidStatusTransitionException.cs
├─ Detecno.Bitacora.Application/
│  ├─ Abstractions/ISupportRequestRepository.cs
│  ├─ Services/SupportRequestService.cs   Casos de uso
│  ├─ Dtos/                               Requests y responses
│  ├─ Exceptions/DuplicateFolioException.cs
│  └─ DependencyInjection.cs
├─ Detecno.Bitacora.Infrastructure/
│  ├─ Persistence/AppDbContext.cs
│  ├─ Persistence/Configurations/SupportRequestConfiguration.cs
│  ├─ Persistence/SupportRequestRepository.cs
│  ├─ Migrations/
│  └─ DependencyInjection.cs
└─ Detecno.Bitacora.Api/
   ├─ Program.cs                          Composition root, Swagger, /health
   ├─ Endpoints/SupportRequestEndpoints.cs
   └─ appsettings.json                    Connection string SQLite
tests/
└─ Detecno.Bitacora.Tests/
   ├─ Domain/                             Tests unitarios (matriz de status, folio)
   └─ Api/                                Tests de integración (WebApplicationFactory)
```

## Prerrequisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download) o superior
- Herramienta `dotnet-ef` (solo si vas a crear/aplicar migraciones):

  ```bash
  dotnet tool install --global dotnet-ef
  ```

## Setup local paso a paso

1. Clonar el repositorio y ubicarte en la raíz (`BitacoraSoporte.sln`).

2. Restaurar dependencias:

   ```bash
   dotnet restore
   ```

3. Crear la base de datos SQLite local aplicando la migración inicial
   (genera `src/Detecno.Bitacora.Api/bitacora.db`):

   ```bash
   dotnet ef database update -p src/Detecno.Bitacora.Infrastructure -s src/Detecno.Bitacora.Api
   ```

4. Compilar:

   ```bash
   dotnet build
   ```

5. Correr las pruebas:

   ```bash
   dotnet test --nologo
   ```

6. Levantar la API:

   ```bash
   dotnet run --project src/Detecno.Bitacora.Api
   ```

7. Con la API corriendo (perfil `http`, puerto `5050` por defecto):
   - Swagger UI: `http://localhost:5050/swagger`
   - Salud: `http://localhost:5050/health` → `200 { "status": "ok" }`

> Si cambias el modelo de datos, genera una nueva migración con
> `dotnet ef migrations add <Nombre> -p src/Detecno.Bitacora.Infrastructure -s src/Detecno.Bitacora.Api`
> y vuelve a aplicar `dotnet ef database update`.

## Endpoints

| Método y ruta | Descripción |
|---|---|
| `GET /health` | Verifica que la API esté disponible |
| `POST /api/support-requests` | Registra una solicitud (folio autogenerado, status inicial `Abierta`) |
| `GET /api/support-requests?status=&category=` | Lista solicitudes, con filtros opcionales |
| `GET /api/support-requests/{id}` | Obtiene una solicitud por id |
| `PATCH /api/support-requests/{id}/status` | Cambia el status según la regla de transición del dominio |

Detalle completo de contratos, validaciones y la regla de transición de status
en [`docs/PLAN.md`](docs/PLAN.md).

## Fuera de alcance (por diseño)

Autenticación/JWT, frontend, paginación avanzada y borrado de solicitudes están
deliberadamente fuera de este ejercicio — ver [`CLAUDE.md`](CLAUDE.md).
