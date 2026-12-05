# BancoUH — Proyecto final (ASP.NET Core Razor Pages, .NET 10)

Migración del proyecto Web Forms (.NET Framework 4.7.2) para poder abrirlo y ejecutarlo en VS Code, sin Visual Studio.
Se conservan las tres capas: `CapaDatos`, `CapaLogica` y la presentación (`Pages`).

## 1. Base de datos (SQL Server Express)

Desde la carpeta `BaseDatos`, en la terminal:

    sqlcmd -S localhost\SQLEXPRESS -E -C -i BancoUH_Final.sql
    sqlcmd -S localhost\SQLEXPRESS -E -C -i CrearAccesoDemo.sql

(O ejecutar los dos archivos en SSMS, en ese orden.)
Nunca ejecutar `BancoUH_Final.sql` sobre una base que ya existe.

Cuenta de demostración: `admin@example.com` / `BancoUH2026!` (solo entorno académico local).

## 2. Cadena de conexión

`appsettings.json` -> `ConnectionStrings:conexion`. Si la instancia no es `localhost\SQLEXPRESS`, cambiarla ahí.

## 3. Ejecutar

    dotnet run

Abrir `https://localhost:7080` (o `http://localhost:5080`).

## Qué cambió respecto a Web Forms

| Antes | Ahora |
|---|---|
| `*.aspx` + code-behind | `Pages/*.cshtml` + `*.cshtml.cs` |
| `PaginaSegura` | `Pages/PaginaSegura.cs` (manda al Login si no hay sesión) |
| `Web.config` | `appsettings.json` |
| `System.Data.SqlClient` | `Microsoft.Data.SqlClient` |
| `Session[...]` | `HttpContext.Session` |
| `Salir_Click` | `Pages/Logout` |
| Repetido en cada catálogo (`Entero`, `Fecha`, `Ejecutar`) | `Pages/CatalogoBase.cs` |

La lógica de las capas de datos y lógica, los procedimientos almacenados, PBKDF2 (SHA-256, 600000 iteraciones)
y los mensajes de las pantallas son los del proyecto original.
