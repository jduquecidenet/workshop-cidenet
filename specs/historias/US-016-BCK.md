# US-016-BCK — Estrategia de backup y recuperación

**Como** responsable de operación del sistema
**Quiero** backups periódicos de la base con restauración a un punto en el tiempo
**Para** no perder cuentas, roles/estados ni el log de auditoría ante un fallo

## Origen

`origin: analisis_completitud` · Área: **BCK** (Backup)

## Clasificación

💡 **Mejora** — es una preocupación de operación/infra; se especifica aunque probablemente exceda el código del MVP del taller.

## Criterios

- Se realizan backups automáticos periódicos de la base de datos (ej. diarios).
- Debe ser posible restaurar la base a un punto en el tiempo (point-in-time recovery).
- Datos que no se pueden perder bajo ninguna circunstancia: cuentas de usuario, sus roles y estados, y el log de auditoría (US-011-AUD).
