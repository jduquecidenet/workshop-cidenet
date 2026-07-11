# US-008-USR — Corte de acceso al desactivar un usuario

**Como** sistema (por decisión del Admin)
**Quiero** invalidar el acceso de un usuario en el momento en que se marca como inactivo
**Para** garantizar que un usuario desactivado no pueda seguir operando

## Origen

`origin: analisis_completitud` · Área: **USR** (Usuarios / acceso)

## Clasificación

🔥 **Crítico** — es una regla de seguridad/acceso: sin esto, desactivar a alguien no tendría efecto real mientras tuviera una sesión viva.

## Criterio

- Cuando un Admin marca a un usuario como inactivo, su sesión abierta deja de ser válida en su siguiente acción: el sistema rechaza la petición (ej. 401/redirige a login) en lugar de permitir seguir operando.
- Refuerza la regla del brief "un usuario inactivo no puede autenticarse": tampoco puede continuar una sesión previa.
