namespace BiometriaAPI.Models.Entities
{
  /// <summary>
  /// Entidad que representa un template biométrico (huella dactilar) de una persona
  /// </summary>
  public class Biometria
  {
    /// <summary>
    /// Identificador único del registro
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Número de DNI (máximo 8 caracteres)
    /// </summary>
    public string Dni { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del dedo (ej: PulgarDerecho, IndiceDerecho, etc)
    /// </summary>
    public string? Dedo { get; set; }

    /// <summary>
    /// Template biométrico en formato binario
    /// </summary>
    public byte[]? Template { get; set; }

    /// <summary>
    /// Fecha de registro
    /// </summary>
    public DateTime FechaRegistro { get; set; }

    /// <summary>
    /// Estado del registro (1=activo, 0=inactivo)
    /// </summary>
    public int Estado { get; set; }

    /// <summary>
    /// Tipo de biometría (1=huella dactilar)
    /// </summary>
    public int Tipo { get; set; }

    /// <summary>
    /// Usuario que realizó el registro
    /// </summary>
    public string? UsuarioRegistro { get; set; }

    /// <summary>
    /// Fecha de la última modificación
    /// </summary>
    public DateTime? FechaUltimaModificacion { get; set; }

    /// <summary>
    /// Algoritmo utilizado para la biometría (ej: ANSI378)
    /// </summary>
    public string? Algoritmo { get; set; }

    /// <summary>
    /// Hash SHA-256 del template
    /// </summary>
    public string? Hash { get; set; }

    // Relaciones
    /// <summary>
    /// Historial de cambios asociados a este registro
    /// </summary>
    public ICollection<HistorialBiometria> HistorialesBiometria { get; set; } = new List<HistorialBiometria>();

    /// <summary>
    /// Auditorías asociadas a este registro
    /// </summary>
    public ICollection<AuditoriaBiometria> AuditoriaBiometria { get; set; } = new List<AuditoriaBiometria>();
  }
}
