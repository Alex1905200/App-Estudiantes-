using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace EduManage.Core.Entities
{
    /// <summary>
    /// Documento de MongoDB que representa un estudiante con sus matrículas embebidas.
    /// Este documento es la TRANSFORMACIÓN de datos relacionales (PostgreSQL) a formato NoSQL.
    /// 
    /// DIFERENCIA CON POSTGRESQL:
    /// - En PostgreSQL: Estudiante y Matrículas están en tablas separadas (normalizado)
    /// - En MongoDB: Todo está en un solo documento (desnormalizado)
    /// 
    /// Este diseño permite:
    /// - Consultas más rápidas (todo en un documento)
    /// - Mejor rendimiento para lectura
    /// - Estructura flexible para cambios futuros
    /// </summary>
    public class EstudianteDoc
    {
        // =====================================================
        // IDENTIFICADOR DE MONGODB
        // =====================================================

        /// <summary>
        /// ID único del documento en MongoDB.
        /// MongoDB genera automáticamente un ObjectId si no se especifica.
        /// Formato: ObjectId("507f1f77bcf86cd799439011")
        /// 
        /// [BsonId] indica que esta propiedad es el _id del documento
        /// [BsonRepresentation] convierte entre string y ObjectId automáticamente
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        // =====================================================
        // REFERENCIA AL ID DE POSTGRESQL
        // =====================================================

        /// <summary>
        /// ID del estudiante en PostgreSQL.
        /// Este campo vincula el documento de MongoDB con el registro de PostgreSQL.
        /// Permite sincronización bidireccional entre ambas bases de datos.
        /// 
        /// [BsonElement] especifica el nombre del campo en MongoDB
        /// </summary>
        [BsonElement("estudiante_id")]
        public int EstudianteId { get; set; }

        // =====================================================
        // INFORMACIÓN PERSONAL DEL ESTUDIANTE
        // =====================================================

        /// <summary>
        /// Nombre completo del estudiante.
        /// En PostgreSQL esto viene de concatenar 'nombre' + 'apellido'.
        /// En MongoDB lo almacenamos junto para simplificar consultas.
        /// </summary>
        [BsonElement("nombre_completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        /// <summary>
        /// Cédula o documento de identidad.
        /// Debe ser único (validado a nivel de aplicación).
        /// </summary>
        [BsonElement("cedula")]
        public string Cedula { get; set; } = string.Empty;

        /// <summary>
        /// Correo electrónico institucional.
        /// Debe ser único (validado a nivel de aplicación).
        /// </summary>
        [BsonElement("email")]
        public string Email { get; set; } = string.Empty;

        // =====================================================
        // INFORMACIÓN ACADÉMICA
        // =====================================================

        /// <summary>
        /// Carrera en la que está inscrito el estudiante.
        /// Ejemplo: "Ingeniería de Sistemas", "Medicina", etc.
        /// </summary>
        [BsonElement("carrera")]
        public string Carrera { get; set; } = string.Empty;

        /// <summary>
        /// Semestre actual del estudiante.
        /// Ejemplo: "7mo", "4to", "2do"
        /// </summary>
        [BsonElement("semestre")]
        public string Semestre { get; set; } = string.Empty;

        /// <summary>
        /// Estado del estudiante: "Activo" o "Inactivo".
        /// </summary>
        [BsonElement("estado")]
        public string Estado { get; set; } = "Activo";

        /// <summary>
        /// Fecha de nacimiento del estudiante.
        /// [BsonDateTimeOptions] especifica cómo se almacena la fecha en MongoDB
        /// Kind = DateTimeKind.Utc asegura que siempre se guarde en UTC
        /// </summary>
        [BsonElement("fecha_nacimiento")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime FechaNacimiento { get; set; }

        /// <summary>
        /// Fecha de ingreso a la institución.
        /// </summary>
        [BsonElement("fecha_ingreso")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime FechaIngreso { get; set; }

        // =====================================================
        // MATRÍCULAS EMBEBIDAS (ARRAY DE SUBDOCUMENTOS)
        // =====================================================

        /// <summary>
        /// Lista de matrículas del estudiante.
        /// 
        /// IMPORTANTE: Esta es la principal DIFERENCIA con PostgreSQL
        /// - En PostgreSQL: Las matrículas están en una tabla separada
        /// - En MongoDB: Las matrículas están dentro del documento del estudiante
        /// 
        /// Ventajas:
        /// - Una sola consulta para obtener estudiante + matrículas
        /// - No necesita JOINs
        /// - Mejor rendimiento de lectura
        /// 
        /// Desventajas:
        /// - El documento puede crecer mucho si hay muchas matrículas
        /// - Actualizaciones son más complejas
        /// </summary>
        [BsonElement("matriculas")]
        public List<MatriculaEmbebida> Matriculas { get; set; } = new List<MatriculaEmbebida>();

        // =====================================================
        // METADATOS Y AUDITORÍA
        // =====================================================

        /// <summary>
        /// Fecha de la última actualización del documento.
        /// Se actualiza cada vez que se sincroniza desde PostgreSQL o se modifica.
        /// </summary>
        [BsonElement("ultima_actualizacion")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime UltimaActualizacion { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Origen del último cambio.
        /// Valores: "PostgreSQL", "MongoDB", "Sincronización"
        /// Permite rastrear de dónde vino la última modificación.
        /// </summary>
        [BsonElement("origen_actualizacion")]
        public string OrigenActualizacion { get; set; } = "MongoDB";

        /// <summary>
        /// Fecha de creación del documento en MongoDB.
        /// </summary>
        [BsonElement("created_at")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // =====================================================
        // CLASE INTERNA: MATRÍCULA EMBEBIDA
        // =====================================================

        /// <summary>
        /// Clase que representa una matrícula como subdocumento dentro del estudiante.
        /// Esta clase NO se mapea a una colección separada.
        /// Existe solo como parte del documento EstudianteDoc.
        /// </summary>
        public class MatriculaEmbebida
        {
            /// <summary>
            /// ID de la matrícula en PostgreSQL.
            /// Permite rastrear la matrícula original.
            /// </summary>
            [BsonElement("matricula_id")]
            public int MatriculaId { get; set; }

            /// <summary>
            /// Nombre del curso.
            /// Ejemplo: "Bases de Datos Avanzadas"
            /// </summary>
            [BsonElement("curso")]
            public string Curso { get; set; } = string.Empty;

            /// <summary>
            /// Código único del curso.
            /// Ejemplo: "BD-401"
            /// </summary>
            [BsonElement("codigo_curso")]
            public string CodigoCurso { get; set; } = string.Empty;

            /// <summary>
            /// Número de créditos del curso.
            /// </summary>
            [BsonElement("creditos")]
            public int Creditos { get; set; }

            /// <summary>
            /// Fecha en que se realizó la matrícula.
            /// </summary>
            [BsonElement("fecha_matricula")]
            [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
            public DateTime FechaMatricula { get; set; }

            /// <summary>
            /// Periodo académico.
            /// Ejemplo: "2024-2", "2025-1"
            /// </summary>
            [BsonElement("periodo_academico")]
            public string PeriodoAcademico { get; set; } = string.Empty;

            /// <summary>
            /// Estado de la matrícula.
            /// Valores: "Activa", "Completada", "Cancelada"
            /// </summary>
            [BsonElement("estado")]
            public string Estado { get; set; } = "Activa";
        }
    }
}