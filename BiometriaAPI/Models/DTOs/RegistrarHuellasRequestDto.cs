namespace BiometriaAPI.Models.DTOs
{
  /// <summary>
  /// DTO para un template en la request POST /api/biometria
  /// </summary>
  public class TemplateRegistroDto
  {
    /// <summary>
    /// Nombre del dedo
    /// </summary>
    public string? Dedo { get; set; }

    /// <summary>
    /// Template en formato Base64
    /// </summary>
    public string? Template { get; set; }

    /// <summary>
    /// Algoritmo utilizado
    /// </summary>
    public string? Algoritmo { get; set; }
  }

  /// <summary>
  /// DTO para la request POST /api/biometria
  /// </summary>
  public class RegistrarHuellasRequestDto
  {
    /// <summary>
    /// Número de DNI
    /// </summary>
    public string? Dni { get; set; }

    /// <summary>
    /// Usuario que registra las huellas
    /// </summary>
    public string? UsuarioRegistro { get; set; }

    /// <summary>
    /// Lista de templates a registrar
    /// </summary>
    public List<TemplateRegistroDto> Templates { get; set; } = new();
  }

  /// <summary>
  /// DTO para la respuesta POST /api/biometria
  /// </summary>
  public class RegistrarHuellasResponseDto
  {
    /// <summary>
    /// Indica si la operación fue exitosa
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Mensaje descriptivo de la operación
    /// </summary>
    public string? Mensaje { get; set; }

    /// <summary>
    /// Lista de IDs de los templates registrados
    /// </summary>
    public List<int> Ids { get; set; } = new();
  }
}
