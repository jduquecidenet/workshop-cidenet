# US-015-RPT — Reporte del log de auditoría

**Como** Admin
**Quiero** consultar el log de auditoría de cambios sobre usuarios
**Para** revisar quién hizo qué y cuándo

## Origen

`origin: analisis_completitud` · Área: **RPT** (Reportes)

## Clasificación

⚡ **Importante** — reporte mínimo incorporado al MVP (el participante lo movió al alcance). Depende de US-011-AUD.

## Criterios

- Solo Admin puede acceder a este reporte (`reports` → lectura; Editor/Viewer no ven el log de auditoría de usuarios).
- Muestra las entradas del log de auditoría (US-011-AUD): actor, usuario afectado, acción (creación, edición, cambio de estado, borrado, reactivación) y marca de tiempo.
- Permite filtrar al menos por rango de fechas y por usuario afectado.
- Es de solo lectura: no se pueden editar ni borrar entradas del log desde el reporte.
- El acceso se valida server-side igual que el resto (sesión + id que coincide + autorización por rol, ver US-010-SEC).
