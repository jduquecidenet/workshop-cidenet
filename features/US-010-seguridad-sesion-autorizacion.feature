@epic_id:EPIC-001
Feature: Autenticación por sesión y autorización server-side
  Como sistema
  Quiero exigir una sesión válida y validar el rol en el servidor
  Para que estar autenticado no baste: hay que estar autorizado, y la identidad no se pueda falsificar

  @story_id:US-010-SEC @origin:analisis_completitud @area:seguridad @priority:1 @complexity:medium @smoke
  Scenario: Una petición con sesión válida es aceptada
    Given tengo una cookie de sesión válida y no expirada
    When realizo una acción permitida para mi rol
    Then el sistema procesa la petición

  @story_id:US-010-SEC @origin:analisis_completitud @area:seguridad @priority:1 @complexity:medium @error_handling
  Scenario: Rechazar petición sin sesión
    Given no tengo cookie de sesión
    When realizo cualquier petición al API
    Then el sistema la rechaza exigiendo autenticación

  @story_id:US-010-SEC @origin:analisis_completitud @area:seguridad @priority:1 @complexity:medium @error_handling
  Scenario: La sesión expira a los 15 minutos
    Given mi cookie de sesión tiene más de 15 minutos de vida
    When realizo una petición al API
    Then el sistema rechaza la petición por sesión expirada
    And debo autenticarme de nuevo

  @story_id:US-010-SEC @origin:analisis_completitud @area:seguridad @priority:1 @complexity:medium @security @error_handling
  Scenario: Rechazar acción no autorizada aunque la sesión sea válida
    Given estoy autenticado como Editor con una sesión válida
    When envío directamente al API una petición de "eliminar usuario"
    Then el backend valida mi rol y rechaza la operación con un error 403

  @story_id:US-010-SEC @origin:analisis_completitud @area:seguridad @priority:1 @complexity:medium @security @error_handling
  Scenario: Rechazar cuando el id de la petición no coincide con la sesión
    Given estoy autenticado como Editor con id 42
    When envío una petición cuyo id de usuario es 7 (un Admin)
    Then el sistema detecta que el id no coincide con la sesión
    And rechaza la petición
