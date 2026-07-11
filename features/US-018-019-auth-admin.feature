@epic_id:EPIC-001
Feature: Reseteo de contraseña por Admin y bootstrap del primer Admin
  Como Admin y como sistema
  Quiero recuperar el acceso de usuarios y garantizar un Admin inicial
  Para operar sin integración de correo y resolver el arranque en vacío

  @story_id:US-018-AUTH @origin:analisis_completitud @area:autenticacion @priority:2 @complexity:medium @smoke
  Scenario: Un Admin resetea la contraseña de un usuario
    Given estoy autenticado como Admin con una sesión válida
    And existe el usuario "ana.gomez@cidenet.com.co"
    When le asigno una contraseña temporal desde la gestión de usuarios
    Then el usuario queda marcado para cambio obligatorio de contraseña en su próximo login
    And la acción queda registrada en el log de auditoría

  @story_id:US-018-AUTH @origin:analisis_completitud @area:autenticacion @priority:2 @complexity:low @error_handling
  Scenario: La contraseña temporal cumple las reglas de fortaleza
    Given estoy autenticado como Admin con una sesión válida
    When asigno una contraseña temporal que no alcanza fortaleza "Seguro"
    Then el sistema rechaza el reseteo

  @story_id:US-018-AUTH @origin:analisis_completitud @area:autenticacion @priority:3 @complexity:low @security
  Scenario: Un Admin no resetea su propia contraseña por esta vía
    Given estoy autenticado como Admin con una sesión válida
    When intento resetear mi propia contraseña desde la gestión de usuarios
    Then el sistema me indica que use mi perfil para cambiarla

  @story_id:US-019-AUTH @origin:analisis_completitud @area:autenticacion @priority:1 @complexity:medium @smoke
  Scenario: El seed inicial crea el primer Admin
    Given la base de datos arranca vacía
    When se ejecuta la migración/seed inicial
    Then existe un usuario Admin por defecto
    And queda marcado para cambio obligatorio de contraseña en el primer login

  @story_id:US-019-AUTH @origin:analisis_completitud @area:autenticacion @priority:2 @complexity:low
  Scenario: El seed es idempotente
    Given ya existe al menos un usuario Admin
    When se ejecuta nuevamente la migración/seed inicial
    Then no se crea un segundo Admin por defecto
