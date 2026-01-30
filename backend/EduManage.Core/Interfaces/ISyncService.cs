using EduManage.Core.Entities;

namespace EduManage.Core.Interfaces
{
    /// <summary>
    /// Interfaz que define el servicio de sincronización entre PostgreSQL y MongoDB.
    /// 
    /// PROPÓSITO ACADÉMICO:
    /// Este servicio demuestra cómo mantener dos bases de datos sincronizadas,
    /// manejando conflictos y registrando todas las operaciones.
    /// 
    /// ESTRATEGIA DE SINCRONIZACIÓN:
    /// - Bidireccional: PostgreSQL ↔ MongoDB
    /// - Resolución de conflictos: "Última actualización gana"
    /// - Auditoría completa: Todos los cambios se registran en logs
    /// </summary>
    public interface ISyncService
    {
        // =====================================================
        // SINCRONIZACIÓN: POSTGRESQL → MONGODB
        // =====================================================

        /// <summary>
        /// Sincroniza UN estudiante de PostgreSQL a MongoDB.
        /// 
        /// PROCESO:
        /// 1. Obtener el estudiante con sus matrículas de PostgreSQL
        /// 2. Transformar a documento MongoDB
        /// 3. Verificar si ya existe en MongoDB (por estudiante_id)
        /// 4. Si existe:
        ///    - Comparar timestamps (updated_at vs ultima_actualizacion)
        ///    - Si PostgreSQL es más reciente → Actualizar MongoDB
        ///    - Si MongoDB es más reciente → No hacer nada (conflicto)
        /// 5. Si NO existe → Insertar en MongoDB
        /// 6. Registrar la operación en sync_logs
        /// </summary>
        /// <param name="estudianteId">ID del estudiante en PostgreSQL</param>
        /// <returns>Resultado de la sincronización</returns>
        Task<SyncResult> SyncPostgresToMongoAsync(int estudianteId);

        /// <summary>
        /// Sincroniza TODOS los estudiantes de PostgreSQL a MongoDB.
        /// Útil para sincronización inicial o completa.
        /// </summary>
        /// <returns>Resultado con estadísticas de la sincronización</returns>
        Task<SyncResult> SyncAllPostgresToMongoAsync();

        // =====================================================
        // SINCRONIZACIÓN: MONGODB → POSTGRESQL
        // =====================================================

        /// <summary>
        /// Sincroniza UN documento de MongoDB a PostgreSQL.
        /// 
        /// PROCESO:
        /// 1. Obtener el documento de MongoDB
        /// 2. Transformar a entidades de PostgreSQL
        /// 3. Verificar si ya existe en PostgreSQL (por id)
        /// 4. Si existe:
        ///    - Comparar timestamps
        ///    - Si MongoDB es más reciente → Actualizar PostgreSQL
        ///    - Si PostgreSQL es más reciente → No hacer nada (conflicto)
        /// 5. Si NO existe → Insertar en PostgreSQL
        /// 6. Sincronizar las matrículas (agregar nuevas, actualizar existentes)
        /// 7. Registrar la operación en sync_logs
        /// </summary>
        /// <param name="mongoId">ObjectId del documento en MongoDB</param>
        /// <returns>Resultado de la sincronización</returns>
        Task<SyncResult> SyncMongoToPostgresAsync(string mongoId);

        /// <summary>
        /// Sincroniza TODOS los documentos de MongoDB a PostgreSQL.
        /// </summary>
        /// <returns>Resultado con estadísticas de la sincronización</returns>
        Task<SyncResult> SyncAllMongoToPostgresAsync();

        // =====================================================
        // SINCRONIZACIÓN BIDIRECCIONAL
        // =====================================================

        /// <summary>
        /// Sincroniza en ambas direcciones basándose en timestamps.
        /// 
        /// ESTRATEGIA: "Última actualización gana"
        /// - Compara los timestamps de ambas bases de datos
        /// - La más reciente sobrescribe a la más antigua
        /// - Resuelve automáticamente los conflictos
        /// </summary>
        /// <param name="estudianteId">ID del estudiante en PostgreSQL</param>
        /// <returns>Resultado indicando qué dirección se sincronizó</returns>
        Task<SyncResult> SyncBidirectionalAsync(int estudianteId);

        // =====================================================
        // CONSULTA DE LOGS
        // =====================================================

        /// <summary>
        /// Obtiene los logs de sincronización.
        /// Útil para auditoría y debugging.
        /// </summary>
        /// <param name="limit">Número máximo de logs a retornar</param>
        /// <returns>Lista de logs ordenados por fecha descendente</returns>
        Task<List<SyncLog>> GetSyncLogsAsync(int limit = 50);

        /// <summary>
        /// Obtiene los logs de sincronización de un estudiante específico.
        /// </summary>
        /// <param name="estudianteId">ID del estudiante</param>
        /// <returns>Lista de logs del estudiante</returns>
        Task<List<SyncLog>> GetSyncLogsByEstudianteAsync(int estudianteId);
    }

    // =====================================================
    // CLASE DE RESULTADO
    // =====================================================

    /// <summary>
    /// Clase que representa el resultado de una operación de sincronización.
    /// Proporciona información detallada sobre qué ocurrió.
    /// </summary>
    public class SyncResult
    {
        /// <summary>
        /// Indica si la sincronización fue exitosa.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Mensaje descriptivo del resultado.
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Número de registros procesados exitosamente.
        /// </summary>
        public int ProcessedCount { get; set; }

        /// <summary>
        /// Número de registros que fallaron.
        /// </summary>
        public int FailedCount { get; set; }

        /// <summary>
        /// Detalles del error si la sincronización falló.
        /// </summary>
        public string? ErrorDetail { get; set; }

        /// <summary>
        /// Timestamp de cuándo se realizó la sincronización.
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Dirección de la sincronización.
        /// Valores: "PostgreSQL→MongoDB", "MongoDB→PostgreSQL", "Bidireccional"
        /// </summary>
        public string Direction { get; set; } = string.Empty;

        /// <summary>
        /// Tiempo que tomó la sincronización en milisegundos.
        /// </summary>
        public long DurationMs { get; set; }
    }
}