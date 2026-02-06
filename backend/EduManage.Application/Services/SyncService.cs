using EduManage.Core.Entities;
using EduManage.Core.Interfaces;
using EduManage.Infrastructure.Data.PostgreSQL;
using EduManage.Infrastructure.Data.MongoDB;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using System.Diagnostics;

namespace EduManage.Application.Services
{
    /// <summary>
    /// Servicio de sincronización entre PostgreSQL y MongoDB.
    /// 
    /// PROPÓSITO ACADÉMICO CRÍTICO:
    /// Este servicio demuestra:
    /// 1. Sincronización bidireccional entre bases de datos
    /// 2. Resolución de conflictos usando timestamps
    /// 3. Auditoría completa de operaciones
    /// 4. Manejo de errores y transacciones
    /// 
    /// ESTRATEGIA: "Última actualización gana"
    /// - Si PostgreSQL.updated_at > MongoDB.ultima_actualizacion → PostgreSQL gana
    /// - Si MongoDB.ultima_actualizacion > PostgreSQL.updated_at → MongoDB gana
    /// </summary>
    public class SyncService : ISyncService
    {
        // =====================================================
        // DEPENDENCIAS INYECTADAS
        // =====================================================

        /// <summary>
        /// Contexto de PostgreSQL para acceso a datos relacionales.
        /// </summary>
        private readonly AppDbContext _postgresContext;

        /// <summary>
        /// Contexto de MongoDB para acceso a documentos.
        /// </summary>
        private readonly MongoDbContext _mongoContext;

        /// <summary>
        /// Servicio de transformación de datos.
        /// </summary>
        private readonly ITransformationService _transformationService;

        // =====================================================
        // CONSTRUCTOR
        // =====================================================

        /// <summary>
        /// Constructor con inyección de dependencias.
        /// </summary>
        public SyncService(
            AppDbContext postgresContext,
            MongoDbContext mongoContext,
            ITransformationService transformationService)
        {
            _postgresContext = postgresContext;
            _mongoContext = mongoContext;
            _transformationService = transformationService;
        }

        // =====================================================
        // SINCRONIZACIÓN: POSTGRESQL → MONGODB
        // =====================================================

        /// <summary>
        /// Sincroniza UN estudiante de PostgreSQL a MongoDB.
        /// 
        /// PROCESO DETALLADO (IMPORTANTE PARA DEFENSA):
        /// </summary>
        public async Task<SyncResult> SyncPostgresToMongoAsync(int estudianteId)
        {
            // Iniciar cronómetro para medir duración
            var stopwatch = Stopwatch.StartNew();
            
            try
            {
                // PASO 1: OBTENER ESTUDIANTE DE POSTGRESQL (con sus matrículas)
                // Include() hace un JOIN para traer las matrículas relacionadas
                var estudiante = await _postgresContext.Estudiantes
                    .Include(e => e.Matriculas)  // IMPORTANTE: JOIN con matrículas
                    .FirstOrDefaultAsync(e => e.Id == estudianteId);

                // Validar que el estudiante existe
                if (estudiante == null)
                {
                    return new SyncResult
                    {
                        Success = false,
                        Message = $"Estudiante con ID {estudianteId} no encontrado en PostgreSQL",
                        Direction = "PostgreSQL→MongoDB",
                        DurationMs = stopwatch.ElapsedMilliseconds
                    };
                }

                // PASO 2: VERIFICAR SI YA EXISTE EN MONGODB
                var existenteEnMongo = await _mongoContext.EstudiantesDoc
                    .Find(e => e.EstudianteId == estudianteId)
                    .FirstOrDefaultAsync();

                // PASO 3: DECIDIR SI ACTUALIZAR O INSERTAR
                if (existenteEnMongo != null)
                {
                    // YA EXISTE EN MONGODB - Verificar conflictos
                    
                    // REGLA DE CONFLICTO: Comparar timestamps
                    if (estudiante.UpdatedAt >= existenteEnMongo.UltimaActualizacion)
                    {
                        // PostgreSQL es más reciente O IGUAL → Actualizar MongoDB
                        var estudianteActualizado = _transformationService
                            .TransformPostgresToMongo(estudiante);
                        
                        // Mantener el _id de MongoDB original
                        estudianteActualizado.Id = existenteEnMongo.Id;
                        
                        // Reemplazar documento completo
                        await _mongoContext.EstudiantesDoc.ReplaceOneAsync(
                            e => e.EstudianteId == estudianteId,
                            estudianteActualizado
                        );

                        // Registrar log exitoso
                        await RegistrarLogAsync(
                            origen: "PostgreSQL",
                            destino: "MongoDB",
                            entidad: "Estudiante",
                            entidadId: estudianteId.ToString(),
                            tipoOperacion: "Actualizar",
                            estado: "Exitosa",
                            mensaje: $"Estudiante {estudiante.NombreCompleto} actualizado en MongoDB con {estudiante.Matriculas.Count} matrículas",
                            duracionMs: stopwatch.ElapsedMilliseconds
                        );

                        stopwatch.Stop();

                        return new SyncResult
                        {
                            Success = true,
                            Message = $"Estudiante actualizado en MongoDB",
                            ProcessedCount = 1,
                            Direction = "PostgreSQL→MongoDB",
                            DurationMs = stopwatch.ElapsedMilliseconds
                        };
                    }
                    else
                    {
                        // MongoDB es más reciente → No sincronizar (CONFLICTO)
                        // Esto ahora cuenta como "exitoso" pero sin cambios
                        stopwatch.Stop();

                        return new SyncResult
                        {
                            Success = true,  // Cambiado a true - no es un error, solo no hay cambios
                            Message = "Sin cambios: MongoDB tiene datos más recientes",
                            ProcessedCount = 0,
                            Direction = "PostgreSQL→MongoDB",
                            DurationMs = stopwatch.ElapsedMilliseconds
                        };
                    }
                }
                else
                {
                    // NO EXISTE EN MONGODB - Insertar nuevo
                    var nuevoEstudiante = _transformationService
                        .TransformPostgresToMongo(estudiante);
                    
                    await _mongoContext.EstudiantesDoc.InsertOneAsync(nuevoEstudiante);

                    // Registrar log exitoso
                    await RegistrarLogAsync(
                        origen: "PostgreSQL",
                        destino: "MongoDB",
                        entidad: "Estudiante",
                        entidadId: estudianteId.ToString(),
                        tipoOperacion: "Crear",
                        estado: "Exitosa",
                        mensaje: $"Estudiante {estudiante.NombreCompleto} creado en MongoDB con {estudiante.Matriculas.Count} matrículas",
                        duracionMs: stopwatch.ElapsedMilliseconds
                    );

                    stopwatch.Stop();

                    return new SyncResult
                    {
                        Success = true,
                        Message = "Estudiante insertado en MongoDB",
                        ProcessedCount = 1,
                        Direction = "PostgreSQL→MongoDB",
                        DurationMs = stopwatch.ElapsedMilliseconds
                    };
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                // Registrar log de error
                await RegistrarLogAsync(
                    origen: "PostgreSQL",
                    destino: "MongoDB",
                    entidad: "Estudiante",
                    entidadId: estudianteId.ToString(),
                    tipoOperacion: "Sincronización",
                    estado: "Fallida",
                    mensaje: $"Error al sincronizar: {ex.Message}",
                    errorDetalle: ex.ToString(),
                    duracionMs: stopwatch.ElapsedMilliseconds
                );

                return new SyncResult
                {
                    Success = false,
                    Message = $"Error: {ex.Message}",
                    ErrorDetail = ex.ToString(),
                    FailedCount = 1,
                    Direction = "PostgreSQL→MongoDB",
                    DurationMs = stopwatch.ElapsedMilliseconds
                };
            }
        }

        /// <summary>
        /// Sincroniza TODOS los estudiantes de PostgreSQL a MongoDB.
        /// </summary>
        public async Task<SyncResult> SyncAllPostgresToMongoAsync()
        {
            var stopwatch = Stopwatch.StartNew();
            int exitosos = 0;
            int fallidos = 0;

            try
            {
                // Obtener todos los estudiantes de PostgreSQL
                var estudiantes = await _postgresContext.Estudiantes
                    .Include(e => e.Matriculas)
                    .ToListAsync();

                // Sincronizar uno por uno
                foreach (var estudiante in estudiantes)
                {
                    var resultado = await SyncPostgresToMongoAsync(estudiante.Id);
                    
                    if (resultado.Success)
                        exitosos++;
                    else
                        fallidos++;
                }

                stopwatch.Stop();

                return new SyncResult
                {
                    Success = fallidos == 0,
                    Message = $"Sincronización completa: {exitosos} exitosos, {fallidos} fallidos",
                    ProcessedCount = exitosos,
                    FailedCount = fallidos,
                    Direction = "PostgreSQL→MongoDB",
                    DurationMs = stopwatch.ElapsedMilliseconds
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                return new SyncResult
                {
                    Success = false,
                    Message = $"Error en sincronización masiva: {ex.Message}",
                    ErrorDetail = ex.ToString(),
                    ProcessedCount = exitosos,
                    FailedCount = fallidos,
                    Direction = "PostgreSQL→MongoDB",
                    DurationMs = stopwatch.ElapsedMilliseconds
                };
            }
        }

        // =====================================================
        // SINCRONIZACIÓN: MONGODB → POSTGRESQL
        // =====================================================

        /// <summary>
        /// Sincroniza UN documento de MongoDB a PostgreSQL.
        /// </summary>
        public async Task<SyncResult> SyncMongoToPostgresAsync(string mongoId)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // PASO 1: OBTENER DOCUMENTO DE MONGODB
                var estudianteDoc = await _mongoContext.EstudiantesDoc
                    .Find(e => e.Id == mongoId)
                    .FirstOrDefaultAsync();

                if (estudianteDoc == null)
                {
                    return new SyncResult
                    {
                        Success = false,
                        Message = $"Documento con ID {mongoId} no encontrado en MongoDB",
                        Direction = "MongoDB→PostgreSQL",
                        DurationMs = stopwatch.ElapsedMilliseconds
                    };
                }

                // PASO 2: TRANSFORMAR A ENTIDADES DE POSTGRESQL
                var (estudiante, matriculas) = _transformationService
                    .TransformMongoToPostgres(estudianteDoc);

                // PASO 3: VERIFICAR SI YA EXISTE EN POSTGRESQL
                var existenteEnPostgres = await _postgresContext.Estudiantes
                    .Include(e => e.Matriculas)
                    .FirstOrDefaultAsync(e => e.Id == estudianteDoc.EstudianteId);

                if (existenteEnPostgres != null)
                {
                    // YA EXISTE - Verificar conflictos
                    if (estudianteDoc.UltimaActualizacion >= existenteEnPostgres.UpdatedAt)
                    {
                        // MongoDB es más reciente O IGUAL → Actualizar PostgreSQL
                        
                        // Actualizar datos del estudiante
                        existenteEnPostgres.Nombre = estudiante.Nombre;
                        existenteEnPostgres.Apellido = estudiante.Apellido;
                        existenteEnPostgres.Cedula = estudiante.Cedula;
                        existenteEnPostgres.Email = estudiante.Email;
                        existenteEnPostgres.Carrera = estudiante.Carrera;
                        existenteEnPostgres.Semestre = estudiante.Semestre;
                        existenteEnPostgres.Estado = estudiante.Estado;
                        existenteEnPostgres.FechaNacimiento = estudiante.FechaNacimiento;
                        existenteEnPostgres.FechaIngreso = estudiante.FechaIngreso;
                        existenteEnPostgres.UpdatedAt = DateTime.UtcNow;

                        // Sincronizar matrículas
                        await SincronizarMatriculasAsync(existenteEnPostgres, matriculas);

                        await _postgresContext.SaveChangesAsync();

                        await RegistrarLogAsync(
                            origen: "MongoDB",
                            destino: "PostgreSQL",
                            entidad: "Estudiante",
                            entidadId: estudianteDoc.EstudianteId.ToString(),
                            tipoOperacion: "Actualizar",
                            estado: "Exitosa",
                            mensaje: $"Estudiante {estudianteDoc.NombreCompleto} actualizado en PostgreSQL con {matriculas.Count} matrículas",
                            duracionMs: stopwatch.ElapsedMilliseconds
                        );

                        stopwatch.Stop();

                        return new SyncResult
                        {
                            Success = true,
                            Message = "Estudiante actualizado en PostgreSQL",
                            ProcessedCount = 1,
                            Direction = "MongoDB→PostgreSQL",
                            DurationMs = stopwatch.ElapsedMilliseconds
                        };
                    }
                    else
                    {
                        stopwatch.Stop();

                        return new SyncResult
                        {
                            Success = true,  // Cambiado a true
                            Message = "Sin cambios: PostgreSQL tiene datos más recientes",
                            ProcessedCount = 0,
                            Direction = "MongoDB→PostgreSQL",
                            DurationMs = stopwatch.ElapsedMilliseconds
                        };
                    }
                }
                else
                {
                    // NO EXISTE - Insertar nuevo
                    _postgresContext.Estudiantes.Add(estudiante);
                    
                    foreach (var matricula in matriculas)
                    {
                        matricula.EstudianteId = estudiante.Id;
                        _postgresContext.Matriculas.Add(matricula);
                    }

                    await _postgresContext.SaveChangesAsync();

                    await RegistrarLogAsync(
                        origen: "MongoDB",
                        destino: "PostgreSQL",
                        entidad: "Estudiante",
                        entidadId: estudiante.Id.ToString(),
                        tipoOperacion: "Crear",
                        estado: "Exitosa",
                        mensaje: $"Estudiante {estudianteDoc.NombreCompleto} creado en PostgreSQL con {matriculas.Count} matrículas",
                        duracionMs: stopwatch.ElapsedMilliseconds
                    );

                    stopwatch.Stop();

                    return new SyncResult
                    {
                        Success = true,
                        Message = "Estudiante insertado en PostgreSQL",
                        ProcessedCount = 1,
                        Direction = "MongoDB→PostgreSQL",
                        DurationMs = stopwatch.ElapsedMilliseconds
                    };
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                await RegistrarLogAsync(
                    origen: "MongoDB",
                    destino: "PostgreSQL",
                    entidad: "Estudiante",
                    entidadId: mongoId,
                    tipoOperacion: "Sincronización",
                    estado: "Fallida",
                    mensaje: $"Error al sincronizar: {ex.Message}",
                    errorDetalle: ex.ToString(),
                    duracionMs: stopwatch.ElapsedMilliseconds
                );

                return new SyncResult
                {
                    Success = false,
                    Message = $"Error: {ex.Message}",
                    ErrorDetail = ex.ToString(),
                    FailedCount = 1,
                    Direction = "MongoDB→PostgreSQL",
                    DurationMs = stopwatch.ElapsedMilliseconds
                };
            }
        }

        /// <summary>
        /// Sincroniza TODOS los documentos de MongoDB a PostgreSQL.
        /// </summary>
        public async Task<SyncResult> SyncAllMongoToPostgresAsync()
        {
            var stopwatch = Stopwatch.StartNew();
            int exitosos = 0;
            int fallidos = 0;

            try
            {
                var documentos = await _mongoContext.EstudiantesDoc
                    .Find(_ => true)
                    .ToListAsync();

                foreach (var doc in documentos)
                {
                    if (doc.Id != null)
                    {
                        var resultado = await SyncMongoToPostgresAsync(doc.Id);
                        
                        if (resultado.Success)
                            exitosos++;
                        else
                            fallidos++;
                    }
                }

                stopwatch.Stop();

                return new SyncResult
                {
                    Success = fallidos == 0,
                    Message = $"Sincronización completa: {exitosos} exitosos, {fallidos} fallidos",
                    ProcessedCount = exitosos,
                    FailedCount = fallidos,
                    Direction = "MongoDB→PostgreSQL",
                    DurationMs = stopwatch.ElapsedMilliseconds
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                return new SyncResult
                {
                    Success = false,
                    Message = $"Error: {ex.Message}",
                    ErrorDetail = ex.ToString(),
                    ProcessedCount = exitosos,
                    FailedCount = fallidos,
                    Direction = "MongoDB→PostgreSQL",
                    DurationMs = stopwatch.ElapsedMilliseconds
                };
            }
        }

        // =====================================================
        // SINCRONIZACIÓN BIDIRECCIONAL
        // =====================================================

        /// <summary>
        /// Sincroniza en ambas direcciones basándose en timestamps.
        /// ESTRATEGIA: "Última actualización gana"
        /// </summary>
        public async Task<SyncResult> SyncBidirectionalAsync(int estudianteId)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // Obtener de ambas bases de datos
                var estudiantePostgres = await _postgresContext.Estudiantes
                    .Include(e => e.Matriculas)
                    .FirstOrDefaultAsync(e => e.Id == estudianteId);

                var estudianteMongo = await _mongoContext.EstudiantesDoc
                    .Find(e => e.EstudianteId == estudianteId)
                    .FirstOrDefaultAsync();

                // Caso 1: Solo existe en PostgreSQL
                if (estudiantePostgres != null && estudianteMongo == null)
                {
                    return await SyncPostgresToMongoAsync(estudianteId);
                }

                // Caso 2: Solo existe en MongoDB
                if (estudiantePostgres == null && estudianteMongo != null && estudianteMongo.Id != null)
                {
                    return await SyncMongoToPostgresAsync(estudianteMongo.Id);
                }

                // Caso 3: Existe en ambos - Comparar timestamps
                if (estudiantePostgres != null && estudianteMongo != null)
                {
                    if (estudiantePostgres.UpdatedAt > estudianteMongo.UltimaActualizacion)
                    {
                        // PostgreSQL más reciente
                        return await SyncPostgresToMongoAsync(estudianteId);
                    }
                    else if (estudianteMongo.UltimaActualizacion > estudiantePostgres.UpdatedAt)
                    {
                        // MongoDB más reciente
                        if (estudianteMongo.Id != null)
                        {
                            return await SyncMongoToPostgresAsync(estudianteMongo.Id);
                        }
                    }
                    else
                    {
                        // Timestamps iguales - No hacer nada
                        stopwatch.Stop();

                        return new SyncResult
                        {
                            Success = true,
                            Message = "Datos sincronizados (timestamps iguales)",
                            Direction = "Bidireccional",
                            DurationMs = stopwatch.ElapsedMilliseconds
                        };
                    }
                }

                stopwatch.Stop();

                return new SyncResult
                {
                    Success = false,
                    Message = "No se encontró el estudiante en ninguna base de datos",
                    Direction = "Bidireccional",
                    DurationMs = stopwatch.ElapsedMilliseconds
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                return new SyncResult
                {
                    Success = false,
                    Message = $"Error en sincronización bidireccional: {ex.Message}",
                    ErrorDetail = ex.ToString(),
                    Direction = "Bidireccional",
                    DurationMs = stopwatch.ElapsedMilliseconds
                };
            }
        }

        // =====================================================
        // MÉTODOS AUXILIARES
        // =====================================================

        /// <summary>
        /// Sincroniza las matrículas de un estudiante en PostgreSQL.
        /// Agrega nuevas, actualiza existentes.
        /// </summary>
        private async Task SincronizarMatriculasAsync(Estudiante estudiante, List<Matricula> nuevasMatriculas)
        {
            foreach (var nuevaMatricula in nuevasMatriculas)
            {
                var existente = estudiante.Matriculas
                    .FirstOrDefault(m => m.Id == nuevaMatricula.Id);

                if (existente != null)
                {
                    // Actualizar existente
                    existente.Curso = nuevaMatricula.Curso;
                    existente.CodigoCurso = nuevaMatricula.CodigoCurso;
                    existente.Creditos = nuevaMatricula.Creditos;
                    existente.FechaMatricula = nuevaMatricula.FechaMatricula;
                    existente.PeriodoAcademico = nuevaMatricula.PeriodoAcademico;
                    existente.Estado = nuevaMatricula.Estado;
                    existente.UpdatedAt = DateTime.UtcNow;
                }
                else
                {
                    // Agregar nueva
                    nuevaMatricula.EstudianteId = estudiante.Id;
                    estudiante.Matriculas.Add(nuevaMatricula);
                }
            }
        }

        /// <summary>
        /// Registra un log de sincronización en MongoDB.
        /// </summary>
        private async Task RegistrarLogAsync(
            string origen,
            string destino,
            string entidad,
            string entidadId,
            string tipoOperacion,
            string estado,
            string mensaje,
            string? errorDetalle = null,
            long duracionMs = 0)
        {
            try
            {
                var log = new SyncLog
                {
                    Origen = origen,
                    Destino = destino,
                    Entidad = entidad,
                    EntidadId = entidadId,
                    TipoOperacion = tipoOperacion,
                    Estado = estado,
                    Mensaje = mensaje,
                    ErrorDetalle = errorDetalle,
                    DuracionMs = duracionMs,
                    RegistrosProcesados = estado == "Exitosa" ? 1 : 0,
                    RegistrosFallidos = estado == "Fallida" ? 1 : 0,
                    FechaSync = DateTime.UtcNow,
                    IniciadoPor = "Sistema"
                };

                await _mongoContext.SyncLogs.InsertOneAsync(log);
            }
            catch
            {
                // Si falla el log, no detener la sincronización
            }
        }

        // =====================================================
        // CONSULTA DE LOGS
        // =====================================================

        /// <summary>
        /// Obtiene los logs de sincronización más recientes.
        /// </summary>
        public async Task<List<SyncLog>> GetSyncLogsAsync(int limit = 50)
        {
            return await _mongoContext.SyncLogs
                .Find(_ => true)
                .SortByDescending(l => l.FechaSync)
                .Limit(limit)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene los logs de un estudiante específico.
        /// </summary>
        public async Task<List<SyncLog>> GetSyncLogsByEstudianteAsync(int estudianteId)
        {
            return await _mongoContext.SyncLogs
                .Find(l => l.EntidadId == estudianteId.ToString())
                .SortByDescending(l => l.FechaSync)
                .ToListAsync();
        }
    }
}