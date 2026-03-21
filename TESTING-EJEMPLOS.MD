# 🧪 Guía Completa de Testing - BiometricAPI

## ✅ Estado Actual

- ✅ **API:** Corriendo en `http://localhost:5000`
- ✅ **Base de Datos:** SQL Server local (Biometria)
- ✅ **Swagger UI:** Disponible en `http://localhost:5000/swagger/index.html`
- ✅ **Compilación:** Exitosa sin errores

---

## 🚀 Acceso a la API

### Opción 1: Swagger UI (Interfaz Gráfica)

**URL:** http://localhost:5000/swagger/index.html

Aquí puedes:

- Ver todos los endpoints disponibles
- Probar cada endpoint con parámetros
- Ver respuestas y ejemplos
- Exportar especificación OpenAPI

### Opción 2: Postman / Insomnia

**Base URL:** `http://localhost:5000`

O importa el Swagger directamente en Postman:

```
Postman > Import > Link > http://localhost:5000/swagger/v1/swagger.json
```

### Opción 3: cURL / PowerShell

Ver ejemplos abajo en esta guía.

---

## 📋 Endpoints Disponibles

### 1. Health Check

```
GET /api/biometria/health
```

**Descripción:** Verificar que la API está activa  
**Parámetros:** Ninguno

**Example cURL:**

```bash
curl http://localhost:5000/api/biometria/health
```

**Example PowerShell:**

```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/biometria/health" -Method Get
```

**Respuesta esperada:**

```
OK o estado HTTP 200
```

---

### 2. Registrar Huellas (POST)

```
POST /api/biometria
```

**Descripción:** Registrar uno o más templates biométricos para un DNI  
**Content-Type:** `application/json`

**Body esperado:**

```json
{
  "dni": "12345678",
  "usuarioRegistro": "operador1",
  "templates": [
    {
      "dedo": "PulgarDerecho",
      "template": "AQABCDEFGH...====",
      "algoritmo": "ANSI378"
    },
    {
      "dedo": "IndiceDerecho",
      "template": "BQABCDEFGH...====",
      "algoritmo": "ANSI378"
    }
  ]
}
```

**Example cURL:**

```bash
curl -X POST http://localhost:5000/api/biometria \
  -H "Content-Type: application/json" \
  -d '{
    "dni": "12345678",
    "usuarioRegistro": "admin",
    "templates": [
      {
        "dedo": "PulgarDerecho",
        "template": "QVFBQkNERUZHSElKS0xNTk9QUVJTVFVWV1hZWlphYmNkZWZnaGlqa2xtbm9w",
        "algoritmo": "ANSI378"
      }
    ]
  }'
```

**Example PowerShell:**

```powershell
$body = @{
    dni = "12345678"
    usuarioRegistro = "admin"
    templates = @(
        @{
            dedo = "PulgarDerecho"
            template = "QVFBQkNERUZHSElKS0xNTk9QUVJTVFVWV1hZWlphYmNkZWZnaGlqa2xtbm9w"
            algoritmo = "ANSI378"
        }
    )
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/biometria" `
  -Method Post `
  -ContentType "application/json" `
  -Body $body
```

**Respuesta esperada:**

```json
{
  "success": true,
  "mensaje": "1 templates registrados correctamente",
  "ids": [1]
}
```

---

### 3. Obtener Biometrías por DNI (GET)

```
GET /api/biometria/{dni}
```

**Descripción:** Obtener todos los templates registrados para un DNI  
**Parámetros:**

- `dni` (string, required): DNI de 8 dígitos

**Example cURL:**

```bash
curl http://localhost:5000/api/biometria/12345678
```

**Example PowerShell:**

```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/biometria/12345678" -Method Get
```

**Respuesta esperada:**

```json
{
  "dni": "12345678",
  "cantidad": 1,
  "templates": [
    {
      "id": 1,
      "dedo": "PulgarDerecho",
      "template": "QVFBQkNERUZHSElKS0xNTk9QUVJTVFVWV1hZWlphYmNkZWZnaGlqa2xtbm9w",
      "fechaRegistro": "2026-03-21T10:30:00",
      "estado": 1,
      "algoritmo": "ANSI378"
    }
  ]
}
```

---

### 4. Verificar Faltantes (POST)

```
POST /api/biometria/verificar-faltantes
```

**Descripción:** Verificar cuáles DNIs NO tienen huellas registradas  
**Content-Type:** `application/json`

**Body esperado:**

```json
{
  "dnis": ["12345678", "87654321", "11223344"]
}
```

**Example cURL:**

```bash
curl -X POST http://localhost:5000/api/biometria/verificar-faltantes \
  -H "Content-Type: application/json" \
  -d '{
    "dnis": ["12345678", "87654321", "11223344"]
  }'
```

**Example PowerShell:**

```powershell
$body = @{
    dnis = @("12345678", "87654321", "11223344")
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/biometria/verificar-faltantes" `
  -Method Post `
  -ContentType "application/json" `
  -Body $body
```

**Respuesta esperada:**

```json
{
  "totalConsultados": 3,
  "conHuellas": 1,
  "sinHuellas": 2,
  "dnisSinHuellas": ["87654321", "11223344"],
  "detalle": [
    {
      "dni": "12345678",
      "tieneHuellas": true,
      "cantidadTemplates": 1
    },
    {
      "dni": "87654321",
      "tieneHuellas": false,
      "cantidadTemplates": 0
    },
    {
      "dni": "11223344",
      "tieneHuellas": false,
      "cantidadTemplates": 0
    }
  ]
}
```

---

## 🧪 Plan de Testing Completo

### Flujo 1: Verificación Básica

```powershell
# 1. Health Check
Invoke-RestMethod "http://localhost:5000/api/biometria/health"
# Esperado: OK o 200

# 2. Registrar DNI "99999999" con 1 template
$registroBody = @{
    dni = "99999999"
    usuarioRegistro = "test_dev"
    templates = @(
        @{
            dedo = "PulgarDerecho"
            template = "VGVzdFRlbXBsYXRlRm9yVGVzdGluZ0pVU1RBVGVzdA=="  # "TestTemplateForTestingJUSTATest" en base64
            algoritmo = "ANSI378"
        }
    )
} | ConvertTo-Json

$registroResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/biometria" `
  -Method Post -ContentType "application/json" -Body $registroBody

Write-Host "Registro exitoso:" $registroResponse.ids

# 3. Obtener las huellas registradas
$obtenerResponse = Invoke-RestMethod "http://localhost:5000/api/biometria/99999999"
Write-Host "Cantidad de templates:" $obtenerResponse.cantidad
Write-Host "DNI registrado:" $obtenerResponse.dni

# 4. Verificar faltantes
$verificarBody = @{
    dnis = @("99999999", "88888888", "77777777")
} | ConvertTo-Json

$verificarResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/biometria/verificar-faltantes" `
  -Method Post -ContentType "application/json" -Body $verificarBody

Write-Host "DNIs sin huellas:" $verificarResponse.dnisSinHuellas.Count
```

### Flujo 2: Testing Masivo

```powershell
# Registrar múltiples DNIs con múltiples dedos

$dnis = @("11111111", "22222222", "33333333", "44444444", "55555555")
$dedos = @("PulgarDerecho", "IndiceDerecho", "MedioDerecho", "AnularDerecho", "MeñiqueDerecho")

foreach ($dni in $dnis) {
    $templates = @()
    foreach ($dedo in $dedos) {
        $templates += @{
            dedo = $dedo
            template = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes("Template_$dni`_$dedo"))
            algoritmo = "ANSI378"
        }
    }

    $body = @{
        dni = $dni
        usuarioRegistro = "bulk_test"
        templates = $templates
    } | ConvertTo-Json

    $response = Invoke-RestMethod -Uri "http://localhost:5000/api/biometria" `
      -Method Post -ContentType "application/json" -Body $body

    Write-Host "DNI $dni - Registrados: $($response.ids.Count) templates"
}

# Verificar cuántos DNIs tienen huellas
$verificarBody = @{
    dnis = $dnis
} | ConvertTo-Json

$verificarResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/biometria/verificar-faltantes" `
  -Method Post -ContentType "application/json" -Body $verificarBody

Write-Host "Resultado: $($verificarResponse.conHuellas) con huellas, $($verificarResponse.sinHuellas) sin huellas"
```

---

## 🔍 Testing Manual en Swagger UI

1. **Abre:** http://localhost:5000/swagger/index.html
2. **Expande cada endpoint** y presiona "Try it out"
3. **Ingresa parámetros** según corresponda
4. **Presiona "Execute"**
5. **Observa respuestas** en la sección "Response"

---

## 📊 Casos de Prueba

### Caso 1: Registro Simple

- **DNI:** 12345678
- **Dedo:** PulgarDerecho
- **Template:** Base64 string válido
- **Algoritmo:** ANSI378
- **Resultado esperado:** success = true, ids = [1]

### Caso 2: Múltiples Templates

- **DNI:** 87654321
- **Dedos:** 5 dedos diferentes
- **Resultado esperado:** success = true, ids = [2,3,4,5,6]

### Caso 3: Consultar Existentes

- **DNI:** 12345678
- **Resultado esperado:** cantidad > 0, templates lleno

### Caso 4: Verificar Faltantes

- **DNIs:** 3 existentes + 2 inexistentes
- **Resultado esperado:** sinHuellas = 2

### Caso 5: DNI Inválido

- **DNI:** "invalid" (no es 8 dígitos)
- **Resultado esperado:** Error HTTP 400

### Caso 6: Template Duplicado

- **DNI:** Mismo DNI + mismo dedo
- **Resultado esperado:** Handle gracefully (error o sobreescribir)

---

## 🛠️ Troubleshooting

### "Connection refused"

```
Error: Unable to connect to http://localhost:5000

Solución:
1. Verificar que la API está corriendo (ver puerto en netstat)
2. Verificar firewall
3. Intentar https://localhost:5001 en lugar de http
```

### "Database connection failed"

```
Error: Cannot connect to SQL Server

Solución:
1. Verificar SQL Server está corriendo
2. Verificar connection string en appsettings.json
3. Ejecutar: "CREATE DATABASE Biometria" manualmente
```

### "Invalid token / Invalid JSON"

```
Error: JSON parse error

Solución:
1. Validar que el JSON está bien formado
2. Verificar que "template" es un string válido en Base64
3. Verificar comillas y comas
```

---

## 📝 Script Completo de Testing en PowerShell

```powershell
# Script: Test-BiometricAPI.ps1

param(
    [string]$BaseUrl = "http://localhost:5000",
    [bool]$Verbose = $true
)

function Test-HealthCheck {
    Write-Host "🔄 Probando Health Check..."
    try {
        $response = Invoke-RestMethod "$BaseUrl/api/biometria/health" -Method Get
        Write-Host "✅ Health Check: OK" -ForegroundColor Green
        return $true
    } catch {
        Write-Host "❌ Health Check FALLÓ: $_" -ForegroundColor Red
        return $false
    }
}

function Test-RegisterBiometric {
    Write-Host "🔄 Probando Registro de Biometría..."
    try {
        $body = @{
            dni = "99999999"
            usuarioRegistro = "script_test"
            templates = @(
                @{
                    dedo = "PulgarDerecho"
                    template = "VGVzdFRlbXBsYXRl"
                    algoritmo = "ANSI378"
                }
            )
        } | ConvertTo-Json

        $response = Invoke-RestMethod "$BaseUrl/api/biometria" `
          -Method Post -ContentType "application/json" -Body $body

        if ($response.success) {
            Write-Host "✅ Registro Exitoso - IDs: $($response.ids)" -ForegroundColor Green
            return $response.ids[0]
        } else {
            Write-Host "❌ Registro Falló: $($response.mensaje)" -ForegroundColor Red
            return $null
        }
    } catch {
        Write-Host "❌ Error en Registro: $_" -ForegroundColor Red
        return $null
    }
}

function Test-GetBiometric {
    param([string]$DNI)
    Write-Host "🔄 Probando Obtener Biometría para DNI: $DNI..."
    try {
        $response = Invoke-RestMethod "$BaseUrl/api/biometria/$DNI" -Method Get

        if ($response.cantidad -gt 0) {
            Write-Host "✅ Biometría Encontrada - Cantidad: $($response.cantidad)" -ForegroundColor Green
            return $true
        } else {
            Write-Host "⚠️ No hay biometrías para este DNI" -ForegroundColor Yellow
            return $false
        }
    } catch {
        Write-Host "❌ Error al obtener: $_" -ForegroundColor Red
        return $false
    }
}

function Test-VerifyMissing {
    param([array]$DNIs)
    Write-Host "🔄 Probando Verificar Faltantes con $($ DNIs.Count) DNIs..."
    try {
        $body = @{
            dnis = $DNIs
        } | ConvertTo-Json

        $response = Invoke-RestMethod "$BaseUrl/api/biometria/verificar-faltantes" `
          -Method Post -ContentType "application/json" -Body $body

        Write-Host "✅ Con Huellas: $($response.conHuellas), Sin Huellas: $($response.sinHuellas)" -ForegroundColor Green
        return $true
    } catch {
        Write-Host "❌ Error en Verificación: $_" -ForegroundColor Red
        return $false
    }
}

# Ejecutar todas las pruebas
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  🧪 TESTING BIOMETRIC API" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$testsPassed = 0
$testsFailed = 0

if (Test-HealthCheck) { $testsPassed++ } else { $testsFailed++ }

$testDNI = "99999999"
if (Test-RegisterBiometric) { $testsPassed++ } else { $testsFailed++ }

if (Test-GetBiometric $testDNI) { $testsPassed++ } else { $testsFailed++ }

if (Test-VerifyMissing @($testDNI, "88888888", "77777777")) { $testsPassed++ } else { $testsFailed++ }

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  📊 RESUMEN" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "✅ Pruebas Exitosas: $testsPassed" -ForegroundColor Green
Write-Host "❌ Pruebas Fallidas: $testsFailed" -ForegroundColor Red
Write-Host ""
```

---

## 📞 Notas Importantes

- **Base64 Templates:** Los templates DEBEN ser strings válidos en Base64
- **DNI Format:** 8 dígitos exactamente
- **Timeouts:** Operaciones masivas pueden tomar más de 30 segundos
- **Logging:** Verificar logs en `BiometriaAPI/bin/Debug/net8.0/logs/`
- **Database:** Se crea automáticamente si no existe

---

## ✨ Próximos Pasos

1. **Testing Local:** Ejecutar todas las pruebas en http://localhost:5000
2. **Documentación:** Validar que Swagger muestra todos los endpoints
3. **Cliente:** Pasar instrucciones a IA de VS 2025 para generar cliente
4. **Producción:** Implementar cambios de seguridad antes de deploy

---

**Fecha:** Marzo 21, 2026  
**Version:** 1.0  
**Estado:** API Operacional ✅
