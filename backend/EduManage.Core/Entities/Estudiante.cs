using System;
using System.Collections.Generic;

namespace EduManage.Core.Entities
{
    /// <summary>
    /// Entidad que representa un estudiante en la base de datos PostgreSQL.
    /// Esta clase mapea directamente con la tabla "estudiantes".
    /// </summary>
    public class Estudiante
    {
        // =====================================================
        // PROPIEDADES PRINCIPALES
        // =====================================================

        /// <summary>
        /// Identificador único del estudiante (Primary Key).
        /// Generado automáticamente por PostgreSQL como SERIAL.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre del estudiante.
        /// Obligatorio, máximo 100 caracteres.
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Apellido del estudiante.
        /// Obligatorio, máximo 100 caracteres.
        /// </summary>
        public string Apellido { get; set; } = string.Empty;

        /// <summary>
        /// Cédula o documento de identidad del estudiante.
        /// Debe ser único en la base de datos.
        /// Obligatorio, máximo 20 caracteres.
        /// </summary>
        public string Cedula { get; set; } = string.Empty;

        /// <summary>
        /// Correo electrónico institucional del estudiante.
        /// Debe ser único en la base de datos.
        /// Obligatorio, máximo 150 caracteres.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Carrera en la que está inscrito el estudiante.
        /// Ejemplo: "Ingeniería de Sistemas", "Medicina", etc.
        /// Obligatorio, máximo 100 caracteres.
        /// </summary>
        public string Carrera { get; set; } = string.Empty;

        /// <summary>
        /// Semestre actual del estudiante.
        /// Ejemplo: "1ro", "2do", "7mo", etc.
        /// Obligatorio, máximo 10 caracteres.
        /// </summary>
        public string Semestre { get; set; } = string.Empty;

        /// <summary>
        /// Fecha de nacimiento del estudiante.
        /// Obligatorio.
        /// </summary>
        public DateTime FechaNacimiento { get; set; }

        /// <summary>
        /// Fecha en la que el estudiante ingresó a la institución.
        /// Por defecto toma la fecha actual si no se especifica.
        /// </summary>
        public DateTime FechaIngreso { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Estado actual del estudiante.
        /// Valores permitidos: "Activo", "Inactivo".
        /// Por defecto es "Activo".
        /// </summary>
        public string Estado { get; set; } = "Activo";

        // =====================================================
        // PROPIEDADES DE AUDITORÍA (TIMESTAMPS)
        // =====================================================

        /// <summary>
        /// Fecha y hora de creación del registro.
        /// Se establece automáticamente al crear el estudiante.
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
        /// Colección de matrículas asociadas a este estudiante.
        /// Relación 1:N (Un estudiante puede tener muchas matrículas).
        /// Esta propiedad permite navegar desde Estudiante hacia sus Matrículas.
        /// </summary>
        public virtual ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();

        // =====================================================
        // PROPIEDADES CALCULADAS (NO MAPEADAS A BD)
        // =====================================================

        /// <summary>
        /// Nombre completo del estudiante (Nombre + Apellido).
        /// Esta propiedad no se almacena en la BD, se calcula en tiempo de ejecución.
        /// </summary>
        public string NombreCompleto => $"{Nombre} {Apellido}";

        /// <summary>
        /// Edad calculada del estudiante basada en la fecha de nacimiento.
        /// Esta propiedad no se almacena en la BD, se calcula en tiempo de ejecución.
        /// </summary>
        public int Edad
        {
            get
            {
                var hoy = DateTime.Today;
                var edad = hoy.Year - FechaNacimiento.Year;
                
                // Restar un año si aún no ha cumplido años este año
                if (FechaNacimiento.Date > hoy.AddYears(-edad))
                {
                    edad--;
                }
                
                return edad;
            }
        }

        /// <summary>
        /// Indica si el estudiante está activo.
        /// Esta propiedad facilita las validaciones en el código.
        /// </summary>
        public bool EstaActivo => Estado == "Activo";

        // =====================================================
        // CONSTRUCTOR
        // =====================================================

        /// <summary>
        /// Constructor por defecto.
        /// Inicializa la colección de matrículas vacía.
        /// </summary>
        public Estudiante()
        {
            Matriculas = new List<Matricula>();
        }
    }
}