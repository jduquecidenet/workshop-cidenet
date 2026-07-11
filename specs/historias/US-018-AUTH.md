# US-018-AUTH — Reseteo de contraseña por Admin

**Como** Admin
**Quiero** resetear la contraseña de un usuario
**Para** devolverle el acceso cuando la olvidó (sin integración de correo)

## Origen

`origin: analisis_completitud` · Área: **SEC/AUTH** (Autenticación).

## Clasificación

⚡ **Importante** — es el mecanismo de recuperación de acceso del módulo, dado que no hay correo.

## Criterios

- Desde la gestión de usuarios, un Admin puede asignar una contraseña temporal a un usuario.
- Tras el reseteo, el usuario queda marcado para **cambio obligatorio de contraseña en el próximo login** (ver US-017-AUTH).
- La contraseña temporal cumple las mismas reglas de fortaleza (mín. 8, "Seguro") y se almacena hasheada; nunca se muestra en respuestas del API.
- La acción de reseteo queda registrada en el log de auditoría (actor, usuario afectado, fecha).
- Un Admin no resetea su propia contraseña por esta vía: la cambia por su perfil (US-007).
- La operación se valida server-side (sesión + rol Admin, ver US-010-SEC).
