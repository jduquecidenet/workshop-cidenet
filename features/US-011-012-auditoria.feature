@epic_id:EPIC-002
Feature: Auditoría e integridad de datos de referencia
  Como Admin (auditor) y como sistema
  Quiero registrar los cambios sobre usuarios y proteger los roles base
  Para garantizar trazabilidad e integridad del modelo de acceso

  @story_id:US-011-AUD @origin:analisis_completitud @area:auditoria @priority:2 @complexity:medium @smoke
  Scenario Outline: Registrar en el log cada cambio sobre un usuario
    Given estoy autenticado como Admin con una sesión válida
    When realizo la acción "<accion>" sobre un usuario
    Then queda una entrada en el log con actor, usuario afectado y marca de tiempo

    Examples:
      | accion               |
      | creación             |
      | edición de datos     |
      | cambio de estado     |
      | borrado              |
      | reactivación         |

  @story_id:US-011-AUD @origin:analisis_completitud @area:auditoria @priority:2 @complexity:low @security @error_handling
  Scenario: El log no se puede alterar ni borrar desde la aplicación
    Given existen entradas en el log de auditoría
    When se intenta editar o borrar una entrada del log
    Then el sistema lo impide: el log es de solo agregado

  @story_id:US-012-AUD @origin:analisis_completitud @area:auditoria @priority:1 @complexity:low @security @error_handling
  Scenario: No se puede crear un rol nuevo
    Given estoy autenticado como Admin con una sesión válida
    When envío una petición para crear un rol nuevo
    Then el sistema la rechaza: el catálogo de roles es fijo

  @story_id:US-012-AUD @origin:analisis_completitud @area:auditoria @priority:1 @complexity:low @security @error_handling
  Scenario: No se puede eliminar un rol base
    Given estoy autenticado como Admin con una sesión válida
    When envío una petición para eliminar el rol "Editor"
    Then el sistema la rechaza: los 3 roles base no se eliminan
