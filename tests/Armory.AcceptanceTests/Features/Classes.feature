@classes
Feature: Gestionar clases

Scenario: EXITO_Crear, consultar, editar y eliminar una clase
    Given una clase nueva con nombre único
    When creo la clase
    Then la respuesta es 201 y la clase está guardada
    When consulto la clase y el listado
    Then ambos contienen la clase
    When edito la clase con datos válidos
    Then la respuesta es 200 y los cambios están guardados
    When elimino la clase
    Then la respuesta es 204 y la clase ya no existe

Scenario: ERROR_Rechazar nombres duplicados al crear y editar
    Given dos clases existentes con nombres únicos
    When intento crear y editar usando un nombre existente
    Then ambas respuestas son 422 con error de nombre y no se modifican los datos

Scenario Outline: ERROR_Validar los datos al crear y editar
    Given una clase existente con nombre único
    When intento crear y editar con datos inválidos "<invalid>"
    Then ambas respuestas son 422 con error en "<field>" y no se modifican los datos
    Examples:
      | invalid          | field       |
      | nombre vacío     | name        |
      | nombre largo     | name        |
      | descripción larga| description |

Scenario: ERROR_Consultar, editar y eliminar una clase inexistente
    When consulto, edito y elimino una clase inexistente
    Then las tres respuestas son 404 con formato de error
