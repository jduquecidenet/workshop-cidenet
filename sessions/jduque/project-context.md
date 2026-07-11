# Contexto del proyecto — jduque

> Esqueleto inicial a partir del caso aportado. Solo contexto explícito en el brief — las reglas de negocio y edge cases se descubren en las fases siguientes (no se pre-llenan aquí).

## Nombre del caso

Módulo de administración de usuarios, roles y permisos — Taller AI-First CIDENET.

## Contexto en 1-2 frases

Una empresa necesita un módulo de administración de usuarios para su plataforma interna: crear cuentas, asignar roles con permisos específicos, y controlar quién puede hacer qué dentro del sistema (componente de seguridad y gobernanza).

## Actores / roles que menciona el caso

- **Admin** — administrador del sistema, acceso total (gestiona usuarios, roles y permisos).
- **Editor** — colaborador con permisos de escritura, crea/edita contenido, ve usuarios pero no los gestiona.
- **Viewer** — usuario de solo lectura, solo consulta, puede modificar su propio perfil.

## Recursos mencionados

users, roles, permissions, reports — cada uno con acciones C/R/U/D.

## Procesos principales (explícitos en el brief)

- Gestión de usuarios (crear, editar, eliminar, listar/buscar/filtrar).
- Asignación de roles.
- Configuración de permisos por rol (matriz de permisos).
- Reportes e informes del sistema.

## Pantallas mencionadas

Tabla de usuarios, formulario de creación/edición, matriz de permisos, confirmación de eliminación.

## Integraciones

No se mencionan integraciones externas en el brief.
