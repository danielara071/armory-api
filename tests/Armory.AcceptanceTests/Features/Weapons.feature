@weapons
Feature: Gestionar armas y sus clases

Scenario: EXITO_Ver el listado de armas con su rareza y clases
    Given un bastón épico para Mago y Chamán
    When consulto el listado con la paginación predeterminada
    Then veo el bastón con su rareza y ambas clases con identificadores y nombres

Scenario: EXITO_Ver las armas que puede usar una clase
    Given una daga para Guerrero, Arquero y Mago, un bastón para Mago y Chamán y Excalibur para Guerrero
    When filtro únicamente por la clase Mago
    Then recibo solo la daga y el bastón

Scenario: EXITO_Filtrar armas por nombre y rareza
    Given dos espadas de distinta rareza y un arco épico
    When filtro por nombre parcial de espada y rareza épica
    Then recibo solo la espada épica

Scenario: EXITO_Listado paginado
    Given dos clases disponibles para armas
    And existen quince armas de prueba con diferentes rarezas y clases
    When consulto la segunda página de diez armas de prueba
    Then recibo cinco armas de un total de quince

Scenario: EXITO_Ver un arma
    Given Excalibur legendaria para Guerrero
    When consulto el arma por su identificador
    Then recibo su precio, rareza y clase con identificadores y nombres

Scenario: ERROR_Ver un arma que no existe
    When consulto un arma inexistente
    Then recibo status 404 para el arma

Scenario: EXITO_Crear un arma para todas las clases
    Given cuatro clases disponibles para armas
    When creo un arma común para todas las clases disponibles
    Then el arma se guarda y se muestra con las cuatro clases

Scenario: EXITO_Crear un arma legendaria para una clase
    Given dos clases disponibles para armas
    When creo un arma de rareza 4 con precio 9999.99 para una clase
    Then la creación de arma se acepta

Scenario: ERROR_Crear un arma legendaria para más de una clase
    Given dos clases disponibles para armas
    When intento crear un arma con el caso "legendaria múltiple"
    Then la creación devuelve 422 con el error esperado en "classes"

Scenario: ERROR_Crear un arma con precio fuera del rango de su rareza
    Given dos clases disponibles para armas
    When intento crear un arma con el caso "precio fuera rango"
    Then la creación devuelve 422 con el error esperado en "price"

Scenario: ERROR_Crear un arma con una rareza que no existe
    Given dos clases disponibles para armas
    When intento crear un arma con el caso "rareza inexistente"
    Then la creación devuelve 422 con el error esperado en "rarityId"

Scenario: ERROR_Crear un arma sin clases
    Given dos clases disponibles para armas
    When intento crear un arma con el caso "sin clases"
    Then la creación devuelve 422 con el error esperado en "classes"

Scenario: ERROR_Crear un arma con una clase que no existe
    Given dos clases disponibles para armas
    When intento crear un arma con el caso "clase inexistente"
    Then la creación devuelve 422 con el error esperado en "classes"

Scenario: ERROR_Crear un arma con nombre en uso
    Given un arma asignada a una sola clase
    When intento crear un arma con el caso "nombre duplicado"
    Then la creación devuelve 422 con el error esperado en "name"

Scenario: EXITO_Editar un arma, su rareza y sus clases
    Given un bastón épico para Mago y Chamán
    When cambio el arma a rara y le quito una clase
    Then el arma conserva los cambios en la base de datos

Scenario: ERROR_Editar un arma a legendaria teniendo varias clases
    Given un bastón épico para Mago y Chamán
    When cambio el bastón a legendario sin quitar clases
    Then recibo 422 en clases y el bastón sigue siendo épico con ambas clases

Scenario: EXITO_Eliminar un arma
    Given un arma asignada a una sola clase
    When elimino el arma
    Then el arma desaparece y sus clases permanecen

Scenario: EXITO_Crear, consultar, editar y eliminar un arma
    Given dos clases disponibles para armas
    When creo un arma común para todas las clases disponibles
    Then el arma se guarda y se muestra con rareza y clases
    When cambio el arma a rara y le quito una clase
    Then el arma conserva los cambios en la base de datos
    When elimino el arma
    Then el arma desaparece y sus clases permanecen

Scenario Outline: ERROR_Rechazar datos inválidos al crear y editar armas
    Given dos clases disponibles para armas
    And un arma común asignada a ambas clases
    When intento crear y editar un arma con el caso "<caso>"
    Then ambas operaciones rechazan el campo "<campo>" y el arma permanece intacta
    Examples:
      | caso                | campo       |
      | nombre vacío        | name        |
      | nombre largo        | name        |
      | nombre duplicado    | name        |
      | descripción larga   | description |
      | rareza inexistente  | rarityId    |
      | precio ausente      | price       |
      | precio fuera rango  | price       |
      | precio con decimales| price       |
      | sin clases          | classes     |
      | clase inexistente   | classes     |
      | clases repetidas    | classes     |
      | legendaria múltiple | classes     |

Scenario: EXITO_Filtrar y paginar armas
    Given dos clases disponibles para armas
    And existen quince armas de prueba con diferentes rarezas y clases
    When filtro armas por nombre, clase y rareza y solicito la segunda página
    Then recibo los resultados y el total correspondientes

Scenario: ERROR_Consultar, editar y eliminar un arma inexistente
    When consulto, edito y elimino un arma inexistente
    Then las tres operaciones de armas devuelven 404 con formato de error

Scenario Outline: EXITO_Aceptar precios en los límites de rareza
    Given dos clases disponibles para armas
    When creo un arma de rareza <rareza> con precio <precio> para una clase
    Then la creación de arma se acepta
    Examples:
      | rareza | precio  |
      | 1      | 1.00    |
      | 1      | 100.00  |
      | 4      | 2000.01 |
      | 4      | 10000.00|

Scenario: EXITO_Eliminar una clase después de eliminar su arma
    Given dos clases disponibles para armas
    And un arma común asignada a ambas clases
    When elimino el arma y después una de sus clases
    Then la clase se elimina correctamente

Scenario Outline: ERROR_Rechazar paginación inválida
    When consulto armas con "<parametro>" igual a cero
    Then la paginación se rechaza en el campo "<parametro>"
    Examples:
      | parametro |
      | page      |
      | pageSize  |
