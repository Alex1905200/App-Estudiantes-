using Microsoft.EntityFrameworkCore;
using EduManage.Core.Entities;
using EduManage.Infrastructure.Data.PostgreSQL.Configurations;

namespace EduManage.Infrastructure.Data.PostgreSQL
{
    /// <summary>
    /// Contexto de base de datos para PostgreSQL.
    /// Esta clase es el punto central de Entity Framework Core para interactuar con la BD.
    /// Hereda de DbContext que proporciona toda la funcionalidad de EF Core.
    /// </summary>
    public class AppDbContext : DbContext
    {
        // =====================================================
        // DbSet - REPRESENTAN LAS TABLAS DE LA BASE DE DATOS
        // =====================================================

        /// <summary>
        /// DbSet de Estudiantes.
        /// Representa la tabla "estudiantes" en PostgreSQL.
        /// Permite realizar operaciones CRUD (Create, Read, Update, Delete).
        /// </summary>
        public DbSet<Estudiante> Estudiantes { get; set; } = null!;

        /// <summary>
        /// DbSet de Matrículas.
        /// Representa la tabla "matriculas" en PostgreSQL.
        /// Permite realizar operaciones CRUD sobre las matrículas.
        /// </summary>
        public DbSet<Matricula> Matriculas { get; set; } = null!;

        // =====================================================
        // CONSTRUCTOR
        // =====================================================

        /// <summary>
        /// Constructor del contexto.
        /// Recibe las opciones de configuración (como la cadena de conexión).
        /// Estas opciones se inyectan desde Program.cs o Startup.cs.
        /// </summary>
        /// <param name="options">Opciones de configuración del DbContext</param>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            // El constructor base inicializa el contexto con las opciones proporcionadas
        }

        // =====================================================
        // OnModelCreating - CONFIGURACIÓN DEL MODELO
        // =====================================================

        /// <summary>
        /// Configura el modelo de datos usando Fluent API.
        /// Este método se ejecuta cuando EF Core construye el modelo de la BD.
        /// Aquí aplicamos las configuraciones personalizadas de cada entidad.
        /// </summary>
        /// <param name="modelBuilder">Constructor del modelo de EF Core</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Llamar al método base (obligatorio)
            base.OnModelCreating(modelBuilder);

            // =====================================================
            // APLICAR CONFIGURACIONES DESDE ARCHIVOS SEPARADOS
            // =====================================================
            
            // Aplicar la configuración de Estudiante desde EstudianteConfiguration.cs
            // Esto mantiene el código organizado y separado por entidad
            modelBuilder.ApplyConfiguration(new EstudianteConfiguration());

            // Aplicar la configuración de Matricula desde MatriculaConfiguration.cs
            modelBuilder.ApplyConfiguration(new MatriculaConfiguration());

            // =====================================================
            // CONFIGURACIÓN GLOBAL DE ESQUEMA
            // =====================================================

            // Establecer el esquema por defecto como "public" (esquema estándar de PostgreSQL)
            modelBuilder.HasDefaultSchema("public");

            // =====================================================
            // CONVENCIONES GLOBALES
            // =====================================================

            // Configurar todas las propiedades string para usar VARCHAR en lugar de TEXT
            // Esto optimiza el almacenamiento en PostgreSQL
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    // Si la propiedad es string y no tiene un tipo específico configurado
                    if (property.ClrType == typeof(string) && property.GetColumnType() == null)
                    {
                        // Establecer un límite de 500 caracteres por defecto
                        property.SetMaxLength(500);
                    }
                }
            }
        }

        // =====================================================
        // SaveChangesAsync - SOBRESCRIBIR PARA AUDITORÍA
        // =====================================================

        /// <summary>
        /// Sobrescribe SaveChangesAsync para agregar funcionalidad de auditoría automática.
        /// Este método se ejecuta cada vez que se guardan cambios en la BD.
        /// Actualiza automáticamente CreatedAt y UpdatedAt.
        /// </summary>
        /// <param name="cancellationToken">Token de cancelación</param>
        /// <returns>Número de registros afectados</returns>
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Obtener todas las entidades que están siendo rastreadas por EF Core
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                // =====================================================
                // ACTUALIZAR TIMESTAMP DE MODIFICACIÓN
                // =====================================================
                
                // Si la entidad tiene una propiedad "UpdatedAt", actualizarla
                var updatedAtProperty = entry.Properties
                    .FirstOrDefault(p => p.Metadata.Name == "UpdatedAt");

                if (updatedAtProperty != null)
                {
                    updatedAtProperty.CurrentValue = DateTime.UtcNow;
                }

                // =====================================================
                // ESTABLECER TIMESTAMP DE CREACIÓN (SOLO PARA NUEVOS)
                // =====================================================
                
                // Si es una entidad nueva (Added), establecer CreatedAt
                if (entry.State == EntityState.Added)
                {
                    var createdAtProperty = entry.Properties
                        .FirstOrDefault(p => p.Metadata.Name == "CreatedAt");

                    if (createdAtProperty != null && createdAtProperty.CurrentValue == null)
                    {
                        createdAtProperty.CurrentValue = DateTime.UtcNow;
                    }
                }
            }

            // Llamar al método base para guardar los cambios
            return await base.SaveChangesAsync(cancellationToken);
        }

        // =====================================================
        // MÉTODOS DE UTILIDAD (OPCIONALES)
        // =====================================================

        /// <summary>
        /// Obtiene el estado actual de una entidad.
        /// Útil para debugging y logging.
        /// </summary>
        /// <param name="entity">Entidad a verificar</param>
        /// <returns>Estado de la entidad</returns>
        public EntityState GetEntityState(object entity)
        {
            return Entry(entity).State;
        }

        /// <summary>
        /// Desconecta (detach) una entidad del contexto.
        /// Útil cuando se quiere dejar de rastrear una entidad.
        /// </summary>
        /// <param name="entity">Entidad a desconectar</param>
        public void DetachEntity(object entity)
        {
            Entry(entity).State = EntityState.Detached;
        }
    }
}