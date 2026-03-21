# Biometría API - Guía de Pruebas

Este documento contiene ejemplos reales para probar todos los endpoints de la API.

## 📌 URL Base

- **Desarrollo:** `http://localhost:5000`
- **HTTPS:** `https://localhost:5001`

---

## ✅ Test 1: Health Check

Verificar que la API está funcionando

### cURL

```bash
curl -X GET "http://localhost:5000/api/biometria/health"
```

### Respuesta esperada (200 OK)

```json
{
  "status": "API Biometría está funcionando correctamente"
}
```

---

## ✅ Test 2: Registrar Huellas (POST /api/biometria)

### cURL

```bash
curl -X POST "http://localhost:5000/api/biometria" \
  -H "Content-Type: application/json" \
  -d '{
    "dni": "12345678",
    "usuarioRegistro": "admin",
    "templates": [
      {
        "dedo": "PulgarDerecho",
        "template": "Qk1QAAA+AAAFAA4ADgAJAAkACQACAAIACQAJAAAAAAAEAAAABAAAABAAAAA==",
        "algoritmo": "ANSI378"
      },
      {
        "dedo": "IndiceDerecho",
        "template": "Qk1QAAA+AAAFAA4ADgAJAAkACQACAAIACQAJAAAAAAAEAAAABAAAABAAAAA==",
        "algoritmo": "ANSI378"
      }
    ]
  }'
```

### Respuesta esperada (201 Created)

```json
{
  "success": true,
  "mensaje": "2 templates registrados correctamente",
  "ids": [1, 2]
}
```

---

## ✅ Test 3: Obtener Huellas por DNI (GET /api/biometria/{dni})

### cURL

```bash
curl -X GET "http://localhost:5000/api/biometria/12345678"
```

### Respuesta esperada (200 OK)

```json
{
  "dni": "12345678",
  "templates": [
    {
      "id": 1,
      "dedo": "PulgarDerecho",
      "template": "Qk1QAAA+AAAFAA4ADgAJAAkACQACAAIACQAJAAAAAAAEAAAABAAAABAAAAA==",
      "fechaRegistro": "2026-03-20T14:30:45.1234567",
      "estado": 1,
      "algoritmo": "ANSI378"
    },
    {
      "id": 2,
      "dedo": "IndiceDerecho",
      "template": "Qk1QAAA+AAAFAA4ADgAJAAkACQACAAIACQAJAAAAAAAEAAAABAAAABAAAAA==",
      "fechaRegistro": "2026-03-20T14:30:45.1234567",
      "estado": 1,
      "algoritmo": "ANSI378"
    }
  ],
  "cantidad": 2
}
```

---

## ✅ Test 4: DNI sin huellas (esperado error 404)

### cURL

```bash
curl -X GET "http://localhost:5000/api/biometria/99999999"
```

### Respuesta esperada (404 Not Found)

```json
{
  "mensaje": "No se encontraron templates para el DNI: 99999999"
}
```

---

## ✅ Test 5: Verificar DNIs Faltantes (POST /api/biometria/verificar-faltantes)

### Registrar más datos primero:

```bash
curl -X POST "http://localhost:5000/api/biometria" \
  -H "Content-Type: application/json" \
  -d '{
    "dni": "87654321",
    "usuarioRegistro": "user1",
    "templates": [
      {
        "dedo": "PulgarDerecho",
        "template": "Qk1QAAA+AAAFAA4ADgAJAAkACQACAAIACQAJAAAAAAAEAAAABAAAABAAAAA==",
        "algoritmo": "ANSI378"
      }
    ]
  }'
```

### Luego verificar faltantes:

```bash
curl -X POST "http://localhost:5000/api/biometria/verificar-faltantes" \
  -H "Content-Type: application/json" \
  -d '{
    "dnis": ["12345678", "87654321", "11111111", "22222222"]
  }'
```

### Respuesta esperada (200 OK)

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
      "cantidadTemplates": 2
    },
    {
      "dni": "87654321",
      "tieneHuellas": true,
      "cantidadTemplates": 1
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

---

## ✅ Test 6: Validación - DNI inválido

### cURL

```bash
curl -X GET "http://localhost:5000/api/biometria/123456789012"
```

### Respuesta esperada (400 Bad Request)

```json
{
  "mensaje": "DNI inválido"
}
```

---

## ✅ Test 7: Validación - Sin DNI en registro

### cURL

```bash
curl -X POST "http://localhost:5000/api/biometria" \
  -H "Content-Type: application/json" \
  -d '{
    "dni": "",
    "usuarioRegistro": "admin",
    "templates": []
  }'
```

### Respuesta esperada (400 Bad Request)

```json
{
  "mensaje": "DNI y templates son requeridos"
}
```

---

## 📝 Usando Postman

### Importar en Postman:

1. Copiar la colección abajo
2. En Postman: Ir a `File > Import`
3. Pegar el JSON
4. Usar la colección para las pruebas

### Colección de Postman:

```json
{
  "info": {
    "name": "Biometría API",
    "schema": "https://schema.getpostman.com/json/collection/v2.1.0/collection.json"
  },
  "item": [
    {
      "name": "Health Check",
      "request": {
        "method": "GET",
        "url": "{{baseUrl}}/api/biometria/health"
      }
    },
    {
      "name": "Registrar Huellas",
      "request": {
        "method": "POST",
        "url": "{{baseUrl}}/api/biometria",
        "body": {
          "mode": "raw",
          "raw": "{\"dni\": \"12345678\", \"usuarioRegistro\": \"admin\", \"templates\": [{\"dedo\": \"PulgarDerecho\", \"template\": \"Qk1QAAA+AAAFAA4ADgAJAAkACQACAAIACQAJAAAAAAAEAAAABAAAABAAAAA==\", \"algoritmo\": \"ANSI378\"}]}"
        }
      }
    },
    {
      "name": "Obtener Huellas",
      "request": {
        "method": "GET",
        "url": "{{baseUrl}}/api/biometria/12345678"
      }
    },
    {
      "name": "Verificar Faltantes",
      "request": {
        "method": "POST",
        "url": "{{baseUrl}}/api/biometria/verificar-faltantes",
        "body": {
          "mode": "raw",
          "raw": "{\"dnis\": [\"12345678\", \"87654321\", \"11111111\"]}"
        }
      }
    }
  ],
  "variable": [
    {
      "key": "baseUrl",
      "value": "http://localhost:5000"
    }
  ]
}
```

---

## 🧪 Test Completo con PowerShell

Crear archivo `test_api.ps1`:

```powershell
$baseUrl = "http://localhost:5000"

# Test 1: Health
Write-Host "=== Test 1: Health Check ===" -ForegroundColor Green
Invoke-RestMethod -Uri "$baseUrl/api/biometria/health" -Method Get | ConvertTo-Json

# Test 2: Registrar
Write-Host "`n=== Test 2: Registrar Huellas ===" -ForegroundColor Green
$body = @{
    dni = "12345678"
    usuarioRegistro = "admin"
    templates = @(
        @{
            dedo = "PulgarDerecho"
            template = "Qk1QAAA+AAAFAA4ADgAJAAkACQACAAIACQAJAAAAAAAEAAAABAAAABAAAAA=="
            algoritmo = "ANSI378"
        }
    )
} | ConvertTo-Json

Invoke-RestMethod -Uri "$baseUrl/api/biometria" -Method Post -Body $body -ContentType "application/json" | ConvertTo-Json

# Test 3: Obtener
Write-Host "`n=== Test 3: Obtener Huellas ===" -ForegroundColor Green
Invoke-RestMethod -Uri "$baseUrl/api/biometria/12345678" -Method Get | ConvertTo-Json

# Test 4: Verificar Faltantes
Write-Host "`n=== Test 4: Verificar Faltantes ===" -ForegroundColor Green
$body = @{
    dnis = @("12345678", "99999999")
} | ConvertTo-Json

Invoke-RestMethod -Uri "$baseUrl/api/biometria/verificar-faltantes" -Method Post -Body $body -ContentType "application/json" | ConvertTo-Json
```

Ejecutar:

```powershell
cd c:\Proyectos\Biometric-API\BiometriaAPI
.\test_api.ps1
```

---

## ✨ Conclusión

Si todos los tests pasan ✅, la API está lista para:

- Desarrollo local
- Pruebas en ambiente de pruebas
- Despliegue a producción

¡Éxito! 🎉
