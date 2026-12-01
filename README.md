# Northwind Integral Lab

Aplicación web ASP.NET Core MVC para consultar y administrar datos de Northwind usando PostgreSQL y Entity Framework Core.

## Requisitos

- **.NET SDK 11**: el proyecto actualmente apunta a `net11.0` y utiliza Entity Framework Core/Npgsql 11. .NET 10 por sí solo no compila este proyecto; habría que migrar el framework y los paquetes para usarlo.
- **PostgreSQL**: servidor y base de datos Northwind restaurada.
- **pgAdmin 4**: para crear la base de datos, ejecutar scripts y revisar tablas.
- **Visual Studio Code**: recomendado junto con la extensión C# Dev Kit.

## Restaurar Northwind en PostgreSQL

El proyecto no incluye un script ni un respaldo de la base de datos. Obtén el archivo SQL o respaldo del material del curso y sigue la opción correspondiente.

### Con un script `.sql`

1. En pgAdmin, crea una base de datos llamada `Northwind` (o el nombre que vayas a usar en la cadena de conexión).
2. Selecciona la base de datos y abre **Tools > Query Tool**.
3. Abre el archivo `.sql` y ejecútalo para crear las tablas y cargar los datos.

También puedes usar `psql` desde PowerShell:

```powershell
psql -h localhost -p 5432 -U postgres -d Northwind -f "C:\ruta\al\script.sql"
```

### Con un respaldo de PostgreSQL

En pgAdmin, crea la base de datos y usa **Restore** sobre ella. Si el respaldo es de formato custom (`.backup` o `.dump`), también puedes restaurarlo así:

```powershell
pg_restore -h localhost -p 5432 -U postgres -d Northwind --no-owner "C:\ruta\al\respaldo.backup"
```

La estructura restaurada debe incluir las tablas que utiliza la aplicación, como `categories`, `customers`, `employees`, `orders`, `order_details`, `products`, `region`, `shippers`, `suppliers`, `territories` y `us_states`, además de `employee_territories`.

## Cadena de conexión

La aplicación lee la conexión `NorthwindConnection`. Configúrala mediante una variable de entorno para no guardar la contraseña en el repositorio. En PowerShell:

```powershell
$env:ConnectionStrings__NorthwindConnection = "Host=localhost;Port=5432;Database=Northwind;Username=postgres;Password=TU_PASSWORD"
```

La variable solo permanece disponible en esa terminal. Ejecuta los comandos de la aplicación en la misma sesión.

## Restaurar, compilar y ejecutar

Desde la carpeta del proyecto:

```powershell
dotnet restore
dotnet build
dotnet run
```

Abre en el navegador la URL que muestre `dotnet run` (por ejemplo, `https://localhost:xxxx`).

## Scaffolding de Entity Framework Core

El proyecto ya contiene el contexto y los modelos scaffolded. Para volver a generarlos desde la base de datos, instala la herramienta EF Core si aún no la tienes:

```powershell
dotnet tool install --global dotnet-ef --version 11.0.0
```

Si ya está instalada, actualízala con:

```powershell
dotnet tool update --global dotnet-ef --version 11.0.0
```

Después de configurar la variable de conexión en la misma terminal, ejecuta desde la carpeta del proyecto:

```powershell
dotnet ef dbcontext scaffold "$env:ConnectionStrings__NorthwindConnection" Npgsql.EntityFrameworkCore.PostgreSQL --output-dir Models --context-dir Data --context NorthwindContext --use-database-names --no-onconfiguring --force
```

`--force` sobrescribe archivos scaffolded existentes. Haz una copia de seguridad y revisa los cambios antes de ejecutar el comando si personalizaste modelos o el contexto.

## Módulos y rutas

Con el servidor ejecutándose localmente, las rutas predeterminadas son:

| Módulo | Ruta |
| --- | --- |
| Panel principal | `/` o `/Home/Index` |
| Categorías | `/Categories` |
| Clientes | `/Customers` |
| Empleados | `/Employees` |
| Pedidos | `/Orders` |
| Detalles de pedidos | `/OrderDetails` |
| Productos | `/Products` |
| Regiones | `/Regions` |
| Transportistas | `/Shippers` |
| Proveedores | `/Suppliers` |
| Territorios | `/Territories` |
| Estados | `/UsStates` |

Los listados muestran hasta cinco registros por página. Las rutas de acciones siguen el patrón `/Controlador/Acción`; por ejemplo, `/Products/Details/1`.

## Capturas de pantalla

Las capturas son opcionales y todavía no están incluidas en el repositorio. Para agregarlas, guarda imágenes de la aplicación (por ejemplo, el dashboard y un listado) en una carpeta `docs/screenshots/` y enlázalas aquí con Markdown.

## Historial de commits

[Ver el historial de commits en GitHub](https://github.com/Andres-Ushina/Lab1U2_Aplicaci-nDeConexi-nADatos/commits/master/)
