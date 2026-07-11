# US-017-AUTH — Iniciar sesión (login)

**Como** usuario registrado y activo
**Quiero** iniciar sesión con mi email y contraseña
**Para** acceder al sistema según los permisos de mi rol

## Origen

`origin: analisis_completitud` · Área: **SEC/AUTH** (Autenticación) — historia surgida de la observación DQS-lite (el login estaba implícito).

## Clasificación

🔥 **Crítico** — es la puerta de entrada del módulo; sin login no hay sesión ni control de acceso.

## Criterios

### Login
- El usuario ingresa email + contraseña; si las credenciales son correctas y el usuario está activo, se crea una sesión (cookie, expiración por inactividad de 15 min — ver US-010-SEC).
- Un usuario inactivo o borrado no puede iniciar sesión (ver US-008-USR).
- La contraseña se compara contra el hash almacenado, nunca en texto plano (ver US-009-SEC).
- Ante credenciales inválidas se muestra un mensaje **genérico** ("email o contraseña incorrectos"), sin revelar cuál falló ni si el email existe.
- Aplica el bloqueo por intentos fallidos (5 en 5 min → bloqueo 15 min — ver US-013-MON).
- Cada intento (exitoso o fallido) se registra en el log/monitoreo.

### Expiración de sesión
- La sesión expira por **inactividad**: se renueva con cada acción del usuario, y solo caduca tras 15 minutos sin actividad.

### Sesión única
- Un usuario tiene **una sola sesión activa** a la vez: iniciar sesión en un dispositivo/navegador nuevo invalida (cierra) la sesión anterior.

### Logout
- Existe un botón de cierre de sesión que **invalida la sesión de inmediato** y redirige a la pantalla de login.

### Cambio de contraseña forzado
- Un usuario con contraseña temporal (por reseteo de Admin o por seed inicial) debe **cambiarla obligatoriamente** en su primer inicio de sesión antes de poder usar el sistema.

## Historias relacionadas creadas junto a esta

- **US-018-AUTH** — Reseteo de contraseña por Admin.
- **US-019-AUTH** — Bootstrap del primer Admin (seed inicial).
