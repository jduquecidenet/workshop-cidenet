metadata: { version: "1.0", alumno: "jduque", last_updated: "2026-07-10" }
project_state:
  current_phase: "completed"   # epicas | historias | criterios | completitud | gherkin | completed
  current_skill: null
epicas_phase:
  status: "in_progress"
  epics:
    EPIC-001:
      nombre: "Gestión de usuarios y roles"
      descripcion: "Crear/editar/eliminar usuarios, asignarles roles."
      vuifed: { valor: 10, usuarios: 8, impacto: 10, factibilidad: 6, esfuerzo: 9, dependencias: 9 }
    EPIC-002:
      nombre: "Permisos y reportes"
      descripcion: "Matriz de permisos por rol, reportes del sistema."
      vuifed: { valor: 5, usuarios: 5, impacto: 5, factibilidad: 9, esfuerzo: 6, dependencias: 4 }
  ready_for_handoff: true
historias_phase:
  status: "in_progress"
  order: ["gestion_usuarios", "asignacion_roles", "matriz_permisos"]
  decisiones: { rol_inmutable_tras_creacion: true }
  stories:
    US-001: { titulo: "Crear usuario", rol: "Admin", epica: "EPIC-001" }
    US-002: { titulo: "Listar y buscar usuarios", rol: "Admin", epica: "EPIC-001" }
    US-003: { titulo: "Editar usuario", rol: "Admin", epica: "EPIC-001" }
    US-004: { titulo: "Eliminar usuario", rol: "Admin", epica: "EPIC-001" }
    US-005: { titulo: "Ver matriz de permisos", rol: "Admin/Editor (lectura)", epica: "EPIC-002" }
    US-006: { titulo: "Activar/desactivar permiso individual", rol: "Admin", epica: "EPIC-002" }
    US-007: { titulo: "Actualizar mi propio perfil", rol: "Editor/Viewer", epica: "EPIC-001" }
  prioridad: ["US-001", "US-002", "US-003", "US-004", "US-005", "US-006", "US-007"]
  ready_for_handoff: true
criterios_phase:
  status: "in_progress"
  completadas: ["US-001", "US-002", "US-003", "US-004", "US-005", "US-006", "US-007"]
  pendientes: []
  decisiones: { columna_admin_no_editable_en_matriz: true, autoedicion_unificada_para_los_3_roles_via_US-007: true }
  ready_for_handoff: true
completitud_phase:
  status: "in_progress"
  current_area: "AUD"        # CFG | USR | SEC | AUD | MON | INT | MNT | RPT | BCK | TST
  cobertura_areas:
    CFG: { gaps: 0, nota: "Parámetros fijados: contraseña min 8 chars, tabla 25 por página, dominio @cidenet.com.co fijo en código por ahora (no configurable)." }
  gaps_descubiertos:
    - "CFG: contraseña mínimo 8 caracteres (regla añadida a US-001)."
    - "CFG: tabla de usuarios máximo 25 registros por página (ajuste a US-002)."
    - "CFG: dominio de correo permitido queda fijo en código por ahora, no configurable."
    - "USR 🔥: al desactivar un usuario, su sesión abierta se invalida de inmediato (US-008-USR)."
    - "USR 🔥: no se puede inactivar al único Admin activo — protección del 'último Admin' aplica también a inactivar (regla añadida a US-003)."
    - "SEC 🔥: la contraseña/hash nunca sale en respuestas del API; se almacena hasheada (US-009-SEC)."
    - "SEC 🔥: autenticación por cookie de sesión con TTL 15 min + autorización server-side por rol; identidad = sesión + id de la petición deben coincidir (US-010-SEC)."
    - "AUD ⚡: email normalizado (trim + minúsculas) y unicidad case-insensitive (regla en US-001)."
    - "AUD ⚡: borrado lógico (estado 'borrado'); recrear con email borrado reactiva el registro (US-001/US-004)."
    - "AUD ⚡: log/historial de cambios sobre usuarios, inmutable, para auditoría (US-011-AUD)."
    - "AUD 🔥: los 3 roles son fijos, no se crean ni eliminan (fiel al brief) (US-012-AUD)."
    - "MON ⚡: registro de accesos/autorizaciones fallidos; alerta y bloqueo temporal (15 min) tras 5 fallos en 5 min (US-013-MON)."
    - "INT: sin integraciones externas por ahora (módulo autocontenido, sin correo ni SSO)."
    - "MNT 💡: usuarios borrados se conservan siempre; logs se purgan tras 12 meses; esquema versionado por migraciones (US-014-MNT)."
    - "RPT ⚡: reporte del log de auditoría (quién hizo qué), solo Admin, movido al MVP (US-015-RPT)."
    - "BCK 💡: backups periódicos + restauración a punto en el tiempo; datos críticos: usuarios, roles/estados, log (US-016-BCK)."
    - "TST: cada regla crítica debe tener escenario negativo (violarla a propósito) además del camino feliz — guía para la fase Gherkin."
  current_area: "TST"
  areas_recorridas: ["CFG", "USR", "SEC", "AUD", "MON", "INT", "MNT", "RPT", "BCK", "TST"]
  ready_for_handoff: true
gherkin_phase:
  status: "completed"
  features_generated:
    - "US-001-crear-usuario.feature"
    - "US-002-listar-buscar-usuarios.feature"
    - "US-003-editar-usuario.feature"
    - "US-004-eliminar-usuario.feature"
    - "US-005-ver-matriz-permisos.feature"
    - "US-006-editar-permiso.feature"
    - "US-007-actualizar-perfil.feature"
    - "US-008-009-usuarios-seguridad.feature"
    - "US-010-seguridad-sesion-autorizacion.feature"
    - "US-011-012-auditoria.feature"
    - "US-013-monitoreo-bloqueo.feature"
    - "US-015-reporte-auditoria.feature"
    - "US-014-016-operacion.feature"
    - "US-017-login.feature"
    - "US-018-019-auth-admin.feature"
  historias_auth_agregadas_post_dqs:
    - "US-017-AUTH: login (sesión inactividad 15 min, sesión única, logout inmediato, mensaje genérico, cambio forzado de contraseña temporal)."
    - "US-018-AUTH: reseteo de contraseña por Admin (temporal + cambio obligatorio)."
    - "US-019-AUTH: bootstrap del primer Admin por seed idempotente."
  ready_for_handoff: true
handoff_history: []
