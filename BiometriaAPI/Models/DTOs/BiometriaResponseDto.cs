namespace BiometriaAPI.Models.DTOs
{
  /// <summary>
  /// DTO para los templates en la respuesta GET /api/biometria/{dni}
  /// </summary>
  public class TemplateDto
  {
    /// <summary>
    /// Identificador único del template
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nombre del dedo
    /// </summary>
    public string? Dedo { get; set; }

    /// <summary>
    /// Template en formato Base64
    /// </summary>
    public string? Template { get; set; }

    /// <summary>
    /// Fecha de registro
    /// </summary>
    public DateTime FechaRegistro { get; set; }

    /// <summary>
    /// Estado del registro
    /// </summary>
    public int Estado { get; set; }

    /// <summary>
    /// Algoritmo utilizado
    /// </summary>
    public string? Algoritmo { get; set; }
  }

  /// <summary>
  /// DTO para la respuesta GET /api/biometria/{dni}
  /// </summary>
  public class BiometriaResponseDto
  {
    /// <summary>
    /// Número de DNI
    /// </summary>
    public string? Dni { get; set; }

    /// <summary>
    /// Lista de templates asociados al DNI
    /// </summary>
    public List<TemplateDto> Templates { get; set; } = new();

    /// <summary>
    /// Cantidad total de templates
    /// </summary>
    public int Cantidad { get; set; }
  }
}
