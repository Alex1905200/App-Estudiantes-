using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EduManage.Core.Entities;

namespace EduManage.Infrastructure.Data.PostgreSQL.Configurations
{
    /// <summary>
    /// Configuración de Entity Framework Core para la entidad Estudiante.
    /// Esta clase implementa IEntityTypeConfiguration para separar la configuración
    /// del DbContext y mantener el código organizado.
    /// Aquí se definen las reglas de mapeo entre la entidad C# y la tabla PostgreSQL.
    /// </summary>
    public class EstudianteConfiguration : IEntityTypeConfiguration<Estudiante>
    {
        /// <summary>
        /// Configura el mapeo de la entidad Estudiante.
        /// Este método es llamado automáticamente por EF Core cuando se construye el modelo.
        /// </summary>
        /// <param name="builder">Constructor de configuración de tipo de entidad</param>
        public void Configure(EntityTypeBuilder<Estudiante> builder)
        {
            // =====================================================
            // CONFIGURACIÓN DE TABLA
            // =====================================================

            // Especifica el nombre de la tabla en PostgreSQL y agrega constraint CHECK
            builder.ToTable("estudiantes", t =>
            {
                t.HasCheckConstraint("chk_estado", "estado IN ('Activo', 'Inactivo')");
            });

            // =====================================================
            // CONFIGURACIÓN DE CLAVE PRIMARIA
            // =====================================================

            // Define 'Id' como clave primaria
            builder.HasKey(e => e.Id);

            // Configura Id como columna de identidad (SERIAL en PostgreSQL)
            builder.Property(e => e.Id)
                .HasColumnName("id")  // Nombre de la columna en PostgreSQL (snake_case)
                .ValueGeneratedOnAdd(); // Se genera automáticamente al insertar

            // =====================================================
            // CONFIGURACIÓN DE PROPIEDADES STRING
            // =====================================================

            // Nombre: obligatorio, máximo 100 caracteres
            builder.Property(e => e.Nombre)
                .HasColumnName("nombre")
                .HasMaxLength(100)
                .IsRequired();

            // Apellido: obligatorio, máximo 100 caracteres
            builder.Property(e => e.Apellido)
                .HasColumnName("apellido")
                .HasMaxLength(100)
                .IsRequired();

            // Cédula: obligatorio, máximo 20 caracteres, único
            builder.Property(e => e.Cedula)
                .HasColumnName("cedula")
                .HasMaxLength(20)
                .IsRequired();

            // Email: obligatorio, máximo 150 caracteres, único
            builder.Property(e => e.Email)
                .HasColumnName("email")
                .HasMaxLength(150)
                .IsRequired();

            // Carrera: obligatorio, máximo 100 caracteres
            builder.Property(e => e.Carrera)
                .HasColumnName("carrera")
                .HasMaxLength(100)
                .IsRequired();

            // Semestre: obligatorio, máximo 10 caracteres
            builder.Property(e => e.Semestre)
                .HasColumnName("semestre")
                .HasMaxLength(10)
                .IsRequired();

            // Estado: obligatorio, máximo 20 caracteres, valor por defecto "Activo"
            builder.Property(e => e.Estado)
                .HasColumnName("estado")
                .HasMaxLength(20)
                .IsRequired()
                .HasDefaultValue("Activo");

            // =====================================================
            // CONFIGURACIÓN DE PROPIEDADES FECHA
            // =====================================================

            // Fecha de nacimiento: obligatorio, tipo DATE en PostgreSQL
            builder.Property(e => e.FechaNacimiento)
                .HasColumnName("fecha_nacimiento")
                .HasColumnType("date")
                .IsRequired();

            // Fecha de ingreso: obligatorio, valor por defecto CURRENT_DATE
            builder.Property(e => e.FechaIngreso)
                .HasColumnName("fecha_ingreso")
                .HasColumnType("date")
                .IsRequired()
                .HasDefaultValueSql("CURRENT_DATE");

            // =====================================================
            // CONFIGURACIÓN DE TIMESTAMPS (AUDITORÍA)
            // =====================================================

            // CreatedAt: timestamp automático al crear
            builder.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp")
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // UpdatedAt: timestamp automático al actualizar (manejado por trigger)
            builder.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("timestamp")
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // =====================================================
            // CONFIGURACIÓN DE ÍNDICES
            // =====================================================

            // Índice único en Cédula (no puede haber dos estudiantes con la misma cédula)
            builder.HasIndex(e => e.Cedula)
                .IsUnique()
                .HasDatabaseName("idx_estudiantes_cedula");

            // Índice único en Email (no puede haber dos estudiantes con el mismo email)
            builder.HasIndex(e => e.Email)
                .IsUnique()
                .HasDatabaseName("idx_estudiantes_email");

            // Índice en Estado para búsquedas rápidas por estado
            builder.HasIndex(e => e.Estado)
                .HasDatabaseName("idx_estudiantes_estado");

            // =====================================================
            // CONFIGURACIÓN DE RELACIONES
            // =====================================================

            // Relación 1:N con Matriculas
            // Un estudiante puede tener muchas matrículas
            builder.HasMany(e => e.Matriculas)           // Propiedad de navegación
                .WithOne(m => m.Estudiante)              // Relación inversa
                .HasForeignKey(m => m.EstudianteId)      // Clave foránea
                .OnDelete(DeleteBehavior.Cascade)        // Si se elimina el estudiante, se eliminan sus matrículas
                .HasConstraintName("fk_estudiante");     // Nombre del constraint en PostgreSQL

            // =====================================================
            // PROPIEDADES CALCULADAS (NO MAPEADAS)
            // =====================================================

            // Ignorar propiedades que no se mapean a la BD
            builder.Ignore(e => e.NombreCompleto);  // Esta propiedad se calcula en C#
            builder.Ignore(e => e.Edad);            // Esta propiedad se calcula en C#
            builder.Ignore(e => e.EstaActivo);      // Esta propiedad se calcula en C#

            // =====================================================
            // VALIDACIONES A NIVEL DE BASE DE DATOS
            // =====================================================

            // Constraint CHECK para validar que el estado sea "Activo" o "Inactivo"
            // Esto se sincroniza con el CHECK constraint de PostgreSQL
            builder.ToTable(t => t.HasCheckConstraint(
                "chk_estado",
                "estado IN ('Activo', 'Inactivo')"
            ));
        }
    }
}