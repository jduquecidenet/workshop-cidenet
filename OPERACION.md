# Operación — Retención y respaldo

Notas de operación del módulo (Iteración 14 del PLAN, historias US-014-MNT y US-016-BCK).
Clasificadas 💡 en el discovery: son sobre todo infraestructura, complementan al MVP funcional.

## Retención de datos (US-014-MNT)

- **Usuarios borrados:** se conservan **indefinidamente** (borrado lógico, estado `Deleted`). La rutina de retención no los toca.
- **Logs de auditoría:** se purgan tras **12 meses** (`RetentionPolicy.AuditLogRetention = 365 días`).
- **Esquema:** versionado por **migraciones EF Core** (`src/Infrastructure/Persistence/Migrations`); cada cambio de estructura es una migración reproducible que se aplica al arrancar la API.

La rutina vive en `Application.Maintenance.RetentionService.PurgeExpiredAsync()` (registrada en DI).
Se invoca desde un **job programado** externo (cron, tarea del orquestador, etc.) — no hay un
temporizador dentro de la app a propósito, para mantener el proceso web sin estado de scheduling.
Ejemplo de disparador manual/programado (pseudo): resolver `RetentionService` en un scope y llamar
`PurgeExpiredAsync()`.

## Respaldo y recuperación (US-016-BCK)

Datos que no se pueden perder: cuentas de usuario, sus roles/estados y el log de auditoría.

### Backup (pg_dump)

```bash
# Backup en formato custom (comprimido, apto para pg_restore selectivo)
docker compose exec -T db pg_dump -U postgres -d workshop_cidenet -F c -f /tmp/backup.dump
docker compose cp db:/tmp/backup.dump ./backup-$(date +%F).dump   # copiar al host
```

Programar diariamente (ej. cron del host):

```
0 3 * * *  docker compose exec -T db pg_dump -U postgres -d workshop_cidenet -F c -f /tmp/backup.dump && docker compose cp db:/tmp/backup.dump /respaldos/workshop-$(date +\%F).dump
```

### Restauración (pg_restore)

```bash
docker compose cp ./backup-YYYY-MM-DD.dump db:/tmp/backup.dump
docker compose exec -T db psql -U postgres -c 'CREATE DATABASE workshop_cidenet_restore;'
docker compose exec -T db pg_restore -U postgres -d workshop_cidenet_restore /tmp/backup.dump
```

### Point-in-time recovery (producción)

Para recuperación a un punto exacto en el tiempo (más allá del backup diario), habilitar WAL
archiving en Postgres (`archive_mode=on`, `archive_command`) y restaurar con `recovery_target_time`.
Esto se configura a nivel de infraestructura/servicio gestionado (ej. RDS/Cloud SQL) fuera de este repo.

> Verificado en el entorno de `docker compose`: `pg_dump` genera el backup y `pg_restore` recrea
> las 7 tablas (`Users`, `Roles`, `Permissions`, `Sessions`, `AuditEntries`, `LoginThrottles`,
> `__EFMigrationsHistory`).
