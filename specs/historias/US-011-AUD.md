# US-011-AUD — Historial / log de cambios sobre usuarios

**Como** Admin (auditor)
**Quiero** que los cambios sobre los usuarios queden registrados en un log/historial
**Para** poder auditar quién hizo qué y cuándo, incluso sobre usuarios borrados

## Origen

`origin: analisis_completitud` · Área: **AUD** (Auditoría / integridad)

## Clasificación

⚡ **Importante** — la trazabilidad es parte del objetivo de gobernanza del módulo; el propio participante la introdujo al definir el borrado lógico.

## Criterios

- Cada usuario tiene un estado que incluye al menos: activo, inactivo y **borrado** (borrado lógico; los usuarios borrados no aparecen en la tabla de gestión).
- Las siguientes acciones quedan registradas en el log/historial de la tabla de usuarios, con actor, usuario afectado y marca de tiempo:
  - Creación de un usuario.
  - Edición de datos.
  - Cambio de estado (activo ↔ inactivo, y borrado).
  - Reactivación de un usuario previamente borrado (ver US-001).
- El registro histórico no se puede alterar ni borrar desde la aplicación (solo se agrega).
