@epic_id:EPIC-002
Feature: Ver matriz de permisos
  Como usuario con permiso de lectura sobre permissions (Admin o Editor)
  Quiero ver la matriz de permisos por rol
  Para entender qué puede hacer cada rol en el sistema

  Background:
    Given existe una configuración de permisos por rol almacenada en base de datos

  @story_id:US-005 @origin:discovery_inicial @priority:2 @complexity:low @smoke
  Scenario: Admin ve la matriz reflejando la configuración vigente
    Given estoy autenticado como Admin con una sesión válida
    When abro la pantalla de matriz de permisos
    Then veo los 3 roles como columnas y los 4 recursos como filas
    And las acciones C/R/U/D marcadas coinciden con la configuración almacenada

  @story_id:US-005 @origin:discovery_inicial @priority:2 @complexity:low @security
  Scenario: Editor ve la matriz en solo lectura
    Given estoy autenticado como Editor con una sesión válida
    When abro la pantalla de matriz de permisos
    Then veo la matriz sin toggles clicables

  @story_id:US-005 @origin:discovery_inicial @priority:1 @complexity:low @security @error_handling
  Scenario: Viewer no puede acceder a la matriz
    Given estoy autenticado como Viewer con una sesión válida
    When intento acceder directamente a la URL de la matriz de permisos
    Then el sistema me redirige o muestra un error 403 de acceso no autorizado
