# armory-api

API de armería en .NET 10 con PostgreSQL 17.

## Requisitos

- SDK de .NET 10 compatible con [global.json](global.json) (10.0.405 o un parche posterior de la serie 10.0.4xx).
- Docker en ejecución y Docker Compose con soporte para `--wait`.
- Puerto local `5432` libre para PostgreSQL y `5230` para la API.

Ejecuta los comandos desde la raíz del repositorio.

## Crear la base de datos

```bash
docker compose up -d --wait
dotnet restore
dotnet tool restore
dotnet ef database update --project src/Armory.Infrastructure --startup-project src/Armory.Api
```

Al iniciar con un volumen vacío, PostgreSQL crea la base `armory`. Las migraciones de EF Core crean las tablas `rarities`, `classes`, `weapons` y `weapon_classes` y cargan las rarezas Común, Rara, Épica y Legendaria.

La API en desarrollo, las migraciones y las pruebas usan la conexión de [appsettings.Development.json](src/Armory.Api/appsettings.Development.json). Para usar otra base, define la variable de entorno `ConnectionStrings__DefaultConnection` en cada terminal antes de ejecutar los comandos de .NET.

Si las tablas ya existen pero EF Core muestra las migraciones como pendientes, aplicarlas fallará al intentar crear las mismas tablas. Para conservar los datos, usa otra base vacía. Por ejemplo, con la configuración local de Docker y si `armory_dev` aún no existe, ejecuta en Bash o Zsh:

```bash
export ConnectionStrings__DefaultConnection='Host=localhost;Port=5432;Database=armory_dev;Username=armory_user;Password=armory_dev_password'
dotnet ef database update --project src/Armory.Infrastructure --startup-project src/Armory.Api
```

## Ejecutar la API

```bash
dotnet run --project src/Armory.Api --launch-profile http
```

Abre [Swagger UI](http://localhost:5230/swagger) para probar la API o consulta el [catálogo de rarezas](http://localhost:5230/api/v1/rarities) para verificar la conexión y los datos iniciales.

| Ruta | Métodos |
| --- | --- |
| `/api/v1/rarities` | GET |
| `/api/v1/classes`, `/api/v1/weapons` | GET, POST |
| `/api/v1/classes/{id}`, `/api/v1/weapons/{id}` | GET, PUT, DELETE |

Para crear o editar una clase, envía `name` y, opcionalmente, `description`. Para un arma, envía `name`, `rarityId`, `price` y `classes` (uno o más identificadores de clases existentes, sin repetir). La descripción (`description`) también es opcional.

El listado de armas admite filtros por `name`, `classId` y `rarityId`. La paginación comienza en `page=1` con `pageSize=10` por defecto.

## Ejecutar las pruebas

Las pruebas de aceptación inician la API en memoria y usan PostgreSQL real. Deja la base de datos en ejecución con las migraciones aplicadas. Puedes detener la API con Ctrl+C y ejecutar en la misma terminal:

```bash
dotnet test
```

Los escenarios de Reqnroll crean y eliminan registros de prueba. Usa una base de desarrollo o de pruebas.
