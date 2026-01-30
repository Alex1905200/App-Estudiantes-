using MongoDB.Driver;
using EduManage.Core.Entities;
using Microsoft.Extensions.Options;

namespace EduManage.Infrastructure.Data.MongoDB
{
    /// <summary>
    /// Contexto de MongoDB - equivalente al DbContext de Entity Framework.
    /// Esta clase maneja la conexión a MongoDB y proporciona acceso a las colecciones.
    /// 
    /// DIFERENCIAS CON ENTITY FRAMEWORK:
    /// - EF Core: Usa DbSet<T> y DbContext
    /// - MongoDB: Usa IMongoCollection<T> y MongoClient
    /// 
    /// RESPONSABILIDADES:
    /// 1. Establecer conexión con MongoDB
    /// 2. Proporcionar acceso a las colecciones
    /// 3. Crear colecciones e índices si no existen
    /// 4. Manejar la configuración de la base de datos
    /// </summary>
    public class MongoDbContext
    {
        // =====================================================
        // PROPIEDADES PRIVADAS
        // =====================================================

        /// <summary>
        /// Cliente de MongoDB - maneja la conexión.
        /// Es thread-safe y se puede reutilizar.
        /// </summary>
        private readonly IMongoClient _mongoClient;

        /// <summary>
        /// Base de datos de MongoDB.
        /// Contiene todas las colecciones.
        /// </summary>
        private readonly IMongoDatabase _database;

        /// <summary>
        /// Configuración de MongoDB.
        /// </summary>
        private readonly MongoDbSettings _settings;

        // =====================================================
        // COLECCIONES PÚBLICAS (equivalente a DbSet en EF Core)
        // =====================================================

        /// <summary>
        /// Colección de documentos de estudiantes.
        /// Contiene estudiantes con sus matrículas embebidas.
        /// 
        /// Uso:
        /// - var estudiantes = await EstudiantesDoc.Find(x => x.Estado == "Activo").ToListAsync();
        /// - await EstudiantesDoc.InsertOneAsync(nuevoEstudiante);
        /// </summary>
        public IMongoCollection<EstudianteDoc> EstudiantesDoc { get; }

        /// <summary>
        /// Colección de logs de sincronización.
        /// Registra todas las operaciones de sincronización.
        /// 
        /// Uso:
        /// - await SyncLogs.InsertOneAsync(log);
        /// - var logs = await SyncLogs.Find(x => x.Estado == "Fallida").ToListAsync();
        /// </summary>
        public IMongoCollection<SyncLog> SyncLogs { get; }

        // =====================================================
        // CONSTRUCTOR
        // =====================================================

        /// <summary>
        /// Constructor del contexto de MongoDB.
        /// Se inyecta mediante dependency injection desde Program.cs.
        /// </summary>
        /// <param name="settings">Configuración de MongoDB desde appsettings.json</param>
        public MongoDbContext(IOptions<MongoDbSettings> settings)
        {
            // Obtener la configuración
            _settings = settings.Value;

            // Validar la configuración
            _settings.Validate();

            // =====================================================
            // CREAR CLIENTE DE MONGODB
            // =====================================================

            // Configurar opciones del cliente
            var clientSettings = MongoClientSettings.FromConnectionString(_settings.ConnectionString);
            
            // Configurar timeout
            clientSettings.ServerSelectionTimeout = TimeSpan.FromSeconds(_settings.TimeoutSeconds);
            
            // Configurar pool de conexiones
            clientSettings.MaxConnectionPoolSize = _settings.MaxConnectionPoolSize;
            clientSettings.MinConnectionPoolSize = _settings.MinConnectionPoolSize;

            // Crear el cliente
            _mongoClient = new MongoClient(clientSettings);

            // =====================================================
            // OBTENER LA BASE DE DATOS
            // =====================================================

            _database = _mongoClient.GetDatabase(_settings.DatabaseName);

            // =====================================================
            // OBTENER LAS COLECCIONES
            // =====================================================

            EstudiantesDoc = _database.GetCollection<EstudianteDoc>(_settings.EstudiantesCollectionName);
            SyncLogs = _database.GetCollection<SyncLog>(_settings.SyncLogsCollectionName);

            // =====================================================
            // CREAR COLECCIONES E ÍNDICES SI NO EXISTEN
            // =====================================================

            if (_settings.AutoCreateCollections)
            {
                // Ejecutar de forma síncrona (solo en startup)
                InitializeCollectionsAsync().GetAwaiter().GetResult();
            }
        }

        // =====================================================
        // MÉTODOS PRIVADOS DE INICIALIZACIÓN
        // =====================================================

        /// <summary>
        /// Inicializa las colecciones y crea índices.
        /// Se ejecuta automáticamente al crear el contexto.
        /// </summary>
        private async Task InitializeCollectionsAsync()
        {
            try
            {
                // Crear índices para la colección de estudiantes
                await CreateEstudiantesIndexesAsync();

                // Crear índices para la colección de logs
                await CreateSyncLogsIndexesAsync();
            }
            catch (Exception ex)
            {
                // Log del error (en producción usarías un logger)
                Console.WriteLine($"Error al inicializar colecciones de MongoDB: {ex.Message}");
            }
        }

        /// <summary>
        /// Crea índices para la colección de estudiantes.
        /// Los índices mejoran el rendimiento de las consultas.
        /// </summary>
        private async Task CreateEstudiantesIndexesAsync()
        {
            // Índice único en EstudianteId (referencia a PostgreSQL)
            var estudianteIdIndex = Builders<EstudianteDoc>.IndexKeys
                .Ascending(x => x.EstudianteId);
            await EstudiantesDoc.Indexes.CreateOneAsync(
                new CreateIndexModel<EstudianteDoc>(estudianteIdIndex, 
                    new CreateIndexOptions { Unique = true, Name = "idx_estudiante_id" })
            );

            // Índice único en Cedula
            var cedulaIndex = Builders<EstudianteDoc>.IndexKeys
                .Ascending(x => x.Cedula);
            await EstudiantesDoc.Indexes.CreateOneAsync(
                new CreateIndexModel<EstudianteDoc>(cedulaIndex, 
                    new CreateIndexOptions { Unique = true, Name = "idx_cedula" })
            );

            // Índice único en Email
            var emailIndex = Builders<EstudianteDoc>.IndexKeys
                .Ascending(x => x.Email);
            await EstudiantesDoc.Indexes.CreateOneAsync(
                new CreateIndexModel<EstudianteDoc>(emailIndex, 
                    new CreateIndexOptions { Unique = true, Name = "idx_email" })
            );

            // Índice en Estado (para filtros)
            var estadoIndex = Builders<EstudianteDoc>.IndexKeys
                .Ascending(x => x.Estado);
            await EstudiantesDoc.Indexes.CreateOneAsync(
                new CreateIndexModel<EstudianteDoc>(estadoIndex, 
                    new CreateIndexOptions { Name = "idx_estado" })
            );

            // Índice en UltimaActualizacion (para sincronización)
            var ultimaActualizacionIndex = Builders<EstudianteDoc>.IndexKeys
                .Descending(x => x.UltimaActualizacion);
            await EstudiantesDoc.Indexes.CreateOneAsync(
                new CreateIndexModel<EstudianteDoc>(ultimaActualizacionIndex, 
                    new CreateIndexOptions { Name = "idx_ultima_actualizacion" })
            );
        }

        /// <summary>
        /// Crea índices para la colección de logs de sincronización.
        /// </summary>
        private async Task CreateSyncLogsIndexesAsync()
        {
            // Índice en FechaSync (descendente - más recientes primero)
            var fechaSyncIndex = Builders<SyncLog>.IndexKeys
                .Descending(x => x.FechaSync);
            await SyncLogs.Indexes.CreateOneAsync(
                new CreateIndexModel<SyncLog>(fechaSyncIndex, 
                    new CreateIndexOptions { Name = "idx_fecha_sync" })
            );

            // Índice en Estado (para filtrar por exitoso/fallido)
            var estadoIndex = Builders<SyncLog>.IndexKeys
                .Ascending(x => x.Estado);
            await SyncLogs.Indexes.CreateOneAsync(
                new CreateIndexModel<SyncLog>(estadoIndex, 
                    new CreateIndexOptions { Name = "idx_estado" })
            );

            // Índice compuesto: Origen + Destino
            var origenDestinoIndex = Builders<SyncLog>.IndexKeys
                .Ascending(x => x.Origen)
                .Ascending(x => x.Destino);
            await SyncLogs.Indexes.CreateOneAsync(
                new CreateIndexModel<SyncLog>(origenDestinoIndex, 
                    new CreateIndexOptions { Name = "idx_origen_destino" })
            );
        }

        // =====================================================
        // MÉTODOS PÚBLICOS DE UTILIDAD
        // =====================================================

        /// <summary>
        /// Verifica si la conexión a MongoDB es exitosa.
        /// Útil para health checks.
        /// </summary>
        public async Task<bool> CanConnectAsync()
        {
            try
            {
                // Intentar listar las colecciones (operación simple)
                await _database.ListCollectionNamesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Obtiene el cliente de MongoDB.
        /// Útil para operaciones avanzadas.
        /// </summary>
        public IMongoClient GetClient() => _mongoClient;

        /// <summary>
        /// Obtiene la base de datos de MongoDB.
        /// Útil para operaciones avanzadas.
        /// </summary>
        public IMongoDatabase GetDatabase() => _database;
    }
}