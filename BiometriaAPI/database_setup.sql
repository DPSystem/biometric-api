/* =====================================================
   SCRIPT DE CREACIÓN DE TABLAS - BIOMETRÍA API
   ===================================================== */

-- Crear tabla Biometria
CREATE TABLE [dbo].[Biometria]
(
  [Id] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
  [Dni] [nvarchar](8) NOT NULL,
  [Dedo] [nvarchar](32) NULL,
  [Template] [varbinary](max) NULL,
  [FechaRegistro] [datetime2](7) NOT NULL DEFAULT (getdate()),
  [Estado] [int] NOT NULL,
  [Tipo] [int] NOT NULL,
  [UsuarioRegistro] [nvarchar](100) NULL,
  [FechaUltimaModificacion] [datetime2](7) NULL,
  [Algoritmo] [nvarchar](50) NULL,
  [Hash] [nvarchar](64) NULL
);

-- Crear índice en Dni para mejorar performance
CREATE INDEX [IX_Biometria_Dni] ON [dbo].[Biometria]([Dni]);

-- Crear tabla AuditoriaBiometria
CREATE TABLE [dbo].[AuditoriaBiometria]
(
  [Id] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
  [BiometriaId] [int] NULL,
  [UsuarioAcceso] [nvarchar](100) NULL,
  [FechaAcceso] [datetime2](7) NOT NULL,
  [TipoAcceso] [nvarchar](50) NULL,
  [IP] [nvarchar](50) NULL,
  [Detalle] [nvarchar](max) NULL,
  FOREIGN KEY([BiometriaId])
        REFERENCES [dbo].[Biometria] ([Id]) ON DELETE CASCADE
);

-- Crear índice en BiometriaId
CREATE INDEX [IX_AuditoriaBiometria_BiometriaId] ON [dbo].[AuditoriaBiometria]([BiometriaId]);

-- Crear tabla HistorialBiometria
CREATE TABLE [dbo].[HistorialBiometria]
(
  [Id] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
  [BiometriaId] [int] NOT NULL,
  [FechaCambio] [datetime2](7) NOT NULL,
  [UsuarioCambio] [nvarchar](100) NULL,
  [CambioTipo] [nvarchar](100) NULL,
  [TemplateAnterior] [varbinary](max) NULL,
  [Motivo] [nvarchar](max) NULL,
  CONSTRAINT [FK_HistorialBiometria_Biometria] FOREIGN KEY([BiometriaId])
        REFERENCES [dbo].[Biometria] ([Id]) ON DELETE CASCADE
);

-- Crear índice en BiometriaId
CREATE INDEX [IX_HistorialBiometria_BiometriaId] ON [dbo].[HistorialBiometria]([BiometriaId]);

-- Mensaje de confirmación
SELECT 'Base de datos creada exitosamente' AS [Resultado];
