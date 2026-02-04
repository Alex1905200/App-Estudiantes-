# 🔁 SINCRONIZACIÓN BIDIRECCIONAL - EduManage

Documento técnico que explica el proceso de sincronización entre PostgreSQL y MongoDB, incluyendo resolución de conflictos y auditoría.

---

## 📋 Tabla de Contenidos

1. [Introducción](#introducción)
2. [Estrategia de Sincronización](#estrategia-de-sincronización)
3. [Proceso PostgreSQL → MongoDB](#proceso-postgresql--mongodb)
4. [Proceso MongoDB → PostgreSQL](#proceso-mongodb--postgresql)
5. [Sincronización Bidireccional](#sincronización-bidireccional)
6. [Resolución de Conflictos](#resolución-de-conflictos)
7. [Auditoría y Logs](#auditoría-y-logs)
8. [Casos de Uso](#casos-de-uso)

---

## 1. Introducción

### ¿Qué es la Sincronización?

La sincronización es el proceso de mantener **consistentes** los datos entre dos bases de datos diferentes, asegurando que:

- ✅ Los cambios en una BD se reflejen en la otra
- ✅ Los conflictos se resuelvan automáticamente
- ✅ Se mantenga un registro de auditoría
- ✅ La integridad de los datos se preserve

### Objetivo del Sistema

Implementar **sincronización bidireccional** que permita:

```
PostgreSQL ←──────────────→ MongoDB
   (Origen)                 (Destino)
      │                         │
      └─────── Sincronizar ─────┘
              ↕
    Última actualización gana
```

---

## 2. Estrategia de Sincronización

### 2.1 Estrategia: "Última Actualización Gana"

Esta estrategia utiliza **timestamps** para determinar qué versión de los datos es más reciente.

```
┌─────────────────────────────────────────────────────────┐
│           ESTRATEGIA: Last Write Wins (LWW)             │
└─────────────────────────────────────────────────────────┘

Concepto:
├── Cada registro tiene un timestamp de actualización
├── Al sincronizar, se comparan los timestamps
└── La versión más reciente sobrescribe a la antigua

Ventajas:
├── ✅ Simple de implementar
├── ✅ Fácil de entender
├── ✅ Resolución automática
└── ✅ No requiere intervención manual

Desventajas:
├── ❌ Pueden perderse cambios simultáneos
├── ❌ No detecta ediciones concurrentes
└── ❌ No es ideal para alta concurrencia
```

### 2.2 Campos de Control

#### PostgreSQL

```sql
estudiantes
├── created_at  TIMESTAMP DEFAULT CURRENT_TIMESTAMP
└── updated_at  TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                          ON UPDATE CURRENT_TIMESTAMP
```

#### MongoDB

```javascript
{
  created_at: ISODate("2026-01-30T10:00:00Z"),
  ultima_actualizacion: ISODate("2026-01-30T15:30:00Z"),
  origen_actualizacion: "PostgreSQL" | "MongoDB"
}
```

### 2.3 Comparación de Timestamps

```
┌──────────────────────────────────────────────────────┐
│            LÓGICA DE COMPARACIÓN                     │
└──────────────────────────────────────────────────────┘

IF PostgreSQL.updated_at > MongoDB.ultima_actualizacion
   THEN PostgreSQL es más reciente
   → Sincronizar: PostgreSQL → MongoDB

ELSE IF MongoDB.ultima_actualizacion > PostgreSQL.updated_at
   THEN MongoDB es más reciente
   → Sincronizar: MongoDB → PostgreSQL

ELSE (timestamps iguales)
   THEN Datos ya sincronizados
   → No hacer nada
```

---

## 3. Proceso PostgreSQL → MongoDB

### 3.1 Diagrama de Flujo

```
┌─────────────────────────────────────────────────────────┐
│  INICIO: SyncPostgresToMongoAsync(estudianteId)         │
└─────────────────────────────────────────────────────────┘
                        │
                        ▼
┌─────────────────────────────────────────────────────────┐
│  PASO 1: Obtener estudiante de PostgreSQL               │
│                                                          │
│  var estudiante = await _postgresContext.Estudiantes    │
│      .Include(e => e.Matriculas)                         │
│      .FirstOrDefaultAsync(e => e.Id == estudianteId);    │
└─────────────────────────────────────────────────────────┘
                        │
                        ▼
                ┌───────┴───────┐
                │ ¿Existe?      │
                └───────┬───────┘
                        │
            NO          │          SÍ
             │          │           │
             ▼          │           ▼
    ┌──────────────┐   │   ┌──────────────────────────┐
    │ Retornar     │   │   │ PASO 2: Buscar en MongoDB│
    │ Error 404    │   │   │                          │
    └──────────────┘   │   │ var mongoDoc = await     │
                       │   │   _mongoContext          │
                       │   │   .EstudiantesDoc.Find() │
                       │   └──────────────────────────┘
                       │                │
                       │                ▼
                       │        ┌───────┴────────┐
                       │        │ ¿Existe en     │
                       │        │  MongoDB?      │
                       │        └───────┬────────┘
                       │                │
                       │    NO          │          SÍ
                       │     │          │           │
                       │     ▼          │           ▼
                       │ ┌────────┐    │   ┌─────────────────┐
                       │ │INSERTAR│    │   │ COMPARAR        │
                       │ │ NUEVO  │    │   │ TIMESTAMPS      │
                       │ └────────┘    │   └─────────────────┘
                       │     │         │           │
                       │     │         │           ▼
                       │     │         │   ┌───────┴────────┐
                       │     │         │   │PG.updated_at > │
                       │     │         │   │Mongo.ultima?   │
                       │     │         │   └───────┬────────┘
                       │     │         │           │
                       │     │         │   SÍ      │      NO
                       │     │         │    │      │       │
                       │     │         │    ▼      │       ▼
                       │     │         │ ┌──────┐ │  ┌─────────┐
                       │     │         │ │UPDATE│ │  │NO SYNC  │
                       │     │         │ └──────┘ │  │(Conflicto)
                       │     │         │    │     │  └─────────┘
                       └─────┼─────────┴────┘     │
                             │                    │
                             ▼                    ▼
┌─────────────────────────────────────────────────────────┐
│  PASO 3: Transformar PostgreSQL → MongoDB               │
│                                                          │
│  var mongoDoc = _transformationService                   │
│      .TransformPostgresToMongo(estudiante);              │
└─────────────────────────────────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────┐
│  PASO 4: Guardar en MongoDB                             │
│                                                          │
│  await _mongoContext.EstudiantesDoc                      │
│      .InsertOneAsync(mongoDoc)  // o ReplaceOneAsync    │
└─────────────────────────────────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────┐
│  PASO 5: Registrar en sync_logs                         │
│                                                          │
│  await RegistrarLogAsync(                                │
│      origen: "PostgreSQL",                               │
│      destino: "MongoDB",                                 │
│      estado: "Exitosa"                                   │
│  );                                                      │
└─────────────────────────────────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────┐
│  FIN: Retornar SyncResult                               │
│  {                                                       │
│    success: true,                                        │
│    message: "Estudiante sincronizado",                   │
│    processedCount: 1,                                    │
│    direction: "PostgreSQL→MongoDB"                       │
│  }                                                       │
└─────────────────────────────────────────────────────────┘
```

### 3.2 Código Completo

```csharp
public async Task<SyncResult> SyncPostgresToMongoAsync(int estudianteId)
{
    var stopwatch = Stopwatch.StartNew();

    try
    {
        // ══════════════════════════════════════════════════
        // PASO 1: OBTENER DE POSTGRESQL
        // ══════════════════════════════════════════════════
        var estudiante = await _postgresContext.Estudiantes
            .Include(e => e.Matriculas)  // JOIN con matrículas
            .FirstOrDefaultAsync(e => e.Id == estudianteId);

        if (estudiante == null)
        {
            return new SyncResult
            {
                Success = false,
                Message = $"Estudiante {estudianteId} no encontrado",
                Direction = "PostgreSQL→MongoDB"
            };
        }

        // ══════════════════════════════════════════════════
        // PASO 2: VERIFICAR EXISTENCIA EN MONGODB
        // ══════════════════════════════════════════════════
        var existenteEnMongo = await _mongoContext.EstudiantesDoc
            .Find(e => e.EstudianteId == estudianteId)
            .FirstOrDefaultAsync();

        // ══════════════════════════════════════════════════
        // PASO 3: DECIDIR ACCIÓN
        // ══════════════════════════════════════════════════
        if (existenteEnMongo != null)
        {
            // YA EXISTE - Comparar timestamps
            if (estudiante.UpdatedAt > existenteEnMongo.UltimaActualizacion)
            {
                // PostgreSQL más reciente → ACTUALIZAR
                var actualizado = _transformationService
                    .TransformPostgresToMongo(estudiante);

                actualizado.Id = existenteEnMongo.Id; // Mantener _id

                await _mongoContext.EstudiantesDoc.ReplaceOneAsync(
                    e => e.EstudianteId == estudianteId,
                    actualizado
                );

                await RegistrarLogAsync(
                    origen: "PostgreSQL",
                    destino: "MongoDB",
                    tipoOperacion: "Actualizar",
                    estado: "Exitosa",
                    mensaje: $"Actualizado: {estudiante.NombreCompleto}"
                );

                return new SyncResult
                {
                    Success = true,
                    Message = "Estudiante actualizado en MongoDB",
                    ProcessedCount = 1,
                    Direction = "PostgreSQL→MongoDB",
                    DurationMs = stopwatch.ElapsedMilliseconds
                };
            }
            else
            {
                // MongoDB más reciente → NO SINCRONIZAR
                return new SyncResult
                {
                    Success = false,
                    Message = "MongoDB tiene datos más recientes",
                    Direction = "PostgreSQL→MongoDB"
                };
            }
        }
        else
        {
            // NO EXISTE - INSERTAR
            var nuevo = _transformationService
                .TransformPostgresToMongo(estudiante);

            await _mongoContext.EstudiantesDoc.InsertOneAsync(nuevo);

            await RegistrarLogAsync(
                origen: "PostgreSQL",
                destino: "MongoDB",
                tipoOperacion: "Crear",
                estado: "Exitosa",
                mensaje: $"Creado: {estudiante.NombreCompleto}"
            );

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

        await RegistrarLogAsync(
            origen: "PostgreSQL",
            destino: "MongoDB",
            tipoOperacion: "Sincronización",
            estado: "Fallida",
            mensaje: ex.Message,
            errorDetalle: ex.ToString()
        );

        return new SyncResult
        {
            Success = false,
            Message = $"Error: {ex.Message}",
            ErrorDetail = ex.ToString(),
            FailedCount = 1
        };
    }
}
```

### 3.3 Ejemplo de Ejecución

**Escenario:** Actualizar estudiante en PostgreSQL y sincronizar

```bash
# 1. Actualizar en PostgreSQL
UPDATE estudiantes
SET semestre = '6to', updated_at = NOW()
WHERE id = 1;

# 2. Sincronizar a MongoDB
POST /api/sync/postgres-to-mongo/1

# 3. Resultado
{
  "success": true,
  "message": "Estudiante actualizado en MongoDB",
  "processedCount": 1,
  "direction": "PostgreSQL→MongoDB",
  "durationMs": 145
}
```

---

## 4. Proceso MongoDB → PostgreSQL

### 4.1 Diferencias Clave

```
┌──────────────────────────────────────────────────────┐
│    DIFERENCIAS: MongoDB → PostgreSQL                 │
└──────────────────────────────────────────────────────┘

Complejidad:
├── PostgreSQL → Mongo: Simple (JOIN → Embeber)
└── Mongo → PostgreSQL: Complejo (Separar → Relacionar)

Pasos Adicionales:
├── 1. Separar nombre_completo
├── 2. Crear/actualizar estudiante
├── 3. Sincronizar matrículas una por una
├──    a. Verificar si existe cada matrícula
├──    b. Actualizar o insertar
└──    c. Mantener relación FK
```

### 4.2 Código de Sincronización de Matrículas

```csharp
private async Task SincronizarMatriculasAsync(
    Estudiante estudiante,
    List<Matricula> nuevasMatriculas)
{
    foreach (var nuevaMatricula in nuevasMatriculas)
    {
        // Buscar si la matrícula ya existe
        var existente = estudiante.Matriculas
            .FirstOrDefault(m => m.Id == nuevaMatricula.Id);

        if (existente != null)
        {
            // ACTUALIZAR matrícula existente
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
            // AGREGAR nueva matrícula
            nuevaMatricula.EstudianteId = estudiante.Id; // ← FK
            estudiante.Matriculas.Add(nuevaMatricula);
        }
    }

    // EF Core detecta los cambios automáticamente
    // Se guardarán al hacer SaveChangesAsync()
}
```

---

## 5. Sincronización Bidireccional

### 5.1 Proceso de Decisión

```
┌─────────────────────────────────────────────────────────┐
│  SyncBidirectionalAsync(estudianteId)                   │
└─────────────────────────────────────────────────────────┘
                        │
                        ▼
┌─────────────────────────────────────────────────────────┐
│  PASO 1: Obtener de AMBAS bases de datos                │
│                                                          │
│  var pgEstudiante = await _postgresContext...            │
│  var mongoDoc = await _mongoContext...                   │
└─────────────────────────────────────────────────────────┘
                        │
                        ▼
┌─────────────────────────────────────────────────────────┐
│  PASO 2: Verificar existencia                           │
└─────────────────────────────────────────────────────────┘
                        │
        ┌───────────────┼───────────────┐
        │               │               │
        ▼               ▼               ▼
┌──────────────┐ ┌──────────────┐ ┌──────────────┐
│Solo en PG    │ │Solo en Mongo │ │En ambas      │
│              │ │              │ │              │
│Sync: PG→Mongo│ │Sync: Mongo→PG│ │Comparar      │
│              │ │              │ │timestamps    │
└──────────────┘ └──────────────┘ └──────┬───────┘
                                          │
                        ┌─────────────────┼─────────────────┐
                        │                 │                 │
                        ▼                 ▼                 ▼
                ┌──────────────┐  ┌──────────────┐  ┌──────────────┐
                │PG más reciente│ │Mongo más rec.│ │Iguales       │
                │              │  │              │  │              │
                │Sync: PG→Mongo│  │Sync: Mongo→PG│  │No sincronizar│
                └──────────────┘  └──────────────┘  └──────────────┘
```

### 5.2 Código Completo

```csharp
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

        // ══════════════════════════════════════════════════
        // CASO 1: Solo existe en PostgreSQL
        // ══════════════════════════════════════════════════
        if (estudiantePostgres != null && estudianteMongo == null)
        {
            return await SyncPostgresToMongoAsync(estudianteId);
        }

        // ══════════════════════════════════════════════════
        // CASO 2: Solo existe en MongoDB
        // ══════════════════════════════════════════════════
        if (estudiantePostgres == null && estudianteMongo != null)
        {
            if (estudianteMongo.Id != null)
            {
                return await SyncMongoToPostgresAsync(estudianteMongo.Id);
            }
        }

        // ══════════════════════════════════════════════════
        // CASO 3: Existe en ambos - Comparar timestamps
        // ══════════════════════════════════════════════════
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
                // Timestamps iguales
                stopwatch.Stop();

                return new SyncResult
                {
                    Success = true,
                    Message = "Datos ya sincronizados (timestamps iguales)",
                    Direction = "Bidireccional",
                    DurationMs = stopwatch.ElapsedMilliseconds
                };
            }
        }

        stopwatch.Stop();

        return new SyncResult
        {
            Success = false,
            Message = "Estudiante no encontrado en ninguna base de datos",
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
```

---

## 6. Resolución de Conflictos

### 6.1 Tipos de Conflictos

```
┌─────────────────────────────────────────────────────────┐
│              TIPOS DE CONFLICTOS                         │
└─────────────────────────────────────────────────────────┘

1. CONFLICTO DE ACTUALIZACIÓN:
   ├── Ambas DBs tienen el mismo registro
   ├── Ambas fueron actualizadas
   └── Timestamps diferentes

2. CONFLICTO DE INSERCIÓN:
   ├── Registro nuevo en ambas DBs
   ├── Mismo estudiante_id
   └── Ambos intentan crear

3. CONFLICTO DE ELIMINACIÓN:
   ├── Eliminado en una DB
   └── Actualizado en la otra
```

### 6.2 Estrategias de Resolución

#### Estrategia 1: Última Actualización Gana (Actual)

```
VENTAJAS:
├── ✅ Simple
├── ✅ Automática
├── ✅ Rápida
└── ✅ Sin intervención manual

DESVENTAJAS:
├── ❌ Pueden perderse cambios
├── ❌ No detecta ediciones simultáneas
└── ❌ No es ideal para alta concurrencia

CUÁNDO USAR:
└── Sistema con baja concurrencia de ediciones
```

#### Estrategia 2: Versioning (Alternativa)

```sql
-- Agregar campo de versión
ALTER TABLE estudiantes ADD COLUMN version INT DEFAULT 1;

-- Al actualizar
UPDATE estudiantes
SET nombre = 'Nuevo', version = version + 1
WHERE id = 1 AND version = 5;

-- Si version cambió, hubo conflicto
```

#### Estrategia 3: Merge Manual (Alternativa)

```
Al detectar conflicto:
├── 1. Guardar ambas versiones
├── 2. Notificar al usuario
├── 3. Permitir selección manual
└── 4. Aplicar la versión elegida
```

### 6.3 Ejemplo de Conflicto

**Escenario:**

```
T0: Estudiante sincronizado en ambas DBs
    PostgreSQL.updated_at = 2026-01-30 10:00:00
    MongoDB.ultima_actualizacion = 2026-01-30 10:00:00

T1: Usuario A actualiza en PostgreSQL
    UPDATE estudiantes SET semestre = '6to'
    PostgreSQL.updated_at = 2026-01-30 11:00:00

T2: Usuario B actualiza en MongoDB (sin sincronizar)
    db.estudiantes_doc.updateOne(
        {estudiante_id: 1},
        {$set: {semestre: '7mo'}}
    )
    MongoDB.ultima_actualizacion = 2026-01-30 11:30:00

T3: Sincronización bidireccional
    RESULTADO: MongoDB gana (timestamp más reciente)
    PostgreSQL.semestre = '7mo' (sobrescrito)

    PÉRDIDA: El cambio a '6to' se perdió
```

**Solución Mejorada:**

```
1. Usar campos de versión
2. Implementar logs de cambios
3. Permitir merge manual en conflictos
```

---

## 7. Auditoría y Logs

### 7.1 Estructura de SyncLog

```javascript
{
  _id: ObjectId("..."),

  // Información de la sincronización
  origen: "PostgreSQL" | "MongoDB",
  destino: "MongoDB" | "PostgreSQL",
  tipo_operacion: "Crear" | "Actualizar" | "Eliminar",

  // Entidad sincronizada
  entidad: "Estudiante",
  entidad_id: "1",

  // Resultado
  estado: "Exitosa" | "Fallida" | "Parcial",
  mensaje: "Estudiante actualizado correctamente",
  error_detalle: null,

  // Estadísticas
  registros_procesados: 1,
  registros_fallidos: 0,
  duracion_ms: 245,

  // Metadatos
  fecha_sync: ISODate("2026-01-30T15:45:00Z"),
  iniciado_por: "Sistema" | "Usuario",
  ip_origen: "192.168.1.100"
}
```

### 7.2 Registrar Logs

```csharp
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
```

### 7.3 Consultar Logs

```csharp
// Obtener logs recientes
var logs = await _mongoContext.SyncLogs
    .Find(_ => true)
    .SortByDescending(l => l.FechaSync)
    .Limit(50)
    .ToListAsync();

// Filtrar por estado
var fallidos = await _mongoContext.SyncLogs
    .Find(l => l.Estado == "Fallida")
    .ToListAsync();

// Filtrar por estudiante
var logsEstudiante = await _mongoContext.SyncLogs
    .Find(l => l.EntidadId == "1")
    .ToListAsync();
```

---

## 8. Casos de Uso

### Caso 1: Sincronización Inicial

```
Escenario:
└── PostgreSQL tiene 100 estudiantes
└── MongoDB está vacío

Solución:
└── POST /api/sync/postgres-to-mongo/all

Resultado:
└── 100 estudiantes insertados en MongoDB
└── Tiempo: ~5 segundos
```

### Caso 2: Actualización Diaria

```
Escenario:
└── Sincronizar todos los cambios del día

Solución:
└── Cronjob que ejecuta sincronización bidireccional

Código:
// En Program.cs o un servicio background
services.AddHostedService<SyncBackgroundService>();

// SyncBackgroundService.cs
protected override async Task ExecuteAsync(CancellationToken stoppingToken)
{
    while (!stoppingToken.IsCancellationRequested)
    {
        // Sincronizar todos
        await _syncService.SyncAllPostgresToMongoAsync();
        await _syncService.SyncAllMongoToPostgresAsync();

        // Esperar 24 horas
        await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
    }
}
```

### Caso 3: Sincronización en Tiempo Real

```
Escenario:
└── Usuario actualiza en frontend
└── Se debe sincronizar inmediatamente

Solución:
// En el Controller
[HttpPut("estudiantes/{id}")]
public async Task<IActionResult> UpdateEstudiante(int id, [FromBody] EstudianteDto dto)
{
    // 1. Actualizar en PostgreSQL
    await _estudiantesRepository.UpdateAsync(id, dto);

    // 2. Sincronizar a MongoDB
    await _syncService.SyncPostgresToMongoAsync(id);

    return Ok();
}
```

---

## 📊 Resumen

```
┌─────────────────────────────────────────────────────────┐
│              RESUMEN DE SINCRONIZACIÓN                   │
└─────────────────────────────────────────────────────────┘

Estrategia:
└── Última actualización gana (timestamp-based)

Direcciones:
├── PostgreSQL → MongoDB (normalizado → desnormalizado)
├── MongoDB → PostgreSQL (desnormalizado → normalizado)
└── Bidireccional (compara timestamps)

Auditoría:
└── Todos los cambios se registran en sync_logs

Conflictos:
└── Resolución automática basada en timestamps

Rendimiento:
├── Sincronización individual: ~200ms
└── Sincronización masiva (100 registros): ~5s
```

---

**Autor:** Alexander Montero
**Fecha:** Enero 2026  
**Versión:** 1.0
