using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EduManage.Core.Entities;

namespace EduManage.Infrastructure.Data.PostgreSQL.Configurations
{
    /// <summary>
    /// Configuración de Entity Framework Core para la entidad Matricula.
    /// Esta clase implementa IEntityTypeConfiguration para separar la configuración
    /// del DbContext y mantener el código organizado.
    /// Aquí se definen las reglas de mapeo entre la entidad C# y la tabla PostgreSQL.
    /// </summary>
    public class MatriculaConfiguration : IEntityTypeConfiguration<Matricula>
    {
        /// <summary>
        /// Configura el mapeo de la entidad Matricula.
        /// Este método es llamado automáticamente por EF Core cuando se construye el modelo.
        /// </summary>
        /// <param name="builder">Constructor de configuración de tipo de entidad</param>
        public void Configure(EntityTypeBuilder<Matricula> builder)
        {
            // =====================================================
            // CONFIGURACIÓN DE TABLA
            // =====================================================

            // Especifica el nombre de la tabla en PostgreSQL
            // Especifica el nombre de la tabla en PostgreSQL y agrega constraints CHECK
            builder.ToTable("matriculas", t =>
            {
                // Constraint CHECK para validar créditos positivos
                t.HasCheckConstraint("chk_creditos", "creditos > 0");
                
                // Constraint CHECK para validar estados permitidos
                t.HasCheckConstraint(
                    "chk_estado_matricula",
                    "estado IN ('Activa', 'Completada', 'Cancelada')"
                );
            });

            // =====================================================
            // CONFIGURACIÓN DE CLAVE PRIMARIA
            // =====================================================

            // Define 'Id' como clave primaria
            builder.HasKey(m => m.Id);

            // Configura Id como columna de identidad (SERIAL en PostgreSQL)
            builder.Property(m => m.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            // =====================================================
            // CONFIGURACIÓN DE CLAVE FORÁNEA
            // =====================================================

            // EstudianteId: referencia a la tabla estudiantes
            builder.Property(m => m.EstudianteId)
                .HasColumnName("estudiante_id")
                .IsRequired();

            // =====================================================
            // CONFIGURACIÓN DE PROPIEDADES STRING
            // =====================================================

            // Curso: obligatorio, máximo 100 caracteres
            builder.Property(m => m.Curso)
                .HasColumnName("curso")
                .HasMaxLength(100)
                .IsRequired();

            // Código de curso: obligatorio, máximo 20 caracteres
            builder.Property(m => m.CodigoCurso)
                .HasColumnName("codigo_curso")
                .HasMaxLength(20)
                .IsRequired();

            // Periodo académico: obligatorio, máximo 20 caracteres
            builder.Property(m => m.PeriodoAcademico)
                .HasColumnName("periodo_academico")
                .HasMaxLength(20)
                .IsRequired();

            // Estado: obligatorio, máximo 20 caracteres, valor por defecto "Activa"
            builder.Property(m => m.Estado)
                .HasColumnName("estado")
                .HasMaxLength(20)
                .IsRequired()
                .HasDefaultValue("Activa");

            // =====================================================
            // CONFIGURACIÓN DE PROPIEDADES NUMÉRICAS
            // =====================================================

            // Créditos: obligatorio, debe ser mayor a 0
            builder.Property(m => m.Creditos)
                .HasColumnName("creditos")
                .IsRequired();

            // =====================================================
            // CONFIGURACIÓN DE PROPIEDADES FECHA
            // =====================================================

            // Fecha de matrícula: obligatorio, tipo DATE, valor por defecto CURRENT_DATE
            builder.Property(m => m.FechaMatricula)
                .HasColumnName("fecha_matricula")
                .HasColumnType("date")
                .IsRequired()
                .HasDefaultValueSql("CURRENT_DATE");

            // =====================================================
            // CONFIGURACIÓN DE TIMESTAMPS (AUDITORÍA)
            // =====================================================

            // CreatedAt: timestamp automático al crear
            builder.Property(m => m.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp")
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // UpdatedAt: timestamp automático al actualizar (manejado por trigger)
            builder.Property(m => m.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("timestamp")
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // =====================================================
            // CONFIGURACIÓN DE ÍNDICES
            // =====================================================

            // Índice en EstudianteId para búsquedas rápidas de matrículas por estudiante
            builder.HasIndex(m => m.EstudianteId)
                .HasDatabaseName("idx_matriculas_estudiante");

            // Índice en CodigoCurso para búsquedas rápidas por curso
            builder.HasIndex(m => m.CodigoCurso)
                .HasDatabaseName("idx_matriculas_codigo");

            // Índice en PeriodoAcademico para búsquedas por periodo
            builder.HasIndex(m => m.PeriodoAcademico)
                .HasDatabaseName("idx_matriculas_periodo");

            // Índice compuesto: estudiante + curso + periodo (evita duplicados)
            builder.HasIndex(m => new { m.EstudianteId, m.CodigoCurso, m.PeriodoAcademico })
                .IsUnique()
                .HasDatabaseName("idx_matriculas_unique");

            // =====================================================
            // CONFIGURACIÓN DE RELACIONES
            // =====================================================

            // Relación N:1 con Estudiante
            // Muchas matrículas pertenecen a un estudiante
            // Esta configuración se complementa con la definida en EstudianteConfiguration
            builder.HasOne(m => m.Estudiante)           // Una matrícula tiene un estudiante
                .WithMany(e => e.Matriculas)            // Un estudiante tiene muchas matrículas
                .HasForeignKey(m => m.EstudianteId)     // Clave foránea
                .OnDelete(DeleteBehavior.Cascade)       // Si se elimina el estudiante, se eliminan sus matrículas
                .HasConstraintName("fk_estudiante");    // Nombre del constraint

            // =====================================================
            // PROPIEDADES CALCULADAS (NO MAPEADAS)
            // =====================================================

            // Ignorar propiedades que no se mapean a la BD
            builder.Ignore(m => m.EstaActiva);      // Calculada en C#
            builder.Ignore(m => m.EstaCompletada);  // Calculada en C#
            builder.Ignore(m => m.EstaCancelada);   // Calculada en C#

            // =====================================================
            // VALIDACIONES A NIVEL DE BASE DE DATOS
            // =====================================================

            // Constraint CHECK para validar créditos positivos
            builder.HasCheckConstraint(
                "chk_creditos",
                "creditos > 0"
            );

            // Constraint CHECK para validar estados permitidos
            builder.HasCheckConstraint(
                "chk_estado_matricula",
                "estado IN ('Activa', 'Completada', 'Cancelada')"
            );
        }
    }
}