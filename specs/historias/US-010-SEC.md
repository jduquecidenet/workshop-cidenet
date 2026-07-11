# US-010-SEC — Autenticación por sesión y autorización server-side

**Como** sistema
**Quiero** exigir una sesión válida y validar el rol en el servidor para cada acción
**Para** que estar autenticado no baste: hay que estar autorizado, y la identidad no se pueda falsificar

## Origen

`origin: analisis_completitud` · Área: **SEC** (Seguridad / autorización)

## Clasificación

🔥 **Crítico** — es la base de toda la gobernanza del módulo; sin enforcement server-side, la matriz de permisos es decorativa.

## Criterios

### Autenticación (sesión)
- Toda petición al API debe venir con una cookie de sesión válida en el navegador.
- La sesión tiene un tiempo de vida de **15 minutos**; al expirar, la sesión deja de ser válida y el usuario debe autenticarse de nuevo.
- Un usuario inactivo no puede autenticarse ni continuar una sesión (ver US-008-USR).

### Autorización (rol)
- El API valida el rol del usuario en el servidor para cada acción que cambia datos; si el rol no permite la acción, la rechaza (403) aunque la sesión sea válida.
- La identidad para decidir el rol se toma de **la sesión autenticada Y del id enviado en la petición, que deben coincidir**. Si el id de la petición no corresponde al de la sesión, la petición se rechaza (evita que un rol suplante a otro poniendo un id ajeno).
- El enforcement es server-side: no depende de que la interfaz oculte botones (esos son solo una ayuda visual).
