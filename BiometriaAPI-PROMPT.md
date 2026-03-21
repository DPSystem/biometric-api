# PROMPT para IA - Generación de Web API .NET de Biometría

## Instrucciones para usar este prompt
Copia todo el contenido debajo de esta línea y pégalo en tu IA favorita (ChatGPT, Claude, etc.).

---

# PROMPT COMPLETO

Necesito que me generes una **Web API completa en .NET 8** para gestionar un sistema de biometría (huellas dactilares) basado en la siguiente estructura de base de datos SQL Server.

## Estructura de la Base de Datos

```sql
-- Tabla principal: Biometria
CREATE TABLE [dbo].[Biometria](
    [Id] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Dni] [nvarchar](8) NOT NULL,
    [Dedo] [nvarchar](32) NULL,
    [Template] [varbinary](max) NULL,
    [FechaRegistro] [datetime2](7) NOT NULL DEFAULT (getdate()),
    [Estado] [int] NOT NULL,
    [Tipo] [int] NOT NULL,
    [UsuarioRegistro] [nvarchar](100) NULL,
    [FechaUltimaModificacion] [datetime2](7) NULL,
    [Algoritmo] [nvarchar](50) NULL,
    [Hash] [nvarchar](64) NULL
)

-- Tabla de auditoría
CREATE TABLE [dbo].[AuditoriaBiometria](
    [Id] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [BiometriaId] [int] NULL,
    [UsuarioAcceso] [nvarchar](100) NULL,
    [FechaAcceso] [datetime2](7) NOT NULL,
    [TipoAcceso] [nvarchar](50) NULL,
    [IP] [nvarchar](50) NULL,
    [Detalle] [nvarchar](max) NULL
)

-- Tabla de historial
CREATE TABLE [dbo].[HistorialBiometria](
    [Id] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [BiometriaId] [int] NOT NULL,
    [FechaCambio] [datetime2](7) NOT NULL,
    [UsuarioCambio] [nvarchar](100) NULL,
    [CambioTipo] [nvarchar](100) NULL,
    [TemplateAnterior] [varbinary](max) NULL,
    [Motivo] [nvarchar](max) NULL,
    CONSTRAINT [FK_HistorialBiometria_Biometria] FOREIGN KEY([BiometriaId])
        REFERENCES [dbo].[Biometria] ([Id]) ON DELETE CASCADE
)
```

## Requisitos Funcionales de la API

La API debe implementar **3 endpoints principales**:

### 1️⃣ GET /api/biometria/{dni}
**Objetivo:** Obtener todos los templates (huellas) de un DNI específico

**Respuesta esperada:**
```json
{
  "dni": "12345678",
  "templates": [
    {
      "id": 1,
      "dedo": "PulgarDerecho",
      "template": "base64_encoded_data",
      "fechaRegistro": "2026-03-20T10:30:00",
      "estado": 1,
      "algoritmo": "ANSI378"
    }
  ],
  "cantidad": 1
}
```

### 2️⃣ POST /api/biometria
**Objetivo:** Registrar uno o más templates biométricos para un DNI

**Request esperado:**
```json
{
  "dni": "12345678",
  "usuarioRegistro": "admin",
  "templates": [
    {
      "dedo": "PulgarDerecho",
      "template": "base64_encoded_binary_data",
      "algoritmo": "ANSI378"
    },
    {
      "dedo": "IndiceDerecho",
      "template": "base64_encoded_binary_data",
      "algoritmo": "ANSI378"
    }
  ]
}
```

**Respuesta:**
```json
{
  "success": true,
  "mensaje": "2 templates registrados correctamente",
  "ids": [15, 16]
}
```

**Lógica adicional:**
- Generar un hash SHA-256 del template y guardarlo en el campo `Hash`
- Establecer `Estado = 1` (activo) por defecto
- Establecer `Tipo = 1` por defecto
- Guardar el template como `byte[]` (viene en Base64)

### 3️⃣ POST /api/biometria/verificar-faltantes
**Objetivo:** Recibir una lista de DNIs y devolver cuáles NO tienen huellas registradas

**Request:**
```json
{
  "dnis": ["12345678", "87654321", "11111111", "22222222"]
}
```

**Respuesta:**
```json
{
  "totalConsultados": 4,
  "conHuellas": 2,
  "sinHuellas": 2,
  "dnisSinHuellas": ["11111111", "22222222"],
  "detalle": [
    {
      "dni": "12345678",
      "tieneHuellas": true,
      "cantidadTemplates": 3
    },
    {
      "dni": "87654321",
      "tieneHuellas": true,
      "cantidadTemplates": 2
    },
    {
      "dni": "11111111",
      "tieneHuellas": false,
      "cantidadTemplates": 0
    },
    {
      "dni": "22222222",
      "tieneHuellas": false,
      "cantidadTemplates": 0
    }
  ]
}
```

## Requisitos Técnicos

### Stack Tecnológico
- **.NET 8** (o .NET 6/7 si lo prefieres)
- **ASP.NET Core Web API**
- **Entity Framework Core** para acceso a datos
- **SQL Server** como base de datos
- **Swagger/OpenAPI** para documentación

### Estructura del Proyecto

Quiero que la solución tenga esta arquitectura limpia:

```
BiometriaAPI/
├── Controllers/
│   └── BiometriaController.cs
├── Models/
│   ├── Entities/          (Clases que mapean las tablas)
│   │   ├── Biometria.cs
│   │   ├── AuditoriaBiometria.cs
│   │   └── HistorialBiometria.cs
│   └── DTOs/              (Data Transfer Objects)
│       ├── BiometriaResponseDto.cs
│       ├── RegistrarHuellasRequestDto.cs
│       └── VerificarFaltantesDto.cs
├── Data/
│   └── BiometriaDbContext.cs
├── Services/
│   ├── IBiometriaService.cs
│   └── BiometriaService.cs
├── appsettings.json
└── Program.cs
```

### Configuraciones Importantes

1. **Connection String** (en `appsettings.json`):
```json
{
  "ConnectionStrings": {
    "BiometriaDB": "Server=.;Database=Biometria;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

2. **DbContext**: Debe incluir:
   - Los 3 DbSet (Biometrias, AuditoriasBiometria, HistorialesBiometria)
   - Configuración de relaciones (FK con CASCADE DELETE)
   - Índices en el campo `Dni` para mejorar performance

3. **Conversión Base64 ↔ Byte[]**:
   - **Guardar**: `byte[] templateBytes = Convert.FromBase64String(templateString);`
   - **Leer**: `string templateBase64 = Convert.ToBase64String(templateBytes);`

4. **Generación de Hash SHA-256**:
```csharp
using System.Security.Cryptography;

private string GenerarHash(byte[] data)
{
    using var sha256 = SHA256.Create();
    var hashBytes = sha256.ComputeHash(data);
    return Convert.ToHexString(hashBytes);
}
```

## Lo que DEBES entregar

Genera TODO el código necesario para esta API, incluyendo:

✅ **Entidades** (Biometria, AuditoriaBiometria, HistorialBiometria) con atributos de EF Core  
✅ **DTOs** para request/response de cada endpoint  
✅ **DbContext** configurado con relaciones e índices  
✅ **Servicio** (BiometriaService) con la lógica de negocio de los 3 endpoints  
✅ **Controlador** (BiometriaController) con los 3 endpoints documentados  
✅ **Program.cs** completo con configuración de Swagger, DbContext, inyección de dependencias  
✅ **appsettings.json** con connection string  

## Consideraciones Adicionales

- Usa **async/await** en todos los métodos que accedan a la base de datos
- Maneja correctamente los casos donde:
  - Un DNI no tiene huellas registradas (devolver 404)
  - Se intenta registrar sin DNI o sin templates (devolver 400 BadRequest)
- Documenta los endpoints con **comentarios XML** para Swagger
- Incluye manejo básico de excepciones

## Formato de Entrega

Por favor, entrega el código de forma que pueda:
1. Copiar cada archivo directamente
2. Ejecutar `dotnet run` y tener la API funcionando
3. Probar los endpoints desde Swagger

¿Puedes generar toda esta API completa y lista para usar?

---

**NOTA ADICIONAL (OPCIONAL):**  
Si quieres que la IA también incluya:
- Middleware de auditoría automática
- Autenticación JWT
- Health checks
- Dockerización

Agrega al final del prompt:

---

### Extras Opcionales (si tienes tiempo)

También me gustaría que incluyas:
- [ ] **Middleware de Auditoría**: Que registre automáticamente en `AuditoriaBiometria` cada request con IP, usuario, tipo de acceso
- [ ] **Dockerfile** para containerizar la aplicación
- [ ] **Health Check** endpoint (`/health`) que verifique la conexión a la BD
- [ ] **Logging con Serilog** para producción
