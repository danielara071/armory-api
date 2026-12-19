# armory-api

API de armería en .NET 10 con PostgreSQL.

## Requisitos

- SDK de .NET 10 (versión indicada en `global.json`).
- Docker y Docker Compose.

## Crear la base de datos

Desde la raíz del repositorio, inicia PostgreSQL, restaura la herramienta local de EF Core y aplica las migraciones:

```bash
docker compose up -d
dotnet tool restore
dotnet dotnet-ef database update --project src/Armory.Infrastructure --startup-project src/Armory.Api
```

La migración inicial crea la tabla `rarities` y carga las cuatro rarezas. La configuración de desarrollo usa la conexión de `src/Armory.Api/appsettings.Development.json`; puedes sustituirla mediante la variable de entorno `ConnectionStrings__DefaultConnection`. La migración inicial requiere una base sin una tabla `public.rarities` preexistente.

## Ejecutar la API y las pruebas

```bash
dotnet run --project src/Armory.Api
dotnet test
```

Las pruebas actuales necesitan una base accesible con el catálogo inicial aplicado. Si se cambia la conexión de la API, configura también `ConnectionStrings__DefaultConnection` al ejecutar las pruebas.
