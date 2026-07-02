# CLAUDE.md — Bitácora de Soporte

## Qué es este proyecto
API interna de Grupo Detecno para registrar y consultar solicitudes de soporte.
Proyecto de capacitación (Ejercicio 1, Nivel 1). Alcance deliberadamente pequeño.

## Stack
- .NET 10 / ASP.NET Core (API) / EF Core
- Base de datos: SQLite (archivo local `bitacora.db`) — SOLO para este ejercicio;
  en producción sería SQL Server.
- Tests: xUnit

## Arquitectura
Clean Architecture. El dominio no depende de nada externo.

src/
├── Bitacora.Domain/          → Entidad y reglas de negocio
├── Bitacora.Application/     → Casos de uso e interfaces
├── Bitacora.Infrastructure/  → EF Core (SQLite)
└── Bitacora.Api/             → Endpoints, Swagger, DI
tests/
└── Bitacora.Tests/           → xUnit

## Comandos
- Build: dotnet build
- Tests: dotnet test --nologo
- Correr: dotnet run --project src/Bitacora.Api

## Estándares obligatorios
1. Seguridad OWASP Top 10: inputs validados, queries vía EF Core (nunca SQL
   concatenado), sin secretos en código, logging sin datos sensibles.
2. Nombres de clases, métodos y variables en inglés. Comentarios en español.
3. XML docs (summary) en clases y métodos públicos; endpoints con summary
   para Swagger.
4. Al reportar, entregar resúmenes claros; los archivos se crean completos.
5. Antes de generar código, leer los archivos existentes del repo.

## Git
- Ramas: main (producción) y develop (integración). Trabajo en feature/...
- Commits en inglés con Conventional Commits (feat:, fix:, test:, docs:, chore:).
- NUNCA push directo a main ni develop. Todo entra por Pull Request.

## Fuera de alcance de este ejercicio (NO implementar)
- Autenticación/JWT (en producción sí llevaría; hoy queda fuera a propósito)
- Frontend, paginación avanzada, borrado de solicitudes
