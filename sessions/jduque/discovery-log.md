# Bitácora de discovery — jduque

## 🎯 Épicas (2026-07-10)

- **EPIC-001 — Gestión de usuarios y roles**: VUIFED promedio 8.7/10 (valor 10, usuarios 8, impacto 10, factibilidad 6, esfuerzo 9, dependencias 9). MVP completo.
- **EPIC-002 — Permisos y reportes**: VUIFED promedio 5.7/10 (valor 5, usuarios 5, impacto 5, factibilidad 9, esfuerzo 6, dependencias 4). MVP parcial: solo la matriz de permisos entra; los reportes del sistema quedan fuera del MVP por estar vagamente definidos en el brief.
- Artefactos: `specs/epicas/EPIC-001.md`, `specs/epicas/EPIC-002.md`.

## 📝 Historias (2026-07-11)

- 7 historias INVEST: US-001 Crear usuario, US-002 Listar/buscar usuarios, US-003 Editar usuario, US-004 Eliminar usuario, US-005 Ver matriz de permisos, US-006 Activar/desactivar permiso individual, US-007 Actualizar mi propio perfil.
- **Decisión de diseño clave:** el rol se asigna solo al crear el usuario y es inmutable después — para cambiarlo hay que eliminar y recrear el usuario. No existe historia de "cambiar rol".
- Prioridad de construcción: US-001 → US-002 → US-003 → US-004 → US-005 → US-006 → US-007.
- Artefactos: `specs/historias/US-001.md` … `US-007.md`.

## ⚡ Criterios (2026-07-11)

- Criterios SMART completos para las 7 historias en `specs/criterios/US-001.yaml` … `US-007.yaml`.
- Decisiones clave capturadas: dominio de email restringido a `@cidenet.com.co`; contraseña con doble confirmación e indicador de fortaleza mínimo "Seguro"; email único globalmente; el rol se selecciona solo al crear (no editable después).
- **Decisión de negocio importante:** los permisos del rol Admin en la matriz de permisos NO son editables desde la UI (ni por el propio Admin) — se gestionan directamente por el equipo de desarrollo. Solo Editor y Viewer son editables vía la matriz.
- Autoedición de perfil unificada: Admin, Editor y Viewer editan su propio perfil por la misma pantalla (US-007); la edición de otros usuarios (US-003) es exclusiva de Admin y no incluye rol ni contraseña.
- US-003 a US-007 se completaron en modo acelerado (a solicitud del participante), aplicando buenas prácticas profesionales de sistemas de gestión de usuarios, y fueron revisadas y aprobadas en bloque por el participante.

## 🔍 Completitud (2026-07-11)

Recorridas las 10 áreas del ciclo de vida. Gaps descubiertos:

- **CFG**: contraseña mín. 8 caracteres; tabla 25/página; dominio `@cidenet.com.co` fijo en código (no configurable por ahora).
- **USR** 🔥: al desactivar un usuario su sesión se invalida de inmediato (US-008-USR); no se puede inactivar al último Admin (regla en US-003).
- **SEC** 🔥: la contraseña/hash nunca se expone y se guarda hasheada (US-009-SEC); autenticación por cookie de sesión (TTL 15 min) + autorización server-side por rol, con identidad = sesión + id de la petición que deben coincidir (US-010-SEC).
- **AUD**: email normalizado (trim + minúsculas) con unicidad case-insensitive ⚡; borrado lógico con reactivación al recrear un email borrado ⚡ (US-001/US-004); log/historial inmutable de cambios ⚡ (US-011-AUD); los 3 roles son fijos, no se crean ni eliminan 🔥 (US-012-AUD, fiel al brief tras que el participante lo reconsiderara).
- **MON** ⚡: registro de accesos fallidos + alerta + bloqueo temporal de 15 min tras 5 fallos en 5 min (US-013-MON).
- **INT**: sin integraciones externas por ahora (sin correo ni SSO).
- **MNT** 💡: usuarios borrados se conservan siempre; logs se purgan a 12 meses; esquema versionado por migraciones (US-014-MNT).
- **RPT** ⚡: reporte del log de auditoría, solo Admin, movido al MVP (US-015-RPT).
- **BCK** 💡: backups periódicos + restauración a punto en el tiempo (US-016-BCK).
- **TST**: cada regla crítica tendrá su escenario negativo además del camino feliz.

Historias de gap creadas: US-008-USR, US-009-SEC, US-010-SEC, US-011-AUD, US-012-AUD, US-013-MON, US-014-MNT, US-015-RPT, US-016-BCK.

## 🔧 Gherkin + cierre (2026-07-11)

- Generados 13 archivos `.feature` en `features/` (camino feliz + escenarios negativos por regla), tags `@story_id`/`@origin`/`@priority`/`@complexity`.
- Reporte DQS-lite en `sessions/jduque/dqs-lite.md`: cobertura sólida en las 10 áreas, SEC y AUD como columnas vertebrales, todas las reglas críticas con escenario negativo, sin gaps 🔥 abiertos. Observación: el login no se modeló como historia propia.
- Consolidada `specs/SPEC.md` (épicas, historias, 20 reglas de negocio, matriz de permisos, endpoints, pantallas, referencia a criterios y features).
- Eliminado el `.feature` de ejemplo (biblioteca).
- **Discovery COMPLETADO.** Siguiente paso: `/plan`.

## 🔒 Addendum — Login formalizado (2026-07-11)

A petición del participante, el login dejó de asumirse implícito y se modeló como historias propias. Decisiones tomadas en entrevista de completitud:

- **Recuperación de contraseña (sin correo):** un Admin asigna contraseña temporal → cambio obligatorio al primer login. (US-018-AUTH)
- **Bootstrap:** primer Admin por migración/seed idempotente con cambio forzado de contraseña. (US-019-AUTH)
- **Expiración de sesión:** por inactividad (15 min, se renueva con cada acción).
- **Sesiones concurrentes:** sesión única — un nuevo login cierra la anterior.
- **Logout:** botón que invalida la sesión de inmediato y redirige al login.
- **Mensaje de error:** genérico ante credenciales inválidas o cuenta inactiva/borrada (no revela cuál falló).

Artefactos añadidos: `specs/historias/US-017-AUTH.md`, `US-018-AUTH.md`, `US-019-AUTH.md`; `specs/criterios/US-017.yaml`; `features/US-017-login.feature`, `features/US-018-019-auth-admin.feature`. SPEC.md actualizado (reglas 21-24, endpoints de auth).
