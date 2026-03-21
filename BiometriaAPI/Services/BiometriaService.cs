using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using BiometriaAPI.Data;
using BiometriaAPI.Models.DTOs;
using BiometriaAPI.Models.Entities;

namespace BiometriaAPI.Services
{
  /// <summary>
  /// Implementación del servicio de gestión de biometría
  /// </summary>
  public class BiometriaService : IBiometriaService
  {
    private readonly BiometriaDbContext _context;
    private readonly ILogger<BiometriaService> _logger;

    /// <summary>
    /// Constructor que recibe el contexto de BD y logger
    /// </summary>
    /// <param name="context">Contexto de Entity Framework</param>
    /// <param name="logger">Logger para auditoría</param>
    public BiometriaService(BiometriaDbContext context, ILogger<BiometriaService> logger)
    {
      _context = context;
      _logger = logger;
    }

    /// <summary>
    /// Obtiene todos los templates de un DNI específico
    /// </summary>
    /// <param name="dni">Número de DNI</param>
    /// <returns>DTO con los templates asociados al DNI</returns>
    public async Task<BiometriaResponseDto?> ObtenerBiometriasPorDniAsync(string dni)
    {
      try
      {
        _logger.LogInformation($"Consultando biometrías para DNI: {dni}");

        var biometrias = await _context.Biometrias
            .Where(b => b.Dni == dni && b.Estado == 1)
            .ToListAsync();

        if (biometrias == null || biometrias.Count == 0)
        {
          _logger.LogWarning($"No se encontraron biometrías para DNI: {dni}");
          return null;
        }

        var templates = biometrias.Select(b => new TemplateDto
        {
          Id = b.Id,
          Dedo = b.Dedo,
          Template = b.Template != null ? Convert.ToBase64String(b.Template) : null,
          FechaRegistro = b.FechaRegistro,
          Estado = b.Estado,
          Algoritmo = b.Algoritmo
        }).ToList();

        return new BiometriaResponseDto
        {
          Dni = dni,
          Templates = templates,
          Cantidad = templates.Count
        };
      }
      catch (Exception ex)
      {
        _logger.LogError($"Error al obtener biometrías para DNI {dni}: {ex.Message}");
        throw;
      }
    }

    /// <summary>
    /// Registra uno o más templates biométricos para un DNI
    /// </summary>
    /// <param name="request">DTO con los datos a registrar</param>
    /// <returns>DTO con resultado de la operación e IDs de los registros creados</returns>
    public async Task<RegistrarHuellasResponseDto> RegistrarHuellasAsync(RegistrarHuellasRequestDto request)
    {
      try
      {
        // Validación de entrada
        if (string.IsNullOrWhiteSpace(request.Dni) || request.Templates == null || request.Templates.Count == 0)
        {
          _logger.LogWarning("Request inválido: DNI vacío o sin templates");
          return new RegistrarHuellasResponseDto
          {
            Success = false,
            Mensaje = "El DNI y los templates son requeridos"
          };
        }

        _logger.LogInformation($"Registrando {request.Templates.Count} templates para DNI: {request.Dni}");

        var biometriasNuevas = new List<Biometria>();
        var ids = new List<int>();

        foreach (var template in request.Templates)
        {
          if (string.IsNullOrWhiteSpace(template.Template))
          {
            continue;
          }

          try
          {
            // Convertir Base64 a bytes
            var templateBytes = Convert.FromBase64String(template.Template);

            // Generar hash SHA-256
            var hash = GenerarHash(templateBytes);

            var biometria = new Biometria
            {
              Dni = request.Dni,
              Dedo = template.Dedo,
              Template = templateBytes,
              Hash = hash,
              FechaRegistro = DateTime.Now,
              Estado = 1,
              Tipo = 1,
              UsuarioRegistro = request.UsuarioRegistro,
              Algoritmo = template.Algoritmo
            };

            biometriasNuevas.Add(biometria);
          }
          catch (FormatException ex)
          {
            _logger.LogError($"Error al decodificar Base64 para dedo {template.Dedo}: {ex.Message}");
            continue;
          }
        }

        if (biometriasNuevas.Count == 0)
        {
          _logger.LogWarning("No se pudieron procesar ninguno de los templates");
          return new RegistrarHuellasResponseDto
          {
            Success = false,
            Mensaje = "No se pudieron procesar los templates"
          };
        }

        // Guardar en la base de datos
        _context.Biometrias.AddRange(biometriasNuevas);
        await _context.SaveChangesAsync();

        ids = biometriasNuevas.Select(b => b.Id).ToList();

        _logger.LogInformation($"Se registraron {biometriasNuevas.Count} templates exitosamente");

        return new RegistrarHuellasResponseDto
        {
          Success = true,
          Mensaje = $"{biometriasNuevas.Count} templates registrados correctamente",
          Ids = ids
        };
      }
      catch (Exception ex)
      {
        _logger.LogError($"Error al registrar huellas: {ex.Message}");
        return new RegistrarHuellasResponseDto
        {
          Success = false,
          Mensaje = $"Error al registrar templates: {ex.Message}"
        };
      }
    }

    /// <summary>
    /// Verifica cuáles DNIs no tienen huellas registradas
    /// </summary>
    /// <param name="request">DTO con la lista de DNIs a verificar</param>
    /// <returns>DTO con el detalle de cuáles DNIs tienen o no huellas</returns>
    public async Task<VerificarFaltantesResponseDto> VerificarFaltantesAsync(VerificarFaltantesRequestDto request)
    {
      try
      {
        if (request.Dnis == null || request.Dnis.Count == 0)
        {
          _logger.LogWarning("Request inválido: lista de DNIs vacía");
          return new VerificarFaltantesResponseDto
          {
            TotalConsultados = 0,
            ConHuellas = 0,
            SinHuellas = 0
          };
        }

        _logger.LogInformation($"Verificando {request.Dnis.Count} DNIs");

        var detalle = new List<VerificarFaltantesDetalleDto>();
        var dnisSinHuellas = new List<string>();

        foreach (var dni in request.Dnis)
        {
          // Contar huellas para este DNI
          var cantidadTemplates = await _context.Biometrias
              .Where(b => b.Dni == dni && b.Estado == 1)
              .CountAsync();

          var tieneHuellas = cantidadTemplates > 0;

          detalle.Add(new VerificarFaltantesDetalleDto
          {
            Dni = dni,
            TieneHuellas = tieneHuellas,
            CantidadTemplates = cantidadTemplates
          });

          if (!tieneHuellas)
          {
            dnisSinHuellas.Add(dni);
          }
        }

        var conHuellas = detalle.Count(d => d.TieneHuellas);
        var sinHuellas = detalle.Count(d => !d.TieneHuellas);

        _logger.LogInformation($"Verificación completada: {conHuellas} con huellas, {sinHuellas} sin huellas");

        return new VerificarFaltantesResponseDto
        {
          TotalConsultados = request.Dnis.Count,
          ConHuellas = conHuellas,
          SinHuellas = sinHuellas,
          DnisSinHuellas = dnisSinHuellas,
          Detalle = detalle
        };
      }
      catch (Exception ex)
      {
        _logger.LogError($"Error al verificar faltantes: {ex.Message}");
        throw;
      }
    }

    /// <summary>
    /// Genera un hash SHA-256 de los datos
    /// </summary>
    /// <param name="data">Array de bytes a hashear</param>
    /// <returns>String hexadecimal del hash</returns>
    private string GenerarHash(byte[] data)
    {
      using var sha256 = SHA256.Create();
      var hashBytes = sha256.ComputeHash(data);
      return Convert.ToHexString(hashBytes);
    }
  }
}
