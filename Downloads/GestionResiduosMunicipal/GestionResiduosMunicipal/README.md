# Sistema Municipal de Gestión de Residuos

Aplicación ASP.NET Core MVC (.NET 8) sobre SQL Server que implementa, por ahora,
los dos primeros requerimientos funcionales del backlog:

| Código | Módulo | Estado |
|--------|--------|--------|
| RF-01  | Gestión de Usuarios (registro, login, autenticación segura, 3 roles) | ✅ Implementado |
| RF-02  | Geolocalización (domicilio vía GPS o mapa interactivo) | ✅ Implementado |
| RF-03  | Reporte Ciudadano | ⏳ Pendiente (próxima entrega) |
| RF-04  | Servicios Especiales | ⏳ Pendiente (próxima entrega) |
| RF-05  | Historial y Estados | ⏳ Pendiente |

## Stack técnico
- **ASP.NET Core 8 MVC** (Razor Views, sin SPA)
- **Entity Framework Core 8** + SQL Server, mapeado 1:1 sobre `Database/schema.sql`
- **Autenticación por cookies** (`Microsoft.AspNetCore.Authentication.Cookies`) con
  `PasswordHasher<Usuario>` de ASP.NET Core Identity (hash seguro, sin usar las
  tablas estándar de Identity — se respeta la tabla `usuarios` ya definida).
- **Autorización por roles**: `ciudadano`, `conductor`, `admin` vía `[Authorize(Roles = "...")]`.
- **Leaflet + OpenStreetMap** (sin API key) para el mapa interactivo de RF-02, más
  la API de Geolocalización del navegador para "usar mi ubicación actual".

## Estructura del repositorio
```
GestionResiduosMunicipal.sln
Database/
  schema.sql                  <- script de base de datos tal como fue provisto
src/GestionResiduosMunicipal/
  Controllers/
    AccountController.cs      <- RF-01: registro, login, logout
    CiudadanoController.cs    <- RF-02: guardar domicilio
    HomeController.cs
  Models/                     <- Usuario, Ciudadano, Conductor, Administrador
  ViewModels/                 <- Register/Login/Ubicacion view models
  Data/ApplicationDbContext.cs
  Views/
  wwwroot/
```

## Cómo ejecutarlo en Visual Studio

1. Crea la base de datos ejecutando `Database/schema.sql` contra tu instancia de
   SQL Server (SSMS o Azure Data Studio).
2. Abre `GestionResiduosMunicipal.sln` en Visual Studio 2022 (con la carga de
   trabajo "ASP.NET y desarrollo web").
3. Edita la cadena de conexión en `src/GestionResiduosMunicipal/appsettings.json`
   (o mejor, usa **User Secrets** para no subir credenciales al repo).
4. Visual Studio restaurará automáticamente los paquetes NuGet al abrir la
   solución (requiere conexión a internet; no se restauraron en el entorno
   donde se generó este proyecto).
5. Ejecuta con F5. La primera pantalla te permite **Registrarte** eligiendo uno
   de los 3 roles; según el rol verás campos adicionales (licencia/placa para
   conductor, área para administrador).
6. Al iniciar sesión como **ciudadano**, ve a "Mi domicilio" para fijar tu
   ubicación en el mapa o mediante GPS del navegador (RF-02).

> Nota: como no hay SDK de .NET disponible en el entorno donde generé este
> proyecto, no pude correr `dotnet build`/`dotnet restore` aquí. El código
> sigue las convenciones estándar de .NET 8 y debería compilar sin cambios en
> Visual Studio, pero revisa el primer build por si tu versión exacta de
> paquetes NuGet difiere.

## Flujo de trabajo con Git Flow

Este repo ya está inicializado siguiendo el modelo **Git Flow**:

- `main` → código estable / listo para producción.
- `develop` → integración de features.
- `feature/rf01-gestion-usuarios` → RF-01, mergeada a `develop`.
- `feature/rf02-geolocalizacion` → RF-02, mergeada a `develop`.

Para subir esto a GitHub:

```bash
# 1. Crea el repositorio vacío en GitHub (sin README/licencia)
git remote add origin https://github.com/<tu-usuario>/<tu-repo>.git

# 2. Sube ambas ramas principales
git push -u origin main
git push -u origin develop

# 3. (opcional) sube también las ramas de feature para que tu compañero las vea
git push -u origin feature/rf01-gestion-usuarios
git push -u origin feature/rf02-geolocalizacion
```

Para las próximas features (RF-03 y RF-04, que le tocan a tu compañero), el
flujo habitual con Git Flow sería:

```bash
git checkout develop
git pull
git checkout -b feature/rf03-reporte-ciudadano
# ... trabajar, commitear ...
git checkout develop
git merge --no-ff feature/rf03-reporte-ciudadano
git push origin develop
```

Cuando tengas una versión estable de todas las features, se mergea `develop`
a `main` y se etiqueta una release (`git tag -a v1.0.0 -m "Release 1.0.0"`).
