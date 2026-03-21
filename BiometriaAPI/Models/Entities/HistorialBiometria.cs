namespace BiometriaAPI.Models.Entities
{
  /// <summary>
  /// Entidad que registra el historial de cambios en los datos biométricos
  /// </summary>
  public class HistorialBiometria
  {
    /// <summary>
    /// Identificador único del registro de historial
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Referencia al ID de la biometría modificada
    /// </summary>
    public int BiometriaId { get; set; }

    /// <summary>
    /// Fecha y hora del cambio
    /// </summary>
    public DateTime FechaCambio { get; set; }

    /// <summary>
    /// Usuario que realizó el cambio
    /// </summary>
    public string? UsuarioCambio { get; set; }

    /// <summary>
    /// Tipo de cambio realizados (ej: Actualización, Eliminación)
    /// </summary>
    public string? CambioTipo { get; set; }

    /// <summary>
    /// Template anterior antes del cambio
    /// </summary>
    public byte[]? TemplateAnterior { get; set; }

    /// <summary>
    /// Motivo del cambio
    /// </summary>
    public string? Motivo { get; set; }

    // Relaciones
    /// <summary>
    /// Referencia a la biometría asociada
    /// </summary>
    public Biometria Biometria { get; set; } = null!;
  }
}
