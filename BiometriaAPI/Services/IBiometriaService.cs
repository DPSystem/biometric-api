using BiometriaAPI.Models.DTOs;

namespace BiometriaAPI.Services
{
  /// <summary>
  /// Interfaz que define los servicios para gestión de biometría
  /// </summary>
  public interface IBiometriaService
  {
    /// <summary>
    /// Obtiene todos los templates de un DNI específico
    /// </summary>
    /// <param name="dni">Número de DNI</param>
    /// <returns>DTO con los templates asociados al DNI</returns>
    Task<BiometriaResponseDto?> ObtenerBiometriasPorDniAsync(string dni);

    /// <summary>
    /// Registra uno o más templates biométricos para un DNI
    /// </summary>
    /// <param name="request">DTO con los datos a registrar</param>
    /// <returns>DTO con resultado de la operación e IDs de los registros creados</returns>
    Task<RegistrarHuellasResponseDto> RegistrarHuellasAsync(RegistrarHuellasRequestDto request);

    /// <summary>
    /// Verifica cuáles DNIs no tienen huellas registradas
    /// </summary>
    /// <param name="request">DTO con la lista de DNIs a verificar</param>
    /// <returns>DTO con el detalle de cuáles DNIs tienen o no huellas</returns>
    Task<VerificarFaltantesResponseDto> VerificarFaltantesAsync(VerificarFaltantesRequestDto request);
  }
}
