# StoreApp - CRUD de Productos con Arquitectura Limpia

API REST para gestión de productos desarrollada en ASP.NET Core con Arquitectura Limpia (Clean Architecture).

## 📁 Estructura del Proyecto

```
StoreApp/
├── StoreApp.Domain/          # Capa de Dominio
│   ├── Entities/             # Entidades del negocio
│   └── Repositories/         # Interfaces de repositorios
│
├── StoreApp.Application/     # Capa de Aplicación
│   ├── DTOs/                 # Data Transfer Objects
│   └── Services/             # Servicios de aplicación
│
├── StoreApp.Infrastructure/  # Capa de Infraestructura
│   ├── Data/                 # DbContext
│   └── Repositories/         # Implementación de repositorios
│
└── StoreApp.API/            # Capa de Presentación
    └── Controllers/          # Controladores de la API
```

## 🏗️ Arquitectura Limpia

La aplicación sigue los principios de Clean Architecture:

1. **Domain**: Contiene las entidades de negocio y reglas de negocio
2. **Application**: Casos de uso y lógica de aplicación
3. **Infrastructure**: Implementación de acceso a datos
4. **API**: Punto de entrada de la aplicación

### Flujo de Dependencias
```
API → Application → Domain
         ↑
   Infrastructure
```

## 🚀 Tecnologías Utilizadas

- **.NET 8.0**
- **ASP.NET Core Web API**
- **Entity Framework Core 8.0**
- **SQL Server**
- **Swagger/OpenAPI**

## 📋 Requisitos Previos

- .NET 8.0 SDK o superior
- SQL Server (LocalDB o SQL Server Express)
- Visual Studio 2022 o Visual Studio Code

## ⚙️ Configuración

### 1. Clonar o descargar el proyecto

### 2. Configurar la cadena de conexión

Edita el archivo `StoreApp.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=StoreAppDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

### 3. Crear la base de datos

Abre una terminal en la carpeta raíz del proyecto y ejecuta:

```bash
# Navegar a la carpeta de la API
cd StoreApp.API

# Crear migración inicial
dotnet ef migrations add InitialCreate --project ../StoreApp.Infrastructure --startup-project .

# Aplicar migración a la base de datos
dotnet ef database update --project ../StoreApp.Infrastructure --startup-project .
```

### 4. Ejecutar la aplicación

```bash
# Desde la carpeta StoreApp.API
dotnet run
```

O presiona F5 en Visual Studio.

La API estará disponible en:
- **HTTPS**: https://localhost:7001
- **HTTP**: http://localhost:5001
- **Swagger UI**: https://localhost:7001 (en desarrollo)

## 📡 Endpoints de la API

### Productos

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/productos` | Obtiene todos los productos |
| GET | `/api/productos/{codigo}` | Obtiene un producto por código |
| POST | `/api/productos` | Crea un nuevo producto |
| PUT | `/api/productos/{codigo}` | Actualiza un producto |
| DELETE | `/api/productos/{codigo}` | Elimina un producto |

## 📝 Ejemplos de Uso

### Crear un producto

```http
POST /api/productos
Content-Type: application/json

{
  "nombre": "Laptop Dell XPS",
  "precio": 3500000,
  "stock": 10
}
```

**Respuesta:**
```json
{
  "exito": true,
  "mensaje": "Producto creado exitosamente",
  "producto": {
    "codigo": 123456,
    "nombre": "Laptop Dell XPS",
    "precio": 3500000,
    "stock": 10,
    "estado": "DISPONIBLE"
  }
}
```

### Obtener todos los productos

```http
GET /api/productos
```

**Respuesta:**
```json
{
  "exito": true,
  "mensaje": "Productos obtenidos exitosamente",
  "productos": [
    {
      "codigo": 123456,
      "nombre": "Laptop Dell XPS",
      "precio": 3500000,
      "stock": 10,
      "estado": "DISPONIBLE"
    }
  ]
}
```

### Actualizar un producto

```http
PUT /api/productos/123456
Content-Type: application/json

{
  "precio": 3200000,
  "agregarStock": 5
}
```

### Eliminar un producto

```http
DELETE /api/productos/123456
```

## 🎯 Características

### Entidad Producto

- **Código**: Generado automáticamente (6 dígitos)
- **Nombre**: Requerido
- **Precio**: Debe ser mayor a cero
- **Stock**: No puede ser negativo
- **Estado**: DISPONIBLE, AGOTADO, DESCONTINUADO

### Reglas de Negocio

1. El precio debe ser mayor a cero
2. El stock no puede ser negativo
3. Al crear un producto, su estado es DISPONIBLE
4. Cuando el stock llega a cero, el estado cambia a AGOTADO
5. Al agregar stock a un producto agotado, vuelve a DISPONIBLE

### Validaciones

- Precio positivo al crear/actualizar
- Stock no negativo
- Validación de existencia al actualizar/eliminar
- Manejo de excepciones de reglas de negocio

## 🧪 Pruebas con Swagger

1. Ejecuta la aplicación
2. Abre el navegador en https://localhost:7001
3. Verás la interfaz de Swagger UI
4. Prueba los diferentes endpoints directamente desde el navegador

## 📊 Base de Datos

La aplicación usa Entity Framework Core con SQL Server. La tabla `Productos` tiene la siguiente estructura:

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Codigo | int | Clave primaria |
| Nombre | nvarchar(200) | Nombre del producto |
| Precio | decimal(18,2) | Precio del producto |
| Stock | int | Cantidad en inventario |
| Estado | nvarchar(max) | Estado del producto |

## 🔧 Comandos Útiles

```bash
# Restaurar paquetes
dotnet restore

# Compilar solución
dotnet build

# Ejecutar la API
dotnet run --project StoreApp.API

# Crear nueva migración
dotnet ef migrations add NombreMigracion --project StoreApp.Infrastructure --startup-project StoreApp.API

# Actualizar base de datos
dotnet ef database update --project StoreApp.Infrastructure --startup-project StoreApp.API

# Eliminar última migración
dotnet ef migrations remove --project StoreApp.Infrastructure --startup-project StoreApp.API
```

## 🎨 Personalización

### Cambiar la base de datos

Para usar otra base de datos (PostgreSQL, MySQL, etc.):

1. Instala el paquete NuGet correspondiente
2. Modifica el `ApplicationDbContext`
3. Actualiza la cadena de conexión en `appsettings.json`

### Agregar nuevas funcionalidades

Sigue la arquitectura limpia:

1. Agrega la lógica de negocio en `Domain`
2. Crea los DTOs y servicios en `Application`
3. Implementa los repositorios en `Infrastructure`
4. Crea los endpoints en `API`

## 📄 Licencia

Este proyecto es de código abierto y está disponible para uso educativo.

## 👨‍💻 Autor

Desarrollado como ejemplo de implementación de Clean Architecture en ASP.NET Core.
