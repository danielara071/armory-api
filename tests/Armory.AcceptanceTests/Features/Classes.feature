Feature: Gestionar clases

@classes
Scenario: EXITO_Ver el listado de clases
    Given dos clases existentes con nombres únicos
    When consulto el listado de clases
    Then recibo status 200 y ambas clases con sus nombres

@classes
Scenario: EXITO_Ver una clase
    Given una clase existente con nombre único
    When consulto la clase por su identificador
    Then recibo status 200 con su nombre y descripción

@classes
Scenario: ERROR_Ver una clase que no existe
    When consulto una clase inexistente
    Then recibo status 404 para la clase

@classes
Scenario: EXITO_Crear una clase
    Given una clase nueva con nombre único
    When creo la clase
    Then la respuesta es 201 y la clase está guardada

@classes
Scenario: ERROR_Crear una clase con nombre en uso
    Given una clase existente con nombre único
    When creo la clase
    Then recibo status 422 por nombre de clase duplicado

@classes
Scenario: ERROR_Crear una clase sin nombre
    When creo una clase sin enviar el nombre
    Then recibo status 422 en el nombre de clase

@classes
Scenario: EXITO_Editar una clase
    Given una clase existente con nombre único
    When cambio el nombre y la descripción de la clase
    Then la respuesta es 200 y los cambios están guardados

@classes
Scenario: ERROR_Editar una clase con nombre vacío
    Given una clase existente con nombre único
    When edito la clase con nombre vacío
    Then recibo status 422 en el nombre de clase
    And la clase conserva su nombre y descripción originales

@classes
Scenario: EXITO_Eliminar una clase
    Given una clase existente con nombre único
    When elimino la clase
    Then la respuesta es 204 y la clase ya no existe

@weapons
Scenario: ERROR_Eliminar una clase con armas
    Given un arma asignada a una sola clase
    When intento eliminar una clase asignada
    Then la eliminación de clase se rechaza y la clase permanece

@weapons
Scenario: EXITO_Eliminar una clase después de quitarle sus armas
    Given dos clases disponibles para armas
    And un arma común asignada a ambas clases
    When quito la clase del arma y vuelvo a eliminarla
    Then la clase se elimina correctamente

@classes
Scenario: ERROR_Rechazar nombres duplicados al crear y editar
    Given dos clases existentes con nombres únicos
    When intento crear y editar usando un nombre existente
    Then ambas respuestas son 422 con error de nombre y no se modifican los datos

@classes
Scenario Outline: ERROR_Validar los datos al crear y editar
    Given una clase existente con nombre único
    When intento crear y editar con datos inválidos "<invalid>"
    Then ambas respuestas son 422 con error en "<field>" y no se modifican los datos
    Examples:
      | invalid          | field       |
      | nombre vacío     | name        |
      | nombre largo     | name        |
      | descripción larga| description |

@classes
Scenario: ERROR_Consultar, editar y eliminar una clase inexistente
    When consulto, edito y elimino una clase inexistente
    Then las tres respuestas son 404 con formato de error
