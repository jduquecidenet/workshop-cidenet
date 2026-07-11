# US-009-SEC — La contraseña nunca se expone

**Como** sistema
**Quiero** que la contraseña (y su hash) nunca aparezca en ninguna respuesta del API
**Para** evitar filtrar credenciales, incluso cifradas

## Origen

`origin: analisis_completitud` · Área: **SEC** (Seguridad / autorización)

## Clasificación

🔥 **Crítico** — filtrar el hash de contraseña es una brecha de seguridad directa.

## Criterio

- Ninguna respuesta del API (listar, obtener, editar, perfil propio) incluye el campo de contraseña ni su hash, para ningún rol.
- La contraseña solo viaja del cliente al servidor al crear (US-001) o al cambiarla (US-007), nunca de vuelta.
- Se almacena hasheada (nunca en texto plano) con un algoritmo de hashing de contraseñas adecuado (ej. bcrypt/argon2).
