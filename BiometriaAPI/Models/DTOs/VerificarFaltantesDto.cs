namespace BiometriaAPI.Models.DTOs
{
  /// <summary>
  /// DTO para un item en el detalle de respuesta de verificar faltantes
  /// </summary>
  public class VerificarFaltantesDetalleDto
  {
    /// <summary>
    /// Número de DNI
    /// </summary>
    public string? Dni { get; set; }

    /// <summary>
    /// Indica si el DNI tiene huellas registradas
    /// </summary>
    public bool TieneHuellas { get; set; }

    /// <summary>
    /// Cantidad de templates registrados
    /// </summary>
    public int CantidadTemplates { get; set; }
  }

  /// <summary>
  /// DTO para la request POST /api/biometria/verificar-faltantes
  /// </summary>
  public class VerificarFaltantesRequestDto
  {
    /// <summary>
    /// Lista de DNIs a verificar
    /// </summary>
    public List<string> Dnis { get; set; } = new();
  }

  /// <summary>
  /// DTO para la respuesta POST /api/biometria/verificar-faltantes
  /// </summary>
  public class VerificarFaltantesResponseDto
  {
    /// <summary>
    /// Total de DNIs consultados
    /// </summary>
    public int TotalConsultados { get; set; }

    /// <summary>
    /// Cantidad de DNIs con huellas registradas
    /// </summary>
    public int ConHuellas { get; set; }

    /// <summary>
    /// Cantidad de DNIs sin huellas registradas
    /// </summary>
    public int SinHuellas { get; set; }

    /// <summary>
    /// Lista de DNIs que no tienen huellas registradas
    /// </summary>
    public List<string> DnisSinHuellas { get; set; } = new();

    /// <summary>
    /// Detalle completo de cada DNI consultado
    /// </summary>
    public List<VerificarFaltantesDetalleDto> Detalle { get; set; } = new();
  }
}
