<p align="center">
  <img src="assets/banner.png" alt="Gestor de Proyectos API (ASP.NET Core & Repository Pattern)" width="100%" />
</p>

# Gestor de Proyectos API (ASP.NET Core & Repository Pattern)

Backend en **C# / ASP.NET Core** organizado por capas aplicando el patrón **Repository**, paginación con metadatos (`PagedList`, `MetaData`), modelos auditables (`AuditBaseModel`) y migraciones de Entity Framework Core.

## Estructura del proyecto

```text
csharp-project-manager-api/
├── assets/banner.png
├── database/               # Scripts SQL auxiliares
└── src/
    ├── App/                # Program, Startup, DbContext y AutoMapper Profiles
    ├── Controllers/        # Controladores REST (cuentas, clientes, transacciones)
    ├── Interfaces/         # Contratos genéricos y por entidad
    ├── Migrations/         # Migraciones Entity Framework Core
    ├── Models/             # Entidades, respuestas, DTOs y paginación
    └── Repositories/       # Implementaciones de repositorio y RepositoryManager
```

---

*Proyecto individual de [Luis Daniel Méndez Sosa](https://linkedin.com/in/ldmsboy) · Ingeniero en Ciberseguridad (INTEC).*
