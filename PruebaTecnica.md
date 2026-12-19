# Prueba técnica

## Objetivo

Evaluar tus capacidades técnicas con una API sencilla, parecida a lo que hacemos en el día a día: reglas de negocio, catálogos, base de datos y pruebas automatizadas.

## Contexto

Estamos haciendo un juego de rol. Hay varias **clases** de personaje (Guerrero, Arquero, Chamán, Mago…) y una **armería** con armas que se compran con monedas de oro.

- Hay armas que pueden usar **todas** las clases (ej. "Daga oxidada").
- Hay armas que solo pueden usar **algunas** clases (ej. "Bastón de fuego": Mago y Chamán).
- Hay armas que solo puede usar **una** clase (ej. "Excalibur": Guerrero).

Cada arma tiene una **rareza** (Común, Rara, Épica, Legendaria) y su precio depende de ella.

## Entregable

1. Liga a un repositorio Git (GitHub) con el código fuente.
2. Un `README.md` en la raíz del repositorio que explique:
   - Qué necesito instalar para correrlo.
   - Cómo crear la base de datos (script SQL o migraciones), **incluyendo los datos del catálogo de rarezas**.
   - Cómo levantar la API.
   - Cómo correr las pruebas.

> Si la API o las pruebas no corren siguiendo tu README, la prueba no se puede evaluar.

## Tiempo de entrega

1 semana a partir de la fecha en que se asigna (ej. de viernes a viernes).

## Dudas

Ibrahim Esparza – ibrahim.esparza@scisa.com.mx – 8128999804

---

## Tecnologías

- **.NET 10**, como **API REST**.
- Base de datos: **SQL Server (recomendado)**. Se acepta otra base relacional.
- Pruebas: **Reqnroll + xUnit**.
- Puedes usar Entity Framework, Dapper o ADO.NET, lo que prefieras.

---

## Entidades

Los tipos de base de datos son de SQL Server. Si usas otra base, usa el equivalente.

### Rareza (catálogo, solo lectura)
Se crea con datos iniciales; la API **no** la crea, edita ni elimina.

| Campo | Tipo en BD | Tipo en C# | Reglas |
|---|---|---|---|
| Id | `INT` (PK) | `int` | Valor fijo del catálogo |
| Nombre | `NVARCHAR(50)` | `string` | Requerido. Único |
| PrecioMinimo | `DECIMAL(10,2)` | `decimal` | Requerido |
| PrecioMaximo | `DECIMAL(10,2)` | `decimal` | Requerido |
| MaxClases | `INT NULL` | `int?` | Opcional. Máximo de clases que puede tener un arma de esta rareza. `NULL` = sin límite |

Datos iniciales:

| Id | Nombre | PrecioMinimo | PrecioMaximo | MaxClases |
|---|---|---|---|---|
| 1 | Común | 1.00 | 100.00 | NULL |
| 2 | Rara | 100.01 | 500.00 | NULL |
| 3 | Épica | 500.01 | 2,000.00 | NULL |
| 4 | Legendaria | 2,000.01 | 10,000.00 | 1 |

### Clase
| Campo | Tipo en BD | Tipo en C# | Reglas |
|---|---|---|---|
| Id | `INT IDENTITY` (PK) | `int` | Lo genera la base de datos |
| Nombre | `NVARCHAR(50)` | `string` | Requerido. Único entre todas las clases |
| Descripcion | `NVARCHAR(200) NULL` | `string?` | Opcional |

### Arma
| Campo | Tipo en BD | Tipo en C# | Reglas |
|---|---|---|---|
| Id | `INT IDENTITY` (PK) | `int` | Lo genera la base de datos |
| Nombre | `NVARCHAR(50)` | `string` | Requerido. Único entre todas las armas |
| Descripcion | `NVARCHAR(200) NULL` | `string?` | Opcional |
| RarezaId | `INT` (FK → Rareza) | `int` | Requerido. Debe existir en el catálogo |
| Precio | `DECIMAL(10,2)` | `decimal` | Requerido. Monedas de oro, máximo 2 decimales. Debe estar **dentro del rango de su rareza** |

### ArmaClase (tabla intermedia)
| Campo | Tipo en BD | Tipo en C# | Reglas |
|---|---|---|---|
| ArmaId | `INT` (FK → Arma) | `int` | Parte de la PK compuesta |
| ClaseId | `INT` (FK → Clase) | `int` | Parte de la PK compuesta |

Un arma debe tener **al menos una** clase.

### Relación
Una clase puede usar N armas y un arma puede ser usada por N clases (relación **N:N** mediante `ArmaClase`).

### Reglas de negocio
1. El precio del arma debe estar entre el `PrecioMinimo` y el `PrecioMaximo` de su rareza.
2. Si la rareza tiene `MaxClases`, el arma **no puede tener más clases** que ese número (ej. una Legendaria solo puede pertenecer a 1 clase).
3. No se puede eliminar una clase que tenga armas asignadas.

Los valores de las reglas 1 y 2 se leen del **catálogo de rarezas** en la base de datos; no se escriben en el código.

### Ejemplos
| Arma | Rareza | Precio | Clases | ¿Válida? |
|---|---|---|---|---|
| Daga oxidada | Común | 15.00 | Todas | ✅ |
| Arco largo | Rara | 250.00 | Arquero | ✅ |
| Bastón de fuego | Épica | 1,200.00 | Mago, Chamán | ✅ |
| Excalibur | Legendaria | 9,999.99 | Guerrero | ✅ |
| Excalibur | Legendaria | 9,999.99 | Guerrero, Arquero | ❌ Legendaria con 2 clases |
| Espada de madera | Común | 150.00 | Guerrero | ❌ Precio fuera del rango de Común |

---

## Requerimientos funcionales

### Rarezas
1. El usuario puede **ver el listado** de rarezas con su rango de precio y su máximo de clases.

### Clases
1. El usuario puede **crear** una clase.
2. El usuario puede **editar** una clase (mismas reglas que al crear).
3. El usuario puede **ver el listado** de clases.
4. El usuario puede **ver una** clase por su Id.
5. El usuario puede **eliminar** una clase.
   - **No** se puede eliminar una clase que tenga armas asignadas.
   - Si se eliminan sus armas o se les quita esa clase, entonces **sí** se puede eliminar.

### Armas
1. El usuario puede **crear** un arma con su rareza y sus clases.
2. El usuario puede **editar** un arma, su rareza y sus clases (mismas reglas que al crear).
3. El usuario puede **ver el listado** de armas.
   - Filtro opcional por **nombre** (que contenga el texto).
   - Filtro opcional por **clase** (Id): "¿qué armas puede usar un Mago?".
   - Filtro opcional por **rareza** (Id).
   - **Paginado** (`page` y `pageSize`, por defecto 1 y 10).
4. El usuario puede **ver un** arma por su Id.
5. Al ver un arma (en el listado o individual) se muestran su rareza y sus clases con **Id y nombre**, no solo el Id.
6. El usuario puede **eliminar** un arma.

---

## Contrato de la API

### Rutas
| Método | Ruta | Respuesta exitosa |
|---|---|---|
| GET | `/api/v1/rarities` | 200 |
| GET | `/api/v1/classes` | 200 |
| GET | `/api/v1/classes/{id}` | 200 |
| POST | `/api/v1/classes` | 201 |
| PUT | `/api/v1/classes/{id}` | 200 |
| DELETE | `/api/v1/classes/{id}` | 204 |
| GET | `/api/v1/weapons?name=&classId=&rarityId=&page=1&pageSize=10` | 200 |
| GET | `/api/v1/weapons/{id}` | 200 |
| POST | `/api/v1/weapons` | 201 |
| PUT | `/api/v1/weapons/{id}` | 200 |
| DELETE | `/api/v1/weapons/{id}` | 204 |

### Status de error
| Caso | Status |
|---|---|
| El registro no existe | 404 |
| No cumple una validación o regla de negocio (requerido, único, rango de precio, máximo de clases, tiene armas, etc.) | 422 |
| Error no controlado | 500 (sin mostrar detalles internos) |

### Formato de error (igual en **todos** los errores)
```json
{
  "errors": [
    { "field": "price", "message": "El precio debe estar entre 1.00 y 100.00 para la rareza Común" }
  ]
}
```
Si el error no es de un campo en particular, `field` va en `null`.

### Ejemplo de rareza
```json
{
  "id": 4,
  "name": "Legendaria",
  "minPrice": 2000.01,
  "maxPrice": 10000.00,
  "maxClasses": 1
}
```
`maxClasses` va en `null` cuando la rareza no tiene límite.

### Ejemplo de arma
```json
{
  "id": 3,
  "name": "Bastón de fuego",
  "description": "Lanza bolas de fuego",
  "price": 1200.00,
  "rarity": { "id": 3, "name": "Épica" },
  "classes": [
    { "id": 3, "name": "Chamán" },
    { "id": 4, "name": "Mago" }
  ]
}
```

### Ejemplo de listado paginado
```json
{
  "items": [ ... ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 23
}
```

---

## Requerimientos no funcionales

1. Las validaciones de **crear** y **editar** son las mismas: **no dupliques código**.
2. Usa `decimal` para el precio.
3. Los rangos de precio y el máximo de clases se leen del **catálogo de rarezas** en la base de datos. No los escribas en el código (ej. nada de `if (rarezaId == 4)`).
4. Separa el código por responsabilidades (por ejemplo: controllers, servicios/reglas, acceso a datos). No metas todo en el controller.
5. Las pruebas de Reqnroll deben pegarle a la **API y a una base de datos real** (no mocks).
   - Cada escenario debe dejar la base de datos como la encontró, o prepararla él mismo, para que los escenarios no dependan entre sí.

---

## Features

Los nombres de los escenarios empiezan con `EXITO_` o `ERROR_`.
Los escenarios de abajo son el **mínimo**. Puedes agregar más.

### Feature: El usuario puede consultar las rarezas

```gherkin
Scenario: EXITO_Ver el catálogo de rarezas
    When hago un GET a /api/v1/rarities
    Then debería recibir status 200
    And debería ver las rarezas "Común", "Rara", "Épica" y "Legendaria" con su precio mínimo, precio máximo y máximo de clases
    And la rareza "Legendaria" debería tener máximo 1 clase
```

### Feature: El usuario puede gestionar las clases

```gherkin
Scenario: EXITO_Ver el listado de clases
    Given existen las clases "Guerrero" y "Mago"
    When hago un GET a /api/v1/classes
    Then debería recibir status 200
    And debería ver las clases "Guerrero" y "Mago"

Scenario: EXITO_Ver una clase
    Given existe la clase "Guerrero"
    When hago un GET a /api/v1/classes/{id} de "Guerrero"
    Then debería recibir status 200
    And debería ver el nombre y la descripción de la clase

Scenario: ERROR_Ver una clase que no existe
    When hago un GET a /api/v1/classes/99999
    Then debería recibir status 404

Scenario: EXITO_Crear una clase
    Given tengo datos para crear una clase con nombre "Arquero"
    When hago un POST a /api/v1/classes
    Then debería recibir status 201
    And la clase "Arquero" debería existir en la base de datos

Scenario: ERROR_Crear una clase con nombre en uso
    Given existe la clase "Arquero"
    And tengo datos para crear una clase con nombre "Arquero"
    When hago un POST a /api/v1/classes
    Then debería recibir status 422
    And debería recibir el error "El nombre ya está en uso" en el campo "name"

Scenario: ERROR_Crear una clase sin nombre
    Given tengo datos para crear una clase sin nombre
    When hago un POST a /api/v1/classes
    Then debería recibir status 422
    And debería recibir un error en el campo "name"

Scenario: EXITO_Editar una clase
    Given existe la clase "Chaman"
    And tengo datos para editarla con nombre "Chamán"
    When hago un PUT a /api/v1/classes/{id} de "Chaman"
    Then debería recibir status 200
    And en la base de datos la clase debería llamarse "Chamán"

Scenario: ERROR_Editar una clase con nombre vacío
    Given existe la clase "Mago"
    And tengo datos para editarla con nombre vacío
    When hago un PUT a /api/v1/classes/{id} de "Mago"
    Then debería recibir status 422
    And debería recibir un error en el campo "name"
    And en la base de datos la clase debería seguir llamándose "Mago"

Scenario: EXITO_Eliminar una clase
    Given existe la clase "Bardo" sin armas
    When hago un DELETE a /api/v1/classes/{id} de "Bardo"
    Then debería recibir status 204
    And la clase "Bardo" no debería existir en la base de datos

Scenario: ERROR_Eliminar una clase con armas
    Given existe el arma "Arco largo" que solo puede usar la clase "Arquero"
    When hago un DELETE a /api/v1/classes/{id} de "Arquero"
    Then debería recibir status 422
    And la clase "Arquero" debería seguir existiendo en la base de datos

Scenario: EXITO_Eliminar una clase después de quitarle sus armas
    Given existe el arma "Daga oxidada" que pueden usar las clases "Guerrero" y "Bardo"
    And edito el arma "Daga oxidada" para que solo la use "Guerrero"
    When hago un DELETE a /api/v1/classes/{id} de "Bardo"
    Then debería recibir status 204
```

### Feature: El usuario puede gestionar las armas

```gherkin
Scenario: EXITO_Ver el listado de armas con su rareza y clases
    Given existe el arma "Bastón de fuego" Épica que pueden usar "Mago" y "Chamán"
    When hago un GET a /api/v1/weapons
    Then debería recibir status 200
    And el arma "Bastón de fuego" debería mostrar la rareza "Épica" y las clases "Mago" y "Chamán" con su nombre

Scenario: EXITO_Ver las armas que puede usar una clase
    Given existe el arma "Daga oxidada" que pueden usar "Guerrero", "Arquero" y "Mago"
    And existe el arma "Bastón de fuego" que pueden usar "Mago" y "Chamán"
    And existe el arma "Excalibur" que solo puede usar "Guerrero"
    When hago un GET a /api/v1/weapons filtrando por la clase "Mago"
    Then debería recibir status 200
    And debería ver solo "Daga oxidada" y "Bastón de fuego"

Scenario: EXITO_Filtrar armas por nombre y rareza
    Given existen las armas "Espada corta" Común, "Espada rúnica" Épica y "Arco largo" Raro
    When hago un GET a /api/v1/weapons con name "Espada" y la rareza "Épica"
    Then debería recibir status 200
    And debería ver solo "Espada rúnica"

Scenario: EXITO_Listado paginado
    Given existen 15 armas
    When hago un GET a /api/v1/weapons con page 2 y pageSize 10
    Then debería recibir status 200
    And debería recibir 5 armas
    And totalCount debería ser 15

Scenario: EXITO_Ver un arma
    Given existe el arma "Excalibur" Legendaria que solo puede usar "Guerrero"
    When hago un GET a /api/v1/weapons/{id} de "Excalibur"
    Then debería recibir status 200
    And debería ver su precio, la rareza "Legendaria" y la clase "Guerrero" con sus nombres

Scenario: ERROR_Ver un arma que no existe
    When hago un GET a /api/v1/weapons/99999
    Then debería recibir status 404

Scenario: EXITO_Crear un arma para todas las clases
    Given existen las clases "Guerrero", "Arquero", "Chamán" y "Mago"
    And tengo datos para crear el arma "Daga oxidada" Común con precio 15.00 para todas esas clases
    When hago un POST a /api/v1/weapons
    Then debería recibir status 201
    And el arma "Daga oxidada" debería existir en la base de datos ligada a las 4 clases

Scenario: EXITO_Crear un arma legendaria para una clase
    Given existe la clase "Guerrero"
    And tengo datos para crear el arma "Excalibur" Legendaria con precio 9999.99 para "Guerrero"
    When hago un POST a /api/v1/weapons
    Then debería recibir status 201

Scenario: ERROR_Crear un arma legendaria para más de una clase
    Given existen las clases "Guerrero" y "Arquero"
    And tengo datos para crear el arma "Excalibur" Legendaria con precio 9999.99 para "Guerrero" y "Arquero"
    When hago un POST a /api/v1/weapons
    Then debería recibir status 422
    And debería recibir el error "La rareza Legendaria permite máximo 1 clase" en el campo "classes"

Scenario: ERROR_Crear un arma con precio fuera del rango de su rareza
    Given existe la clase "Guerrero"
    And tengo datos para crear el arma "Espada de madera" Común con precio 150.00 para "Guerrero"
    When hago un POST a /api/v1/weapons
    Then debería recibir status 422
    And debería recibir el error "El precio debe estar entre 1.00 y 100.00 para la rareza Común" en el campo "price"

Scenario: ERROR_Crear un arma con una rareza que no existe
    Given existe la clase "Guerrero"
    And tengo datos para crear el arma "Espada" con la rareza 99999 para "Guerrero"
    When hago un POST a /api/v1/weapons
    Then debería recibir status 422
    And debería recibir un error en el campo "rarityId"

Scenario: ERROR_Crear un arma sin clases
    Given tengo datos para crear el arma "Espada" Común con precio 10.00 sin clases
    When hago un POST a /api/v1/weapons
    Then debería recibir status 422
    And debería recibir un error en el campo "classes"

Scenario: ERROR_Crear un arma con una clase que no existe
    Given tengo datos para crear el arma "Espada" Común con precio 10.00 para la clase 99999
    When hago un POST a /api/v1/weapons
    Then debería recibir status 422
    And debería recibir un error en el campo "classes"

Scenario: ERROR_Crear un arma con nombre en uso
    Given existe el arma "Arco largo" que solo puede usar "Arquero"
    And tengo datos para crear el arma "Arco largo" Raro con precio 250.00 para "Arquero"
    When hago un POST a /api/v1/weapons
    Then debería recibir status 422
    And debería recibir el error "El nombre ya está en uso" en el campo "name"

Scenario: EXITO_Editar un arma, su rareza y sus clases
    Given existe el arma "Bastón de fuego" Épica que pueden usar "Mago" y "Chamán"
    And tengo datos para editarla como Rara con precio 400.00 solo para "Mago"
    When hago un PUT a /api/v1/weapons/{id} de "Bastón de fuego"
    Then debería recibir status 200
    And en la base de datos "Bastón de fuego" debería ser Rara, costar 400.00 y solo usarla "Mago"

Scenario: ERROR_Editar un arma a legendaria teniendo varias clases
    Given existe el arma "Bastón de fuego" Épica que pueden usar "Mago" y "Chamán"
    And tengo datos para editarla como Legendaria con precio 5000.00 sin cambiar sus clases
    When hago un PUT a /api/v1/weapons/{id} de "Bastón de fuego"
    Then debería recibir status 422
    And debería recibir un error en el campo "classes"
    And en la base de datos "Bastón de fuego" debería seguir siendo Épica

Scenario: EXITO_Eliminar un arma
    Given existe el arma "Arco largo" que solo puede usar "Arquero"
    When hago un DELETE a /api/v1/weapons/{id} de "Arco largo"
    Then debería recibir status 204
    And el arma "Arco largo" no debería existir en la base de datos
    And la clase "Arquero" debería seguir existiendo
```

---

## Puntos extra (opcional)

- Eliminar armas con **baja lógica** (activa / inactiva) en lugar de borrarlas de la tabla. Las inactivas no aparecen en los GET ni cuentan para las reglas.
- Que los mensajes de error vengan de un **archivo de recursos** en lugar de estar escritos directamente en el código.
- Documentar la API con **Swagger / OpenAPI**.