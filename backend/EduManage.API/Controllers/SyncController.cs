using Microsoft.AspNetCore.Mvc;
using EduManage.Core.Interfaces;

namespace EduManage.API.Controllers
{
    /// <summary>
    /// Controller para operaciones de sincronización entre PostgreSQL y MongoDB.
    /// 
    /// PROPÓSITO ACADÉMICO:
    /// Este controller expone los endpoints para sincronizar datos entre las dos bases de datos.
    /// Permite demostrar la funcionalidad de transformación y sincronización.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class SyncController : ControllerBase
    {
        // =====================================================
        // DEPENDENCIAS INYECTADAS
        // =====================================================

        private readonly ISyncService _syncService;
        private readonly ILogger<SyncController> _logger;

        // =====================================================
        // CONSTRUCTOR
        // =====================================================

        public SyncController(ISyncService syncService, ILogger<SyncController> logger)
        {
            _syncService = syncService;
            _logger = logger;
        }

        // =====================================================
        // ENDPOINTS: POSTGRESQL → MONGODB
        // =====================================================

        /// <summary>
        /// Sincroniza UN estudiante de PostgreSQL a MongoDB.
        /// </summary>
        /// <param name="estudianteId">ID del estudiante en PostgreSQL</param>
        /// <returns>Resultado de la sincronización</returns>
        /// <response code="200">Sincronización exitosa</response>
        /// <response code="400">Error en la sincronización</response>
        [HttpPost("postgres-to-mongo/{estudianteId}")]
        [ProducesResponseType(typeof(SyncResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SyncPostgresToMongo(int estudianteId)
        {
            _logger.LogInformation("Iniciando sincronización PostgreSQL → MongoDB para estudiante {EstudianteId}", estudianteId);

            var resultado = await _syncService.SyncPostgresToMongoAsync(estudianteId);

            if (resultado.Success)
            {
                _logger.LogInformation("Sincronización exitosa: {Message}", resultado.Message);
                return Ok(resultado);
            }
            else
            {
                _logger.LogWarning("Sincronización fallida: {Message}", resultado.Message);
                return BadRequest(resultado);
            }
        }

        /// <summary>
        /// Sincroniza TODOS los estudiantes de PostgreSQL a MongoDB.
        /// </summary>
        /// <returns>Resultado de la sincronización masiva</returns>
        [HttpPost("postgres-to-mongo/all")]
        [ProducesResponseType(typeof(SyncResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> SyncAllPostgresToMongo()
        {
            _logger.LogInformation("Iniciando sincronización masiva PostgreSQL → MongoDB");

            var resultado = await _syncService.SyncAllPostgresToMongoAsync();

            _logger.LogInformation(
                "Sincronización masiva completada: {Procesados} exitosos, {Fallidos} fallidos",
                resultado.ProcessedCount,
                resultado.FailedCount
            );

            return Ok(resultado);
        }

        // =====================================================
        // ENDPOINTS: MONGODB → POSTGRESQL
        // =====================================================

        /// <summary>
        /// Sincroniza UN documento de MongoDB a PostgreSQL.
        /// </summary>
        /// <param name="mongoId">ObjectId del documento en MongoDB</param>
        /// <returns>Resultado de la sincronización</returns>
        [HttpPost("mongo-to-postgres/{mongoId}")]
        [ProducesResponseType(typeof(SyncResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SyncMongoToPostgres(string mongoId)
        {
            _logger.LogInformation("Iniciando sincronización MongoDB → PostgreSQL para documento {MongoId}", mongoId);

            var resultado = await _syncService.SyncMongoToPostgresAsync(mongoId);

            if (resultado.Success)
            {
                _logger.LogInformation("Sincronización exitosa: {Message}", resultado.Message);
                return Ok(resultado);
            }
            else
            {
                _logger.LogWarning("Sincronización fallida: {Message}", resultado.Message);
                return BadRequest(resultado);
            }
        }

        /// <summary>
        /// Sincroniza TODOS los documentos de MongoDB a PostgreSQL.
        /// </summary>
        /// <returns>Resultado de la sincronización masiva</returns>
        [HttpPost("mongo-to-postgres/all")]
        [ProducesResponseType(typeof(SyncResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> SyncAllMongoToPostgres()
        {
            _logger.LogInformation("Iniciando sincronización masiva MongoDB → PostgreSQL");

            var resultado = await _syncService.SyncAllMongoToPostgresAsync();

            _logger.LogInformation(
                "Sincronización masiva completada: {Procesados} exitosos, {Fallidos} fallidos",
                resultado.ProcessedCount,
                resultado.FailedCount
            );

            return Ok(resultado);
        }

        // =====================================================
        // ENDPOINTS: SINCRONIZACIÓN BIDIRECCIONAL
        // =====================================================

        /// <summary>
        /// Sincroniza bidireccionalm un estudiante basándose en timestamps.
        /// La base de datos con la última actualización gana.
        /// </summary>
        /// <param name="estudianteId">ID del estudiante en PostgreSQL</param>
        /// <returns>Resultado indicando qué dirección se sincronizó</returns>
        [HttpPost("bidirectional/{estudianteId}")]
        [ProducesResponseType(typeof(SyncResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> SyncBidirectional(int estudianteId)
        {
            _logger.LogInformation("Iniciando sincronización bidireccional para estudiante {EstudianteId}", estudianteId);

            var resultado = await _syncService.SyncBidirectionalAsync(estudianteId);

            _logger.LogInformation("Sincronización bidireccional: {Message}", resultado.Message);

            return Ok(resultado);
        }

        // =====================================================
        // ENDPOINTS: LOGS DE SINCRONIZACIÓN
        // =====================================================

        /// <summary>
        /// Obtiene los logs de sincronización más recientes.
        /// </summary>
        /// <param name="limit">Número máximo de logs a retornar (por defecto: 50)</param>
        /// <returns>Lista de logs de sincronización</returns>
        [HttpGet("logs")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSyncLogs([FromQuery] int limit = 50)
        {
            _logger.LogInformation("Obteniendo {Limit} logs de sincronización", limit);

            var logs = await _syncService.GetSyncLogsAsync(limit);

            return Ok(new
            {
                total = logs.Count,
                logs = logs
            });
        }

        /// <summary>
        /// Obtiene los logs de sincronización de un estudiante específico.
        /// </summary>
        /// <param name="estudianteId">ID del estudiante</param>
        /// <returns>Lista de logs del estudiante</returns>
        [HttpGet("logs/estudiante/{estudianteId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSyncLogsByEstudiante(int estudianteId)
        {
            _logger.LogInformation("Obteniendo logs de sincronización para estudiante {EstudianteId}", estudianteId);

            var logs = await _syncService.GetSyncLogsByEstudianteAsync(estudianteId);

            return Ok(new
            {
                estudianteId = estudianteId,
                total = logs.Count,
                logs = logs
            });
        }

        // =====================================================
        // ENDPOINT: ESTADÍSTICAS DE SINCRONIZACIÓN
        // =====================================================

        /// <summary>
        /// Obtiene estadísticas de las sincronizaciones realizadas.
        /// </summary>
        /// <returns>Estadísticas generales</returns>
        [HttpGet("stats")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSyncStats()
        {
            var logs = await _syncService.GetSyncLogsAsync(1000);

            var stats = new
            {
                totalSincronizaciones = logs.Count,
                exitosas = logs.Count(l => l.Estado == "Exitosa"),
                fallidas = logs.Count(l => l.Estado == "Fallida"),
                porDireccion = new
                {
                    postgresToMongo = logs.Count(l => l.Origen == "PostgreSQL"),
                    mongoToPostgres = logs.Count(l => l.Origen == "MongoDB")
                },
                duracionPromedio = logs.Any() ? logs.Average(l => l.DuracionMs) : 0,
                ultimaSincronizacion = logs.Any() ? logs.Max(l => l.FechaSync) : (DateTime?)null
            };

            return Ok(stats);
        }
    }
}