# EPIC-001 — Gestión de usuarios y roles

## Descripción

Crear, editar y eliminar cuentas de usuario, y asignarles roles (Admin, Editor, Viewer). Es la base de control de acceso del módulo: sin esto no hay separación de responsabilidades entre quién administra, quién edita y quién solo consulta.

## VUIFED

| Eje | Score | Nota |
|---|---|---|
| 💼 Valor de negocio | 10/10 | Crítico — obligatorio para la división de responsabilidades. |
| 👥 Usuarios | 8/10 | Amplio — Admin y Editor la usan a diario; Viewer ocasionalmente. |
| 🎯 Impacto | 10/10 | Máxima — mantener presentes y controlados los permisos de administrador y edición. |
| 🔧 Factibilidad técnica | 6/10 | Viable con incertidumbre — CRUD conocido, pero hashing de contraseñas y sesiones piden cuidado. |
| 📏 Esfuerzo estimable | 9/10 | Muy acotada — el CRUD y las reglas del brief están bien definidos. |
| 🔗 Dependencias | 9/10 | Autónoma — se puede construir y probar sola. |

**Suma:** 52/60 · **Promedio:** 8.7/10

## MVP

`mvp_included: true` — puntaje alto en todos los ejes; es el núcleo del módulo, confirmado por el participante.
