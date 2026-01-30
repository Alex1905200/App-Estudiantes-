namespace EduManage.Infrastructure.Data.MongoDB
{
    /// <summary>
    /// Clase de configuración para MongoDB.
    /// Esta clase se mapea con la sección "MongoDbSettings" del appsettings.json.
    /// Permite inyectar la configuración de MongoDB mediante dependency injection.
    /// 
    /// USO:
    /// 1. Se configura en appsettings.json
    /// 2. Se registra en Program.cs con services.Configure<MongoDbSettings>()
    /// 3. Se inyecta en servicios que necesiten conectarse a MongoDB
    /// </summary>
    public class MongoDbSettings
    {
        // =====================================================
        // PROPIEDADES DE CONFIGURACIÓN
        // =====================================================

        /// <summary>
        /// Cadena de conexión a MongoDB.
        /// Formato típico: "mongodb://localhost:27017"
        /// Para MongoDB Atlas: "mongodb+srv://user:pass@cluster.mongodb.net"
        /// 
        /// IMPORTANTE: Esta propiedad debe coincidir con el nombre en appsettings.json
        /// </summary>
        public string ConnectionString { get; set; } = "mongodb://localhost:27017";

        /// <summary>
        /// Nombre de la base de datos en MongoDB.
        /// Todas las colecciones se crearán dentro de esta base de datos.
        /// 
        /// Por defecto: "edumanage_mongo"
        /// </summary>
        public string DatabaseName { get; set; } = "edumanage_mongo";

        /// <summary>
        /// Nombre de la colección que almacena los documentos de estudiantes.
        /// Esta colección contiene los datos desnormalizados (estudiante + matrículas).
        /// 
        /// Por defecto: "estudiantes_doc"
        /// </summary>
        public string EstudiantesCollectionName { get; set; } = "estudiantes_doc";

        /// <summary>
        /// Nombre de la colección que almacena los logs de sincronización.
        /// Registra todas las operaciones de sincronización entre PostgreSQL y MongoDB.
        /// 
        /// Por defecto: "sync_logs"
        /// </summary>
        public string SyncLogsCollectionName { get; set; } = "sync_logs";

        // =====================================================
        // PROPIEDADES OPCIONALES (CONFIGURACIÓN AVANZADA)
        // =====================================================

        /// <summary>
        /// Tiempo máximo de espera para operaciones de lectura/escritura (en segundos).
        /// Si una operación tarda más que esto, se considera timeout.
        /// 
        /// Por defecto: 30 segundos
        /// </summary>
        public int TimeoutSeconds { get; set; } = 30;

        /// <summary>
        /// Tamaño máximo del pool de conexiones.
        /// MongoDB reutiliza conexiones del pool para mejorar rendimiento.
        /// 
        /// Por defecto: 100 conexiones
        /// </summary>
        public int MaxConnectionPoolSize { get; set; } = 100;

        /// <summary>
        /// Tamaño mínimo del pool de conexiones.
        /// MongoDB mantiene al menos esta cantidad de conexiones activas.
        /// 
        /// Por defecto: 10 conexiones
        /// </summary>
        public int MinConnectionPoolSize { get; set; } = 10;

        /// <summary>
        /// Indica si se debe crear la base de datos y colecciones automáticamente
        /// si no existen.
        /// 
        /// Por defecto: true (útil para desarrollo)
        /// En producción podría ser false para mayor control
        /// </summary>
        public bool AutoCreateCollections { get; set; } = true;

        // =====================================================
        // MÉTODOS DE UTILIDAD
        // =====================================================

        /// <summary>
        /// Valida que la configuración sea correcta.
        /// Lanza excepciones si faltan configuraciones requeridas.
        /// </summary>
        /// <exception cref="ArgumentNullException">Si falta alguna configuración requerida</exception>
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(ConnectionString))
            {
                throw new ArgumentNullException(nameof(ConnectionString), 
                    "La cadena de conexión de MongoDB no puede estar vacía");
            }

            if (string.IsNullOrWhiteSpace(DatabaseName))
            {
                throw new ArgumentNullException(nameof(DatabaseName), 
                    "El nombre de la base de datos no puede estar vacío");
            }

            if (string.IsNullOrWhiteSpace(EstudiantesCollectionName))
            {
                throw new ArgumentNullException(nameof(EstudiantesCollectionName), 
                    "El nombre de la colección de estudiantes no puede estar vacío");
            }

            if (string.IsNullOrWhiteSpace(SyncLogsCollectionName))
            {
                throw new ArgumentNullException(nameof(SyncLogsCollectionName), 
                    "El nombre de la colección de logs no puede estar vacío");
            }
        }

        /// <summary>
        /// Obtiene una representación en string de la configuración
        /// (útil para logging, sin exponer la contraseña).
        /// </summary>
        public override string ToString()
        {
            // Ocultar la contraseña en la cadena de conexión
            var safeConnectionString = ConnectionString.Contains("@")
                ? $"mongodb://***@{ConnectionString.Split('@').Last()}"
                : "mongodb://localhost:27017";

            return $"MongoDB Settings: Database={DatabaseName}, " +
                   $"Connection={safeConnectionString}";
        }
    }
}