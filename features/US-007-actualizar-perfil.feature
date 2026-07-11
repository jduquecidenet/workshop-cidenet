@epic_id:EPIC-001
Feature: Actualizar mi propio perfil
  Como Editor o Viewer
  Quiero actualizar mi propio perfil (nombre, email, contraseña)
  Para mantener mis datos al día

  Background:
    Given estoy autenticado como "Ana Gómez" con rol "Viewer" y una sesión válida

  @story_id:US-007 @origin:discovery_inicial @priority:2 @complexity:medium @smoke
  Scenario: Actualizar mis propios datos
    When abro "Mi perfil"
    And cambio mi nombre y guardo
    Then los cambios quedan reflejados en mi perfil

  @story_id:US-007 @origin:discovery_inicial @priority:2 @complexity:medium
  Scenario: Cambiar mi contraseña con confirmación y fortaleza válida
    When abro "Mi perfil"
    And ingreso una nueva contraseña con fortaleza "Seguro" y su confirmación coincidente
    And guardo
    Then la contraseña se actualiza
    And debo usarla en el próximo inicio de sesión

  @story_id:US-007 @origin:discovery_inicial @priority:1 @complexity:low @security
  Scenario: No puedo cambiar mi propio rol
    When abro "Mi perfil"
    Then el campo de rol no aparece en la pantalla

  @story_id:US-007 @origin:discovery_inicial @priority:1 @complexity:low @security
  Scenario: No puedo cambiar mi propio estado
    When abro "Mi perfil"
    Then el campo de estado activo/inactivo no aparece como editable

  @story_id:US-007 @origin:discovery_inicial @priority:2 @complexity:low @error_handling
  Scenario: Rechazar cambiar mi email a uno ya usado
    Given existe otro usuario con email "juan.perez@cidenet.com.co"
    When cambio mi email a "juan.perez@cidenet.com.co" y guardo
    Then el sistema muestra un error de email duplicado
