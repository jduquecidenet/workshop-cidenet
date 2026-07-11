@epic_id:EPIC-001
Feature: Corte de acceso y no exposición de credenciales
  Como sistema
  Quiero cortar el acceso de usuarios desactivados y nunca exponer contraseñas
  Para mantener la seguridad y coherencia del control de acceso

  @story_id:US-008-USR @origin:analisis_completitud @area:usuarios @priority:1 @complexity:medium @security @smoke
  Scenario: Cortar el acceso al desactivar un usuario con sesión abierta
    Given el usuario "Ana Gómez" tiene una sesión abierta
    When un Admin la marca como "inactivo"
    And "Ana Gómez" intenta realizar su siguiente acción
    Then el sistema rechaza la petición y la obliga a reautenticarse

  @story_id:US-008-USR @origin:analisis_completitud @area:usuarios @priority:1 @complexity:low @security @error_handling
  Scenario: Un usuario inactivo no puede autenticarse
    Given el usuario "Ana Gómez" está en estado "inactivo"
    When intenta iniciar sesión con credenciales correctas
    Then el sistema le niega el acceso

  @story_id:US-009-SEC @origin:analisis_completitud @area:seguridad @priority:1 @complexity:medium @security @smoke
  Scenario: La contraseña nunca aparece en las respuestas del API
    Given estoy autenticado como Admin con una sesión válida
    When consulto los datos de cualquier usuario o listo la tabla
    Then la respuesta no incluye la contraseña ni su hash en ningún campo

  @story_id:US-009-SEC @origin:analisis_completitud @area:seguridad @priority:1 @complexity:low @security
  Scenario: La contraseña se almacena hasheada
    When se crea un usuario con una contraseña
    Then la contraseña se guarda hasheada, nunca en texto plano
