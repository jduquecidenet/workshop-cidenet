# Reporte DQS-lite — Discovery de jduque

Caso: **Módulo de administración de usuarios, roles y permisos** (Taller AI-First CIDENET).

## Cobertura por área del ciclo de vida

- **⚙️ CFG (Configuración)** — Explorada. Se fijaron parámetros concretos (contraseña ≥ 8 caracteres, 25 registros por página, dominio `@cidenet.com.co`) y se decidió conscientemente dejarlos fijos en código por ahora, no configurables. Queda claro que "hacerlos configurables" es una mejora futura, no un hueco.

- **👥 USR (Usuarios / acceso)** — Explorada a fondo, con dos gaps 🔥 críticos resueltos: el corte inmediato de sesión al desactivar un usuario, y la extensión de la protección del "último Admin" también a la inactivación (no solo a la eliminación). El ciclo activo/inactivo/borrado quedó bien delimitado.

- **🔒 SEC (Seguridad / autorización)** — Área más trabajada. Gaps 🔥 resueltos: la contraseña/hash nunca se expone y se almacena hasheada; autenticación por cookie de sesión con TTL de 15 minutos; autorización server-side por rol; e identidad validada contra sesión + id de la petición (protección contra suplantación). El enforcement quedó explícitamente en el backend, no solo en la UI.

- **🗃️ AUD (Auditoría / integridad)** — Explorada a fondo. Normalización de email (trim + minúsculas) con unicidad case-insensitive; borrado lógico con reactivación al recrear un email borrado; log/historial inmutable de cambios; y roles como datos de referencia fijos (fiel al brief, tras que el participante lo reconsiderara). Es, junto a SEC, la columna vertebral de la spec.

- **📈 MON (Monitoreo)** — Explorada. Registro de accesos fallidos + alerta + bloqueo temporal de 15 min tras 5 fallos en 5 min. Umbral y ventana quedaron medibles.

- **🔗 INT (Integraciones)** — Explorada y cerrada conscientemente: sin integraciones externas por ahora (ni correo ni SSO). No es un hueco, es una decisión de alcance.

- **🔧 MNT (Mantenimiento)** — Explorada (💡). Retención: usuarios borrados se conservan siempre; logs se purgan a 12 meses; esquema versionado por migraciones.

- **📊 RPT (Reportes)** — Explorada. El participante movió al MVP un reporte mínimo: consulta del log de auditoría, solo para Admin. El resto de reportes sigue fuera de alcance, como se decidió en Épicas.

- **💾 BCK (Backup)** — Explorada (💡). Backups periódicos + restauración a punto en el tiempo; datos críticos identificados (usuarios, roles/estados, log).

- **🧪 TST (Testing)** — Explorada. Se acordó que cada regla crítica tendría su escenario negativo además del camino feliz, y esa decisión guio la generación de Gherkin.

## Balance camino-feliz / camino-negativo

Bueno. Casi todas las historias tienen escenarios negativos que violan la regla a propósito: dominio inválido, email duplicado (incluyendo variantes de mayúsculas), contraseñas que no coinciden o débiles, creación sin rol, acceso de Viewer bloqueado (403), Editor intentando acciones de Admin por API, id de petición que no coincide con la sesión, intento de modificar permisos de Admin, intento de crear/eliminar roles, y bloqueo por intentos fallidos. Las reglas 🔥 críticas quedan todas con su contraparte negativa.

## Huecos / observaciones

- **Login/autenticación:** ✅ resuelto tras el cierre inicial. Se formalizó como historias propias (US-017-AUTH login, US-018-AUTH reseteo por Admin, US-019-AUTH bootstrap del primer Admin), cubriendo además: expiración por inactividad (15 min), sesión única, logout inmediato, mensaje genérico ante credenciales inválidas, cambio de contraseña forzado para credenciales temporales, y recuperación de contraseña sin correo (reseteo por Admin). Todos con sus escenarios negativos.
- **MNT y BCK** quedaron como escenarios de documentación (💡): probablemente se validen a nivel de infraestructura más que de código de aplicación. No bloquean el MVP funcional.
- Nada crítico quedó sin resolver: no hay gaps 🔥 abiertos.

_El objetivo era una cobertura sólida por área, no alcanzar un número; la sensación general es de una spec robusta en las áreas que importan para un módulo de gobernanza (SEC + AUD)._
