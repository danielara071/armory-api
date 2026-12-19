@weapons
Feature: Gestionar armas y sus clases

Scenario: EXITO_Crear, consultar, editar y eliminar un arma
    Given dos clases disponibles para armas
    When creo un arma común para ambas clases
    Then el arma se guarda y se muestra con rareza y clases
    When cambio el arma a rara y le quito una clase
    Then el arma conserva los cambios en la base de datos
    When elimino el arma
    Then el arma desaparece y sus clases permanecen

Scenario: EXITO_Una clase asignada no se puede eliminar hasta quitar la asignación
    Given dos clases disponibles para armas
    And un arma común asignada a ambas clases
    When intento eliminar una clase asignada
    Then la eliminación de clase se rechaza y la clase permanece
    When quito la clase del arma y vuelvo a eliminarla
    Then la clase se elimina correctamente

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

Scenario: EXITO_Paginar quince armas
    Given dos clases disponibles para armas
    And existen quince armas de prueba con diferentes rarezas y clases
    When consulto la segunda página de diez armas de prueba
    Then recibo cinco armas de un total de quince

Scenario: EXITO_Crear un arma para cuatro clases
    Given cuatro clases disponibles para armas
    When creo un arma común para ambas clases
    Then el arma se guarda y se muestra con las cuatro clases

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
