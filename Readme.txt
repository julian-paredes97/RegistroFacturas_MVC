Primer punto (RegistroFacturas_MVC):

se debe realizar la instalacion en visual studio de:

- Microsoft.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.sqlServer
-Install-Package Microsoft.EntityFrameworkCore.Tools

usando el NuGet Package Manager para la solucion.

Para crear las tablas en la base de datos:
1. Tener encendido el servicio de sqlserver.
2. En Visual Studio → menú superior → Herramientas > Administrador de paquetes NuGet > Consola del Administrador de paquetes
3. Escribir el siguiente comando: Add-Migration InitialCreate
4. Despues de que se cree la carpeta Migrations(si ya no estaba creada),
   ejecutar el siguiente comando en la consola: Update-Database
