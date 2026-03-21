using Microsoft.EntityFrameworkCore;
using BiometriaAPI.Data;
using BiometriaAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios de base de datos
var connectionString = builder.Configuration.GetConnectionString("BiometriaDB");
builder.Services.AddDbContext<BiometriaDbContext>(options =>
    options.UseSqlServer(connectionString, sqlServerOptions =>
        sqlServerOptions.CommandTimeout(30)));

// Agregar inyección de dependencias para servicios
builder.Services.AddScoped<IBiometriaService, BiometriaService>();

// Agregar controladores
builder.Services.AddControllers();

// Agregar Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
  options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
  {
    Title = "Biometría API",
    Version = "v1.0",
    Description = "API para gestionar datos biométricos (huellas dactilares)",
    Contact = new Microsoft.OpenApi.Models.OpenApiContact
    {
      Name = "Equipo de Desarrollo",
      Email = "soporte@biometria.com"
    }
  });

  // Incluir documentación XML de los comentarios
  var xmlFile = Path.Combine(AppContext.BaseDirectory, "BiometriaAPI.xml");
  if (File.Exists(xmlFile))
  {
    options.IncludeXmlComments(xmlFile);
  }
});

// Agregar CORS si es necesario
builder.Services.AddCors(options =>
{
  options.AddPolicy("AllowAll", policy =>
  {
    policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
  });
});

// Agregar logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Aplicar migraciones automáticamente en desarrollo
using (var scope = app.Services.CreateScope())
{
  var dbContext = scope.ServiceProvider.GetRequiredService<BiometriaDbContext>();
  try
  {
    dbContext.Database.EnsureCreated();
    Console.WriteLine("✓ Base de datos creada/actualizada correctamente");
  }
  catch (Exception ex)
  {
    Console.WriteLine($"✗ Error al crear la base de datos: {ex.Message}");
  }
}

// Configuración de middleware
if (app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI(options =>
  {
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Biometría API v1.0");
    options.RoutePrefix = string.Empty; // Swagger en raíz
  });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();

app.MapControllers();

Console.WriteLine("════════════════════════════════════════════════════");
Console.WriteLine("   🔐 BIOMETRÍA API - Iniciando servidor...");
Console.WriteLine("════════════════════════════════════════════════════");

app.Run();
