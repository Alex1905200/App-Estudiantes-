using EduManage.Core.Entities;
using EduManage.Core.Interfaces;

namespace EduManage.Application.Services
{
    /// <summary>
    /// Servicio de transformación de datos entre PostgreSQL y MongoDB.
    /// 
    /// PROPÓSITO ACADÉMICO CRÍTICO:
    /// Este servicio demuestra las REGLAS DE TRANSFORMACIÓN entre dos paradigmas:
    /// 
    /// 1. RELACIONAL → DOCUMENTAL (PostgreSQL → MongoDB)
    ///    - Datos normalizados (múltiples tablas con relaciones)
    ///    - Se combinan mediante JOIN
    ///    - Se embeben en un solo documento
    /// 
    /// 2. DOCUMENTAL → RELACIONAL (MongoDB → PostgreSQL)
    ///    - Documento único con datos embebidos
    ///    - Se separa en múltiples tablas
    ///    - Se establecen relaciones mediante claves foráneas
    /// </summary>
    public class TransformationService : ITransformationService
    {
        // =====================================================
        // TRANSFORMACIÓN: POSTGRESQL → MONGODB
        // =====================================================

        /// <summary>
        /// Transforma un estudiante de PostgreSQL (relacional) a MongoDB (documental).
        /// 
        /// EXPLICACIÓN PASO A PASO (IMPORTANTE PARA DEFENSA):
        /// </summary>
        public EstudianteDoc TransformPostgresToMongo(Estudiante estudiante)
        {
            // PASO 1: Validar entrada
            // Verificamos que el estudiante no sea nulo
            if (estudiante == null)
            {
                throw new ArgumentNullException(nameof(estudiante), 
                    "El estudiante no puede ser nulo");
            }

            // PASO 2: Crear el documento de MongoDB
            var estudianteDoc = new EstudianteDoc
            {
                // =====================================================
                // MAPEO DIRECTO: Campos que se copian tal cual
                // =====================================================
                
                // El ID de PostgreSQL se guarda como referencia
                // Esto permite rastrear el origen de los datos
                EstudianteId = estudiante.Id,
                
                // TRANSFORMACIÓN: Concatenar nombre + apellido
                // En PostgreSQL están separados, en MongoDB se juntan
                NombreCompleto = $"{estudiante.Nombre} {estudiante.Apellido}",
                
                // Copiar campos directamente
                Cedula = estudiante.Cedula,
                Email = estudiante.Email,
                Carrera = estudiante.Carrera,
                Semestre = estudiante.Semestre,
                Estado = estudiante.Estado,
                FechaNacimiento = estudiante.FechaNacimiento,
                FechaIngreso = estudiante.FechaIngreso,
                
                // =====================================================
                // METADATOS DE SINCRONIZACIÓN
                // =====================================================
                
                // Registrar cuándo se actualizó por última vez
                UltimaActualizacion = estudiante.UpdatedAt,
                
                // Indicar que los datos vienen de PostgreSQL
                OrigenActualizacion = "PostgreSQL",
                
                // Timestamp de creación del documento
                CreatedAt = DateTime.UtcNow
            };

            // PASO 3: TRANSFORMAR MATRÍCULAS (RELACIÓN 1:N → ARRAY EMBEBIDO)
            // Esta es la parte MÁS IMPORTANTE de la transformación
            
            // Verificar si el estudiante tiene matrículas
            if (estudiante.Matriculas != null && estudiante.Matriculas.Any())
            {
                // Convertir cada matrícula de PostgreSQL a subdocumento de MongoDB
                estudianteDoc.Matriculas = estudiante.Matriculas
                    .Select(m => TransformMatriculaToEmbedded(m))
                    .ToList();
            }
            else
            {
                // Si no hay matrículas, inicializar con lista vacía
                estudianteDoc.Matriculas = new List<EstudianteDoc.MatriculaEmbebida>();
            }

            return estudianteDoc;
        }

        /// <summary>
        /// Transforma una matrícula de PostgreSQL a subdocumento de MongoDB.
        /// 
        /// EXPLICACIÓN:
        /// - En PostgreSQL: Matrícula es una FILA en una TABLA separada
        /// - En MongoDB: Matrícula es un OBJETO dentro de un ARRAY
        /// </summary>
        public EstudianteDoc.MatriculaEmbebida TransformMatriculaToEmbedded(Matricula matricula)
        {
            // Validar entrada
            if (matricula == null)
            {
                throw new ArgumentNullException(nameof(matricula), 
                    "La matrícula no puede ser nula");
            }

            // Crear el subdocumento embebido
            return new EstudianteDoc.MatriculaEmbebida
            {
                // Guardar el ID de PostgreSQL como referencia
                MatriculaId = matricula.Id,
                
                // Copiar todos los campos de la matrícula
                Curso = matricula.Curso,
                CodigoCurso = matricula.CodigoCurso,
                Creditos = matricula.Creditos,
                FechaMatricula = matricula.FechaMatricula,
                PeriodoAcademico = matricula.PeriodoAcademico,
                Estado = matricula.Estado
            };
        }

        // =====================================================
        // TRANSFORMACIÓN: MONGODB → POSTGRESQL
        // =====================================================

        /// <summary>
        /// Transforma un documento de MongoDB a entidades de PostgreSQL.
        /// 
        /// EXPLICACIÓN PASO A PASO (IMPORTANTE PARA DEFENSA):
        /// </summary>
        public (Estudiante estudiante, List<Matricula> matriculas) TransformMongoToPostgres(EstudianteDoc estudianteDoc)
        {
            // PASO 1: Validar entrada
            if (estudianteDoc == null)
            {
                throw new ArgumentNullException(nameof(estudianteDoc), 
                    "El documento del estudiante no puede ser nulo");
            }

            // PASO 2: SEPARAR NOMBRE COMPLETO
            // En MongoDB tenemos "Juan Pérez", en PostgreSQL necesitamos separarlo
            var nombrePartes = estudianteDoc.NombreCompleto.Split(' ', 2);
            var nombre = nombrePartes.Length > 0 ? nombrePartes[0] : "";
            var apellido = nombrePartes.Length > 1 ? nombrePartes[1] : "";

            // PASO 3: CREAR ENTIDAD ESTUDIANTE
            var estudiante = new Estudiante
            {
                // Si el EstudianteId existe, significa que ya está en PostgreSQL
                Id = estudianteDoc.EstudianteId,
                
                // Separar el nombre completo
                Nombre = nombre,
                Apellido = apellido,
                
                // Copiar campos directamente
                Cedula = estudianteDoc.Cedula,
                Email = estudianteDoc.Email,
                Carrera = estudianteDoc.Carrera,
                Semestre = estudianteDoc.Semestre,
                Estado = estudianteDoc.Estado,
                // Convertir fechas UTC a Unspecified para PostgreSQL
                FechaNacimiento = DateTime.SpecifyKind(estudianteDoc.FechaNacimiento, DateTimeKind.Unspecified),
                FechaIngreso = DateTime.SpecifyKind(estudianteDoc.FechaIngreso, DateTimeKind.Unspecified),
                CreatedAt = DateTime.SpecifyKind(estudianteDoc.CreatedAt, DateTimeKind.Unspecified),
                UpdatedAt = DateTime.SpecifyKind(estudianteDoc.UltimaActualizacion, DateTimeKind.Unspecified)
            };

            // PASO 4: TRANSFORMAR MATRÍCULAS (ARRAY EMBEBIDO → REGISTROS EN TABLA)
            // Esta es la parte MÁS IMPORTANTE de la transformación inversa
            
            var matriculas = new List<Matricula>();

            if (estudianteDoc.Matriculas != null && estudianteDoc.Matriculas.Any())
            {
                // Convertir cada subdocumento a entidad de PostgreSQL
                foreach (var matriculaEmbebida in estudianteDoc.Matriculas)
                {
                    var matricula = TransformEmbeddedToMatricula(
                        matriculaEmbebida, 
                        estudianteDoc.EstudianteId
                    );
                    
                    matriculas.Add(matricula);
                }
            }

            // Retornar ambas partes: el estudiante y sus matrículas
            return (estudiante, matriculas);
        }

        /// <summary>
        /// Transforma un subdocumento de MongoDB a entidad de PostgreSQL.
        /// 
        /// EXPLICACIÓN:
        /// - En MongoDB: Matrícula es un OBJETO dentro de un ARRAY
        /// - En PostgreSQL: Matrícula es una FILA en una TABLA separada
        /// </summary>
        public Matricula TransformEmbeddedToMatricula(
            EstudianteDoc.MatriculaEmbebida matriculaEmbebida, 
            int estudianteId)
        {
            // Validar entrada
            if (matriculaEmbebida == null)
            {
                throw new ArgumentNullException(nameof(matriculaEmbebida), 
                    "La matrícula embebida no puede ser nula");
            }

            // Crear la entidad de PostgreSQL
            return new Matricula
            {
                // Si tiene ID, significa que ya existe en PostgreSQL
                Id = matriculaEmbebida.MatriculaId,
                
                // IMPORTANTE: Establecer la clave foránea
                // Esto vincula la matrícula con el estudiante en PostgreSQL
                EstudianteId = estudianteId,
                
                // Copiar todos los campos
                Curso = matriculaEmbebida.Curso,
                CodigoCurso = matriculaEmbebida.CodigoCurso,
                Creditos = matriculaEmbebida.Creditos,
                // Convertir fecha UTC a Unspecified para PostgreSQL
                FechaMatricula = DateTime.SpecifyKind(matriculaEmbebida.FechaMatricula, DateTimeKind.Unspecified),
                PeriodoAcademico = matriculaEmbebida.PeriodoAcademico,
                Estado = matriculaEmbebida.Estado,
                
                // Timestamps
                CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified),
                UpdatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified)
            };
        }

        // =====================================================
        // MÉTODOS DE UTILIDAD (PARA DEBUGGING)
        // =====================================================

        /// <summary>
        /// Compara si dos estudiantes son iguales (útil para debugging).
        /// </summary>
        public bool AreEquivalent(Estudiante estudiante, EstudianteDoc estudianteDoc)
        {
            if (estudiante == null || estudianteDoc == null)
                return false;

            var nombreCompleto = $"{estudiante.Nombre} {estudiante.Apellido}";
            
            return estudiante.Id == estudianteDoc.EstudianteId
                && nombreCompleto == estudianteDoc.NombreCompleto
                && estudiante.Cedula == estudianteDoc.Cedula
                && estudiante.Email == estudianteDoc.Email;
        }
    }
}