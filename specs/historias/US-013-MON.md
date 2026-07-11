# US-013-MON — Monitoreo de accesos fallidos y bloqueo temporal

**Como** administrador de seguridad del sistema
**Quiero** registrar y alertar sobre intentos de acceso/autorización fallidos, y bloquear cuentas ante abuso
**Para** detectar y frenar posibles ataques de fuerza bruta

## Origen

`origin: analisis_completitud` · Área: **MON** (Monitoreo)

## Clasificación

⚡ **Importante** — refuerza la seguridad del login; recomendable para el MVP dado que el módulo es de gobernanza.

## Criterios

- Se registran los intentos de login fallidos y las peticiones rechazadas por autorización (rol insuficiente), con marca de tiempo, usuario/IP y acción intentada.
- Umbral: **5 intentos fallidos en 5 minutos** para un mismo usuario/IP → se dispara una alerta (posible ataque).
- Al alcanzar el umbral, la cuenta se **bloquea temporalmente durante 15 minutos**; durante el bloqueo, aunque las credenciales sean correctas, el acceso se rechaza con un mensaje indicando el bloqueo temporal.
- Transcurridos los 15 minutos, la cuenta vuelve a permitir intentos de login.
