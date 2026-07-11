# Historias de operación/infra (clasificadas 💡). Escenarios de documentación:
# probablemente se validen a nivel de infraestructura más que de código de aplicación.
@epic_id:EPIC-001
Feature: Retención de datos y respaldo
  Como responsable de operación del sistema
  Quiero políticas de retención y respaldo
  Para que la base no crezca sin control y no se pierdan datos críticos

  @story_id:US-014-MNT @origin:analisis_completitud @area:mantenimiento @priority:3 @complexity:low
  Scenario: Los usuarios borrados se conservan indefinidamente
    Given existen usuarios en estado "borrado"
    When se ejecuta la rutina de limpieza de datos
    Then los usuarios borrados permanecen en la base

  @story_id:US-014-MNT @origin:analisis_completitud @area:mantenimiento @priority:3 @complexity:low
  Scenario: Los logs se purgan tras el periodo de retención
    Given existen entradas de log con más de 12 meses de antigüedad
    When se ejecuta la rutina de retención
    Then esas entradas se purgan
    And las entradas más recientes se conservan

  @story_id:US-016-BCK @origin:analisis_completitud @area:backup @priority:3 @complexity:low
  Scenario: Backups periódicos de la base
    Given la base de datos está en operación
    When llega el momento del respaldo programado
    Then se genera un backup automático de la base

  @story_id:US-016-BCK @origin:analisis_completitud @area:backup @priority:3 @complexity:medium
  Scenario: Restauración a un punto en el tiempo
    Given existen backups periódicos disponibles
    When se necesita recuperar la base tras una pérdida o corrupción
    Then es posible restaurarla a un punto en el tiempo sin perder usuarios, roles/estados ni el log de auditoría
