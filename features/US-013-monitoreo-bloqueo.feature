@epic_id:EPIC-001
Feature: Monitoreo de accesos fallidos y bloqueo temporal
  Como administrador de seguridad
  Quiero registrar y frenar intentos de acceso fallidos
  Para detectar y frenar posibles ataques de fuerza bruta

  @story_id:US-013-MON @origin:analisis_completitud @area:monitoreo @priority:2 @complexity:medium @smoke
  Scenario: Registrar los intentos de acceso fallidos
    When un intento de inicio de sesión falla
    Then queda registrado con marca de tiempo, usuario/IP y acción intentada

  @story_id:US-013-MON @origin:analisis_completitud @area:monitoreo @priority:2 @complexity:medium @security @error_handling
  Scenario: Bloqueo temporal tras superar el umbral
    Given un usuario/IP acumula 5 intentos fallidos en 5 minutos
    Then se dispara una alerta de posible ataque
    And la cuenta se bloquea temporalmente durante 15 minutos

  @story_id:US-013-MON @origin:analisis_completitud @area:monitoreo @priority:2 @complexity:low @error_handling
  Scenario: El acceso se niega durante el bloqueo aunque las credenciales sean correctas
    Given la cuenta está bloqueada temporalmente
    When el usuario intenta iniciar sesión con credenciales correctas
    Then el sistema niega el acceso indicando el bloqueo temporal

  @story_id:US-013-MON @origin:analisis_completitud @area:monitoreo @priority:3 @complexity:low
  Scenario: El acceso se rehabilita tras el periodo de bloqueo
    Given la cuenta fue bloqueada hace más de 15 minutos
    When el usuario intenta iniciar sesión con credenciales correctas
    Then el sistema permite el intento de acceso
