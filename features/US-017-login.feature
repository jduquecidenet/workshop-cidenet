@epic_id:EPIC-001
Feature: Iniciar sesión (login)
  Como usuario registrado y activo
  Quiero iniciar sesión con mi email y contraseña
  Para acceder al sistema según los permisos de mi rol

  Background:
    Given existe un usuario activo "ana.gomez@cidenet.com.co" con contraseña válida

  @story_id:US-017-AUTH @origin:analisis_completitud @area:autenticacion @priority:1 @complexity:medium @smoke
  Scenario: Iniciar sesión con credenciales correctas
    When ingreso email "ana.gomez@cidenet.com.co" y su contraseña correcta
    Then se crea una sesión válida
    And accedo al sistema según mi rol

  @story_id:US-017-AUTH @origin:analisis_completitud @area:autenticacion @priority:1 @complexity:low @error_handling @security
  Scenario: Rechazar credenciales inválidas con mensaje genérico
    When ingreso email "ana.gomez@cidenet.com.co" con una contraseña incorrecta
    Then el sistema muestra "email o contraseña incorrectos"
    And no revela si el email existe ni cuál dato falló

  @story_id:US-017-AUTH @origin:analisis_completitud @area:autenticacion @priority:1 @complexity:low @error_handling @security
  Scenario Outline: Estados de cuenta que no pueden iniciar sesión
    Given el usuario "<estado_email>" está en estado "<estado>"
    When intenta iniciar sesión con credenciales correctas
    Then el sistema le niega el acceso con un mensaje genérico

    Examples:
      | estado_email                 | estado    |
      | inactivo@cidenet.com.co      | inactivo  |
      | borrado@cidenet.com.co       | borrado   |

  @story_id:US-017-AUTH @origin:analisis_completitud @area:autenticacion @priority:2 @complexity:medium
  Scenario: La sesión expira por inactividad tras 15 minutos
    Given inicié sesión correctamente
    When paso 15 minutos sin realizar ninguna acción
    Then mi sesión caduca y debo volver a autenticarme

  @story_id:US-017-AUTH @origin:analisis_completitud @area:autenticacion @priority:2 @complexity:medium @security
  Scenario: Una nueva sesión cierra la anterior (sesión única)
    Given tengo una sesión activa en el navegador A
    When inicio sesión con el mismo usuario en el navegador B
    Then la sesión del navegador A deja de ser válida en su siguiente acción

  @story_id:US-017-AUTH @origin:analisis_completitud @area:autenticacion @priority:1 @complexity:medium @smoke
  Scenario: Cambio de contraseña obligatorio con contraseña temporal
    Given mi cuenta tiene una contraseña temporal pendiente de cambio
    When inicio sesión con esa contraseña temporal
    Then el sistema me obliga a definir una nueva contraseña antes de continuar

  @story_id:US-017-AUTH @origin:analisis_completitud @area:autenticacion @priority:2 @complexity:low @error_handling
  Scenario: No puedo saltarme el cambio de contraseña pendiente
    Given inicié sesión con una contraseña temporal pendiente de cambio
    When intento navegar a otra URL del sistema sin cambiarla
    Then el sistema me redirige de nuevo al cambio de contraseña

  @story_id:US-017-AUTH @origin:analisis_completitud @area:autenticacion @priority:2 @complexity:low @smoke
  Scenario: Cerrar sesión
    Given tengo una sesión activa
    When hago click en cerrar sesión
    Then la sesión se invalida de inmediato
    And soy redirigido a la pantalla de login
