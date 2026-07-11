# EPIC-002 — Permisos y reportes

## Descripción

Matriz de permisos configurable por rol (activar/desactivar permisos individuales sobre cada recurso) y reportes e informes del sistema.

## VUIFED

| Eje | Score | Nota |
|---|---|---|
| 💼 Valor de negocio | 5/10 | Medio — plus de configurabilidad, no indispensable para el objetivo central. |
| 👥 Usuarios | 5/10 | Moderado — solo Admin controla permisos y genera reportes. |
| 🎯 Impacto | 5/10 | Media — aporta trazabilidad y ajuste fino, complementaria a EPIC-001. |
| 🔧 Factibilidad técnica | 9/10 | Muy viable — matriz de toggles sobre tabla de permisos, patrón conocido. |
| 📏 Esfuerzo estimable | 6/10 | Razonablemente acotada — la matriz es clara, "reportes del sistema" es vago. |
| 🔗 Dependencias | 4/10 | Dependiente — necesita que EPIC-001 (usuarios y roles) exista primero. |

**Suma:** 34/60 · **Promedio:** 5.7/10

## MVP

`mvp_included: partial` — solo la parte de **permisos** (matriz por rol) entra al MVP. Los **reportes del sistema** quedan fuera por ahora: el brief no los define con suficiente detalle (qué reportan, con qué datos) para estimarlos con confianza.
