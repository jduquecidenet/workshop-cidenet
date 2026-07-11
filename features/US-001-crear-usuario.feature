@epic_id:EPIC-001
Feature: Crear usuario
  Como Admin
  Quiero crear usuarios
  Para que tengan acceso al sistema controlado

  Background:
    Given estoy autenticado como Admin con una sesión válida
    And el dominio de correo permitido es "@cidenet.com.co"

  @story_id:US-001 @origin:discovery_inicial @priority:1 @complexity:medium @smoke
  Scenario: Crear un usuario con datos válidos
    Given abro el formulario de creación de usuario
    When completo nombre, apellido, email "juan.perez@cidenet.com.co" y una contraseña con fortaleza "Seguro"
    And confirmo la contraseña con el mismo valor
    And selecciono el rol "Editor"
    And guardo el formulario
    Then el usuario queda creado con estado "activo"
    And aparece en la tabla de usuarios

  @story_id:US-001 @origin:discovery_inicial @priority:1 @complexity:low @error_handling
  Scenario: Rechazar email con dominio no permitido
    Given abro el formulario de creación de usuario
    When ingreso el email "juan.perez@gmail.com"
    And guardo el formulario
    Then el sistema muestra un error específico junto al campo email indicando dominio inválido
    And se muestra un toast no invasivo de error general
    And el usuario no se crea

  @story_id:US-001 @origin:discovery_inicial @priority:1 @complexity:low @error_handling
  Scenario: Rechazar email duplicado de un usuario activo o inactivo
    Given existe un usuario activo con email "juan.perez@cidenet.com.co"
    When intento crear otro usuario con email "juan.perez@cidenet.com.co"
    Then el sistema muestra un error específico de email duplicado
    And el usuario no se crea

  @story_id:US-001 @origin:discovery_inicial @priority:1 @complexity:low @error_handling
  Scenario: Rechazar creación sin rol
    Given abro el formulario de creación de usuario
    When completo todos los campos pero no selecciono ningún rol
    And guardo el formulario
    Then el sistema muestra un error indicando que el rol es obligatorio
    And el usuario no se crea

  @story_id:US-001 @origin:discovery_inicial @priority:1 @complexity:low @error_handling
  Scenario: Rechazar contraseñas que no coinciden
    Given abro el formulario de creación de usuario
    When ingreso una contraseña y una confirmación distintas
    And guardo el formulario
    Then el sistema muestra un error indicando que las contraseñas no coinciden
    And el usuario no se crea

  @story_id:US-001 @origin:discovery_inicial @priority:1 @complexity:medium @data_driven
  Scenario Outline: Validar reglas de contraseña
    Given abro el formulario de creación de usuario
    When ingreso la contraseña "<password>"
    And guardo el formulario
    Then el resultado es "<resultado>"

    Examples:
      | password        | resultado                                          |
      | Abc1!           | error: mínimo 8 caracteres                         |
      | password        | error: fortaleza inferior a "Seguro"               |
      | S3gur@Clave2026 | permite la creación                                |

  @story_id:US-001 @origin:discovery_inicial @priority:2 @complexity:low
  Scenario: Rechazar caracteres especiales en los campos
    Given abro el formulario de creación de usuario
    When ingreso caracteres especiales no permitidos en el campo nombre
    And guardo el formulario
    Then el sistema muestra un error indicando caracteres no válidos
    And el usuario no se crea

  @story_id:US-001 @origin:analisis_completitud @area:auditoria @priority:1 @complexity:medium
  Scenario: Reactivar un usuario previamente borrado al recrear su email
    Given existe un usuario con email "ana.gomez@cidenet.com.co" en estado "borrado"
    When creo un usuario con email "ana.gomez@cidenet.com.co" con datos nuevos
    Then el registro existente se reactiva a estado "activo"
    And se actualiza su información con los datos nuevos
    And el cambio queda registrado en el log de la tabla de usuarios

  @story_id:US-001 @origin:analisis_completitud @area:auditoria @priority:2 @complexity:medium @data_driven
  Scenario Outline: Unicidad de email insensible a mayúsculas y espacios
    Given existe un usuario activo con email "juan.perez@cidenet.com.co"
    When intento crear un usuario con email "<email_ingresado>"
    Then el resultado es "<resultado>"

    Examples:
      | email_ingresado              | resultado                       |
      | Juan.Perez@cidenet.com.co    | error de email duplicado        |
      | juan.perez@cidenet.com.co    | error de email duplicado        |
      | pedro.ruiz@cidenet.com.co    | permite la creación             |
