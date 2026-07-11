# US-019-AUTH — Bootstrap del primer Admin

**Como** sistema
**Quiero** contar con un Admin inicial al arrancar vacío
**Para** resolver el problema del huevo y la gallina (solo un Admin crea usuarios)

## Origen

`origin: analisis_completitud` · Área: **SEC/AUTH** (Autenticación).

## Clasificación

🔥 **Crítico** — sin un primer Admin, nadie podría entrar nunca al sistema recién desplegado.

## Criterios

- Una migración/seed inicial crea un usuario Admin por defecto cuando la base arranca vacía.
- Ese Admin por defecto tiene credenciales iniciales conocidas solo para el arranque, y queda marcado para **cambio obligatorio de contraseña en el primer login** (ver US-017-AUTH).
- El seed es idempotente: no crea un segundo Admin por defecto si ya existe alguno.
- La contraseña inicial se almacena hasheada, nunca en texto plano.
