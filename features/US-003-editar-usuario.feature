@epic_id:EPIC-001
Feature: Editar usuario
  Como Admin
  Quiero editar los datos de un usuario
  Para corregir o actualizar su información

  Background:
    Given estoy autenticado como Admin con una sesión válida
    And existe un usuario "Juan Pérez" con rol "Editor" y estado "activo"

  @story_id:US-003 @origin:discovery_inicial @priority:1 @complexity:medium @smoke
  Scenario: Editar los datos de un usuario
    When abro el formulario de edición de "Juan Pérez"
    Then el formulario está precargado con sus datos actuales
    When cambio su nombre y guardo
    Then los cambios se reflejan de inmediato en la tabla de usuarios

  @story_id:US-003 @origin:discovery_inicial @priority:1 @complexity:low @security
  Scenario: El rol no es editable
    When abro el formulario de edición de "Juan Pérez"
    Then el campo de rol no aparece como editable

  @story_id:US-003 @origin:discovery_inicial @priority:2 @complexity:low
  Scenario: La contraseña no se edita desde esta pantalla
    When abro el formulario de edición de "Juan Pérez"
    Then no hay ningún campo para cambiar la contraseña

  @story_id:US-003 @origin:discovery_inicial @priority:1 @complexity:low @error_handling
  Scenario: Rechazar edición de email a uno ya usado por otro usuario
    Given existe otro usuario con email "ana.gomez@cidenet.com.co"
    When edito el email de "Juan Pérez" a "ana.gomez@cidenet.com.co"
    And guardo
    Then el sistema muestra un error de email duplicado
    And los cambios no se guardan

  @story_id:US-003 @origin:analisis_completitud @area:usuarios @priority:1 @complexity:medium @error_handling
  Scenario: No se puede inactivar al único Admin activo
    Given "Juan Pérez" es el único usuario Admin activo del sistema
    When intento cambiar su estado a "inactivo"
    Then el sistema lo impide con un error explícito
    And "Juan Pérez" permanece activo

  @story_id:US-003 @origin:discovery_inicial @priority:2 @complexity:low @error_handling
  Scenario: Editar un usuario que fue eliminado por otra sesión
    Given "Juan Pérez" fue eliminado por otra sesión mientras el formulario estaba abierto
    When guardo los cambios
    Then el sistema muestra un error indicando que el usuario ya no existe
