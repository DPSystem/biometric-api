using Microsoft.AspNetCore.Mvc;
using BiometriaAPI.Models.DTOs;
using BiometriaAPI.Services;

namespace BiometriaAPI.Controllers
{
  /// <summary>
  /// API Controller para gestionar datos biométricos (huellas dactilares)
  /// </summary>
  [ApiController]
  [Route("api/[controller]")]
  public class BiometriaController : ControllerBase
  {
    private readonly IBiometriaService _biometriaService;
    private readonly ILogger<BiometriaController> _logger;

    /// <summary>
    /// Constructor que recibe la inyección de dependencias
    /// </summary>
    /// <param name="biometriaService">Servicio de biometría</param>
    /// <param name="logger">Logger</param>
    public BiometriaController(IBiometriaService biometriaService, ILogger<BiometriaController> logger)
    {
      _biometriaService = biometriaService;
      _logger = logger;
    }

    /// <summary>
    /// Obtiene todos los templates (huellas) de un DNI específico
    /// </summary>
    /// <param name="dni">Número de DNI (máximo 8 caracteres)</param>
    /// <returns>Objeto con los templates asociados al DNI</returns>
    /// <response code="200">Templates encontrados</response>
    /// <response code="404">No se encontraron templates para el DNI especificado</response>
    /// <response code="400">DNI inválido</response>
    [HttpGet("{dni}")]
    [Produces("application/json")]
    public async Task<ActionResult<BiometriaResponseDto>> ObtenerBiometrias(string dni)
    {
      try
      {
        if (string.IsNullOrWhiteSpace(dni) || dni.Length > 8)
        {
          return BadRequest(new { mensaje = "DNI inválido" });
        }

        _logger.LogInformation($"GET /api/biometria/{dni}");

        var resultado = await _biometriaService.ObtenerBiometriasPorDniAsync(dni);

        if (resultado == null)
        {
          return NotFound(new { mensaje = $"No se encontraron templates para el DNI: {dni}" });
        }

        return Ok(resultado);
      }
      catch (Exception ex)
      {
        _logger.LogError($"Error en GET /api/biometria/{dni}: {ex.Message}");
        return StatusCode(500, new { mensaje = "Error interno del servidor" });
      }
    }

    /// <summary>
    /// Registra uno o más templates biométricos para un DNI
    /// </summary>
    /// <param name="request">Request con los datos de biometría a registrar</param>
    /// <returns>Respuesta con estado de la operación e IDs registrados</returns>
    /// <response code="201">Templates registrados exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpPost]
    [Produces("application/json")]
    [Consumes("application/json")]
    public async Task<ActionResult<RegistrarHuellasResponseDto>> RegistrarHuellas([FromBody] RegistrarHuellasRequestDto request)
    {
      try
      {
        if (request == null || string.IsNullOrWhiteSpace(request.Dni) || request.Templates == null || request.Templates.Count == 0)
        {
          return BadRequest(new { mensaje = "DNI y templates son requeridos" });
        }

        _logger.LogInformation($"POST /api/biometria - DNI: {request.Dni}, Templates: {request.Templates.Count}");

        var resultado = await _biometriaService.RegistrarHuellasAsync(request);

        if (!resultado.Success)
        {
          return BadRequest(resultado);
        }

        return CreatedAtAction(nameof(ObtenerBiometrias), new { dni = request.Dni }, resultado);
      }
      catch (Exception ex)
      {
        _logger.LogError($"Error en POST /api/biometria: {ex.Message}");
        return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
      }
    }

    /// <summary>
    /// Verifica cuáles DNIs NO tienen huellas registradas
    /// </summary>
    /// <param name="request">Request con la lista de DNIs a verificar</param>
    /// <returns>Respuesta con detalle de DNIs con/sin huellas</returns>
    /// <response code="200">Verificación completada</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpPost("verificar-faltantes")]
    [Produces("application/json")]
    [Consumes("application/json")]
    public async Task<ActionResult<VerificarFaltantesResponseDto>> VerificarFaltantes([FromBody] VerificarFaltantesRequestDto request)
    {
      try
      {
        if (request == null || request.Dnis == null || request.Dnis.Count == 0)
        {
          return BadRequest(new { mensaje = "Lista de DNIs es requerida" });
        }

        _logger.LogInformation($"POST /api/biometria/verificar-faltantes - DNIs a verificar: {request.Dnis.Count}");

        var resultado = await _biometriaService.VerificarFaltantesAsync(request);

        return Ok(resultado);
      }
      catch (Exception ex)
      {
        _logger.LogError($"Error en POST /api/biometria/verificar-faltantes: {ex.Message}");
        return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
      }
    }

    /// <summary>
    /// Health check endpoint para verificar que la API está funcionando
    /// </summary>
    /// <returns>Estado OK</returns>
    [HttpGet("health")]
    [Produces("application/json")]
    public IActionResult Health()
    {
      return Ok(new { status = "API Biometría está funcionando correctamente" });
    }
  }
}
