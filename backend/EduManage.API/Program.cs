using Microsoft.EntityFrameworkCore;
using EduManage.Infrastructure.Data.PostgreSQL;
using EduManage.Infrastructure.Data.MongoDB;
using EduManage.Core.Interfaces;
using EduManage.Application.Services;

// =====================================================
// CONFIGURACIÓN DE NPGSQL PARA TIMESTAMPS
// =====================================================
// Habilitar comportamiento legacy para permitir DateTime UTC con timestamp without time zone
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// =====================================================
// CREAR EL BUILDER DE LA APLICACIÓN
// =====================================================
var builder = WebApplication.CreateBuilder(args);

// =====================================================
// 1. CONFIGURAR SERVICIOS
// =====================================================

// Agregar controllers
builder.Services.AddControllers();

// Configurar Swagger para documentación de API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// =====================================================
// 2. CONFIGURAR POSTGRESQL CON ENTITY FRAMEWORK CORE
// =====================================================

// Obtener la cadena de conexión desde appsettings.json
var connectionString = builder.Configuration.GetConnectionString("PostgreSQL");

// Registrar el DbContext con PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
{
    // Usar PostgreSQL (Npgsql)
    options.UseNpgsql(connectionString, npgsqlOptions =>
    {
        // Configurar tiempo de espera para comandos (30 segundos)
        npgsqlOptions.CommandTimeout(30);
        
        // Habilitar retry on failure (reintentar en caso de fallo temporal)
        npgsqlOptions.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(5),
            errorCodesToAdd: null
        );
    });

    // Configuraciones adicionales para desarrollo
    if (builder.Environment.IsDevelopment())
    {
        // Habilitar logging detallado de queries SQL en desarrollo
        options.EnableSensitiveDataLogging();
        options.EnableDetailedErrors();
    }
});

// =====================================================
// 3. CONFIGURAR MONGODB
// =====================================================

// Registrar las configuraciones de MongoDB desde appsettings.json
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings")
);

// Registrar MongoDbContext como Singleton
// Singleton porque MongoClient es thread-safe y debe reutilizarse
builder.Services.AddSingleton<MongoDbContext>();

// =====================================================
// 4. REGISTRAR SERVICIOS DE NEGOCIO
// =====================================================

// Registrar el servicio de transformación de datos
// Scoped: Una instancia por cada petición HTTP
builder.Services.AddScoped<ITransformationService, TransformationService>();

// Registrar el servicio de sincronización
// Scoped: Una instancia por cada petición HTTP
builder.Services.AddScoped<ISyncService, SyncService>();

// =====================================================
// 5. CONFIGURAR CORS (Cross-Origin Resource Sharing)
// =====================================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        // Obtener los orígenes permitidos desde appsettings.json
        var allowedOrigins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? new[] { "http://localhost:5173" };

        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()      // Permitir cualquier método HTTP (GET, POST, PUT, DELETE)
              .AllowAnyHeader()      // Permitir cualquier header
              .AllowCredentials();   // Permitir cookies y credenciales
    });
});

// =====================================================
// 6. CONSTRUIR LA APLICACIÓN
// =====================================================
var app = builder.Build();

// =====================================================
// 7. CONFIGURAR EL PIPELINE DE MIDDLEWARE
// =====================================================

// Usar Swagger solo en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Usar CORS
app.UseCors("AllowFrontend");

// Habilitar autorización (para futuras implementaciones)
app.UseAuthorization();

// Mapear controllers
app.MapControllers();

// =====================================================
// 8. ENDPOINTS DE SALUD (HEALTH CHECK)
// =====================================================

// Endpoint simple para verificar que la API está funcionando
app.MapGet("/", () => new
{
    message = "EduManage API is running",
    version = "1.0.0",
    timestamp = DateTime.UtcNow
});

// Endpoint para verificar conexión a PostgreSQL
app.MapGet("/health/postgresql", async (AppDbContext db) =>
{
    try
    {
        var canConnect = await db.Database.CanConnectAsync();
        
        if (canConnect)
        {
            return Results.Ok(new
            {
                status = "healthy",
                database = "PostgreSQL",
                message = "Conexión exitosa a la base de datos",
                timestamp = DateTime.UtcNow
            });
        }
        else
        {
            return Results.Problem(
                detail: "No se pudo conectar a la base de datos PostgreSQL",
                statusCode: 503
            );
        }
    }
    catch (Exception ex)
    {
        return Results.Problem(
            detail: $"Error al conectar a PostgreSQL: {ex.Message}",
            statusCode: 503
        );
    }
});

// Endpoint para verificar conexión a MongoDB
app.MapGet("/health/mongodb", async (MongoDbContext mongoDb) =>
{
    try
    {
        var canConnect = await mongoDb.CanConnectAsync();
        
        if (canConnect)
        {
            return Results.Ok(new
            {
                status = "healthy",
                database = "MongoDB",
                message = "Conexión exitosa a la base de datos",
                timestamp = DateTime.UtcNow
            });
        }
        else
        {
            return Results.Problem(
                detail: "No se pudo conectar a la base de datos MongoDB",
                statusCode: 503
            );
        }
    }
    catch (Exception ex)
    {
        return Results.Problem(
            detail: $"Error al conectar a MongoDB: {ex.Message}",
            statusCode: 503
        );
    }
});

// =====================================================
// 9. EJECUTAR LA APLICACIÓN
// =====================================================

// Mostrar mensaje en consola
Console.WriteLine("═══════════════════════════════════════════════════");
Console.WriteLine("🎓 EduManage API iniciando...");
Console.WriteLine($"📅 Fecha: {DateTime.Now}");
Console.WriteLine($"🌍 Entorno: {app.Environment.EnvironmentName}");
Console.WriteLine($"🔗 URL: http://localhost:5218");
Console.WriteLine($"📚 Swagger: http://localhost:5218/swagger");
Console.WriteLine("═══════════════════════════════════════════════════");

app.Run();