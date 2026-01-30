using EduManage.Core.Entities;

namespace EduManage.Core.Interfaces
{
    /// <summary>
    /// Interfaz que define el servicio de transformación de datos.
    /// 
    /// PROPÓSITO ACADÉMICO:
    /// Este servicio es el CORAZÓN del proyecto. Demuestra cómo transformar
    /// datos entre dos paradigmas diferentes:
    /// - Relacional (PostgreSQL): Datos normalizados en múltiples tablas
    /// - Documental (MongoDB): Datos desnormalizados en un solo documento
    /// 
    /// REGLAS DE TRANSFORMACIÓN:
    /// 1. PostgreSQL → MongoDB: JOIN de Estudiante + Matrículas → Documento único
    /// 2. MongoDB → PostgreSQL: Documento único → Separar en tablas relacionadas
    /// </summary>
    public interface ITransformationService
    {
        // =====================================================
        // TRANSFORMACIÓN: POSTGRESQL → MONGODB
        // =====================================================

        /// <summary>
        /// Transforma un estudiante de PostgreSQL (relacional) a MongoDB (documental).
        /// 
        /// REGLA DE TRANSFORMACIÓN:
        /// - Entrada: Estudiante (con colección de Matrículas navegables)
        /// - Proceso: 
        ///   1. Tomar datos del estudiante
        ///   2. Concatenar nombre + apellido → nombre_completo
        ///   3. Tomar todas las matrículas del estudiante
        ///   4. Convertir cada matrícula en un subdocumento
        ///   5. Embeber las matrículas dentro del documento del estudiante
        /// - Salida: EstudianteDoc (documento MongoDB con matrículas embebidas)
        /// 
        /// EJEMPLO:
        /// PostgreSQL (2 tablas):
        ///   estudiantes: { id: 1, nombre: "Juan", apellido: "Pérez" }
        ///   matriculas:  { id: 1, estudiante_id: 1, curso: "Matemáticas" }
        ///                { id: 2, estudiante_id: 1, curso: "Física" }
        /// 
        /// MongoDB (1 documento):
        ///   {
        ///     estudiante_id: 1,
        ///     nombre_completo: "Juan Pérez",
        ///     matriculas: [
        ///       { matricula_id: 1, curso: "Matemáticas" },
        ///       { matricula_id: 2, curso: "Física" }
        ///     ]
        ///   }
        /// </summary>
        /// <param name="estudiante">Estudiante de PostgreSQL con sus matrículas</param>
        /// <returns>Documento de estudiante para MongoDB</returns>
        EstudianteDoc TransformPostgresToMongo(Estudiante estudiante);

        // =====================================================
        // TRANSFORMACIÓN: MONGODB → POSTGRESQL
        // =====================================================

        /// <summary>
        /// Transforma un documento de MongoDB a entidades de PostgreSQL.
        /// 
        /// REGLA DE TRANSFORMACIÓN:
        /// - Entrada: EstudianteDoc (documento único con matrículas embebidas)
        /// - Proceso:
        ///   1. Separar nombre_completo → nombre y apellido
        ///   2. Crear entidad Estudiante con datos básicos
        ///   3. Por cada matrícula embebida, crear una entidad Matricula
        ///   4. Establecer la relación estudiante_id en cada matrícula
        /// - Salida: Estudiante + Lista de Matrículas (datos relacionales)
        /// 
        /// EJEMPLO:
        /// MongoDB (1 documento):
        ///   {
        ///     estudiante_id: 1,
        ///     nombre_completo: "Juan Pérez",
        ///     matriculas: [
        ///       { matricula_id: 1, curso: "Matemáticas" },
        ///       { matricula_id: 2, curso: "Física" }
        ///     ]
        ///   }
        /// 
        /// PostgreSQL (2 tablas):
        ///   estudiantes: { id: 1, nombre: "Juan", apellido: "Pérez" }
        ///   matriculas:  { id: 1, estudiante_id: 1, curso: "Matemáticas" }
        ///                { id: 2, estudiante_id: 1, curso: "Física" }
        /// </summary>
        /// <param name="estudianteDoc">Documento de MongoDB</param>
        /// <returns>Tupla con el Estudiante y sus Matrículas</returns>
        (Estudiante estudiante, List<Matricula> matriculas) TransformMongoToPostgres(EstudianteDoc estudianteDoc);

        // =====================================================
        // TRANSFORMACIONES PARCIALES (UTILIDADES)
        // =====================================================

        /// <summary>
        /// Transforma una sola matrícula de PostgreSQL a subdocumento de MongoDB.
        /// Útil para actualizaciones parciales.
        /// </summary>
        EstudianteDoc.MatriculaEmbebida TransformMatriculaToEmbedded(Matricula matricula);

        /// <summary>
        /// Transforma un subdocumento de matrícula a entidad de PostgreSQL.
        /// Útil para actualizaciones parciales.
        /// </summary>
        Matricula TransformEmbeddedToMatricula(EstudianteDoc.MatriculaEmbebida matriculaEmbebida, int estudianteId);
    }
}