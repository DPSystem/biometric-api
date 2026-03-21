namespace BiometriaAPI.Models.Entities
{
  /// <summary>
  /// Entidad que registra la auditoría de accesos a datos biométricos
  /// </summary>
  public class AuditoriaBiometria
  {
    /// <summary>
    /// Identificador único del registro de auditoría
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Referencia al ID de la biometría accedida
    /// </summary>
    public int? BiometriaId { get; set; }

    /// <summary>
    /// Usuario que accedió a los datos
    /// </summary>
    public string? UsuarioAcceso { get; set; }

    /// <summary>
    /// Fecha y hora del acceso
    /// </summary>
    public DateTime FechaAcceso { get; set; }

    /// <summary>
    /// Tipo de acceso (GET, POST, UPDATE, DELETE)
    /// </summary>
    public string? TipoAcceso { get; set; }

    /// <summary>
    /// Dirección IP del cliente que realizó el acceso
    /// </summary>
    public string? IP { get; set; }

    /// <summary>
    /// Detalles adicionales del acceso
    /// </summary>
    public string? Detalle { get; set; }

    // Relaciones
    /// <summary>
    /// Referencias a la biometría asociada
    /// </summary>
    public Biometria? Biometria { get; set; }
  }
}
