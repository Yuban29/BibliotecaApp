# 📚 Sistema de Biblioteca

"La sabiduría al alcance de tu mano" 📖✨
<div align="center">

Aplicación web moderna para la gestión eficiente de bibliotecas físicas y virtuales

<p> <img src="https://img.shields.io/badge/ASP.NET_Core-6.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="ASP.NET Core"> <img src="https://img.shields.io/badge/SQL_Server-2019-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white" alt="SQL Server"> <img src="https://img.shields.io/badge/Entity_Framework-Core-512BD4?style=for-the-badge&logo=nuget&logoColor=white" alt="Entity Framework Core"> <img src="https://img.shields.io/badge/Bootstrap-5-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white" alt="Bootstrap"> </p>




🌐 Demo en Vivo • 🐛 Reportar Bug • ✨ Solicitar Feature

</div>

## 📖 Sobre el Proyecto
Sistema de Biblioteca es una plataforma web desarrollada con ASP.NET Core 6 que permite gestionar libros físicos y digitales, préstamos, usuarios y estadísticas de uso.
Con un diseño responsivo y funcionalidades avanzadas, es ideal para bibliotecas modernas que buscan optimizar su operación.

## ✨ Funcionalidades Principales

📚 Inventario Completo - Catalogación de libros físicos y digitales

👥 Sistema de Roles - Administrador y Usuario

⏳ Gestión de Préstamos - Control automático

🔐 Seguridad 


## 📸 Capturas del Sistema

<div align="center">

### 🔐 Pantalla de Inicio de Sesión

<img width="1855" height="930" alt="image" src="https://github.com/user-attachments/assets/52cc9a1f-6480-4ad0-9538-3738ca2af1e4" />
<img width="1863" height="868" alt="image" src="https://github.com/user-attachments/assets/7c947977-c7cd-452e-aefe-7f41225370f3" />

### 📚 Biblioteca Física

<img width="1861" height="929" alt="image" src="https://github.com/user-attachments/assets/6df95dfe-70d3-422f-890c-9acc4f90a00d" />


### 💻 Biblioteca Virtual

<img width="1860" height="932" alt="image" src="https://github.com/user-attachments/assets/c4d76652-bad2-4fc4-9671-7863bbf1de2e" />


### ⏳ Gestión de Préstamos

<img width="1868" height="930" alt="image" src="https://github.com/user-attachments/assets/1d1f3718-006e-4fda-9428-75e4972938ae" />


</div>

## 🚀 Instalación y Configuración

### 📋 Requisitos Previos

.NET 6 SDK (Descargar)

SQL Server 2019+

Visual Studio 2022 o VS Code

### ⚡ Instalación Rápida
```bash
# 1. 📥 Clonar repositorio
git clone https://github.com/tu-usuario/biblioteca-aspnet.git
cd biblioteca-aspnet

# 2. 📦 Restaurar dependencias
dotnet restore

# 3. 🗄️ Crear base de datos
dotnet ef database update

# 4. 🚀 Ejecutar aplicación
dotnet run


Abrir en el navegador: http://localhost:5000
```
### ⚙️ Configuración de Base de Datos
```bash
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BibliotecaDB;Trusted_Connection=true;"
  }
}
```

## 🏗️ Estructura del Proyecto
```bash
BibliotecaSystem/
├── Controllers/       # Controladores MVC
├── Data/              # Contexto EF y migraciones
├── Models/            # Modelos de datos
├── Views/             # Vistas Razor
└── wwwroot/           # Archivos estáticos
```


## 📝 Scripts Disponibles
```bash
dotnet run                # 🚀 Ejecutar servidor
dotnet test               # 🧪 Ejecutar pruebas unitarias
dotnet ef migrations add  # 🗄️ Crear migración
dotnet ef database update # 🔄 Actualizar base de datos
```

## 🤝 Contribuir
```bash
Fork del repositorio

Crea una rama (git checkout -b feature/nueva-funcionalidad)

Commit de cambios (git commit -m 'Add: nueva funcionalidad')

Push a la rama (git push origin feature/nueva-funcionalidad)

Pull Request para revisión
```
## 🌟 Roadmap

 📚 Gestión básica de libros (v1.0)

 ⏳ Soporte multidioma (v1.2)

 📧 Notificaciones por email (v2.0)

 🌐 Aplicación móvil (v2.1)

## 📄 Licencia
MIT License 
