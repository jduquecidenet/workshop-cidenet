@epic_id:EPIC-002
Feature: Activar/desactivar permiso individual
  Como Admin
  Quiero activar o desactivar un permiso individual de un rol
  Para ajustar el alcance de ese rol sobre un recurso

  Background:
    Given estoy autenticado como Admin con una sesión válida
    And abro la pantalla de matriz de permisos

  @story_id:US-006 @origin:discovery_inicial @priority:2 @complexity:medium @smoke
  Scenario: Cambiar un permiso de Editor o Viewer
    When desactivo el permiso "Delete" del recurso "reports" para el rol "Editor"
    Then el cambio se guarda de inmediato
    And se muestra una confirmación visual de éxito
    And el rol "Editor" pierde ese permiso en su acceso real

  @story_id:US-006 @origin:analisis_completitud @area:seguridad @priority:1 @complexity:medium @security
  Scenario: La columna del rol Admin no es editable desde la UI
    Then los toggles de la columna "Admin" aparecen deshabilitados y no interactivos

  @story_id:US-006 @origin:analisis_completitud @area:seguridad @priority:1 @complexity:medium @security @error_handling
  Scenario: El backend rechaza modificar permisos del rol Admin
    When se envía directamente una petición para modificar un permiso de la columna "Admin"
    Then el backend rechaza la operación con un error explícito

  @story_id:US-006 @origin:discovery_inicial @priority:3 @complexity:low
  Scenario: Dejar un rol sin ningún permiso es válido
    When desactivo todos los permisos del rol "Viewer"
    Then el sistema acepta la configuración sin impedirlo
