# Proyecto Primer CRUD

Este proyecto es un CRUD .NET 9 con una API configurada para usar Entity Framework Core.
Actualmente se migró la configuración para usar PostgreSQL con `Npgsql` y se dejó listo para conectarse a Supabase.

## Qué incluye este README

- Configuración de base de datos en Supabase
- Configuración de la cadena de conexión
- Comandos para migraciones y verificación
- Mensajes de commit recomendados

## Pasos para conectar con Supabase

1. Crea un proyecto en Supabase: https://app.supabase.com/
2. Copia los datos de conexión desde la sección `Settings > Database`.
3. Actualiza estos archivos con la cadena real:
   - `EcoSystem.API/appsettings.json`
   - `EcoSystem.API/appsettings.Development.json`

La cadena debe tener el formato:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=<your-supabase-host>;Port=5432;Database=<your-database-name>;Username=<your-username>;Password=<your-password>;Ssl Mode=Require;Trust Server Certificate=False;"
}
```

Reemplaza:
- `<your-supabase-host>`
- `<your-database-name>`
- `<your-username>`
- `<your-password>`

## Comandos importantes

### Restaurar y construir

```powershell
dotnet restore
dotnet build EcoSystem.sln
```

### Crear o actualizar migraciones

```powershell
dotnet ef migrations add InitialCreate --project EcoSystem.Data --startup-project EcoSystem.API
```

### Aplicar migraciones en la base de datos

```powershell
dotnet ef database update --project EcoSystem.Data --startup-project EcoSystem.API
```

### Ejecutar la API

```powershell
dotnet run --project EcoSystem.API
```

Luego abre Swagger en el navegador en `https://localhost:<puerto>/swagger`.

## Verificación

1. Abre Swagger.
2. Ejecuta `GET /api/productos`.
3. Si la API responde, la conexión y la base de datos funcionan.

## Mensajes de commit recomendados

Estos mensajes son sugeridos para cubrir el avance de tu proyecto. Puedes crear tus propios commits con estos títulos.

1. `Agregar proveedor Npgsql para PostgreSQL`
2. `Configurar DbContext para PostgreSQL con Npgsql`
3. `Configurar cadenas de conexión de Supabase PostgreSQL`
4. `Eliminar migraciones antiguas de SQL Server`
5. `Agregar migración inicial de EF Core para PostgreSQL`
6. `Agregar README con pasos de configuración de Supabase y EF Core`
7. `Separar configuración de conexiones en appsettings`
8. `Documentar comandos EF Core en README`
9. `Documentar uso de dotnet restore/build/run en README`
10. `Agregar notas de prueba de Swagger y endpoints`
11. `Refactorizar Program.cs para uso de migraciones automáticas`
12. `Actualizar documentación de conexión segura usando user-secrets`
13. `Agregar ejemplo de cadena de conexión PostgreSQL en README`
14. `Registrar requerimientos de paquetes EF Core en README`
15. `Preparar cierre de configuración de base de datos y despliegue`

## Sugerencia de comandos Git

Puedes usar este patrón para cada commit:

```powershell
git add <archivos>
git commit -m "<mensaje sugerido>"
git push origin main
```

Por ejemplo:

```powershell
git add EcoSystem.Data/EcoSystem.Data.csproj
git commit -m "Agregar proveedor Npgsql para PostgreSQL"
git push origin main
```

## Notas adicionales

- Si no deseas poner la contraseña en `appsettings.json`, usa `dotnet user-secrets` para mantenerla localmente segura.
- El proyecto actual ya está configurado para `UseNpgsql(...)` en `EcoSystem.API/Program.cs`.
- Si necesitas, puedo darte también los comandos exactos para crear la base en Supabase y llenar la conexión.
