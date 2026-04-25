# Plataforma de Créditos - Gestión de Solicitudes y Evaluación

## Descripción
Plataforma web interna para gestionar solicitudes de crédito de clientes. Permite registrar solicitudes, que serán evaluadas por analistas de riesgo bajo reglas básicas de negocio.

## Stack Tecnológico
- **Framework:** ASP.NET Core MVC (.NET 8)
- **Autenticación:** Identity
- **ORM:** Entity Framework Core con SQLite
- **Sesiones/Cache:** Redis (configurable)
- **Despliegue:** Render.com

## Requisitos Previos
- .NET 8 SDK
- Visual Studio 2022 o VS Code
- Git

## Pasos para Ejecutar Localmente

### 1. Clonar el repositorio
```bash
git clone <url-del-repositorio>
cd PlataformaCreditos
```

### 2. Restaurar paquetes
```bash
dotnet restore
```

### 3. Ejecutar la aplicación
```bash
dotnet run
```

### 4. Acceder a la aplicación
Navegar a `https://localhost:7000` (o el puerto que indique la consola)

## Configuración de Base de Datos

### Migraciones
La base de datos se crea automáticamente al iniciar la aplicación. Para crear migraciones manualmente:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Datos Iniciales (Seed)
El sistema crea automáticamente:
- 1 usuario con rol **Analista**: `analista@plataforma.com` / `Analista123!`
- 1 usuario **Cliente**: `cliente@plataforma.com` / `Cliente123!`
- 2 Clientes con solicitudes de ejemplo

## Variables de Entorno

### Desarrollo Local (appsettings.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "DataSource=app.db;Cache=Shared",
    "Redis": ""
  }
}
```

### Producción (Render.com)
```
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://0.0.0.0:${PORT}
ConnectionStrings__DefaultConnection=<cadena-sqlite-o-postgres>
Redis__ConnectionString=<url-redis>
```

## Modelos de Datos

### Cliente
- `Id`: Identificador único
- `UsuarioId`: FK a IdentityUser
- `IngresosMensuales`: decimal (debe ser > 0)
- `Activo`: bool

### SolicitudCredito
- `Id`: Identificador único
- `ClienteId`: FK a Cliente
- `MontoSolicitado`: decimal (debe ser > 0)
- `FechaSolicitud`: DateTime
- `Estado`: Pendiente | Aprobado | Rechazado
- `MotivoRechazo`: string (opcional)

## Reglas de Negocio

1. **Un cliente solo puede tener una solicitud Pendiente** a la vez
2. **No se puede aprobar** si el monto excede 5 veces los ingresos mensuales
3. **El monto solicitado** no puede superar 10 veces los ingresos mensuales

## Roles

- **Usuario**: Puede registrar y ver sus solicitudes
- **Analista**: Puede aprobar/rechazar solicitudes pendientes

## Estructura de Ramas

| Rama | Descripción |
|------|-------------|
| `feature/bootstrap-dominio` | Bootstrap + Modelo de datos |
| `feature/catalogo-solicitudes` | Catálogo de solicitudes y filtros |
| `feature/solicitudes` | Registro y validaciones de solicitud |
| `feature/sesion-redis` | Sesiones y Redis |
| `feature/panel-analista` | Panel de Analista (rol) |
| `deploy/render` | Despliegue en Render |

## URL de Render
<!-- Agregar URL después del despliegue -->