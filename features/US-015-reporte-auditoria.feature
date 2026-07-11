@epic_id:EPIC-002
Feature: Reporte del log de auditoría
  Como Admin
  Quiero consultar el log de auditoría de cambios sobre usuarios
  Para revisar quién hizo qué y cuándo

  Background:
    Given existen entradas en el log de auditoría de usuarios

  @story_id:US-015-RPT @origin:analisis_completitud @area:reportes @priority:2 @complexity:medium @smoke
  Scenario: Admin consulta el reporte de auditoría
    Given estoy autenticado como Admin con una sesión válida
    When abro el reporte del log de auditoría
    Then veo las entradas con actor, usuario afectado, acción y marca de tiempo

  @story_id:US-015-RPT @origin:analisis_completitud @area:reportes @priority:2 @complexity:low
  Scenario: Filtrar el reporte por fecha y usuario
    Given estoy autenticado como Admin con una sesión válida
    When filtro el reporte por un rango de fechas y un usuario afectado
    Then el reporte muestra solo las entradas que cumplen los filtros

  @story_id:US-015-RPT @origin:analisis_completitud @area:reportes @priority:1 @complexity:low @security @error_handling
  Scenario Outline: Solo Admin puede ver el reporte de auditoría
    Given estoy autenticado como "<rol>" con una sesión válida
    When intento acceder al reporte del log de auditoría
    Then el acceso es "<resultado>"

    Examples:
      | rol    | resultado                    |
      | Admin  | permitido                    |
      | Editor | denegado con error 403       |
      | Viewer | denegado con error 403       |
