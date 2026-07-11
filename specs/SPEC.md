# SPEC — Módulo de administración de usuarios, roles y permisos

> Generado por `/discovery` a partir del brief del Taller AI-First (CIDENET), aportado por jduque. Especificación técnica completa: historias, criterios de aceptación y reglas de negocio, validados durante la entrevista.

## Épicas

- **EPIC-001 — Gestión de usuarios y roles** (MVP completo). VUIFED 8.7/10.
- **EPIC-002 — Permisos y reportes** (MVP parcial: matriz de permisos + reporte de auditoría; reportes generales fuera del MVP). VUIFED 5.7/10.

## Historias de usuario

### Núcleo (discovery inicial)

- Como **Admin** quiero **crear usuarios** para que tengan acceso al sistema controlado. (US-001)
- Como **Admin** quiero **ver una lista paginada de usuarios con búsqueda y filtros** para encontrar rápido a quien busco. (US-002)
- Como **Admin** quiero **editar los datos de un usuario** para corregir o actualizar su información. (US-003)
- Como **Admin** quiero **eliminar un usuario** para revocar su acceso cuando ya no lo necesita. (US-004)
- Como **Admin/Editor** quiero **ver la matriz de permisos por rol** para entender qué puede hacer cada rol. (US-005)
- Como **Admin** quiero **activar/desactivar un permiso individual de un rol** para ajustar su alcance. (US-006)
- Como **Editor/Viewer** quiero **actualizar mi propio perfil** para mantener mis datos al día. (US-007)

### Gaps descubiertos en Completitud

- **US-008-USR** — Corte de acceso inmediato al desactivar un usuario. 🔥
- **US-009-SEC** — La contraseña/hash nunca se expone; se almacena hasheada. 🔥
- **US-010-SEC** — Autenticación por sesión (cookie, 15 min) + autorización server-side por rol. 🔥
- **US-011-AUD** — Log/historial inmutable de cambios sobre usuarios. ⚡
- **US-012-AUD** — Los 3 roles son datos de referencia fijos (no se crean ni eliminan). 🔥
- **US-013-MON** — Monitoreo de accesos fallidos + bloqueo temporal. ⚡
- **US-014-MNT** — Retención de datos y versionado del esquema. 💡
- **US-015-RPT** — Reporte del log de auditoría, solo Admin (movido al MVP). ⚡
- **US-016-BCK** — Backups periódicos + restauración a punto en el tiempo. 💡
- **US-017-AUTH** — Iniciar sesión (login): inactividad 15 min, sesión única, logout inmediato, mensaje genérico, cambio forzado de contraseña temporal. 🔥
- **US-018-AUTH** — Reseteo de contraseña por Admin (temporal + cambio obligatorio al ingresar). ⚡
- **US-019-AUTH** — Bootstrap del primer Admin por seed inicial idempotente. 🔥

## Reglas de negocio

Reglas explícitas del brief + descubiertas en la entrevista, cada una verificable:

1. El email debe ser único en todo el sistema; la comparación se hace normalizada (trim + minúsculas), por lo que es insensible a mayúsculas/minúsculas.
2. Solo se acepta el dominio de correo `@cidenet.com.co`.
3. La contraseña debe tener mínimo 8 caracteres, confirmarse en un segundo campo (deben coincidir) y alcanzar fortaleza "Seguro" o superior.
4. La contraseña se almacena hasheada y nunca se devuelve (ni su hash) en respuestas del API.
5. Ningún campo del formulario acepta caracteres especiales; los campos numéricos solo aceptan números; las fechas usan formato dd/mm/aaaa.
6. Todo usuario debe tener exactamente un rol; el rol es obligatorio al crear.
7. El rol se asigna solo al crear y es inmutable después; para cambiarlo se elimina y se recrea el usuario. Ningún usuario puede cambiar su propio rol.
8. Los 3 roles (Admin, Editor, Viewer) son fijos: no se pueden crear ni eliminar.
9. No se puede eliminar ni inactivar al último usuario Admin activo.
10. Un usuario no puede eliminar su propia cuenta.
11. El borrado de usuarios es lógico (estado "borrado"); crear un usuario con un email en estado "borrado" reactiva y actualiza ese registro. Un email activo o inactivo existente da error de duplicado.
12. Un usuario inactivo no puede autenticarse; al desactivar a un usuario con sesión abierta, su sesión se invalida de inmediato.
13. Toda petición al API requiere cookie de sesión válida (TTL 15 minutos); la autorización se valida en el servidor por rol; la identidad se comprueba contra la sesión y el id de la petición, que deben coincidir.
14. La UI oculta acciones no permitidas, pero el enforcement real es server-side (el backend rechaza acciones no autorizadas aunque la UI no las ofrezca).
15. La columna del rol Admin en la matriz de permisos no es editable desde la UI ni por el API; se gestiona directamente por desarrollo. Solo Editor y Viewer son editables; dejar un rol sin permisos es válido.
16. Cada cambio sobre usuarios (creación, edición, cambio de estado, borrado, reactivación) queda registrado en un log inmutable con actor, usuario afectado y marca de tiempo.
17. Se registran los accesos/autorizaciones fallidos; tras 5 intentos fallidos en 5 minutos (por usuario/IP) se dispara alerta y se bloquea la cuenta 15 minutos.
18. La tabla de usuarios muestra máximo 25 registros por página; la búsqueda por nombre/email es parcial e insensible a mayúsculas; los filtros de rol y estado se combinan (AND).
19. Errores de validación: mensaje específico junto al campo + toast no invasivo de error general.
20. Retención: usuarios borrados se conservan siempre; logs se purgan a los 12 meses; el esquema se versiona por migraciones. Backups periódicos con restauración a punto en el tiempo.
21. Login: credenciales inválidas o cuenta inactiva/borrada devuelven un mensaje genérico ("email o contraseña incorrectos") sin revelar cuál falló ni si el email existe.
22. La sesión expira por inactividad (se renueva con cada acción, caduca a los 15 min sin actividad). Un usuario tiene una sola sesión activa: un nuevo login cierra la anterior. El logout invalida la sesión de inmediato.
23. Recuperación de contraseña sin correo: un Admin asigna una contraseña temporal; el usuario debe cambiarla obligatoriamente en su primer login. Un Admin no se resetea a sí mismo por esta vía (usa su perfil).
24. El primer Admin se crea por una migración/seed inicial idempotente, con cambio de contraseña obligatorio al primer ingreso.

## Matriz de permisos (base, del brief)

| Recurso | Admin | Editor | Viewer |
|---|---|---|---|
| users | CRUD | R | — (solo su propio perfil: U) |
| roles | CRUD* | R | — |
| permissions | CRUD* | R | — |
| reports | CRUD | CRUD | R |

\* Los roles no se crean ni eliminan (US-012-AUD); los permisos del rol Admin no se editan desde la app (regla 15).

## Endpoints (esbozo)

| Método | Ruta | Descripción | Quién puede ejecutarlo |
|---|---|---|---|
| POST | /api/auth/login | Iniciar sesión (cookie, inactividad 15 min; sesión única) | Cualquiera (usuario activo) |
| POST | /api/auth/logout | Cerrar sesión (invalida de inmediato) | Autenticado |
| POST | /api/me/change-password | Cambiar contraseña (obligatorio si es temporal) | Autenticado |
| POST | /api/users/{id}/reset-password | Resetear contraseña (temporal) de un usuario | Admin (no a sí mismo) |
| GET | /api/users | Listar/buscar/filtrar usuarios (paginado 25) | Admin, Editor (lectura) |
| POST | /api/users | Crear (o reactivar) usuario | Admin |
| GET | /api/users/{id} | Ver un usuario (sin contraseña) | Admin, Editor |
| PUT | /api/users/{id} | Editar datos de un usuario (no rol, no contraseña) | Admin |
| PATCH | /api/users/{id}/status | Cambiar estado activo/inactivo | Admin |
| DELETE | /api/users/{id} | Borrado lógico | Admin (no a sí mismo, no al último Admin) |
| GET | /api/me | Ver mi perfil | Autenticado |
| PUT | /api/me | Actualizar mi perfil (nombre, email, contraseña; no rol/estado) | Autenticado |
| GET | /api/permissions | Ver matriz de permisos | Admin, Editor |
| PUT | /api/permissions | Cambiar un permiso (solo Editor/Viewer, no Admin) | Admin |
| GET | /api/audit-log | Reporte del log de auditoría (filtros fecha/usuario) | Admin |

## Pantallas

### Tabla de usuarios
- Lista paginada (25/página), búsqueda por nombre/email (parcial, case-insensitive), filtros por rol y estado (combinables).
- Acciones por fila (editar/eliminar) solo visibles para Admin; Editor la ve en solo lectura; Viewer sin acceso (403).
- Estados: carga, vacío amigable ("no se encontraron usuarios"), error.

### Formulario de creación/edición
- Campos: nombre (+ segundo nombre opcional), apellido, email (@cidenet.com.co), contraseña + confirmación con indicador de fortaleza (solo al crear), selector de rol (solo al crear), toggle de estado (solo edición por Admin).
- Contraseña enmascarada con botón "ver mientras se presiona".
- Validación: mensaje por campo + toast; sin caracteres especiales; email único normalizado.

### Matriz de permisos
- Roles en columnas, recursos en filas, acciones C/R/U/D.
- Toggles habilitados solo para Admin sobre columnas Editor/Viewer; columna Admin deshabilitada; Editor en solo lectura; Viewer sin acceso.
- Guardado inmediato con confirmación visual.

### Confirmación de eliminación
- Modal con información del usuario (nombre, email, rol), advertencias (ej. último Admin), confirmación explícita, sin acción destructiva por default.

### Mi perfil
- Nombre/email/contraseña editables por el propio usuario; sin rol ni estado. Único flujo de autoedición para los 3 roles.

### Reporte de auditoría (solo Admin)
- Tabla del log con actor, usuario afectado, acción, fecha; filtros por rango de fechas y usuario; solo lectura.

## Criterios de aceptación (YAML)

Ver `specs/criterios/` — un YAML por historia (US-001 … US-007), con las categorías (escenarios_exito, validaciones_reglas, manejo_errores, requisitos_ux, casos_edge) y `validacion_smart` completa. Las reglas de los gaps de Completitud están reflejadas en los YAML de la historia afectada y en las historias `US-0XX-<AREA>.md`.

## Especificación ejecutable

Ver `features/*.feature` — escenarios Gherkin (camino feliz + negativos) que alimentan el TDD (`/test`).

## Cobertura (DQS-lite)

Ver `sessions/jduque/dqs-lite.md`. Resumen: cobertura sólida en las 10 áreas, con SEC y AUD como columnas vertebrales; todas las reglas 🔥 críticas con escenario negativo; sin gaps críticos abiertos. Observación: el login no se modeló como historia propia (se asume en las reglas de sesión).
