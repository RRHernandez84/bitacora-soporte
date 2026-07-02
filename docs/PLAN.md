# Bitácora de Soporte — Plan de construcción (handoff para Claude Code)

> Documento autocontenido. El ejecutor **no verá** la conversación de diseño; todo lo necesario está aquí.

---

## Contexto para el ejecutor

**Objetivo:** API interno REST para registrar y consultar solicitudes de soporte. Una sola entidad (`SupportRequest`), 4 endpoints de negocio + salud. Sin autenticación y sin frontend (fuera de alcance, no agregar).

**Stack:** .NET 10 · Clean Architecture (Domain/Application/Infrastructure/Api) · EF Core con SQLite (archivo local) · xUnit · Swagger.

**Principio rector:** la solución **más simple** que cumpla los requisitos. No introducir MediatR, CQRS, paginación, soft-delete, ni otras entidades.

### Estructura de carpetas esperada

```
BitacoraSoporte/
├─ BitacoraSoporte.sln
├─ src/
│  ├─ Detecno.Bitacora.Domain/
│  │  ├─ Entities/            (SupportRequest)
│  │  ├─ Enums/               (SupportCategory, SupportStatus)
│  │  ├─ ValueObjects/        (Folio: formato BS-{año}-{0000})
│  │  └─ Exceptions/          (InvalidStatusTransitionException)
│  ├─ Detecno.Bitacora.Application/
│  │  ├─ Abstractions/        (ISupportRequestRepository)
│  │  ├─ Services/            (SupportRequestService / casos de uso)
│  │  └─ Dtos/                (requests y responses)
│  ├─ Detecno.Bitacora.Infrastructure/
│  │  └─ Persistence/         (AppDbContext, configuración de entidad, repositorio, Migrations/)
│  └─ Detecno.Bitacora.Api/
│     ├─ Program.cs
│     └─ Endpoints/           (agrupación de endpoints + salud)
├─ tests/
│  └─ Detecno.Bitacora.Tests/
│     ├─ Domain/              (regla de status, folio)
│     └─ Api/                 (integración con WebApplicationFactory)
└─ README.md                  (opcional)
```

### Estándares que aplican

- `TargetFramework net10.0`, `Nullable` y `ImplicitUsings` habilitados en todos los proyectos.
- **Regla de dependencias (obligatoria):** `Domain` sin referencias a otros proyectos ni a EF Core; `Application → Domain`; `Infrastructure → Application (+Domain)`; `Api → Application + Infrastructure`. **EF Core solo puede aparecer en `Infrastructure`** (y el paquete Design en `Api` para migraciones). `Application` permanece agnóstica a persistencia a través de `ISupportRequestRepository`.
- Enums persistidos como **string** (conversión EF) y serializados como **string** en JSON (`JsonStringEnumConverter`). JSON en camelCase.
- Timestamps en **UTC** (`DateTime.UtcNow`).
- Errores con `ProblemDetails`: `400` validación, `404` no encontrado, `409` transición inválida.
- Convenciones C#: PascalCase, métodos asíncronos con sufijo `Async`.
- La regla de negocio de status vive en el **dominio** (método de cambio de estado que lanza `InvalidStatusTransitionException`); la capa de aplicación la mapea a `409`.

### Comandos

**Fase 1 (scaffold):**
```bash
dotnet new sln -n BitacoraSoporte

dotnet new classlib -n Detecno.Bitacora.Domain        -o src/Detecno.Bitacora.Domain
dotnet new classlib -n Detecno.Bitacora.Application   -o src/Detecno.Bitacora.Application
dotnet new classlib -n Detecno.Bitacora.Infrastructure -o src/Detecno.Bitacora.Infrastructure
dotnet new webapi   -n Detecno.Bitacora.Api           -o src/Detecno.Bitacora.Api      # plantilla minimal API
dotnet new xunit    -n Detecno.Bitacora.Tests         -o tests/Detecno.Bitacora.Tests

dotnet sln add src/Detecno.Bitacora.Domain src/Detecno.Bitacora.Application \
               src/Detecno.Bitacora.Infrastructure src/Detecno.Bitacora.Api \
               tests/Detecno.Bitacora.Tests

# Referencias (respetando la regla de dependencias)
dotnet add src/Detecno.Bitacora.Application   reference src/Detecno.Bitacora.Domain
dotnet add src/Detecno.Bitacora.Infrastructure reference src/Detecno.Bitacora.Application
dotnet add src/Detecno.Bitacora.Api           reference src/Detecno.Bitacora.Application src/Detecno.Bitacora.Infrastructure
dotnet add tests/Detecno.Bitacora.Tests       reference src/Detecno.Bitacora.Domain src/Detecno.Bitacora.Application \
                                                        src/Detecno.Bitacora.Infrastructure src/Detecno.Bitacora.Api

# Paquetes
dotnet add src/Detecno.Bitacora.Infrastructure package Microsoft.EntityFrameworkCore.Sqlite
dotnet add src/Detecno.Bitacora.Infrastructure package Microsoft.EntityFrameworkCore.Design
dotnet add src/Detecno.Bitacora.Api           package Microsoft.AspNetCore.OpenApi
dotnet add src/Detecno.Bitacora.Api           package Swashbuckle.AspNetCore   # Swagger UI — verificar versión compatible con .NET 10
dotnet add tests/Detecno.Bitacora.Tests       package Microsoft.EntityFrameworkCore.Sqlite
dotnet add tests/Detecno.Bitacora.Tests       package Microsoft.AspNetCore.Mvc.Testing

# EF Core: migración inicial y creación de BD
dotnet tool install --global dotnet-ef      # si no está instalado
dotnet ef migrations add InitialCreate -p src/Detecno.Bitacora.Infrastructure -s src/Detecno.Bitacora.Api
dotnet ef database update              -p src/Detecno.Bitacora.Infrastructure -s src/Detecno.Bitacora.Api

dotnet build
dotnet run --project src/Detecno.Bitacora.Api
```

> Nota sobre Swagger en .NET 10: `Microsoft.AspNetCore.OpenApi` genera el documento OpenAPI; para la **UI** usar Swashbuckle.AspNetCore (o, si se prefiere, Scalar). El ejecutor debe confirmar la versión de paquete compatible con .NET 10 al momento de implementar.

**Fase 2 (endpoints, reglas y tests):**
```bash
dotnet build
dotnet test
dotnet run --project src/Detecno.Bitacora.Api
```

---

## Arquitectura

Cuatro capas con la dependencia apuntando hacia el dominio. `Api` es el composition root (DI, Swagger, endpoints, salud). `Infrastructure` implementa el contrato de persistencia definido en `Application`. `Domain` concentra las invariantes de negocio (regla de status y formato de folio) y no conoce EF Core ni ASP.NET.

```mermaid
flowchart TD
    Api["Api (Minimal APIs, Swagger, DI, /health)"]
    App["Application (casos de uso, DTOs, ISupportRequestRepository)"]
    Infra["Infrastructure (EF Core + SQLite, AppDbContext, repo)"]
    Dom["Domain (SupportRequest, enums, regla de status, Folio)"]

    Api --> App
    Api --> Infra
    Infra --> App
    App --> Dom
    Infra -.implementa.-> App

    classDef core fill:#eef,stroke:#334;
    class Dom core;
```

---

## Fase 1 — Scaffold

**Alcance:** crear la solución y los 4 proyectos + proyecto de tests con las referencias correctas; configurar EF Core con SQLite (archivo local); definir la entidad `SupportRequest` y `AppDbContext` con su mapeo; migración inicial; habilitar Swagger; exponer un endpoint de salud. **Sin lógica de negocio todavía.**

**Entregable:**
- Solución `BitacoraSoporte.sln` compilando.
- 4 proyectos `src/*` + `tests/*` con referencias según la regla de dependencias.
- `SupportRequest` (Id `Guid`, Folio, Requester, Category, Description, Status, CreatedAt, UpdatedAt) y `AppDbContext` mapeando enums como string y `Folio` como único.
- Migración `InitialCreate` y BD SQLite creada (archivo local, cadena en `appsettings.json`).
- Swagger UI accesible en desarrollo.
- Endpoint `GET /health` que responde `200`.

**Criterio de aceptación:**
- `dotnet build` sin errores ni warnings de dependencias cruzadas indebidas (Domain/Application sin EF Core).
- `dotnet run` levanta la API.
- `GET /health` → `200` con cuerpo simple (p. ej. `{ "status": "ok" }`).
- Swagger UI carga y lista al menos el endpoint de salud.
- La BD SQLite se genera vía `dotnet ef database update`.

**Qué NO incluye:** los 4 endpoints de negocio, validaciones, regla de transición de status, generación de folio, ni tests de negocio (a lo sumo, un test trivial de salud).

---

## Fase 2 — Endpoints, validaciones, regla de status y tests

**Alcance:** implementar los 4 endpoints con sus contratos, las validaciones de entrada, la generación automática de folio, la regla de negocio de transición de status en el dominio, y los tests xUnit que la cubran.

**Entregable — contratos de los 4 endpoints:**

| # | Método y ruta | Entrada | Salida OK | Errores |
|---|---|---|---|---|
| 1 | `POST /api/support-requests` | `{ requester, category, description }` | `201` + recurso completo (Status inicial `Abierta`, Folio autogenerado) + `Location` | `400` validación |
| 2 | `GET /api/support-requests?status=&category=` | filtros opcionales (enum) | `200` + lista | `400` si un filtro trae valor de enum inválido |
| 3 | `GET /api/support-requests/{id}` | `id` (Guid) en ruta | `200` + recurso | `404` no encontrado |
| 4 | `PATCH /api/support-requests/{id}/status` | `{ status }` (destino) | `200` + recurso actualizado (`UpdatedAt` refrescado) | `404` no encontrado · `409` transición inválida · `400` status ausente/ inválido |

**Validaciones (endpoint 1):** `requester` requerido (1–120 chars); `description` requerido (1–2000 chars); `category` debe ser un valor válido del enum. Respuestas de error como `ProblemDetails`.

**Regla de negocio de status (en `Domain`):**

| Estado actual | Transiciones permitidas |
|---|---|
| `Abierta` | `EnProceso`, `Resuelta`, `Cancelada` |
| `EnProceso` | `Abierta`, `Resuelta`, `Cancelada` |
| `Resuelta` | **solo** `Abierta` (reapertura) |
| `Cancelada` | ninguna (terminal) |

- Cualquier transición no listada lanza `InvalidStatusTransitionException` → la aplicación responde `409`.
- Cambiar al **mismo** estado se rechaza.
- Cada cambio válido actualiza `UpdatedAt` (UTC).

**Folio:** formato `BS-{año}-{secuencia:0000}` (ej. `BS-2026-0001`). Secuencia **por año** basada en el año de `CreatedAt` (UTC), calculada al crear a partir del último folio del año vigente vía el repositorio. Debe ser único (índice único en BD).

**Tests xUnit (mínimo requerido):**
- **Dominio (unitarios, sin BD):** matriz de transición completa — casos válidos (incl. reapertura `Resuelta → Abierta`) e inválidos (desde `Cancelada`, `Resuelta → EnProceso/Cancelada`, mismo estado). Formato/validez de folio.
- **Integración (WebApplicationFactory + SQLite in-memory):** crear devuelve `201` con folio y `Status=Abierta`; obtener por id inexistente → `404`; cambio de status inválido → `409`; cambio válido → `200` y `UpdatedAt` cambiado; filtros de listado por status y category.

**Criterio de aceptación:**
- `dotnet test` en verde con la cobertura de casos anterior.
- Los 4 endpoints responden según la tabla de contratos.
- Regla de status aplicada en el dominio (no solo en el endpoint) y verificada por tests.
- Folio autogenerado, con formato correcto y único.
- Swagger muestra los 4 endpoints con sus modelos.

**Qué NO incluye:** autenticación/autorización, paginación u ordenamiento avanzado, actualización de campos distintos de `status`, borrado (físico o lógico), otras entidades, frontend, ni cualquier funcionalidad fuera de los 4 endpoints y la regla descrita.

---

## Anexos rápidos

**Ejemplo de recurso (respuesta):**
```json
{
  "id": "3f2a...guid",
  "folio": "BS-2026-0001",
  "requester": "Juan Pérez",
  "category": "Hardware",
  "description": "No enciende el monitor.",
  "status": "Abierta",
  "createdAt": "2026-01-15T18:22:03Z",
  "updatedAt": "2026-01-15T18:22:03Z"
}
```

**Enums:**
- `SupportCategory`: `Hardware`, `Software`, `Accesos`, `Otro`.
- `SupportStatus`: `Abierta`, `EnProceso`, `Resuelta`, `Cancelada`.

**Recomendación de tests de integración:** usar SQLite in-memory (`Data Source=:memory:` con la conexión abierta durante el test) y sobreescribir el registro del `AppDbContext` en `WebApplicationFactory` para aislar cada prueba.
