# PLAN — Módulo de administración de usuarios, roles y permisos

> Generado por `/plan` a partir de `specs/SPEC.md` y `features/*.feature`. Iteraciones pequeñas y verificables; cada una termina en un commit con tests en verde (el hook de pre-commit lo exige). Backend primero (modelo → reglas → endpoints), frontend después.
>
> **Cobertura verificada:** todas las historias del SPEC (US-001…US-019) tienen escenarios Gherkin. No hay historias huérfanas.

---

## Iteración 1 — Infraestructura y arranque

**Entregable:** Stack levantado con `docker compose` (Postgres + API .NET + frontend React) y endpoint de salud.
**Done-when:** `docker compose up --build` levanta db+api+frontend; `GET http://localhost:5000/health` responde `{"status":"ok"}` y `http://localhost:5173` carga.

---

## Iteración 2 — Modelo de dominio y esquema base ✅

**Entregable:** Entidades `User` (con estados activo/inactivo/borrado, rol, email, hash de contraseña, flag de cambio de contraseña pendiente), `Role` (catálogo fijo Admin/Editor/Viewer), `Permission` (por rol/recurso/acción). Primera migración que crea el esquema. Seed idempotente del primer Admin (US-019-AUTH).
**Done-when:** la migración aplica sobre la base vacía; los 3 roles y la matriz base existen; el seed crea un único Admin por defecto con cambio de contraseña pendiente; tests de US-019 (seed crea Admin / seed idempotente) en verde.

**✅ Verificado:** migración `InitialCreate` aplicada en Postgres (tablas `Users`/`Roles`/`Permissions`); 3 roles + 12 permisos base sembrados; Admin `admin@cidenet.com.co` (Active, MustChangePassword=true); `dotnet test` 5/5 verde. _Nota: el log de auditoría se traslada a la Iteración 9 (donde entran US-011/US-012), para no adelantar modelo sin sus reglas._

---

## Iteración 3 — Hashing y creación de usuario (reglas de negocio) ✅

**Entregable:** Servicio de creación de usuario con todas sus validaciones: email único normalizado (trim + minúsculas, case-insensitive), dominio `@cidenet.com.co`, contraseña mín. 8 + fortaleza "Seguro" hasheada, rol obligatorio, sin caracteres especiales, y reactivación de un email en estado "borrado".
**Done-when:** tests de US-001 en verde (camino feliz + negativos: dominio, duplicado activo/inactivo, sin rol, contraseñas no coinciden, reglas de contraseña, reactivación de borrado, unicidad case-insensitive) y US-009-SEC (hash almacenado, nunca en respuesta).

**✅ Verificado:** `CreateUserService` (capa de aplicación) con reglas del dominio (`PasswordPolicy`, `EmailRules`, `NameRules`); `UserDto` sin contraseña; `dotnet test` 21/21 verde. Cableada la infra real (BCrypt hasher + repos EF + DI) y el seed del Admin ahora usa hash BCrypt. Migración `AddUserNames` aplicada. _El endpoint HTTP `POST /api/users` se implementa en la Iteración 6 (junto al listado/edición), tras la autorización server-side (It. 5)._

---

## Iteración 4 — Autenticación: login, sesión y logout ✅

**Entregable:** Servicios de autenticación, sesión y cambio de contraseña. Sesión por token con expiración por inactividad (15 min, renovación deslizante), sesión única (nuevo login invalida la anterior), mensaje genérico ante error, corte de acceso para inactivo/borrado, cambio de contraseña forzado para credenciales temporales.
**Done-when:** tests de US-017-AUTH (login ok, credenciales inválidas con mensaje genérico, inactivo/borrado sin acceso, expiración por inactividad, sesión única, cambio forzado y su no-bypass, logout) y US-008-USR (usuario inactivo no autentica) en verde.

**✅ Verificado:** `AuthService` / `SessionService` / `ChangePasswordService` (capa aplicación) con `IClock` (tiempo determinista) e `ISessionRepository`; entidad `Session` con inactividad de 15 min; `dotnet test` 38/38 verde. Infra: `EfSessionRepository`, `SystemClock`, DI, migración `AddSessions` (tabla `Sessions`, índice único de token). _El binding HTTP (endpoints `/api/auth/login` · `/logout` · `/api/me/change-password` con cookie de sesión y el middleware que la valida + gate de cambio-forzado) se implementa en la Iteración 5 junto a la autorización server-side (US-010-SEC), con tests de integración WebApplicationFactory._

---

## Iteración 5 — Autenticación HTTP y autorización server-side ✅

**Entregable:** Middleware de sesión (cookie), gate de cambio de contraseña obligatorio, endpoints de auth (login/logout/change-password/me) y el servicio de autorización por permiso basado en la matriz. Identidad tomada de la cookie de sesión; rechazo 403/401 server-side independiente de la UI.
**Done-when:** tests de US-010-SEC en verde (petición sin sesión rechazada, sesión expirada rechazada, Editor haciendo acción de Admin → 403, id que no coincide con la sesión → rechazo).

**✅ Verificado:** `dotnet test` 53/53 verde (incluye 9 tests de integración WebApplicationFactory). Implementado: `SessionAuthenticationMiddleware` (valida cookie `sid`, expiración por inactividad), `ForcedPasswordChangeMiddleware` (gate US-017), endpoints `POST /api/auth/login` · `POST /api/auth/logout` · `GET /api/me` · `POST /api/me/change-password`, `ICurrentUser`, `EfPermissionService` (autorización por rol/recurso/acción según la matriz). Verificado end-to-end contra Docker (401 sin sesión, 200 login, 403 gate, 204 cambio, 200 tras cambio). Enums serializados como texto.

**Cobertura de US-010:** "petición sin sesión" y "sesión expirada" → tests HTTP aquí. "Autorización por rol" (Editor acción de Admin → 403) → cubierta a nivel de servicio (`PermissionServiceTests` sobre la matriz); su ejercicio HTTP completo (403 en un endpoint real) llega con los endpoints de usuarios: listado/creación (It. 6) y borrado + coincidencia de id de la petición con la sesión (It. 7).

---

## Iteración 6 — Listar/buscar usuarios y edición ✅

**Entregable:** `GET /api/users` (paginado 25, búsqueda parcial case-insensitive, filtros combinables de rol y estado, visibilidad por rol) y `PUT /api/users/{id}` (edición sin rol ni contraseña, unicidad de email excluyendo el propio registro, 403 para Editor/Viewer).
**Done-when:** tests de US-002 (paginación, búsqueda, filtros combinados, estado vacío, página inexistente, Editor solo lectura, Viewer 403) y US-003 (editar, rol no editable, email duplicado, usuario eliminado en paralelo) en verde.

**✅ Verificado:** `dotnet test` 64/64 verde (10 tests de integración nuevos). `ListUsersService` (paginado 25, búsqueda CI, filtros combinables) + `EditUserService` (nombres/email, rol inmutable, unicidad excluyendo el propio, 404 si no existe); `EfUserRepository.SearchAsync`; endpoints `GET /api/users` y `PUT /api/users/{id}` con autorización server-side real (`EndpointAuthorization`): **Viewer→403 al listar, Editor→403 al editar** (cierra la parte HTTP de US-010). Verificado end-to-end contra Docker. _La "coincidencia de id petición↔sesión" se ejercita en la It. 7 (borrado / acciones sobre el propio usuario)._

---

## Iteración 7 — Estados de cuenta y eliminación (borrado lógico) ✅

**Entregable:** `PATCH /api/users/{id}/status` y `DELETE /api/users/{id}` con borrado lógico; protección del último Admin (no eliminar ni inactivar), no auto-eliminación, corte de sesión al desactivar, idempotencia ante doble submit. **Además** se completó `POST /api/users` (crear), que había quedado sin exponer.
**Done-when:** tests de US-004 (borrado lógico, último Admin bloqueado, no auto-eliminación, doble submit) y la parte de US-003/US-008-USR sobre inactivar al último Admin y corte de sesión inmediato, en verde.

**✅ Verificado:** `dotnet test` 74/74 verde. `ChangeUserStatusService` (protege al último Admin activo, corta sesión al inactivar — US-008) y `DeleteUserService` (borrado lógico, no auto-eliminación, no último Admin, idempotente); `User.Activate`, `IUserRepository.CountActiveAdminsAsync`; `BusinessRuleException`→409. Endpoints `POST /api/users`, `PATCH /api/users/{id}/status`, `DELETE /api/users/{id}` con autorización (Editor→403). Verificado end-to-end contra Docker (crear 201 · eliminar 204 · auto-eliminación 409 · corte de sesión al inactivar). **Nota:** el endpoint `POST /api/users` (US-001) se había diferido y quedado pendiente en la It. 6; aquí se completó — con esto la CRUD de usuarios por HTTP está entera (crear/listar/editar/estado/borrar). US-010 id↔sesión: la identidad del actor se toma de la sesión (no de un id del cliente), y se ejercita en la regla de no-auto-eliminación.

---

## Iteración 8 — Perfil propio y reseteo de contraseña por Admin ✅

**Entregable:** `GET/PUT /api/me` (autoedición unificada para los 3 roles, sin rol ni estado) y `POST /api/users/{id}/reset-password` (temporal + cambio obligatorio, no a sí mismo, fortaleza válida, registro en log).
**Done-when:** tests de US-007 (editar propio perfil, cambiar contraseña, no cambiar rol/estado, email duplicado) y US-018-AUTH (reseteo por Admin, fortaleza, no a sí mismo) en verde.

**✅ Verificado:** `dotnet test` 82/82 verde. `PUT /api/me` (autoedición reutilizando `EditUserService` con el id de la sesión, sin requerir permiso de matriz; el rol/estado no son editables por diseño del comando). `ResetPasswordService` + `POST /api/users/{id}/reset-password`: contraseña temporal con `MustChangePassword=true`, no aplica a la propia cuenta (409), valida fortaleza (400), corta la sesión del usuario. `User.ResetPassword`. Verificado end-to-end contra Docker (perfil 200 · reset 204 · login con temporal → mustChangePassword true). _El registro en el log de auditoría del reseteo se añade en la It. 9 (cuando entra US-011-AUD)._

---

## Iteración 9 — Matriz de permisos (ver y editar) con auditoría ✅

**Entregable:** `GET /api/permissions` y `PUT /api/permissions`; columna Admin no editable (UI + backend), solo Editor/Viewer editables, dejar rol sin permisos permitido, roles inmutables (US-012-AUD), y log inmutable de cambios sobre usuarios (US-011-AUD).
**Done-when:** tests de US-005 (ver por rol, Viewer 403), US-006 (editar permiso, columna Admin bloqueada UI y backend, rol sin permisos válido), US-011-AUD (log de cada acción, log inmutable) y US-012-AUD (no crear/eliminar roles) en verde.

**✅ Verificado:** `dotnet test` 93/93 verde. `PermissionMatrixService` (ver matriz; editar rechazando la columna Admin→409) + `Permission.Set`; `EfPermissionRepository`. Endpoints `GET/PUT /api/permissions` (Viewer→403, Editor no edita→403) y `GET /api/roles` (read-only; POST/DELETE roles no existen → rechazados). Log de auditoría (`AuditEntry` append-only, `IAuditLog`/`EfAuditLog`) registrado en los endpoints de usuarios (crear/editar/estado/borrar/reset) y de permisos; migración `AddAuditEntries`. Verificado end-to-end contra Docker (matriz 12 filas · Admin no editable 409 · Editor editable 204 · roles read-only · auditoría persistida). _El reporte de auditoría legible (US-015) es la It. 10; el log ya se está escribiendo._

---

## Iteración 10 — Monitoreo, bloqueo y reporte de auditoría ✅

**Entregable:** Registro de accesos/autorizaciones fallidos; alerta + bloqueo temporal (5 fallos/5 min → 15 min); reporte `GET /api/audit-log` solo Admin con filtros por fecha y usuario.
**Done-when:** tests de US-013-MON (registro, bloqueo tras umbral, acceso negado durante bloqueo, rehabilitación) y US-015-RPT (Admin ve reporte, filtros, Editor/Viewer 403) en verde.

**✅ Verificado:** `dotnet test` 104/104 verde. `LoginThrottle` + `LoginThrottlePolicy` (5 fallos/5 min → bloqueo 15 min, ventana deslizante) + `LoginThrottleService`, integrado en `AuthService` (login bloqueado → 429 aunque la clave sea correcta; se reinicia al autenticar). Reporte: `IAuditQuery`/`EfAuditQuery` + `AuditReportService` + `GET /api/audit-log` **solo Admin** (Editor/Viewer→403, sin sesión→401), con filtros from/to/targetUserId. Migración `AddLoginThrottles`. Verificado end-to-end contra Docker (5 fallos → 429 durante bloqueo · reporte 200). _La "alerta" se materializa como el bloqueo observable + los intentos registrados; no hay notificación externa (INT: sin correo)._

**🎉 Con esta iteración, el backend del MVP está completo** (auth + CRUD de usuarios + matriz de permisos + auditoría + monitoreo). Siguen las iteraciones de frontend (11-13) y operación (14, 💡).

---

## Iteración 11 — Frontend: login y shell autenticado ✅

**Entregable:** Pantalla de login (mensaje genérico, cambio forzado de contraseña temporal), manejo de sesión/expiración y logout, layout base con navegación según rol.
**Done-when:** tests de componente (Vitest) del login y del flujo de cambio forzado pasando; login real contra el API funciona end-to-end.

**✅ Verificado:** `npm test` 6/6 verde + `npm run build` OK. Cliente API (`login`/`logout`/`changePassword`/`fetchSession`, `credentials: include`, `ApiError`), `AuthProvider`/`useAuth` (estados loading/anonymous/mustChange/authenticated), `LoginPage` (mensaje genérico), `ChangePasswordPage` (cambio forzado), `AppShell` (navegación por rol + cerrar sesión). Proxy de Vite (`/api` + `/health` → API) para que la cookie sea same-origin; `docker-compose` pasa `VITE_API_TARGET=http://api:8080`. Verificado end-to-end contra Docker: login vía proxy (5173) setea cookie y `/api/me` responde 200. _Las pantallas de gestión (tabla, formularios, matriz, reportes) se construyen en las Its. 12-13._

---

## Iteración 12 — Frontend: tabla de usuarios y formulario crear/editar ✅

**Entregable:** Tabla paginada con búsqueda/filtros y acciones por rol; formulario de creación/edición con validaciones visibles, contraseña enmascarada con "ver mientras se presiona", indicador de fortaleza, confirmación; modal de confirmación de eliminación con advertencias.
**Done-when:** tests de componente de la tabla (paginación, filtros, visibilidad por rol) y del formulario (validaciones, toasts) en verde; CRUD funciona contra el API.

**✅ Verificado:** `npm test` 12/12 verde + `npm run build` OK. Cliente API extendido (`listUsers`/`createUser`/`updateUser`/`deleteUser`/`changeUserStatus`/`listRoles`). `UsersPage` (tabla, búsqueda, filtros rol/estado, paginación, acciones por rol — Admin gestiona, Editor solo lectura), `UserFormModal` (crear/editar; contraseña con ver-mientras-se-presiona + indicador de fortaleza + confirmación + selector de rol solo al crear; errores del API), `DeleteUserModal` (confirmación explícita con datos y mensaje de regla, ej. último Admin). Conectada al `AppShell`. Verificado end-to-end contra Docker (tabla consume `GET /api/users` vía proxy con sesión → 200).

---

## Iteración 13 — Frontend: matriz de permisos, mi perfil y reporte de auditoría ✅

**Entregable:** Matriz de permisos con toggles (columna Admin deshabilitada, Editor solo lectura); pantalla "Mi perfil"; reporte de auditoría con filtros (solo Admin).
**Done-when:** tests de componente de la matriz (toggles según rol), perfil y reporte en verde; pantallas funcionan contra el API.

**✅ Verificado:** `npm test` 21/21 verde + `npm run build` OK. Cliente API extendido (`getPermissions`/`updatePermission`/`updateOwnProfile`/`getAuditLog`). `PermissionsPage` (matriz de toggles; Admin edita salvo columna Admin deshabilitada; Editor solo lectura), `ProfilePage` (editar nombres/email + cambiar contraseña; sin rol/estado editables), `AuditLogPage` (tabla + estado vacío). `AppShell` con navegación por rol (Usuarios/Permisos/Mi perfil/Reportes) y cierre de sesión. Verificado end-to-end contra Docker (permisos, audit-log y perfil vía proxy → 200). **🎉 Frontend del MVP completo.**

---

## Iteración 14 — Operación: retención y backups (💡) ✅

**Entregable:** Rutina de retención (usuarios borrados se conservan; logs se purgan a 12 meses) y configuración de backups periódicos + restauración a punto en el tiempo.
**Done-when:** tests de US-014-MNT (borrados se conservan, logs viejos se purgan) en verde; backup/restore documentado y verificado en el entorno de `docker compose`.

**✅ Verificado:** `dotnet test` 106/106 verde. `RetentionService.PurgeExpiredAsync` + `RetentionPolicy` (12 meses) + `EfMaintenanceRepository`: purga logs > 12 meses y conserva usuarios borrados (tests con reloj determinista). Documentación en `OPERACION.md` (retención, backup con `pg_dump`, restauración con `pg_restore`, nota de point-in-time con WAL). Verificado en `docker compose`: `pg_dump` genera el backup y `pg_restore` recrea las 7 tablas. La rutina se dispara desde un job programado externo (sin temporizador dentro de la app, a propósito).

<!--
- Iteraciones 2-10: backend (modelo → reglas → endpoints). 11-13: frontend (login primero por ser la puerta de entrada, luego la pantalla más central: usuarios).
- La 14 es en gran parte infra/operación (clasificada 💡 en el discovery); puede recortarse si el tiempo del taller aprieta.
- No avanzar de iteración sin el Done-when anterior cumplido y commiteado.
-->
