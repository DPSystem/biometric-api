# 📋 Instrucciones de Integración - BiometricAPI

## 🎯 Objetivo General

Generar componentes cliente que **consuman completamente la API BiometricAPI** en lugar de realizar operaciones locales. La API es la **única fuente de verdad** para todas las operaciones biométricas.

**Enfoque:** Desarrollo local → Validación → Producción

---

## 📊 Contexto Actual

La **API BiometricAPI** es una solución ASP.NET Core 8 con los siguientes endpoints:

### Endpoints Disponibles

```
GET    /api/biometria/{dni}                          → Obtiene templates de un DNI
POST   /api/biometria                                → Registra nuevos templates
POST   /api/biometria/verificar-faltantes            → Verifica DNIs sin huellas
GET    /api/biometria/health                         → Health check
```

### Base de Datos Actual

| Tabla                | Propósito                                |
| -------------------- | ---------------------------------------- |
| `Biometria`          | Almacena templates biométricos (huellas) |
| `AuditoriaBiometria` | Registra accesos (auditoría)             |
| `HistorialBiometria` | Historial de cambios en templates        |

---

## 🔄 Flujos de Negocio a Implementar

### 1️⃣ Flujo: Captura y Registro de Huellas

**Escenario:** Un operador registra las huellas dactilares de una persona

```
[Cliente WinForms/WPF]
        ↓
   [Captura biométrica con lector]
        ↓
   [Cliente genera template en Base64]
        ↓
   [Envía POST a API: /api/biometria]
        ↓
   [API: Decodifica, valida, almacena en BD]
        ↓
   [Respuesta: IDs de templates registrados]
        ↓
   [Cliente muestra confirmación]
```

**Request esperado:**

```json
{
  "dni": "12345678",
  "usuarioRegistro": "operador1",
  "templates": [
    {
      "dedo": "PulgarDerecho",
      "template": "AQABCDEFGH...base64...XYZ==",
      "algoritmo": "ANSI378"
    },
    {
      "dedo": "IndiceDerecho",
      "template": "AQABCDEFGH...base64...ABC==",
      "algoritmo": "ANSI378"
    }
  ]
}
```

**Response esperado:**

```json
{
  "success": true,
  "mensaje": "2 templates registrados correctamente",
  "ids": [1, 2]
}
```

---

### 2️⃣ Flujo: Verificación de Huellas (1:1 Matching)

**Escenario:** Verificar si una persona es quien dice ser (comparación 1:1)

```
[Cliente]
        ↓
   [Usuario ingresa DNI]
        ↓
   [Cliente captura huella actual]
        ↓
   [Solicita GET /api/biometria/{dni} a API]
        ↓
   [API retorna templates almacenados del DNI]
        ↓
   [Cliente compara template capturado con templates API]
        ↓
   [Cliente ejecuta algoritmo de matching]
        ↓
   [Resultado: Match (True/False) + Score de confianza]
        ↓
   [Cliente muestra: ✅ Acceso permitido / ❌ Acceso denegado]
```

**Consideraciones importantes:**

- El cliente **DEBE** descargar los templates desde la API
- El matching **PUEDE** hacerse en cliente (si tiene la librería) o en API (recomendado)
- Se debe almacenar el resultado en auditoría (logs locales o llamar a endpoint de auditoría)

---

### 3️⃣ Flujo: Búsqueda Biométrica (1:N Matching)

**Escenario:** Buscar a una persona en la base de datos usando su huella dactilar

```
[Cliente]
        ↓
   [Usuario captura huella desconocida]
        ↓
   [Cliente solicita GET /api/biometria para TODOS los DNIs]
        ↓
   [API retorna todos los templates disponibles]
        ↓
   [Cliente compara template capturado con TODOS]
        ↓
   [Cliente ejecuta matching 1:N]
        ↓
   [Resultado: List<DNI> coincidentes + scores]
        ↓
   [Cliente muestra: "Posibles coincidencias: DNI XXX (99% similitud)"]
```

**Consideraciones importantes:**

- Operación **MÁS COSTOSA** que 1:1
- Se requiere descarga de **TODOS** los templates
- Implementar **caché local** de templates con TTL
- Considerar **paginación** si hay muchos DNIs

---

### 4️⃣ Flujo: Verificación de Faltantes

**Escenario:** Antes de una operación masiva, verificar qué DNIs NO tienen huellas registradas

```
[Cliente]
        ↓
   [Usuario carga lista de DNIs (CSV/Excel)]
        ↓
   [Cliente envía POST /api/biometria/verificar-faltantes]
        ↓
   [API verifica quién tiene/no tiene huellas]
        ↓
   [Respuesta: Resumen + lista de DNIs faltantes]
        ↓
   [Cliente muestra: "1,500 personas sin huellas"]
```

**Request:**

```json
{
  "dnis": ["12345678", "87654321", "11223344", ...]
}
```

**Response:**

```json
{
  "totalConsultados": 3,
  "conHuellas": 2,
  "sinHuellas": 1,
  "dnisSinHuellas": ["87654321"]
}
```

---

## 🛠️ Componentes a Implementar en Cliente

### Requerimientos Funcionales

El cliente debe implementar **4 servicios principales**:

#### 1. **Servicio HTTP (APIClient)**

```csharp
public interface IApiClient
{
    // Obtener templates de un DNI
    Task<BiometriaResponseDto> ObtenerBiometrias(string dni);

    // Registrar nuevos templates
    Task<BiometriaResponseDto> RegistrarTemplates(RegistrarHuellasRequestDto request);

    // Verificar DNIs sin huellas
    Task<VerificarFaltantesDto> VerificarFaltantes(string[] dnis);

    // Health check
    Task<bool> HealthCheck();
}
```

**Características:**

- Manejo de timeout (30-60 segundos)
- Reintentos automáticos (máximo 3)
- Logging de requests/responses
- Manejo de excepciones HTTP

#### 2. **Servicio de Matching Biométrico (BiometricMatcher)**

```csharp
public interface IBiometricMatcher
{
    // Comparación 1:1 (verificación)
    MatchResult CompareOneToOne(
        byte[] templateCapturado,
        byte[] templateAlmacenado,
        MatchingAlgorithm algoritmo = MatchingAlgorithm.ANSI378);

    // Comparación 1:N (búsqueda)
    List<MatchResult> CompareOneToMany(
        byte[] templateCapturado,
        List<byte[]> templatesAlmacenados,
        float umbralMinimo = 0.85f);
}

public class MatchResult
{
    public string DNI { get; set; }
    public float Score { get; set; }  // 0.0 - 1.0
    public bool IsMatch { get; set; }
}
```

**Consideraciones:**

- Usar librería externa para matching (si disponible)
- Implementar algoritmo de similitud (distancia Euclidiana, etc.)
- Configurar umbral mínimo de confianza (ej: 0.85 = 85%)

#### 3. **Servicio de Caché Local**

```csharp
public interface IBiometricCache
{
    // Cachear templates por DNI
    void CacheTemplates(string dni, List<BiometriaTemplate> templates);

    // Obtener templates del caché
    List<BiometriaTemplate> GetCached(string dni);

    // Cachear todos los templates (para búsquedas 1:N)
    void CacheAllTemplates(Dictionary<string, List<BiometriaTemplate>> allDniTemplates);

    // Limpiar caché expirado
    void ClearExpired(TimeSpan ttl = null);
}
```

**Configuración sugerida:**

- TTL (Time To Live) de templates: **15 minutos**
- TTL de búsqueda masiva: **60 minutos**
- Tamaño máximo de caché: **100 MB**

#### 4. **Servicio de Auditoría Local**

```csharp
public interface IAuditService
{
    // Registrar intento de verificación
    void LogVerificationAttempt(string dni, bool resultado, float score, string usuario);

    // Registrar búsqueda 1:N
    void LogSearchOperation(List<MatchResult> resultados, string usuario);

    // Registrar registro de huellas
    void LogBiometricRegistration(string dni, int cantidadTemplates, string usuario);

    // Exportar auditoría local
    Task ExportLogsToAPI(string endpoint);
}
```

---

## 📝 Especificaciones Técnicas

### Modelos de Datos

```csharp
// DTO: Response de obtener biometrías
public class BiometriaResponseDto
{
    public string DNI { get; set; }
    public int Cantidad { get; set; }
    public List<BiometriaTemplate> Templates { get; set; }
}

public class BiometriaTemplate
{
    public int Id { get; set; }
    public string Dedo { get; set; }
    public string Template { get; set; }  // Base64
    public DateTime FechaRegistro { get; set; }
    public int Estado { get; set; }
    public string Algoritmo { get; set; }
}

// DTO: Request para registrar
public class RegistrarHuellasRequestDto
{
    public string DNI { get; set; }
    public string UsuarioRegistro { get; set; }
    public List<TemplateData> Templates { get; set; }
}

public class TemplateData
{
    public string Dedo { get; set; }
    public string Template { get; set; }  // Base64
    public string Algoritmo { get; set; }
}
```

### Configuración local (appsettings.json)

```json
{
  "BiometricAPIConfig": {
    "BaseUrl": "https://localhost:5001",
    "Timeout": 60,
    "MaxRetries": 3,
    "HealthCheckInterval": 30,
    "CacheExpiration": 900, // segundos
    "MatchingThreshold": 0.85,
    "LogLevel": "Information"
  },
  "Security": {
    "ValidarCertificado": false, // Solo desarrollo
    "Usuario": "cliente_local",
    "ApiKey": "" // Agregar antes de producción
  }
}
```

---

## 🔐 Seguridad

### ✅ En Desarrollo Local

```
API Base URL: https://localhost:5001
Protocolo: HTTPS (autofirmado permitido)
Autenticación: Ninguna (confiar en red local)
CORS: Habilitado para localhost
```

### ⚠️ Antes de Producción

```csharp
// 1. Validar certificados SSL
services.ConfigureHttpClientDefaults(http =>
{
    http.ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
    {
        AutomaticDecompression = DecompressionMethods.All,
        SslOptions = new System.Net.Security.SslClientAuthenticationOptions
        {
            RemoteCertificateValidationCallback = null  // Validar cert real
        }
    });
});

// 2. Agregar API Key en headers
client.DefaultRequestHeaders.Add("X-API-Key", config["Security:ApiKey"]);

// 3. Implementar autorización en API
services.AddAuthentication("ApiKey")
    .AddScheme<ApiKeyAuthOptions, ApiKeyAuthHandler>("ApiKey", null);

// 4. Encriptar datos sensibles
// - Templates en tránsito (HTTPS)
// - Caché local (con DataProtection API)
```

---

## 📦 Instalación y Configuración Inicial

### Paso 1: Iniciar API localmente

```bash
cd BiometriaAPI
dotnet build
dotnet run --configuration Debug
```

API disponible en: `https://localhost:5001`  
Swagger disponible en: `https://localhost:5001/swagger`

### Paso 2: Crear proyecto cliente

```bash
# Cliente WinForms / WPF
dotnet new winforms -n BiometricClient
# o
dotnet new wpf -n BiometricClient
```

### Paso 3: Instalar nugets

```bash
dotnet add package HttpClientFactory
dotnet add package Microsoft.Extensions.Http
dotnet add package Microsoft.Extensions.Configuration
dotnet add package Microsoft.Extensions.DependencyInjection
```

### Paso 4: Implementar servicios

Ver sección "Componentes a Implementar" arriba.

---

## 🧪 Testing y Validación (Desarrollo Local)

### Test 1: Health Check

```csharp
var resultado = await _apiClient.HealthCheck();
Assert.IsTrue(resultado);
```

### Test 2: Registrar Template

```csharp
var request = new RegistrarHuellasRequestDto
{
    DNI = "12345678",
    UsuarioRegistro = "test_user",
    Templates = new List<TemplateData>
    {
        new TemplateData
        {
            Dedo = "PulgarDerecho",
            Template = Convert.ToBase64String(templateBytes),
            Algoritmo = "ANSI378"
        }
    }
};

var resultado = await _apiClient.RegistrarTemplates(request);
Assert.IsTrue(resultado.Success);
Assert.IsNotNull(resultado.Ids);
```

### Test 3: Obtener Templates

```csharp
var resultado = await _apiClient.ObtenerBiometrias("12345678");
Assert.AreEqual("12345678", resultado.DNI);
Assert.IsTrue(resultado.Cantidad > 0);
```

### Test 4: Verificar Faltantes

```csharp
var dnis = new[] { "12345678", "87654321" };
var resultado = await _apiClient.VerificarFaltantes(dnis);
Assert.AreEqual(2, resultado.TotalConsultados);
```

### Test 5: Matching 1:1

```csharp
var templateCapturado = ObtenerTemplateDelLector();
var resultadoAPI = await _apiClient.ObtenerBiometrias("12345678");
var templateAlmacenado = Convert.FromBase64String(resultadoAPI.Templates[0].Template);

var matchResult = _matcher.CompareOneToOne(templateCapturado, templateAlmacenado);
Assert.IsTrue(matchResult.IsMatch);
Assert.IsTrue(matchResult.Score >= 0.85);
```

### Test 6: Matching 1:N

```csharp
var templateCapturado = ObtenerTemplateDelLector();
var todosLosDatos = await _apiClient.ObtenerTodosLosDatos();

var resultados = _matcher.CompareOneToMany(templateCapturado, todosLosDatos);
Assert.IsTrue(resultados.Count > 0);
Assert.IsTrue(resultados[0].Score >= 0.85);
Assert.IsNotEmpty(resultados[0].DNI);
```

---

## 🚀 Migración a Producción

### Pre-Requisitos

- [ ] **API en servidor de producción** (en lugar de localhost:5001)
- [ ] **Base de datos SQL Server** en producción
- [ ] **Certificado SSL válido** (no autofirmado)
- [ ] **Autenticación OAuth2 o API Key** configurada
- [ ] **Rate limiting** en API
- [ ] **Logs centralizados** (ELK, Application Insights, etc.)

### Cambios Requeridos

#### En appsettings.json (Producción)

```json
{
  "BiometricAPIConfig": {
    "BaseUrl": "https://api-biometric.empresa.com", // URL REAL
    "Timeout": 30,
    "MaxRetries": 2,
    "CacheExpiration": 3600, // 1 hora en producción
    "MatchingThreshold": 0.95, // Más estricto en producción
    "LogLevel": "Error" // Solo errores
  },
  "Security": {
    "ValidarCertificado": true, // ⚠️ OBLIGATORIO
    "Usuario": "app_production",
    "ApiKey": "XXXXXXXXXXXXX" // Desde Azure KeyVault
  }
}
```

#### En Startup

```csharp
// Agregar en Program.cs
if (!env.IsDevelopment())
{
    // Usar Azure KeyVault en producción
    var keyVaultUrl = new Uri($"https://{config["KeyVault:Name"]}.vault.azure.net");
    var credential = new DefaultAzureCredential();
    var client = new SecretClient(keyVaultUrl, credential);

    var apiKey = client.GetSecretAsync("BiometricAPI-Key").Result.Value.Value;

    services.Configure<BiometricAPIConfig>(options =>
    {
        options.ApiKey = apiKey;
        options.BaseUrl = config["BiometricAPIConfig:BaseUrl"];
    });
}
```

### Checklist de Validación

Antes de subir a producción:

- [ ] **Conectividad:** Cliente puede llegar a API en producción
- [ ] **Autenticación:** Cliente se autentica correctamente
- [ ] **Rendimiento:** Operaciones 1:1 < 2 segundos
- [ ] **Rendimiento 1:N:** Operaciones con 10,000 DNIs < 5 segundos
- [ ] **Caché:** Funciona y se expira correctamente
- [ ] **Auditoría:** Todos los accesos se registran
- [ ] **Manejo de errores:** Respuestas HTTP 4xx/5xx se manejan
- [ ] **Logs:** Se envían a sistema centralizado
- [ ] **HTTPS:** Validación de certificado funciona
- [ ] **Rate limiting:** Cliente no excede límites

---

## 📊 Monitoreo en Producción

### Métricas a Seguir

```csharp
// Implementar telemetría
public class BiometricMetrics
{
    public int TotalRegistrosRealizados { get; set; }
    public int TotalVerificacionesSatisfactorias { get; set; }
    public int TotalVerificacionesFallidas { get; set; }
    public float TasaExitoVerificacion { get; set; }  // %
    public double TiempoPromedio_1o1 { get; set; }  // ms
    public double TiempoPromedio_1oN { get; set; }  // ms
    public int TotalBusquedas_1oN { get; set; }
    public int ErroresConexion { get; set; }
}
```

### Alertas Recomendadas

- Tasa de éxito < 95%
- Tiempo promedio 1:1 > 5 segundos
- Tiempo promedio 1:N > 30 segundos
- Errores de conexión > 5 por hora
- API no responde (health check falla)

---

## 🎓 Documentación de Referencia

### Archivos a Consultar

- `BiometriaAPI/README.md` - Documentación de la API
- `BiometriaAPI/TESTING.md` - Guía de testing
- `BiometriaAPI/database_setup.sql` - Estructura de BD
- Swagger: `/swagger/index.html` en la API

### Endpoints Detallados

Ver la especificación OpenAPI en el Swagger de la API.

---

## ⚠️ Consideraciones Importantes

### 1. **Operaciones Locales vs API**

**LOCALIZACIÓN** ❌ (NO HACER)

```csharp
// ❌ INCORRECTO: Guardar archivos localmente
File.WriteAllBytes($"templates/{dni}_pulgar.bin", templateBytes);
```

**CENTRALIZACIÓN** ✅ (CORRECTO)

```csharp
// ✅ CORRECTO: Usar API como única fuente de verdad
await _apiClient.RegistrarTemplates(new RegistrarHuellasRequestDto
{
    DNI = dni,
    UsuarioRegistro = usuario,
    Templates = templates
});
```

### 2. **Caché vs API**

- **Caché local:** Para optimizar performance (1:N searches)
- **API:** Única fuente de verdad para persistencia
- **Invalidación de caché:** Cuando se registran nuevos templates

### 3. **Matching: Cliente vs API**

**Opción A: Matching en cliente** ✅

- Pros: Más rápido, sin load en API
- Contras: Requiere librería de matching
- Usar para: Verificación 1:1 con pocos templates

**Opción B: Matching en API** ✅ (RECOMENDADO)

- Pros: Centralizado, más seguro, escalable
- Contras: Más load en servidor
- Usar para: Búsquedas 1:N, casos críticos

### 4. **Timeouts**

```csharp
// 1:1 Matching (pocos templates): 2-5 segundos
// 1:N Matching (miles de DNIs): 10-60 segundos
// Health check: 5 segundos
```

---

## 🤝 Preguntas para la IA de Visual Studio

Al usar esta documentación con la IA de VS 2025, ser específico:

1. **"Genéra la clase APIClient basada en estas especificaciones"**
2. **"Implementa el servicio IBiometricMatcher con comparación 1:1"**
3. **"Crea un sistema de caché con expiración de 15 minutos"**
4. **"Genera la UI para capturar DNI y huella dactilar"**
5. **"Implementa logging detallado de todas las operaciones"**
6. **"Crea un formulario de configuración (API URL, timeouts, etc.)"**
7. **"Genera tests unitarios para los servicios"**

---

## 📅 Próximos Pasos

1. **Semana 1:** Implementar APIClient y servicios básicos
2. **Semana 2:** Implementar UI de captura y registro
3. **Semana 3:** Testing local exhaustivo
4. **Semana 4:** Integración con lector biométrico real
5. **Semana 5:** Validación en producción
6. **Semana 6:** Deploy a producción

---

## 📞 Soporte

Para dudas sobre la API: Revisar `BiometriaAPI/README.md`  
Para dudas sobre arquitectura cliente: Consultar este documento

**Versión del documento:** 1.0  
**Fecha:** Marzo 2026  
**Estado:** Listo para desarrollo
