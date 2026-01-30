using System;

namespace EduManage.Core.Entities
{
    /// <summary>
    /// Entidad que representa una matrícula en la base de datos PostgreSQL.
    /// Esta clase mapea directamente con la tabla "matriculas".
    /// Una matrícula vincula a un estudiante con un curso específico.
    /// </summary>
    public class Matricula
    {
        // =====================================================
        // PROPIEDADES PRINCIPALES
        // =====================================================

        /// <summary>
        /// Identificador único de la matrícula (Primary Key).
        /// Generado automáticamente por PostgreSQL como SERIAL.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// ID del estudiante al que pertenece esta matrícula (Foreign Key).
        /// Referencia a la tabla "estudiantes".
        /// Obligatorio.
        /// </summary>
        public int EstudianteId { get; set; }

        /// <summary>
        /// Nombre del curso.
        /// Ejemplo: "Bases de Datos Avanzadas", "Cálculo I", etc.
        /// Obligatorio, máximo 100 caracteres.
        /// </summary>
        public string Curso { get; set; } = string.Empty;

        /// <summary>
        /// Código único del curso.
        /// Ejemplo: "BD-401", "MAT-101", etc.
        /// Obligatorio, máximo 20 caracteres.
        /// </summary>
        public string CodigoCurso { get; set; } = string.Empty;

        /// <summary>
        /// Número de créditos académicos del curso.
        /// Debe ser un valor positivo.
        /// Obligatorio.
        /// </summary>
        public int Creditos { get; set; }

        /// <summary>
        /// Fecha en la que se realizó la matrícula.
        /// Por defecto toma la fecha actual si no se especifica.
        /// </summary>
        public DateTime FechaMatricula { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Periodo académico en el que se tomó el curso.
        /// Ejemplo: "2024-1", "2024-2", "2025-1".
        /// Obligatorio, máximo 20 caracteres.
        /// </summary>
        public string PeriodoAcademico { get; set; } = string.Empty;

        /// <summary>
        /// Estado actual de la matrícula.
        /// Valores permitidos: "Activa", "Completada", "Cancelada".
        /// Por defecto es "Activa".
        /// </summary>
        public string Estado { get; set; } = "Activa";

        // =====================================================
        // PROPIEDADES DE AUDITORÍA (TIMESTAMPS)
        // =====================================================

        /// <summary>
        /// Fecha y hora de creación del registro.
        /// Se establece automáticamente al crear la matrícula.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Fecha y hora de la última actualización del registro.
        /// Se actualiza automáticamente mediante un trigger en PostgreSQL.
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // =====================================================
        // PROPIEDADES DE NAVEGACIÓN (RELACIONES)
        // =====================================================

        /// <summary>
        /// Estudiante al que pertenece esta matrícula.
        /// Relación N:1 (Muchas matrículas pertenecen a un estudiante).
        /// Esta propiedad permite navegar desde Matrícula hacia su Estudiante.
        /// Marcada como virtual para permitir Lazy Loading en EF Core.
        /// </summary>
        public virtual Estudiante? Estudiante { get; set; }

        // =====================================================
        // PROPIEDADES CALCULADAS (NO MAPEADAS A BD)
        // =====================================================

        /// <summary>
        /// Indica si la matrícula está activa.
        /// Esta propiedad facilita las validaciones en el código.
        /// </summary>
        public bool EstaActiva => Estado == "Activa";

        /// <summary>
        /// Indica si la matrícula fue completada exitosamente.
        /// </summary>
        public bool EstaCompletada => Estado == "Completada";

        /// <summary>
        /// Indica si la matrícula fue cancelada.
        /// </summary>
        public bool EstaCancelada => Estado == "Cancelada";

        // =====================================================
        // MÉTODOS DE NEGOCIO
        // =====================================================

        /// <summary>
        /// Completa la matrícula cambiando su estado a "Completada".
        /// </summary>
        public void Completar()
        {
            Estado = "Completada";
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Cancela la matrícula cambiando su estado a "Cancelada".
        /// </summary>
        public void Cancelar()
        {
            Estado = "Cancelada";
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Reactiva una matrícula cancelada.
        /// </summary>
        public void Reactivar()
        {
            if (EstaCancelada)
            {
                Estado = "Activa";
                UpdatedAt = DateTime.UtcNow;
            }
        }

        // =====================================================
        // VALIDACIONES
        // =====================================================

        /// <summary>
        /// Valida que los créditos sean mayores a 0.
        /// </summary>
        /// <returns>True si los créditos son válidos.</returns>
        public bool TieneCreditosValidos()
        {
            return Creditos > 0;
        }
    }
}