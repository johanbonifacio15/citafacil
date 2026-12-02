# CitaFacil

![CI](https://github.com/johanbonifacio15/citafacil/actions/workflows/ci.yml/badge.svg)

Aplicación web para gestionar citas y reservas de pequeños negocios (barberías, salones, tutores, servicios técnicos). Evita citas superpuestas, respeta el horario de atención y da al administrador un panel para llevar todo el negocio.

![Dashboard](docs/screenshots/dashboard.jpg)

## Funcionalidades

- Gestión de **citas** con estados (pendiente, confirmada, completada, cancelada) y filtros
- **Validación de solapamiento**: no permite dos citas a la misma hora, ni fuera del horario de atención, ni en fechas pasadas
- Gestión de **servicios** (duración, precio, activo/inactivo) y de **clientes**
- **Dashboard** con resumen del día
- **Login del administrador** con ASP.NET Core Identity
- **Configuración** desde la propia web: nombre del negocio y horario de atención
- Interfaz responsive

## Capturas

| Configuración inicial | Login |
|---|---|
| ![Configuración inicial](docs/screenshots/configuracion_inicial.jpg) | ![Login](docs/screenshots/login.jpg) |

| Citas | Nueva cita |
|---|---|
| ![Citas](docs/screenshots/citas.jpg) | ![Nueva cita](docs/screenshots/nueva_cita.jpg) |

| Configuración | |
|---|---|
| ![Configuración](docs/screenshots/configuracion.jpg) | 

*La pantalla de configuración inicial aparece cuando todavía no hay un administrador configurado. En "Nueva cita" se muestra a propósito el error de solapamiento, para ilustrar la validación.*

## Tecnologías

- ASP.NET Core MVC (.NET 10)
- Entity Framework Core con SQL Server (LocalDB en desarrollo)
- ASP.NET Core Identity
- Bootstrap 5
- xUnit con base de datos en memoria

## Arquitectura

```
CitaFacil/            Proyecto web
├── Controllers/      Reciben la petición y devuelven la vista
├── Models/           Entidades y ViewModels
├── Views/            Páginas Razor
├── Data/             DbContext, migraciones y creador del admin
├── Services/         Lógica de negocio (reglas de las citas)
└── wwwroot/          CSS y JS 
CitaFacil.Tests/      Pruebas unitarias de las reglas de negocio
```

Los controladores son delgados: las reglas viven en `Services/`, y por eso se pueden probar sin levantar la web.

## Cómo ejecutarlo

Requisitos: SDK de .NET 10 y SQL Server LocalDB (viene con Visual Studio).

```bash
git clone https://github.com/johanbonifacio15/citafacil.git
cd citafacil

# Credenciales del administrador
dotnet user-secrets init --project CitaFacil
dotnet user-secrets set "Admin:Email" "admin@ejemplo.com" --project CitaFacil
dotnet user-secrets set "Admin:Password" "ClaveBuena#2026" --project CitaFacil

dotnet run --project CitaFacil
```

Al arrancar, la app aplica las migraciones y crea la cuenta del administrador si no existe. Inicia sesión con el correo y la clave que configuraste.

## Pruebas

```bash
dotnet test
```

Son 17 pruebas sobre las reglas de las citas: solapamiento, citas pegadas, horario de atención, fechas pasadas, servicios inactivos, edición y cambios de estado. Se ejecutan automáticamente en cada push y pull request a `main` con GitHub Actions.