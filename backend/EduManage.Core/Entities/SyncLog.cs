using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace EduManage.Core.Entities
{
    /// <summary>
    /// Documento de MongoDB que registra cada operación de sincronización.
    /// Permite rastrear y auditar todas las sincronizaciones entre PostgreSQL y MongoDB.
    /// 
    /// PROPÓSITO:
    /// - Auditoría: Saber cuándo y cómo se sincronizaron los datos
    /// - Debugging: Investigar problemas de sincronización
    /// - Historial: Mantener un registro completo de cambios
    /// - Monitoreo: Ver el estado de las sincronizaciones
    /// </summary>
    public class SyncLog
    {
        // =====================================================
        // IDENTIFICADOR
        // =====================================================

        /// <summary>
        /// ID único del log en MongoDB.
        /// Generado automáticamente por MongoDB.
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        // =====================================================
        // INFORMACIÓN DE LA SINCRONIZACIÓN
        // =====================================================

        /// <summary>
        /// Base de datos de origen de la sincronización.
        /// Valores: "PostgreSQL" o "MongoDB"
        /// 
        /// Ejemplo:
        /// - "PostgreSQL" → Los datos se leyeron de PostgreSQL
        /// - "MongoDB" → Los datos se leyeron de MongoDB
        /// </summary>
        [BsonElement("origen")]
        public string Origen { get; set; } = string.Empty;

        /// <summary>
        /// Base de datos de destino de la sincronización.
        /// Valores: "PostgreSQL" o "MongoDB"
        /// 
        /// Ejemplo:
        /// - "MongoDB" → Los datos se escribieron en MongoDB
        /// - "PostgreSQL" → Los datos se escribieron en PostgreSQL
        /// </summary>
        [BsonElement("destino")]
        public string Destino { get; set; } = string.Empty;

        /// <summary>
        /// Tipo de operación realizada.
        /// Valores: "Crear", "Actualizar", "Eliminar", "Sincronización Completa"
        /// 
        /// Permite filtrar logs por tipo de operación.
        /// </summary>
        [BsonElement("tipo_operacion")]
        public string TipoOperacion { get; set; } = string.Empty;

        /// <summary>
        /// Entidad que fue sincronizada.
        /// Valores: "Estudiante", "Matricula", "EstudianteDoc"
        /// 
        /// Permite saber qué tipo de datos se sincronizó.
        /// </summary>
        [BsonElement("entidad")]
        public string Entidad { get; set; } = string.Empty;

        /// <summary>
        /// ID de la entidad que fue sincronizada.
        /// Puede ser el ID de PostgreSQL o el ObjectId de MongoDB.
        /// </summary>
        [BsonElement("entidad_id")]
        public string EntidadId { get; set; } = string.Empty;

        // =====================================================
        // RESULTADO DE LA SINCRONIZACIÓN
        // =====================================================

        /// <summary>
        /// Estado de la sincronización.
        /// Valores: "Exitosa", "Fallida", "Parcial"
        /// 
        /// - "Exitosa": Todo se sincronizó correctamente
        /// - "Fallida": Hubo un error y no se sincronizó nada
        /// - "Parcial": Se sincronizó solo parte de los datos
        /// </summary>
        [BsonElement("estado")]
        public string Estado { get; set; } = "Exitosa";

        /// <summary>
        /// Mensaje descriptivo del resultado.
        /// Ejemplos:
        /// - "Estudiante sincronizado correctamente con 3 matrículas"
        /// - "Error: No se encontró el estudiante en PostgreSQL"
        /// - "Sincronización completa: 15 estudiantes actualizados"
        /// </summary>
        [BsonElement("mensaje")]
        public string Mensaje { get; set; } = string.Empty;

        /// <summary>
        /// Detalles del error si la sincronización falló.
        /// Incluye stack trace o información técnica del error.
        /// Se guarda solo si Estado = "Fallida"
        /// </summary>
        [BsonElement("error_detalle")]
        public string? ErrorDetalle { get; set; }

        // =====================================================
        // ESTADÍSTICAS
        // =====================================================

        /// <summary>
        /// Número de registros procesados exitosamente.
        /// Útil para sincronizaciones masivas.
        /// </summary>
        [BsonElement("registros_procesados")]
        public int RegistrosProcesados { get; set; } = 0;

        /// <summary>
        /// Número de registros que fallaron.
        /// Útil para sincronizaciones masivas.
        /// </summary>
        [BsonElement("registros_fallidos")]
        public int RegistrosFallidos { get; set; } = 0;

        /// <summary>
        /// Tiempo que tomó la sincronización en milisegundos.
        /// Permite monitorear el rendimiento.
        /// </summary>
        [BsonElement("duracion_ms")]
        public long DuracionMs { get; set; } = 0;

        // =====================================================
        // METADATOS
        // =====================================================

        /// <summary>
        /// Fecha y hora en que se realizó la sincronización.
        /// Se guarda en UTC para consistencia global.
        /// </summary>
        [BsonElement("fecha_sync")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime FechaSync { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Usuario o sistema que inició la sincronización.
        /// Ejemplo: "Sistema", "Admin", "API"
        /// </summary>
        [BsonElement("iniciado_por")]
        public string IniciadoPor { get; set; } = "Sistema";

        /// <summary>
        /// Dirección IP desde donde se inició la sincronización.
        /// Útil para auditoría de seguridad.
        /// </summary>
        [BsonElement("ip_origen")]
        public string? IpOrigen { get; set; }

        // =====================================================
        // MÉTODOS DE UTILIDAD
        // =====================================================

        /// <summary>
        /// Crea un log de sincronización exitosa.
        /// </summary>
        public static SyncLog CrearExitoso(string origen, string destino, string entidad, string entidadId, string mensaje)
        {
            return new SyncLog
            {
                Origen = origen,
                Destino = destino,
                Entidad = entidad,
                EntidadId = entidadId,
                Estado = "Exitosa",
                Mensaje = mensaje,
                TipoOperacion = "Sincronización",
                FechaSync = DateTime.UtcNow
            };
        }

        /// <summary>
        /// Crea un log de sincronización fallida.
        /// </summary>
        public static SyncLog CrearFallido(string origen, string destino, string entidad, string entidadId, string mensaje, string errorDetalle)
        {
            return new SyncLog
            {
                Origen = origen,
                Destino = destino,
                Entidad = entidad,
                EntidadId = entidadId,
                Estado = "Fallida",
                Mensaje = mensaje,
                ErrorDetalle = errorDetalle,
                TipoOperacion = "Sincronización",
                FechaSync = DateTime.UtcNow
            };
        }
    }
}