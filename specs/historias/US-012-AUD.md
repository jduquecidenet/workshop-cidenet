# US-012-AUD — Los roles son datos de referencia inmutables

**Como** sistema
**Quiero** que los 3 roles base no se puedan crear ni eliminar
**Para** proteger la integridad del modelo de acceso (datos de referencia fijos)

## Origen

`origin: analisis_completitud` · Área: **AUD** (Auditoría / integridad) · Fiel al brief

## Clasificación

🔥 **Crítico** — es una regla de integridad del brief; los roles son la base del control de acceso.

## Criterios

- El catálogo de roles es fijo: Admin, Editor, Viewer.
- El API rechaza cualquier petición que intente crear un rol nuevo o eliminar uno de los 3 existentes.
- Estas peticiones se validan igual que el resto: cookie de sesión válida, id de la petición que coincide con la sesión, y autorización por rol server-side (ver US-010-SEC).
