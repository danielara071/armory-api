@rarities
Feature: Consultar el catálogo de rarezas

Scenario: EXITO_Ver el catálogo de rarezas
    When consulto el catálogo de rarezas
    Then recibo las cuatro rarezas con sus rangos y máximo de clases
