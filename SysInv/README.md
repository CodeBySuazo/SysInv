# SysInv – Sistema de Gestión de Inventario
**Programación III · ITLA · Kelyn Tejada**

---

## 🚀 Cómo levantar el proyecto desde cero

### 1. Prerrequisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- [SQL Server 2019+](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) o SQL Server Express / LocalDB
- [Visual Studio 2022](https://visualstudio.microsoft.com/) o VS Code con extensión C#

---

### 2. Crear el proyecto en Visual Studio

```
Archivo → Nuevo proyecto → ASP.NET Core Web App (Model-View-Controller)
Nombre: SysInv
Framework: .NET 8.0
Autenticación: Individual Accounts  ← importante
```

---

### 3. Instalar paquetes NuGet

Abre la **Consola del Administrador de paquetes** (Tools → NuGet Package Manager):

```powershell
Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 8.0.0
Install-Package Microsoft.EntityFrameworkCore.Tools -Version 8.0.0
Install-Package Microsoft.EntityFrameworkCore.Design -Version 8.0.0
Install-Package Microsoft.AspNetCore.Identity.EntityFrameworkCore -Version 8.0.0
Install-Package Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation -Version 8.0.0
```

---

### 4. Copiar los archivos del proyecto

Reemplaza / crea los archivos con los entregados:

```
SysInv/
├── Models/
│   ├── ApplicationUser.cs
│   ├── Category.cs
│   ├── Supplier.cs
│   ├── Product.cs
│   └── InventoryMovement.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Services/
│   ├── Interfaces/
│   │   └── IServices.cs
│   ├── CategoryService.cs
│   ├── SupplierService.cs
│   ├── ProductService.cs
│   └── InventoryService.cs
├── Controllers/
│   └── Controllers.cs
├── ViewModels/
│   └── ViewModels.cs
├── Program.cs
├── appsettings.json
└── SysInv.csproj
```

---

### 5. Configurar la cadena de conexión

En `appsettings.json`, ajusta la conexión según tu SQL Server:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SysInvDB;Trusted_Connection=True;"
}
```

Si usas SQL Server con usuario y contraseña:
```json
"DefaultConnection": "Server=localhost;Database=SysInvDB;User Id=sa;Password=TuPassword;TrustServerCertificate=True;"
```

---

### 6. Crear la base de datos con migraciones

```powershell
# En la Consola del Administrador de paquetes:
Add-Migration InitialCreate
Update-Database
```

O con CLI:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

### 7. Ejecutar el proyecto

```bash
dotnet run
# o presiona F5 en Visual Studio
```

---

### 8. Credenciales del admin por defecto

| Campo | Valor |
|-------|-------|
| Email | `admin@sysinv.com` |
| Contraseña | `Admin123!` |
| Rol | Administrador |

> ⚠️ Cambia la contraseña en producción.

---

## 🏗️ Arquitectura del proyecto

```
┌─────────────────────────────────────────────┐
│              Razor Views (UI)               │
├─────────────────────────────────────────────┤
│           Controllers (MVC)                 │
│  Dashboard │ Products │ Inventory │ Account │
├─────────────────────────────────────────────┤
│          Services (Lógica de negocio)       │
│  ProductSvc │ CategorySvc │ InventorySvc   │
├─────────────────────────────────────────────┤
│     ApplicationDbContext (EF Core)          │
├─────────────────────────────────────────────┤
│          SQL Server Database                │
└─────────────────────────────────────────────┘
```

## 📋 Módulos incluidos

| Módulo | Descripción |
|--------|-------------|
| Auth | Login, registro de usuarios, roles (Admin/Consultor) |
| Categorías | CRUD con validación de nombre único |
| Proveedores | CRUD con validación de email único |
| Productos | CRUD, SKU único, baja lógica, imagen |
| Inventario | Entradas/Salidas, historial, alerta bajo stock |
| Dashboard | Métricas KPIs en tiempo real |

## 🔜 Próximos pasos

- [ ] Agregar Razor Views para cada módulo
- [ ] Implementar reportes PDF (FastReport / RDLC)
- [ ] Pruebas unitarias con xUnit + Moq
- [ ] Pruebas de UI con Selenium WebDriver
- [ ] Configurar GitHub Actions para CI/CD
