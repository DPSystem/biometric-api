using Microsoft.EntityFrameworkCore;
using BiometriaAPI.Models.Entities;

namespace BiometriaAPI.Data
{
  /// <summary>
  /// Contexto de Entity Framework Core para la gestión de datos biométricos
  /// </summary>
  public class BiometriaDbContext : DbContext
  {
    /// <summary>
    /// Constructor que recibe las opciones de configuración del DbContext
    /// </summary>
    /// <param name="options">Opciones de configuración de DbContext</param>
    public BiometriaDbContext(DbContextOptions<BiometriaDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// DbSet para la tabla Biometria
    /// </summary>
    public DbSet<Biometria> Biometrias { get; set; }

    /// <summary>
    /// DbSet para la tabla AuditoriaBiometria
    /// </summary>
    public DbSet<AuditoriaBiometria> AuditoriaBiometrias { get; set; }

    /// <summary>
    /// DbSet para la tabla HistorialBiometria
    /// </summary>
    public DbSet<HistorialBiometria> HistorialBiometrias { get; set; }

    /// <summary>
    /// Configura el modelo de datos, relaciones e índices
    /// </summary>
    /// <param name="modelBuilder">Constructor del modelo</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      base.OnModelCreating(modelBuilder);

      // Configuración de la tabla Biometria
      modelBuilder.Entity<Biometria>(entity =>
      {
        entity.ToTable("Biometria");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.Id)
                  .ValueGeneratedOnAdd();

        entity.Property(e => e.Dni)
                  .IsRequired()
                  .HasMaxLength(8);

        entity.Property(e => e.Dedo)
                  .HasMaxLength(32);

        entity.Property(e => e.FechaRegistro)
                  .HasDefaultValueSql("GETDATE()");

        entity.Property(e => e.UsuarioRegistro)
                  .HasMaxLength(100);

        entity.Property(e => e.Algoritmo)
                  .HasMaxLength(50);

        entity.Property(e => e.Hash)
                  .HasMaxLength(64);

        // Crear índice en Dni para mejorar performance en búsquedas
        entity.HasIndex(e => e.Dni)
                  .HasDatabaseName("IX_Biometria_Dni");

        // Relaciones
        entity.HasMany(e => e.HistorialesBiometria)
                  .WithOne(h => h.Biometria)
                  .HasForeignKey(h => h.BiometriaId)
                  .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.AuditoriaBiometria)
                  .WithOne(a => a.Biometria)
                  .HasForeignKey(a => a.BiometriaId)
                  .OnDelete(DeleteBehavior.Cascade);
      });

      // Configuración de la tabla AuditoriaBiometria
      modelBuilder.Entity<AuditoriaBiometria>(entity =>
      {
        entity.ToTable("AuditoriaBiometria");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.Id)
                  .ValueGeneratedOnAdd();

        entity.Property(e => e.UsuarioAcceso)
                  .HasMaxLength(100);

        entity.Property(e => e.TipoAcceso)
                  .HasMaxLength(50);

        entity.Property(e => e.IP)
                  .HasMaxLength(50);

        // Índice en BiometriaId para búsquedas rápidas
        entity.HasIndex(e => e.BiometriaId)
                  .HasDatabaseName("IX_AuditoriaBiometria_BiometriaId");
      });

      // Configuración de la tabla HistorialBiometria
      modelBuilder.Entity<HistorialBiometria>(entity =>
      {
        entity.ToTable("HistorialBiometria");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.Id)
                  .ValueGeneratedOnAdd();

        entity.Property(e => e.BiometriaId)
                  .IsRequired();

        entity.Property(e => e.UsuarioCambio)
                  .HasMaxLength(100);

        entity.Property(e => e.CambioTipo)
                  .HasMaxLength(100);

        // Índice en BiometriaId para búsquedas rápidas
        entity.HasIndex(e => e.BiometriaId)
                  .HasDatabaseName("IX_HistorialBiometria_BiometriaId");

        // Relación con cascada (ya definida en Biometria)
        entity.HasOne(e => e.Biometria)
                  .WithMany(b => b.HistorialesBiometria)
                  .HasForeignKey(e => e.BiometriaId)
                  .OnDelete(DeleteBehavior.Cascade);
      });
    }
  }
}
