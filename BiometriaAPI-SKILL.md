# SKILL: Web API .NET - Sistema de Biometría

## Descripción
Skill para crear una Web API completa en .NET que gestiona templates biométricos (huellas dactilares) con funcionalidades de registro, consulta y auditoría.

## Estructura de la Base de Datos

### Tabla: Biometria
Almacena los templates biométricos de cada persona.

**Campos principales:**
- `Id` (int, PK, Identity): Identificador único
- `Dni` (nvarchar(8), NOT NULL): Documento de identidad
- `Dedo` (nvarchar(32)): Identificador del dedo
- `Template` (varbinary(max)): Template biométrico en formato binario
- `FechaRegistro` (datetime2): Fecha de registro (default: getdate())
- `Estado` (int): Estado del registro (0=Inactivo, 1=Activo)
- `Tipo` (int): Tipo de template
- `UsuarioRegistro` (nvarchar(100)): Usuario que registró
- `FechaUltimaModificacion` (datetime2): Última modificación
- `Algoritmo` (nvarchar(50)): Algoritmo usado para generar el template
- `Hash` (nvarchar(64)): Hash del template para validación

### Tabla: AuditoriaBiometria
Registra todos los accesos al sistema.

**Campos:**
- `Id` (int, PK, Identity)
- `BiometriaId` (int, FK nullable)
- `UsuarioAcceso` (nvarchar(100))
- `FechaAcceso` (datetime2)
- `TipoAcceso` (nvarchar(50)): GET, POST, PUT, DELETE
- `IP` (nvarchar(50))
- `Detalle` (nvarchar(max))

### Tabla: HistorialBiometria
Mantiene historial de cambios en templates.

**Campos:**
- `Id` (int, PK, Identity)
- `BiometriaId` (int, FK, ON DELETE CASCADE)
- `FechaCambio` (datetime2)
- `UsuarioCambio` (nvarchar(100))
- `CambioTipo` (nvarchar(100))
- `TemplateAnterior` (varbinary(max))
- `Motivo` (nvarchar(max))

## Requisitos Funcionales

### 1. Obtener Templates por DNI
**Endpoint:** `GET /api/biometria/{dni}`

**Descripción:** Devuelve todos los templates (huellas) registrados para un DNI específico.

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

### 2. Registrar Huellas
**Endpoint:** `POST /api/biometria`

**Descripción:** Registra uno o más templates biométricos para un DNI.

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

### 3. Verificar DNIs sin Huellas
**Endpoint:** `POST /api/biometria/verificar-faltantes`

**Descripción:** Recibe una lista de DNIs y devuelve cuáles NO tienen huellas registradas.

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

## Arquitectura Recomendada

### Estructura de Proyecto
```
BiometriaAPI/
├── Controllers/
│   └── BiometriaController.cs
├── Models/
│   ├── Entities/
│   │   ├── Biometria.cs
│   │   ├── AuditoriaBiometria.cs
│   │   └── HistorialBiometria.cs
│   ├── DTOs/
│   │   ├── BiometriaResponseDto.cs
│   │   ├── RegistrarHuellasRequestDto.cs
│   │   └── VerificarFaltantesDto.cs
│   └── Enums/
│       ├── EstadoBiometria.cs
│       └── TipoBiometria.cs
├── Data/
│   └── BiometriaDbContext.cs
├── Services/
│   ├── IBiometriaService.cs
│   ├── BiometriaService.cs
│   ├── IAuditoriaService.cs
│   └── AuditoriaService.cs
├── Repositories/
│   ├── IBiometriaRepository.cs
│   └── BiometriaRepository.cs
├── Middleware/
│   └── AuditoriaMiddleware.cs
├── appsettings.json
└── Program.cs
```

## Implementación Paso a Paso

### Paso 1: Crear el Proyecto
```bash
dotnet new webapi -n BiometriaAPI
cd BiometriaAPI
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Swashbuckle.AspNetCore
```

### Paso 2: Configurar Connection String
**appsettings.json:**
```json
{
  "ConnectionStrings": {
    "BiometriaDB": "Server=.;Database=Biometria;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Paso 3: Crear Entidades

**Models/Entities/Biometria.cs:**
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BiometriaAPI.Models.Entities
{
    [Table("Biometria")]
    public class Biometria
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(8)]
        public string Dni { get; set; } = string.Empty;

        [MaxLength(32)]
        public string? Dedo { get; set; }

        public byte[]? Template { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public int Estado { get; set; } = 1;

        public int Tipo { get; set; }

        [MaxLength(100)]
        public string? UsuarioRegistro { get; set; }

        public DateTime? FechaUltimaModificacion { get; set; }

        [MaxLength(50)]
        public string? Algoritmo { get; set; }

        [MaxLength(64)]
        public string? Hash { get; set; }

        // Navegación
        public virtual ICollection<HistorialBiometria> Historiales { get; set; } = new List<HistorialBiometria>();
    }
}
```

**Models/Entities/AuditoriaBiometria.cs:**
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BiometriaAPI.Models.Entities
{
    [Table("AuditoriaBiometria")]
    public class AuditoriaBiometria
    {
        [Key]
        public int Id { get; set; }

        public int? BiometriaId { get; set; }

        [MaxLength(100)]
        public string? UsuarioAcceso { get; set; }

        public DateTime FechaAcceso { get; set; } = DateTime.Now;

        [MaxLength(50)]
        public string? TipoAcceso { get; set; }

        [MaxLength(50)]
        public string? IP { get; set; }

        public string? Detalle { get; set; }
    }
}
```

**Models/Entities/HistorialBiometria.cs:**
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BiometriaAPI.Models.Entities
{
    [Table("HistorialBiometria")]
    public class HistorialBiometria
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int BiometriaId { get; set; }

        public DateTime FechaCambio { get; set; } = DateTime.Now;

        [MaxLength(100)]
        public string? UsuarioCambio { get; set; }

        [MaxLength(100)]
        public string? CambioTipo { get; set; }

        public byte[]? TemplateAnterior { get; set; }

        public string? Motivo { get; set; }

        // Navegación
        [ForeignKey("BiometriaId")]
        public virtual Biometria? Biometria { get; set; }
    }
}
```

### Paso 4: Crear DTOs

**Models/DTOs/TemplateDto.cs:**
```csharp
namespace BiometriaAPI.Models.DTOs
{
    public class TemplateDto
    {
        public int Id { get; set; }
        public string Dedo { get; set; } = string.Empty;
        public string Template { get; set; } = string.Empty; // Base64
        public DateTime FechaRegistro { get; set; }
        public int Estado { get; set; }
        public string? Algoritmo { get; set; }
    }

    public class BiometriaResponseDto
    {
        public string Dni { get; set; } = string.Empty;
        public List<TemplateDto> Templates { get; set; } = new();
        public int Cantidad { get; set; }
    }

    public class RegistrarTemplateDto
    {
        public string Dedo { get; set; } = string.Empty;
        public string Template { get; set; } = string.Empty; // Base64
        public string Algoritmo { get; set; } = "ANSI378";
    }

    public class RegistrarHuellasRequestDto
    {
        public string Dni { get; set; } = string.Empty;
        public string UsuarioRegistro { get; set; } = string.Empty;
        public List<RegistrarTemplateDto> Templates { get; set; } = new();
    }

    public class RegistrarHuellasResponseDto
    {
        public bool Success { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public List<int> Ids { get; set; } = new();
    }

    public class VerificarFaltantesRequestDto
    {
        public List<string> Dnis { get; set; } = new();
    }

    public class DniDetalleDto
    {
        public string Dni { get; set; } = string.Empty;
        public bool TieneHuellas { get; set; }
        public int CantidadTemplates { get; set; }
    }

    public class VerificarFaltantesResponseDto
    {
        public int TotalConsultados { get; set; }
        public int ConHuellas { get; set; }
        public int SinHuellas { get; set; }
        public List<string> DnisSinHuellas { get; set; } = new();
        public List<DniDetalleDto> Detalle { get; set; } = new();
    }
}
```

### Paso 5: Crear DbContext

**Data/BiometriaDbContext.cs:**
```csharp
using Microsoft.EntityFrameworkCore;
using BiometriaAPI.Models.Entities;

namespace BiometriaAPI.Data
{
    public class BiometriaDbContext : DbContext
    {
        public BiometriaDbContext(DbContextOptions<BiometriaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Biometria> Biometrias { get; set; }
        public DbSet<AuditoriaBiometria> AuditoriasBiometria { get; set; }
        public DbSet<HistorialBiometria> HistorialesBiometria { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de relaciones
            modelBuilder.Entity<HistorialBiometria>()
                .HasOne(h => h.Biometria)
                .WithMany(b => b.Historiales)
                .HasForeignKey(h => h.BiometriaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Índices para mejorar performance
            modelBuilder.Entity<Biometria>()
                .HasIndex(b => b.Dni);

            modelBuilder.Entity<Biometria>()
                .HasIndex(b => new { b.Dni, b.Estado });
        }
    }
}
```

### Paso 6: Crear Servicios

**Services/IBiometriaService.cs:**
```csharp
using BiometriaAPI.Models.DTOs;

namespace BiometriaAPI.Services
{
    public interface IBiometriaService
    {
        Task<BiometriaResponseDto?> ObtenerTemplatesPorDni(string dni);
        Task<RegistrarHuellasResponseDto> RegistrarHuellas(RegistrarHuellasRequestDto request);
        Task<VerificarFaltantesResponseDto> VerificarDnisFaltantes(VerificarFaltantesRequestDto request);
    }
}
```

**Services/BiometriaService.cs:**
```csharp
using BiometriaAPI.Data;
using BiometriaAPI.Models.DTOs;
using BiometriaAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace BiometriaAPI.Services
{
    public class BiometriaService : IBiometriaService
    {
        private readonly BiometriaDbContext _context;

        public BiometriaService(BiometriaDbContext context)
        {
            _context = context;
        }

        public async Task<BiometriaResponseDto?> ObtenerTemplatesPorDni(string dni)
        {
            var templates = await _context.Biometrias
                .Where(b => b.Dni == dni && b.Estado == 1)
                .Select(b => new TemplateDto
                {
                    Id = b.Id,
                    Dedo = b.Dedo ?? string.Empty,
                    Template = Convert.ToBase64String(b.Template ?? Array.Empty<byte>()),
                    FechaRegistro = b.FechaRegistro,
                    Estado = b.Estado,
                    Algoritmo = b.Algoritmo
                })
                .ToListAsync();

            if (!templates.Any())
                return null;

            return new BiometriaResponseDto
            {
                Dni = dni,
                Templates = templates,
                Cantidad = templates.Count
            };
        }

        public async Task<RegistrarHuellasResponseDto> RegistrarHuellas(RegistrarHuellasRequestDto request)
        {
            var ids = new List<int>();

            foreach (var templateDto in request.Templates)
            {
                var templateBytes = Convert.FromBase64String(templateDto.Template);
                var hash = GenerarHash(templateBytes);

                var biometria = new Biometria
                {
                    Dni = request.Dni,
                    Dedo = templateDto.Dedo,
                    Template = templateBytes,
                    FechaRegistro = DateTime.Now,
                    Estado = 1,
                    Tipo = 1,
                    UsuarioRegistro = request.UsuarioRegistro,
                    Algoritmo = templateDto.Algoritmo,
                    Hash = hash
                };

                _context.Biometrias.Add(biometria);
                await _context.SaveChangesAsync();
                ids.Add(biometria.Id);
            }

            return new RegistrarHuellasResponseDto
            {
                Success = true,
                Mensaje = $"{request.Templates.Count} templates registrados correctamente",
                Ids = ids
            };
        }

        public async Task<VerificarFaltantesResponseDto> VerificarDnisFaltantes(VerificarFaltantesRequestDto request)
        {
            var detalle = new List<DniDetalleDto>();
            var dnisSinHuellas = new List<string>();

            foreach (var dni in request.Dnis)
            {
                var count = await _context.Biometrias
                    .Where(b => b.Dni == dni && b.Estado == 1)
                    .CountAsync();

                var tieneHuellas = count > 0;

                detalle.Add(new DniDetalleDto
                {
                    Dni = dni,
                    TieneHuellas = tieneHuellas,
                    CantidadTemplates = count
                });

                if (!tieneHuellas)
                {
                    dnisSinHuellas.Add(dni);
                }
            }

            return new VerificarFaltantesResponseDto
            {
                TotalConsultados = request.Dnis.Count,
                ConHuellas = detalle.Count(d => d.TieneHuellas),
                SinHuellas = dnisSinHuellas.Count,
                DnisSinHuellas = dnisSinHuellas,
                Detalle = detalle
            };
        }

        private string GenerarHash(byte[] data)
        {
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(data);
            return Convert.ToHexString(hashBytes);
        }
    }
}
```

### Paso 7: Crear Controller

**Controllers/BiometriaController.cs:**
```csharp
using BiometriaAPI.Models.DTOs;
using BiometriaAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BiometriaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BiometriaController : ControllerBase
    {
        private readonly IBiometriaService _biometriaService;

        public BiometriaController(IBiometriaService biometriaService)
        {
            _biometriaService = biometriaService;
        }

        /// <summary>
        /// Obtiene todos los templates biométricos de un DNI
        /// </summary>
        [HttpGet("{dni}")]
        [ProducesResponseType(typeof(BiometriaResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObtenerTemplates(string dni)
        {
            var resultado = await _biometriaService.ObtenerTemplatesPorDni(dni);

            if (resultado == null)
                return NotFound(new { mensaje = $"No se encontraron templates para el DNI {dni}" });

            return Ok(resultado);
        }

        /// <summary>
        /// Registra uno o más templates biométricos
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(RegistrarHuellasResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RegistrarHuellas([FromBody] RegistrarHuellasRequestDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(request.Dni) || request.Templates.Count == 0)
                return BadRequest(new { mensaje = "DNI y Templates son requeridos" });

            var resultado = await _biometriaService.RegistrarHuellas(request);
            return CreatedAtAction(nameof(ObtenerTemplates), new { dni = request.Dni }, resultado);
        }

        /// <summary>
        /// Verifica qué DNIs de una lista no tienen huellas registradas
        /// </summary>
        [HttpPost("verificar-faltantes")]
        [ProducesResponseType(typeof(VerificarFaltantesResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VerificarFaltantes([FromBody] VerificarFaltantesRequestDto request)
        {
            if (!ModelState.IsValid || request.Dnis.Count == 0)
                return BadRequest(new { mensaje = "Debe proporcionar al menos un DNI" });

            var resultado = await _biometriaService.VerificarDnisFaltantes(request);
            return Ok(resultado);
        }
    }
}
```

### Paso 8: Configurar Program.cs

**Program.cs:**
```csharp
using BiometriaAPI.Data;
using BiometriaAPI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "Biometria API", 
        Version = "v1",
        Description = "API para gestión de templates biométricos"
    });
});

// Database
builder.Services.AddDbContext<BiometriaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BiometriaDB")));

// Services
builder.Services.AddScoped<IBiometriaService, BiometriaService>();

// CORS (opcional, según necesidades)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
```

## Ejecución y Pruebas

### 1. Ejecutar el Proyecto
```bash
dotnet run
```

### 2. Acceder a Swagger
```
https://localhost:7xxx/swagger
```

### 3. Pruebas con cURL

**Obtener templates:**
```bash
curl -X GET "https://localhost:7xxx/api/biometria/12345678"
```

**Registrar huellas:**
```bash
curl -X POST "https://localhost:7xxx/api/biometria" \
  -H "Content-Type: application/json" \
  -d '{
    "dni": "12345678",
    "usuarioRegistro": "admin",
    "templates": [
      {
        "dedo": "PulgarDerecho",
        "template": "base64data...",
        "algoritmo": "ANSI378"
      }
    ]
  }'
```

**Verificar faltantes:**
```bash
curl -X POST "https://localhost:7xxx/api/biometria/verificar-faltantes" \
  -H "Content-Type: application/json" \
  -d '{
    "dnis": ["12345678", "87654321", "11111111"]
  }'
```

## Mejoras Opcionales

### 1. Auditoría Automática (Middleware)
Crear middleware para registrar automáticamente en `AuditoriaBiometria`.

### 2. Versionado de API
```csharp
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
});
```

### 3. Autenticación JWT
```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => { /* config */ });
```

### 4. Rate Limiting
```csharp
builder.Services.AddRateLimiter(options => { /* config */ });
```

### 5. Logging con Serilog
```bash
dotnet add package Serilog.AspNetCore
```

### 6. Health Checks
```csharp
builder.Services.AddHealthChecks()
    .AddDbContextCheck<BiometriaDbContext>();
```

## Seguridad

1. **Encriptar templates en reposo:** Usar Always Encrypted de SQL Server
2. **HTTPS obligatorio:** Solo permitir conexiones seguras
3. **Validación de entrada:** Implementar FluentValidation
4. **Sanitización de DNI:** Validar formato y longitud
5. **Límite de tamaño:** Restringir tamaño de templates

## Performance

1. **Índices en BD:** Ya configurados en DNI y Estado
2. **Paginación:** Para endpoints que devuelven muchos registros
3. **Caché:** Usar Redis para templates frecuentemente consultados
4. **Async/Await:** Ya implementado en todos los métodos

## Deployment

### Docker
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["BiometriaAPI.csproj", "./"]
RUN dotnet restore
COPY . .
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BiometriaAPI.dll"]
```

### IIS
1. Publicar: `dotnet publish -c Release`
2. Configurar Application Pool (.NET CLR Version: No Managed Code)
3. Copiar archivos a `C:\inetpub\wwwroot\BiometriaAPI`

## Mantenimiento

- **Backups diarios** de la base de datos
- **Monitoreo** de logs y errores
- **Limpieza periódica** de auditorías antiguas
- **Actualización** de dependencias NuGet

## Referencias

- [ASP.NET Core Web API](https://learn.microsoft.com/en-us/aspnet/core/web-api/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [SQL Server Best Practices](https://learn.microsoft.com/en-us/sql/relational-databases/security/encryption/always-encrypted-database-engine)
