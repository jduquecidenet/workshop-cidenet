@epic_id:EPIC-001
Feature: Eliminar usuario
  Como Admin
  Quiero eliminar un usuario
  Para revocar su acceso cuando ya no lo necesita

  Background:
    Given estoy autenticado como Admin con una sesión válida

  @story_id:US-004 @origin:discovery_inicial @priority:1 @complexity:medium @smoke
  Scenario: Eliminar un usuario con confirmación explícita
    Given existe un usuario "Ana Gómez" con rol "Editor"
    When hago click en "Eliminar" en su fila
    Then se abre un modal de confirmación con su nombre, email y rol
    When confirmo explícitamente la eliminación
    Then el usuario pasa a estado "borrado"
    And desaparece de la tabla de usuarios

  @story_id:US-004 @origin:discovery_inicial @priority:1 @complexity:medium @error_handling
  Scenario: No se puede eliminar el último usuario Admin
    Given "Root Admin" es el único usuario con rol Admin activo
    When intento eliminar a "Root Admin"
    Then el modal muestra una advertencia indicando que es el único Admin
    And la confirmación queda bloqueada
    And el usuario no se elimina

  @story_id:US-004 @origin:analisis_completitud @area:usuarios @priority:1 @complexity:low @error_handling
  Scenario: Un usuario no puede eliminar su propia cuenta
    Given estoy autenticado como el Admin "Carla"
    When intento eliminar mi propia cuenta "Carla"
    Then el sistema lo impide con un error explícito

  @story_id:US-004 @origin:analisis_completitud @area:auditoria @priority:2 @complexity:medium
  Scenario: La eliminación queda registrada en el log
    Given existe un usuario "Ana Gómez"
    When elimino a "Ana Gómez"
    Then queda registrado en el log quién la eliminó, a quién y cuándo

  @story_id:US-004 @origin:discovery_inicial @priority:2 @complexity:low
  Scenario: El doble submit no duplica ni rompe la operación
    Given existe un usuario "Ana Gómez"
    When confirmo la eliminación dos veces seguidas
    Then la operación se aplica una sola vez sin error
