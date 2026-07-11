@epic_id:EPIC-001
Feature: Listar y buscar usuarios
  Como Admin
  Quiero ver una lista paginada de usuarios con búsqueda y filtros
  Para encontrar rápido a quien busco

  Background:
    Given estoy autenticado como Admin con una sesión válida
    And existen múltiples usuarios con distintos roles y estados

  @story_id:US-002 @origin:discovery_inicial @priority:1 @complexity:medium @smoke
  Scenario: Ver la tabla paginada de usuarios
    When abro la tabla de usuarios
    Then veo como máximo 25 usuarios por página
    And puedo navegar entre páginas

  @story_id:US-002 @origin:discovery_inicial @priority:1 @complexity:low
  Scenario: Buscar por coincidencia parcial insensible a mayúsculas
    Given existe un usuario llamado "Juan Pérez"
    When busco "jua"
    Then el usuario "Juan Pérez" aparece en los resultados

  @story_id:US-002 @origin:discovery_inicial @priority:2 @complexity:low @data_driven
  Scenario Outline: Combinar búsqueda y filtros de rol y estado
    When busco "<texto>" y filtro por rol "<rol>" y estado "<estado>"
    Then la tabla muestra solo los usuarios que cumplen todos los criterios

    Examples:
      | texto | rol    | estado   |
      | ana   | Editor | activo   |
      |       | Viewer | inactivo |

  @story_id:US-002 @origin:discovery_inicial @priority:2 @complexity:low @error_handling
  Scenario: Filtro sin resultados muestra estado vacío
    When aplico un filtro que no coincide con ningún usuario
    Then se muestra un estado vacío amigable "no se encontraron usuarios"

  @story_id:US-002 @origin:discovery_inicial @priority:2 @complexity:low
  Scenario: Pedir una página inexistente se maneja sin error
    Given la lista filtrada tiene solo 3 páginas
    When solicito la página 99
    Then el sistema responde sin error mostrando la última página válida o una lista vacía

  @story_id:US-002 @origin:discovery_inicial @priority:1 @complexity:medium @security
  Scenario: Editor ve la tabla en solo lectura
    Given estoy autenticado como Editor con una sesión válida
    When abro la tabla de usuarios
    Then veo la lista completa de usuarios
    But no veo los botones de editar ni eliminar por fila

  @story_id:US-002 @origin:discovery_inicial @priority:1 @complexity:medium @security @error_handling
  Scenario: Viewer no puede acceder a la tabla de usuarios
    Given estoy autenticado como Viewer con una sesión válida
    When intento acceder directamente a la URL de la tabla de usuarios
    Then el sistema me redirige o muestra un error 403 de acceso no autorizado
