using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduManage.Core.Entities;
using EduManage.Infrastructure.Data.PostgreSQL;
using EduManage.Infrastructure.Data.MongoDB;
using MongoDB.Driver;

namespace EduManage.API.Controllers
{
    /// <summary>
    /// Controller para operaciones CRUD de estudiantes.
    /// Permite consultar datos de ambas bases de datos (PostgreSQL y MongoDB).
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class EstudiantesController : ControllerBase
    {
        private readonly AppDbContext _postgresContext;
        private readonly MongoDbContext _mongoContext;
        private readonly ILogger<EstudiantesController> _logger;

        public EstudiantesController(
            AppDbContext postgresContext,
            MongoDbContext mongoContext,
            ILogger<EstudiantesController> logger)
        {
            _postgresContext = postgresContext;
            _mongoContext = mongoContext;
            _logger = logger;
        }

        // =====================================================
        // ENDPOINTS: POSTGRESQL
        // =====================================================

        /// <summary>
        /// Obtiene todos los estudiantes de PostgreSQL.
        /// </summary>
        /// <returns>Lista de estudiantes con sus matrículas</returns>
        [HttpGet("postgres")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetEstudiantesPostgres()
        {
            _logger.LogInformation("Obteniendo estudiantes de PostgreSQL");

            var estudiantes = await _postgresContext.Estudiantes
                .Include(e => e.Matriculas)
                .OrderBy(e => e.Id)
                .ToListAsync();

            return Ok(new
            {
                database = "PostgreSQL",
                total = estudiantes.Count,
                estudiantes = estudiantes.Select(e => new
                {
                    e.Id,
                    nombreCompleto = e.NombreCompleto,
                    e.Cedula,
                    e.Email,
                    e.Carrera,
                    e.Semestre,
                    e.Estado,
                    e.FechaNacimiento,
                    e.FechaIngreso,
                    totalMatriculas = e.Matriculas.Count,
                    matriculas = e.Matriculas.Select(m => new
                    {
                        m.Id,
                        m.Curso,
                        m.CodigoCurso,
                        m.Creditos,
                        m.PeriodoAcademico,
                        m.Estado
                    })
                })
            });
        }

        /// <summary>
        /// Obtiene un estudiante específico de PostgreSQL por ID.
        /// </summary>
        /// <param name="id">ID del estudiante</param>
        /// <returns>Estudiante con sus matrículas</returns>
        [HttpGet("postgres/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEstudiantePostgres(int id)
        {
            _logger.LogInformation("Obteniendo estudiante {EstudianteId} de PostgreSQL", id);

            var estudiante = await _postgresContext.Estudiantes
                .Include(e => e.Matriculas)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (estudiante == null)
            {
                return NotFound(new { message = $"Estudiante con ID {id} no encontrado en PostgreSQL" });
            }

            return Ok(new
            {
                database = "PostgreSQL",
                estudiante = new
                {
                    estudiante.Id,
                    nombreCompleto = estudiante.NombreCompleto,
                    estudiante.Cedula,
                    estudiante.Email,
                    estudiante.Carrera,
                    estudiante.Semestre,
                    estudiante.Estado,
                    estudiante.FechaNacimiento,
                    estudiante.FechaIngreso,
                    estudiante.CreatedAt,
                    estudiante.UpdatedAt,
                    totalMatriculas = estudiante.Matriculas.Count,
                    matriculas = estudiante.Matriculas.Select(m => new
                    {
                        m.Id,
                        m.Curso,
                        m.CodigoCurso,
                        m.Creditos,
                        m.FechaMatricula,
                        m.PeriodoAcademico,
                        m.Estado
                    })
                }
            });
        }

        // =====================================================
        // ENDPOINTS: MONGODB
        // =====================================================

        /// <summary>
        /// Obtiene todos los documentos de estudiantes de MongoDB.
        /// </summary>
        /// <returns>Lista de documentos de estudiantes</returns>
        [HttpGet("mongodb")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetEstudiantesMongo()
        {
            _logger.LogInformation("Obteniendo estudiantes de MongoDB");

            var documentos = await _mongoContext.EstudiantesDoc
                .Find(_ => true)
                .SortBy(e => e.EstudianteId)
                .ToListAsync();

            return Ok(new
            {
                database = "MongoDB",
                total = documentos.Count,
                estudiantes = documentos.Select(e => new
                {
                    mongoId = e.Id,
                    estudianteId = e.EstudianteId,
                    e.NombreCompleto,
                    e.Cedula,
                    e.Email,
                    e.Carrera,
                    e.Semestre,
                    e.Estado,
                    e.FechaNacimiento,
                    e.FechaIngreso,
                    e.UltimaActualizacion,
                    e.OrigenActualizacion,
                    totalMatriculas = e.Matriculas.Count,
                    matriculas = e.Matriculas
                })
            });
        }

        /// <summary>
        /// Obtiene un documento de estudiante específico de MongoDB por su ObjectId.
        /// </summary>
        /// <param name="id">ObjectId del documento en MongoDB</param>
        /// <returns>Documento del estudiante</returns>
        [HttpGet("mongodb/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEstudianteMongo(string id)
        {
            _logger.LogInformation("Obteniendo documento {DocumentoId} de MongoDB", id);

            var documento = await _mongoContext.EstudiantesDoc
                .Find(e => e.Id == id)
                .FirstOrDefaultAsync();

            if (documento == null)
            {
                return NotFound(new { message = $"Documento con ID {id} no encontrado en MongoDB" });
            }

            return Ok(new
            {
                database = "MongoDB",
                documento = new
                {
                    mongoId = documento.Id,
                    estudianteId = documento.EstudianteId,
                    documento.NombreCompleto,
                    documento.Cedula,
                    documento.Email,
                    documento.Carrera,
                    documento.Semestre,
                    documento.Estado,
                    documento.FechaNacimiento,
                    documento.FechaIngreso,
                    documento.UltimaActualizacion,
                    documento.OrigenActualizacion,
                    documento.CreatedAt,
                    totalMatriculas = documento.Matriculas.Count,
                    matriculas = documento.Matriculas
                }
            });
        }

        /// <summary>
        /// Obtiene un documento de estudiante de MongoDB por su ID de PostgreSQL.
        /// </summary>
        /// <param name="estudianteId">ID del estudiante en PostgreSQL</param>
        /// <returns>Documento del estudiante</returns>
        [HttpGet("mongodb/by-estudiante/{estudianteId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEstudianteMongoByEstudianteId(int estudianteId)
        {
            _logger.LogInformation("Obteniendo documento de estudiante {EstudianteId} de MongoDB", estudianteId);

            var documento = await _mongoContext.EstudiantesDoc
                .Find(e => e.EstudianteId == estudianteId)
                .FirstOrDefaultAsync();

            if (documento == null)
            {
                return NotFound(new { message = $"Estudiante con ID {estudianteId} no encontrado en MongoDB" });
            }

            return Ok(new
            {
                database = "MongoDB",
                documento = new
                {
                    mongoId = documento.Id,
                    estudianteId = documento.EstudianteId,
                    documento.NombreCompleto,
                    documento.Cedula,
                    documento.Email,
                    documento.Carrera,
                    documento.Semestre,
                    documento.Estado,
                    totalMatriculas = documento.Matriculas.Count,
                    matriculas = documento.Matriculas
                }
            });
        }

        // =====================================================
        // ENDPOINT: COMPARACIÓN
        // =====================================================

        /// <summary>
        /// Compara los datos de un estudiante en ambas bases de datos.
        /// Útil para verificar sincronización.
        /// </summary>
        /// <param name="estudianteId">ID del estudiante</param>
        /// <returns>Comparación de datos entre PostgreSQL y MongoDB</returns>
        [HttpGet("compare/{estudianteId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> CompareEstudiante(int estudianteId)
        {
            _logger.LogInformation("Comparando estudiante {EstudianteId} entre bases de datos", estudianteId);

            // Obtener de PostgreSQL
            var postgres = await _postgresContext.Estudiantes
                .Include(e => e.Matriculas)
                .FirstOrDefaultAsync(e => e.Id == estudianteId);

            // Obtener de MongoDB
            var mongo = await _mongoContext.EstudiantesDoc
                .Find(e => e.EstudianteId == estudianteId)
                .FirstOrDefaultAsync();

            return Ok(new
            {
                estudianteId = estudianteId,
                existeEnPostgres = postgres != null,
                existeEnMongo = mongo != null,
                postgresql = postgres != null ? new
                {
                    nombreCompleto = postgres.NombreCompleto,
                    postgres.Email,
                    postgres.Estado,
                    totalMatriculas = postgres.Matriculas.Count,
                    updatedAt = postgres.UpdatedAt
                } : null,
                mongodb = mongo != null ? new
                {
                    mongo.NombreCompleto,
                    mongo.Email,
                    mongo.Estado,
                    totalMatriculas = mongo.Matriculas.Count,
                    ultimaActualizacion = mongo.UltimaActualizacion,
                    mongo.OrigenActualizacion
                } : null,
                sincronizado = postgres != null && mongo != null,
                necesitaSincronizacion = postgres != null && mongo != null &&
                    postgres.UpdatedAt != mongo.UltimaActualizacion
            });
        }

        // =====================================================
        // ENDPOINT: ESTADÍSTICAS GENERALES
        // =====================================================

        /// <summary>
        /// Obtiene estadísticas generales de ambas bases de datos.
        /// </summary>
        /// <returns>Estadísticas comparativas</returns>
        [HttpGet("stats")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStats()
        {
            _logger.LogInformation("Obteniendo estadísticas generales");

            // Estadísticas de PostgreSQL
            var totalPostgres = await _postgresContext.Estudiantes.CountAsync();
            var activosPostgres = await _postgresContext.Estudiantes
                .CountAsync(e => e.Estado == "Activo");
            var totalMatriculasPostgres = await _postgresContext.Matriculas.CountAsync();

            // Estadísticas de MongoDB
            var totalMongo = await _mongoContext.EstudiantesDoc
                .CountDocumentsAsync(_ => true);
            var activosMongo = await _mongoContext.EstudiantesDoc
                .CountDocumentsAsync(e => e.Estado == "Activo");

            return Ok(new
            {
                postgresql = new
                {
                    totalEstudiantes = totalPostgres,
                    estudiantesActivos = activosPostgres,
                    estudiantesInactivos = totalPostgres - activosPostgres,
                    totalMatriculas = totalMatriculasPostgres,
                    promedioMatriculasPorEstudiante = totalPostgres > 0
                        ? Math.Round((double)totalMatriculasPostgres / totalPostgres, 2)
                        : 0
                },
                mongodb = new
                {
                    totalDocumentos = totalMongo,
                    documentosActivos = activosMongo,
                    documentosInactivos = totalMongo - activosMongo
                },
                diferencias = new
                {
                    diferenciaTotal = Math.Abs(totalPostgres - (int)totalMongo),
                    sincronizado = totalPostgres == (int)totalMongo
                }
            });
        }
    }
}