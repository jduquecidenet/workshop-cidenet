# US-014-MNT — Retención y limpieza de datos

**Como** responsable de mantenimiento del sistema
**Quiero** una política clara de retención de datos
**Para** que la base no crezca sin control conservando lo que sí importa

## Origen

`origin: analisis_completitud` · Área: **MNT** (Mantenimiento)

## Clasificación

💡 **Mejora** — no bloquea el MVP funcional, pero conviene dejarlo especificado.

## Criterios

- Los usuarios en estado "borrado" se conservan indefinidamente (no se purgan), para preservar historial y permitir reactivación.
- Los registros de log (auditoría de cambios e intentos de acceso fallidos) se purgan tras un periodo de retención de **12 meses**.
- El esquema de base de datos se versiona mediante migraciones (cada cambio de estructura es una migración reproducible), de modo que las actualizaciones de estructura queden trazadas.
