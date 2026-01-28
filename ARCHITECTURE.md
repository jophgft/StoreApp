# Diagrama de Arquitectura - StoreApp

## Arquitectura de Capas

```mermaid
graph TB
    subgraph "Presentación"
        API[StoreApp.API<br/>Controllers]
    end
    
    subgraph "Aplicación"
        Services[ProductoService]
        DTOs[DTOs]
    end
    
    subgraph "Dominio"
        Entities[Producto Entity]
        IRepo[IProductoRepository]
        Rules[Reglas de Negocio]
    end
    
    subgraph "Infraestructura"
        Repo[ProductoRepository]
        DbContext[ApplicationDbContext]
        DB[(SQL Server)]
    end
    
    API --> Services
    API --> DTOs
    Services --> IRepo
    Services --> DTOs
    Services --> Entities
    Repo -.implements.-> IRepo
    Repo --> DbContext
    DbContext --> DB
    Entities --> Rules
    
    style API fill:#e1f5ff
    style Services fill:#fff4e1
    style Entities fill:#ffe1f5
    style Repo fill:#e1ffe1
```

## Flujo de Creación de Producto

```mermaid
sequenceDiagram
    participant C as Cliente
    participant API as ProductosController
    participant S as ProductoService
    participant E as Producto Entity
    participant R as ProductoRepository
    participant DB as Database
    
    C->>API: POST /api/productos
    API->>S: CrearProductoAsync(dto)
    S->>E: new Producto(nombre, precio, stock)
    
    alt Validación exitosa
        E-->>S: Producto válido
        S->>R: CrearAsync(producto)
        R->>DB: INSERT INTO Productos
        DB-->>R: Success
        R-->>S: Producto creado
        S-->>API: ProductoResponseDto (éxito)
        API-->>C: 201 Created
    else Validación fallida
        E-->>S: ReglaNegocioException
        S-->>API: ProductoResponseDto (error)
        API-->>C: 400 Bad Request
    end
```

## Estructura de Proyecto

```mermaid
graph LR
    Domain[StoreApp.Domain<br/>Sin dependencias]
    Application[StoreApp.Application<br/>Depende de Domain]
    Infrastructure[StoreApp.Infrastructure<br/>Depende de Domain]
    API[StoreApp.API<br/>Depende de Application<br/>e Infrastructure]
    
    Application --> Domain
    Infrastructure --> Domain
    API --> Application
    API --> Infrastructure
    
    style Domain fill:#ffe1f5
    style Application fill:#fff4e1
    style Infrastructure fill:#e1ffe1
    style API fill:#e1f5ff
```

## Modelo de Datos

```mermaid
erDiagram
    Producto {
        int Codigo PK
        string Nombre
        decimal Precio
        int Stock
        string Estado
    }
```

## Estados del Producto

```mermaid
stateDiagram-v2
    [*] --> DISPONIBLE: Crear producto
    DISPONIBLE --> AGOTADO: Stock = 0
    AGOTADO --> DISPONIBLE: Agregar stock
    DISPONIBLE --> DESCONTINUADO: Cambiar estado
    AGOTADO --> DESCONTINUADO: Cambiar estado
    DESCONTINUADO --> [*]: Eliminar
```
