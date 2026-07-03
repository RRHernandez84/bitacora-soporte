# Memoria técnica — Bitácora de Soporte

Registro de decisiones técnicas por sesión de trabajo. Complementa a
`docs/PLAN.md` (qué se planeó) con el porqué de las decisiones tomadas durante
la implementación.

---

## 2026-07-02

### Qué se construyó

- **Fase 1 (scaffold):** solución `BitacoraSoporte` con las 4 capas de Clean
  Architecture (`Domain`, `Application`, `Infrastructure`, `Api`) + proyecto de
  tests, con las referencias de proyecto correctas. Entidad `SupportRequest` y
  enums (`SupportCategory`, `SupportStatus`), `AppDbContext` con SQLite
  (enums mapeados como string, `Folio` único), migración inicial, Swagger UI y
  `GET /health`.
- **Fase 2 (endpoints y reglas de negocio):** los 4 endpoints de negocio
  (`POST`, `GET` con filtros, `GET /{id}`, `PATCH /{id}/status`), la regla de
  transición de status en `Domain` (`SupportRequest.ChangeStatus`), la
  generación de folio por año (`BS-{año}-{secuencia:0000}`), validaciones de
  entrada con respuesta `ProblemDetails`, y la suite de tests xUnit (34 tests:
  matriz completa de transiciones de status, formato de folio, e integración
  contra la API real con SQLite en memoria).
- **Revisión de código y correcciones:** revisión senior contra checklist
  OWASP / regla de negocio / fronteras de Clean Architecture / XML docs.
  Se corrigieron los 3 hallazgos de severidad media: manejo de errores seguro
  en producción, condición de carrera en la generación de folio, y
  encapsulamiento del `Status` de la entidad.

### Decisiones tomadas y por qué

- **`.sln` en vez de `.slnx`:** `dotnet new sln` en .NET 10 genera por defecto
  el nuevo formato XML (`.slnx`). Se regeneró con `-f sln` porque el plan pide
  explícitamente el entregable `BitacoraSoporte.sln`.
- **Vulnerabilidades de paquetes en el scaffold:** las plantillas de .NET 10
  traían dos vulnerabilidades conocidas de severidad alta (NU1903):
  `Microsoft.OpenApi 2.0.0` y `SQLitePCLRaw.lib.e_sqlite3 2.1.11`. Se
  resolvieron porque el proyecto exige explícitamente estándares OWASP: la
  primera se resolvió sola al agregar `Swashbuckle.AspNetCore` (NuGet eligió
  la versión más alta transitiva, 2.7.5); la segunda se fijó manualmente a
  `3.50.3`. Se intentó fijar `Microsoft.OpenApi` a la serie 3.x directamente,
  pero rompe el generador de código de `Microsoft.AspNetCore.OpenApi` (aún no
  compatible con OpenApi 3.x), así que se dejó resolver de forma transitiva.
- **`AddInfrastructure`/`AddApplication` como métodos de extensión:** para que
  `Api` nunca necesite referenciar paquetes de EF Core directamente (regla
  explícita del plan: "EF Core solo en Infrastructure"), el registro de
  `DbContext`/`UseSqlite` vive encapsulado dentro de `Infrastructure`.
- **Swagger UI + `Microsoft.AspNetCore.OpenApi`, no Swashbuckle completo:** se
  usa `MapOpenApi()` para generar el documento OpenAPI y solo
  `Swashbuckle.AspNetCore.SwaggerUI` para la interfaz visual, apuntando al
  documento ya generado. Evita tener dos generadores de OpenAPI compitiendo.
- **Validación de entrada manual en el endpoint, no en `Application`:** los
  checks de `requester`/`description` viven en el endpoint y devuelven
  `Results.ValidationProblem` directamente, para que `Application` no dependa
  de tipos de ASP.NET Core. La validación de `category`/`status` inválidos se
  apoya en el comportamiento nativo de deserialización JSON (enum no
  reconocido o propiedad no-nullable ausente → `400` automático del
  framework), sin código adicional.
- **`Folio` como clase estática, no un value object completo:** el campo
  `Folio` de la entidad sigue siendo `string`; `Domain.ValueObjects.Folio` solo
  aporta `Format`/`IsValid`/`ParseSequence`. Se evitó envolver el campo en un
  tipo con conversión EF propia por ser complejidad no solicitada para el
  alcance del ejercicio.
- **Aislamiento de tests de integración sin `IClassFixture`:**
  `CustomWebApplicationFactory` se instancia en el constructor de la clase de
  test (xUnit crea una instancia de la clase por cada método), dando una base
  SQLite en memoria distinta por test — evita que un test contamine los datos
  que otro test usa para filtrar/contar.
- **`SupportRequest.Status` con `private set` (post-revisión):** el setter
  público permitía asignar el estado sin pasar por `ChangeStatus`, saltándose
  la regla de transición que es el corazón del dominio. Se agregó el factory
  `SupportRequest.Create(...)` para la creación inicial (siempre `Abierta`);
  el único otro camino de mutación es `ChangeStatus`.
- **Reintento acotado ante colisión de folio (post-revisión):** dos creaciones
  concurrentes pueden calcular el mismo folio antes de que cualquiera guarde.
  El índice único de BD lo detecta, pero antes ese conflicto se filtraba como
  un `500` crudo de SQLite. Ahora `SupportRequestRepository` traduce el
  `DbUpdateException` a `DuplicateFolioException` (tipo de `Application`, para
  no filtrar un tipo de EF Core hacia arriba), y `SupportRequestService`
  reintenta hasta 3 veces con un folio nuevo antes de propagar el error.
- **Manejador de excepciones genérico fuera de `Development` (post-revisión):**
  se comprobó en esta misma sesión que, sin este manejador, una excepción no
  controlada devuelve al cliente el stack trace completo, el tipo de
  excepción y hasta los headers de la request. Ahora, fuera de `Development`,
  se responde un `ProblemDetails` genérico vía `UseExceptionHandler` +
  `IProblemDetailsService`.

### Qué quedó fuera de alcance

- Autenticación/JWT, frontend, paginación avanzada y borrado de solicitudes —
  excluidos a propósito por `CLAUDE.md`.
- Tests dedicados para el `400` de validación en creación y para filtros con
  enum inválido en el listado (sí implementados y verificados manualmente,
  pero no cubiertos por un test automatizado — se priorizó el mínimo de tests
  pedido explícitamente por `docs/PLAN.md`).
- Hallazgos de severidad **baja** de la revisión de código, dejados
  documentados pero sin corregir por decisión explícita: XML docs faltantes en
  algunos métodos públicos, inconsistencia de mayúsculas/minúsculas entre la
  validación de `category` en el body (case-sensitive) y en los filtros de
  listado (case-insensitive), desbordamiento teórico del folio si una
  secuencia anual superara 9999, y el archivo `Detecno.Bitacora.Api.http`
  con un endpoint de ejemplo (`/weatherforecast`) que ya no existe.
- Manejo de reintentos/circuit breaker para fallos de base de datos más allá
  de la colisión de folio (por ejemplo, timeouts de conexión) — no pedido por
  el alcance del ejercicio.
