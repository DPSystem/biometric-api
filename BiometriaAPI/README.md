# Biometría API - .NET 8

Una **Web API completa en .NET 8** para gestionar un sistema de biometría (huellas dactilares) con SQL Server.

## 📋 Descripción

API REST para registrar, obtener y verificar templates biométricos (huellas dactilares) de personas identificadas por su DNI.

## 🚀 Características

✅ **3 Endpoints principales:**

- `GET /api/biometria/{dni}` - Obtener templates de un DNI
- `POST /api/biometria` - Registrar nuevos templates
- `POST /api/biometria/verificar-faltantes` - Verificar DNIs sin huellas

✅ **Tecnología moderna:**

- .NET 8 con ASP.NET Core Web API
- Entity Framework Core para acceso a datos
- SQL Server como base de datos
- Swagger/OpenAPI para documentación interactiva
- Async/Await para operaciones asincrónicas
- Logging integrado

✅ **Seguridad y auditoría:**

- Hash SHA-256 de templates
- Tabla de auditoría para registrar accesos
- Tabla de historial para cambios
- Validación de entrada en todos los endpoints

## 📁 Estructura del Proyecto

```
BiometriaAPI/
├── Controllers/
│   └── BiometriaController.cs          # API endpoints
├── Models/
│   ├── Entities/                       # Clases que mapean tablas
│   │   ├── Biometria.cs
│   │   ├── AuditoriaBiometria.cs
│   │   └── HistorialBiometria.cs
│   └── DTOs/                           # Data Transfer Objects
│       ├── BiometriaResponseDto.cs
│       ├── RegistrarHuellasRequestDto.cs
│       └── VerificarFaltantesDto.cs
├── Data/
│   └── BiometriaDbContext.cs           # Contexto de EF Core
├── Services/
│   ├── IBiometriaService.cs            # Interfaz del servicio
│   └── BiometriaService.cs             # Implementación
├── Properties/
│   └── launchSettings.json
├── BiometriaAPI.csproj
├── Program.cs                          # Configuración principal
├── appsettings.json                    # Configuración de producción
├── appsettings.Development.json        # Configuración de desarrollo
├── database_setup.sql                  # Script para crear BD
└── README.md (este archivo)
```

## 🛠️ Requisitos Previos

- **.NET 8 SDK** (Descargar desde https://dotnet.microsoft.com/download)
- **SQL Server** (LocalDB, Express o cualquier versión)
- **Visual Studio Code**, **Visual Studio** o **Rider**

## 📦 Instalación y Ejecución

### Paso 1: Clonar o descargar el proyecto

```bash
cd c:\Proyectos\Biometric-API\BiometriaAPI
```

### Paso 2: Restaurar dependencias

```bash
dotnet restore
```

### Paso 3: Crear la base de datos

Opción A - Usando Entity Framework (automático):

```bash
# La BD se crea automáticamente al ejecutar la aplicación
```

Opción B - Ejecutar el script SQL manualmente:

1. Abrir SQL Server Management Studio
2. Conectarse a tu servidor SQL Server
3. Crear una base de datos llamada "Biometria"
4. Ejecutar el archivo `database_setup.sql`

### Paso 4: Verificar la cadena de conexión

En `appsettings.json`, modificar si es necesario:

```json
{
  "ConnectionStrings": {
    "BiometriaDB": "Server=.;Database=Biometria;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Si usas SQL Server Express:

```
Server=localhost\SQLEXPRESS;Database=Biometria;Trusted_Connection=True;TrustServerCertificate=True;
```

### Paso 5: Ejecutar la aplicación

```bash
dotnet run
```

La API se abrirá automáticamente en:

- 🌐 **Desarrollo:** http://localhost:5000
- 🔒 **HTTPS:** https://localhost:5001

### Paso 6: Acceder a Swagger

Swagger abrirá automáticamente en http://localhost:5000

Si no se abre automáticamente, ir a:

```
http://localhost:5000
o
https://localhost:5001
```

## 📡 Ejemplos de Uso

### 1️⃣ Obtener templates de un DNI

**Request:**

```bash
curl -X GET "http://localhost:5000/api/biometria/12345678" -H "accept: application/json"
```

**Response (200 OK):**

```json
{
  "dni": "12345678",
  "templates": [
    {
      "id": 1,
      "dedo": "PulgarDerecho",
      "template": "base64_encoded_data...",
      "fechaRegistro": "2026-03-20T10:30:00",
      "estado": 1,
      "algoritmo": "ANSI378"
    }
  ],
  "cantidad": 1
}
```

**Response (404 Not Found):**

```json
{
  "mensaje": "No se encontraron templates para el DNI: 12345678"
}
```

### 2️⃣ Registrar templates

**Request:**

```bash
curl -X POST "http://localhost:5000/api/biometria" \
  -H "Content-Type: application/json" \
  -d '{
    "dni": "12345678",
    "usuarioRegistro": "admin",
    "templates": [
      {
        "dedo": "PulgarDerecho",
        "template": "Qk1QAAA...",
        "algoritmo": "ANSI378"
      },
      {
        "dedo": "IndiceDerecho",
        "template": "Qk1QAAA...",
        "algoritmo": "ANSI378"
      }
    ]
  }'
```

**Response (201 Created):**

```json
{
  "success": true,
  "mensaje": "2 templates registrados correctamente",
  "ids": [15, 16]
}
```

**Response (400 Bad Request):**

```json
{
  "mensaje": "DNI y templates son requeridos"
}
```

### 3️⃣ Verificar DNIs sin huellas

**Request:**

```bash
curl -X POST "http://localhost:5000/api/biometria/verificar-faltantes" \
  -H "Content-Type: application/json" \
  -d '{
    "dnis": ["12345678", "87654321", "11111111", "22222222"]
  }'
```

**Response (200 OK):**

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

### 4️⃣ Health Check

**Request:**

```bash
curl -X GET "http://localhost:5000/api/biometria/health"
```

**Response (200 OK):**

```json
{
  "status": "API Biometría está funcionando correctamente"
}
```

## 🔄 Ciclo de Vida del Desarrollo

### Desarrollo Local

1. **Clonar y configurar:**

   ```bash
   dotnet restore
   ```

2. **Ejecutar en desarrollo:**

   ```bash
   dotnet run
   ```

3. **Probar en Swagger:**
   - Ir a http://localhost:5000
   - Probar todos los endpoints

4. **Ver logs en consola**

### Antes de Producción

1. **Verificar la cadena de conexión** en `appsettings.json`
2. **Cambiar secrets** en `appsettings.json` si es necesario
3. **Desabilitar Swagger** en producción (solo en desarrollo)
4. **Compilar en Release:**
   ```bash
   dotnet build -c Release
   ```

### Despliegue a Producción

#### Opción 1: Windows Server (IIS)

```bash
# Publicar como carpeta autocontenida
dotnet publish -c Release -o ./publish

# Copiar la carpeta 'publish' a tu servidor IIS
# Crear un Application Pool en IIS
# Crear un sitio que apunte a la carpeta 'publish'
```

#### Opción 2: Docker (Recomendado)

1. **Crear Dockerfile (crear archivo sin extensión):**

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /build
COPY . .
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 5000 5001
ENTRYPOINT ["dotnet", "BiometriaAPI.dll"]
```

2. **Compilar imagen Docker:**

```bash
docker build -t biometria-api:latest .
```

3. **Ejecutar contenedor:**

```bash
docker run -p 5000:5000 -p 5001:5001 \
  -e "ConnectionStrings__BiometriaDB=Server=tu_servidor_sqlserver;Database=Biometria;..." \
  biometria-api:latest
```

#### Opción 3: Azure App Service

```bash
# Publicar directamente a Azure
dotnet publish -c Release
# Usar Azure DevOps o GitHub Actions para CI/CD
```

## 🧪 Testing

### Con Swagger (Recomendado)

1. Ejecutar `dotnet run`
2. Ir a http://localhost:5000
3. Probar cada endpoint directamente desde la UI de Swagger

### Con Postman

1. Descargar Postman desde https://www.postman.com/
2. Importar la colección de endpoints (adjunta)
3. Probar en desarrollo y producción

### Con cURL (desde PowerShell o Terminal)

Ejemplos incluidos arriba ↑

## 📊 Diagrama de Base de Datos

```
┌─────────────────────────────────┐
│        Biometria                │
├─────────────────────────────────┤
│ Id (PK)                         │
│ Dni                             │
│ Dedo                            │
│ Template (varbinary)            │
│ FechaRegistro                   │
│ Estado                          │
│ Tipo                            │
│ UsuarioRegistro                 │
│ FechaUltimaModificacion         │
│ Algoritmo                       │
│ Hash (SHA-256)                  │
└──────────┬──────────────────────┘
           │
           ├─────────────────────┐
           │                     │
           ▼                     ▼
┌──────────────────────┐  ┌──────────────────────┐
│ HistorialBiometria   │  │ AuditoriaBiometria   │
├──────────────────────┤  ├──────────────────────┤
│ Id (PK)              │  │ Id (PK)              │
│ BiometriaId (FK)     │  │ BiometriaId (FK)*    │
│ FechaCambio          │  │ UsuarioAcceso        │
│ UsuarioCambio        │  │ FechaAcceso          │
│ CambioTipo           │  │ TipoAcceso           │
│ TemplateAnterior     │  │ IP                   │
│ Motivo               │  │ Detalle              │
└──────────────────────┘  └──────────────────────┘
```

## 🔐 Consideraciones de Seguridad

⚠️ **Para Producción:**

1. ✅ Cambiar el Connection String por uno seguro
2. ✅ Usar HTTPS obligatoriamente
3. ✅ Implementar autenticación JWT
4. ✅ Desabilitar Swagger en producción
5. ✅ Usar secretos seguros (Azure Key Vault, appsettings de producción)
6. ✅ Implementar CORS restrictivo
7. ✅ Validar y sanitizar todas las entradas
8. ✅ Backups automáticos de la base de datos
9. ✅ Logging y monitoreo en producción

## 📝 Archivo Ejemplo: Registrar Huellas

**biometria_data.json** (Ejemplo con datos reales):

```json
{
  "dni": "12345678",
  "usuarioRegistro": "admin",
  "templates": [
    {
      "dedo": "PulgarDerecho",
      "template": "Qk1QAAA+AAAFAA4ADgAJAAkACQACAAIACQAJAAAAAAAEAAAABAAAAA==",
      "algoritmo": "ANSI378"
    },
    {
      "dedo": "IndiceDerecho",
      "template": "Qk1QAAA+AAAFAA4ADgAJAAkACQACAAIACQAJAAAAAAAEAAAABAAAAA==",
      "algoritmo": "ANSI378"
    }
  ]
}
```

## 🤝 Soporte

Para problemas o dudas:

1. Revisar los logs en consola
2. Verificar la cadena de conexión SQL Server
3. Verificar que SQL Server está ejecutándose
4. Verificar que el puerto 5000 está disponible

## 📄 Licencia

Este proyecto es de código abierto y está disponible bajo la licencia MIT.

---

**¡Hecho con ❤️ para gestionar biometría de forma segura!**

Última actualización: Marzo 2026
