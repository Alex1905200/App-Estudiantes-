# 🧪 PLAN DE PRUEBAS - EduManage

Documento que describe los casos de prueba para verificar el correcto funcionamiento del sistema de integración PostgreSQL + MongoDB.

---

## 📋 Tabla de Contenidos

1. [Introducción](#introducción)
2. [Tipos de Pruebas](#tipos-de-pruebas)
3. [Pruebas de Conexión](#pruebas-de-conexión)
4. [Pruebas de Transformación](#pruebas-de-transformación)
5. [Pruebas de Sincronización](#pruebas-de-sincronización)
6. [Pruebas de Resolución de Conflictos](#pruebas-de-resolución-de-conflictos)
7. [Pruebas de API](#pruebas-de-api)
8. [Pruebas de Rendimiento](#pruebas-de-rendimiento)
9. [Matriz de Pruebas](#matriz-de-pruebas)

---

## 1. Introducción

### 1.1 Objetivo

Verificar que el sistema cumple con todos los requisitos funcionales y no funcionales, especialmente:

- ✅ Transformación correcta entre paradigmas
- ✅ Sincronización bidireccional sin pérdida de datos
- ✅ Resolución adecuada de conflictos
- ✅ Auditoría completa de operaciones
- ✅ Rendimiento aceptable

### 1.2 Alcance

```
Componentes a Probar:
├── Bases de Datos (PostgreSQL y MongoDB)
├── Servicios de Transformación
├── Servicios de Sincronización
├── API REST (Controllers)
├── Logs de Auditoría
└── Integridad de Datos
```

### 1.3 Herramientas

- **Swagger UI** - Pruebas interactivas de API
- **Postman** - Automatización de pruebas
- **psql** - Cliente PostgreSQL
- **mongosh** - Cliente MongoDB
- **curl** - Pruebas desde terminal

---

## 2. Tipos de Pruebas

### 2.1 Clasificación

```
┌─────────────────────────────────────────────────────┐
│              TIPOS DE PRUEBAS                        │
└─────────────────────────────────────────────────────┘

1. Pruebas Funcionales:
   ├── Conexión a bases de datos
   ├── Transformación de datos
   ├── Sincronización
   └── CRUD de estudiantes

2. Pruebas de Integración:
   ├── PostgreSQL ↔ MongoDB
   ├── API ↔ Bases de datos
   └── Flujos completos

3. Pruebas de Validación:
   ├── Integridad de datos
   ├── Constraints y validaciones
   └── Resolución de conflictos

4. Pruebas de Rendimiento:
   ├── Tiempo de sincronización
   ├── Carga masiva
   └── Consultas concurrentes
```

---

## 3. Pruebas de Conexión

### 3.1 PC-01: Verificar Conexión PostgreSQL

**Objetivo:** Validar que el sistema puede conectarse a PostgreSQL.

**Prerrequisitos:**

- PostgreSQL instalado y corriendo
- Base de datos `edumanage_db` creada

**Pasos:**

```bash
# 1. Ejecutar health check
curl http://localhost:5000/health/postgresql
```

**Resultado Esperado:**

```json
{
  "status": "healthy",
  "database": "PostgreSQL",
  "message": "Conexión exitosa a la base de datos",
  "timestamp": "2026-01-30T15:30:00Z"
}
```

**Criterio de Aceptación:**

- ✅ Status code: 200 OK
- ✅ status: "healthy"
- ✅ Sin errores en consola

---

### 3.2 PC-02: Verificar Conexión MongoDB

**Objetivo:** Validar que el sistema puede conectarse a MongoDB.

**Prerrequisitos:**

- MongoDB instalado y corriendo
- Base de datos `edumanage_mongo` creada

**Pasos:**

```bash
# 1. Ejecutar health check
curl http://localhost:5000/health/mongodb
```

**Resultado Esperado:**

```json
{
  "status": "healthy",
  "database": "MongoDB",
  "message": "Conexión exitosa a la base de datos",
  "timestamp": "2026-01-30T15:30:00Z"
}
```

**Criterio de Aceptación:**

- ✅ Status code: 200 OK
- ✅ status: "healthy"
- ✅ Sin errores en consola

---

### 3.3 PC-03: Verificar Datos de Prueba en PostgreSQL

**Objetivo:** Confirmar que los datos de prueba fueron cargados correctamente.

**Pasos:**

```sql
-- Conectarse a PostgreSQL
psql -U postgres -d edumanage_db

-- Contar estudiantes
SELECT COUNT(*) FROM estudiantes;

-- Contar matrículas
SELECT COUNT(*) FROM matriculas;

-- Verificar relaciones
SELECT e.id, e.nombre, e.apellido, COUNT(m.id) as total_matriculas
FROM estudiantes e
LEFT JOIN matriculas m ON m.estudiante_id = e.id
GROUP BY e.id, e.nombre, e.apellido;
```

**Resultado Esperado:**

```
count
-------
7

count
-------
15

id | nombre  | apellido | total_matriculas
----+---------+----------+------------------
1  | Juan    | Pérez    | 3
2  | María   | García   | 2
...
```

**Criterio de Aceptación:**

- ✅ 7 estudiantes en total
- ✅ 15 matrículas en total
- ✅ Todas las matrículas tienen estudiante_id válido
- ✅ Constraints funcionando (cedula y email únicos)

---

## 4. Pruebas de Transformación

### 4.1 PT-01: Transformación PostgreSQL → MongoDB

**Objetivo:** Verificar que la transformación relacional → documental es correcta.

**Prerrequisitos:**

- Estudiante con ID=1 existe en PostgreSQL
- MongoDB vacío o sin el estudiante

**Pasos:**

```bash
# 1. Ver datos en PostgreSQL
curl http://localhost:5000/api/estudiantes/postgres/1

# 2. Sincronizar a MongoDB
curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/1

# 3. Ver resultado en MongoDB
curl http://localhost:5000/api/estudiantes/mongodb/by-estudiante/1
```

**Resultado Esperado:**

```json
{
  "mongoId": "...",
  "estudianteId": 1,
  "nombreCompleto": "Juan Pérez", // ← Concatenado
  "cedula": "1234567890",
  "email": "juan.perez@universidad.edu",
  "carrera": "Ingeniería en Sistemas",
  "semestre": "5to",
  "totalMatriculas": 3,
  "matriculas": [
    // ← Array embebido
    {
      "matriculaId": 1,
      "curso": "Matemáticas Avanzadas",
      "creditos": 4
    }
    // ... más matrículas
  ]
}
```

**Criterio de Aceptación:**

- ✅ nombre + apellido → nombre_completo
- ✅ Matrículas embebidas en array
- ✅ Todos los campos mapeados correctamente
- ✅ Timestamps correctos (ultima_actualizacion)
- ✅ origen_actualizacion = "PostgreSQL"

---

### 4.2 PT-02: Transformación MongoDB → PostgreSQL

**Objetivo:** Verificar que la transformación documental → relacional es correcta.

**Prerrequisitos:**

- Documento existe en MongoDB
- PostgreSQL sin ese estudiante (o con datos antiguos)

**Pasos:**

```bash
# 1. Insertar documento manualmente en MongoDB
mongosh

use edumanage_mongo
db.estudiantes_doc.insertOne({
  estudiante_id: 100,
  nombre_completo: "Ana Martínez",
  cedula: "9999999999",
  email: "ana.martinez@mail.com",
  carrera: "Medicina",
  semestre: "3er",
  estado: "Activo",
  matriculas: [
    {
      matricula_id: 200,
      curso: "Anatomía",
      creditos: 5
    }
  ],
  ultima_actualizacion: new Date(),
  origen_actualizacion: "Manual"
})

# 2. Obtener el ObjectId del documento
db.estudiantes_doc.findOne({estudiante_id: 100})

# 3. Sincronizar a PostgreSQL (usar el _id obtenido)
curl -X POST http://localhost:5000/api/sync/mongo-to-postgres/<OBJECT_ID>

# 4. Verificar en PostgreSQL
curl http://localhost:5000/api/estudiantes/postgres/100
```

**Resultado Esperado:**

```json
{
  "estudiante": {
    "id": 100,
    "nombreCompleto": "Ana Martínez",
    "nombre": "Ana", // ← Separado
    "apellido": "Martínez", // ← Separado
    "cedula": "9999999999",
    "email": "ana.martinez@mail.com",
    "totalMatriculas": 1,
    "matriculas": [
      // ← Registros separados
      {
        "id": 200,
        "estudianteId": 100, // ← FK
        "curso": "Anatomía",
        "creditos": 5
      }
    ]
  }
}
```

**Criterio de Aceptación:**

- ✅ nombre_completo → nombre + apellido
- ✅ Array embebido → registros en tabla matriculas
- ✅ FK (estudiante_id) establecida correctamente
- ✅ Todos los campos mapeados
- ✅ Sin pérdida de información

---

### 4.3 PT-03: Transformación Bidireccional Conserva Datos

**Objetivo:** Verificar que transformar de ida y vuelta no pierde información.

**Pasos:**

```bash
# 1. Obtener datos originales
curl http://localhost:5000/api/estudiantes/postgres/1 > original.json

# 2. Sincronizar PG → Mongo
curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/1

# 3. Eliminar de PostgreSQL (simulación)
psql -U postgres -d edumanage_db -c "DELETE FROM estudiantes WHERE id = 1"

# 4. Sincronizar Mongo → PG
curl -X POST http://localhost:5000/api/sync/mongo-to-postgres/<MONGO_ID>

# 5. Comparar datos finales
curl http://localhost:5000/api/estudiantes/postgres/1 > final.json

# 6. Comparar archivos
diff original.json final.json
```

**Resultado Esperado:**

- Los datos deben ser idénticos (excepto timestamps)

**Criterio de Aceptación:**

- ✅ Mismo número de matrículas
- ✅ Mismos valores en todos los campos
- ✅ Sin pérdida de información

---

## 5. Pruebas de Sincronización

### 5.1 PS-01: Sincronización Individual (PG → Mongo)

**Objetivo:** Sincronizar un estudiante específico.

**Pasos:**

```bash
# 1. Sincronizar estudiante ID=1
curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/1

# 2. Verificar resultado
curl http://localhost:5000/api/estudiantes/compare/1
```

**Resultado Esperado:**

```json
{
  "success": true,
  "message": "Estudiante insertado en MongoDB",
  "processedCount": 1,
  "failedCount": 0,
  "direction": "PostgreSQL→MongoDB",
  "durationMs": 150
}
```

**Criterio de Aceptación:**

- ✅ success: true
- ✅ processedCount: 1
- ✅ Tiempo < 500ms
- ✅ Log registrado en sync_logs

---

### 5.2 PS-02: Sincronización Masiva (PG → Mongo)

**Objetivo:** Sincronizar todos los estudiantes.

**Pasos:**

```bash
# 1. Limpiar MongoDB (opcional)
mongosh
use edumanage_mongo
db.estudiantes_doc.deleteMany({})

# 2. Sincronizar todos
curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/all

# 3. Verificar cantidad
curl http://localhost:5000/api/estudiantes/mongodb
```

**Resultado Esperado:**

```json
{
  "success": true,
  "message": "Sincronización completa: 7 exitosos, 0 fallidos",
  "processedCount": 7,
  "failedCount": 0,
  "direction": "PostgreSQL→MongoDB",
  "durationMs": 1500
}
```

**Criterio de Aceptación:**

- ✅ 7 estudiantes sincronizados
- ✅ 0 fallos
- ✅ Tiempo < 5000ms
- ✅ 7 logs en sync_logs

---

### 5.3 PS-03: Sincronización Bidireccional

**Objetivo:** Verificar que la sincronización bidireccional funciona correctamente.

**Escenario 1: PostgreSQL más reciente**

```bash
# 1. Sincronizar inicialmente
curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/1

# 2. Esperar 2 segundos
sleep 2

# 3. Actualizar en PostgreSQL
psql -U postgres -d edumanage_db -c "UPDATE estudiantes SET semestre = '6to' WHERE id = 1"

# 4. Sincronización bidireccional
curl -X POST http://localhost:5000/api/sync/bidirectional/1

# 5. Verificar que MongoDB se actualizó
curl http://localhost:5000/api/estudiantes/mongodb/by-estudiante/1 | grep "6to"
```

**Resultado Esperado:**

- MongoDB debe tener semestre = "6to"
- Direction: "PostgreSQL→MongoDB"

**Escenario 2: MongoDB más reciente**

```bash
# 1. Actualizar en MongoDB
mongosh
use edumanage_mongo
db.estudiantes_doc.updateOne(
  {estudiante_id: 1},
  {$set: {semestre: "7mo", ultima_actualizacion: new Date()}}
)

# 2. Sincronización bidireccional
curl -X POST http://localhost:5000/api/sync/bidirectional/1

# 3. Verificar que PostgreSQL se actualizó
curl http://localhost:5000/api/estudiantes/postgres/1 | grep "7mo"
```

**Resultado Esperado:**

- PostgreSQL debe tener semestre = "7mo"
- Direction: "MongoDB→PostgreSQL"

**Criterio de Aceptación:**

- ✅ Timestamps comparados correctamente
- ✅ Dirección correcta elegida
- ✅ Datos sincronizados sin pérdida

---

### 5.4 PS-04: Sincronización con Estudiante Inexistente

**Objetivo:** Verificar manejo de errores.

**Pasos:**

```bash
# Intentar sincronizar estudiante que no existe
curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/9999
```

**Resultado Esperado:**

```json
{
  "success": false,
  "message": "Estudiante con ID 9999 no encontrado en PostgreSQL",
  "direction": "PostgreSQL→MongoDB"
}
```

**Criterio de Aceptación:**

- ✅ success: false
- ✅ Mensaje de error claro
- ✅ Status code: 400 Bad Request
- ✅ No crashea la aplicación

---

## 6. Pruebas de Resolución de Conflictos

### 6.1 PRC-01: Conflicto - PostgreSQL Gana

**Objetivo:** Verificar que cuando PostgreSQL es más reciente, gana el conflicto.

**Pasos:**

```bash
# 1. Sincronizar estado inicial
curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/1

# 2. Registrar timestamp de MongoDB
MONGO_TIME=$(curl http://localhost:5000/api/estudiantes/mongodb/by-estudiante/1 | jq -r '.ultimaActualizacion')

# 3. Esperar 3 segundos
sleep 3

# 4. Actualizar PostgreSQL
psql -U postgres -d edumanage_db -c "UPDATE estudiantes SET estado = 'Inactivo' WHERE id = 1"

# 5. Intentar sincronizar de nuevo
curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/1

# 6. Verificar que MongoDB se actualizó
curl http://localhost:5000/api/estudiantes/mongodb/by-estudiante/1
```

**Resultado Esperado:**

- MongoDB debe tener estado = "Inactivo"
- ultima_actualizacion > MONGO_TIME anterior
- origen_actualizacion = "PostgreSQL"

**Criterio de Aceptación:**

- ✅ PostgreSQL sobrescribió MongoDB
- ✅ Timestamp actualizado
- ✅ Sin pérdida de otros datos

---

### 6.2 PRC-02: Conflicto - MongoDB Gana

**Objetivo:** Verificar que cuando MongoDB es más reciente, gana el conflicto.

**Pasos:**

```bash
# 1. Estado inicial sincronizado
curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/1

# 2. Esperar 3 segundos
sleep 3

# 3. Actualizar MongoDB
mongosh
use edumanage_mongo
db.estudiantes_doc.updateOne(
  {estudiante_id: 1},
  {
    $set: {
      estado: "Graduado",
      ultima_actualizacion: new Date()
    }
  }
)

# 4. Intentar sincronizar de PostgreSQL a MongoDB (no debe cambiar)
curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/1

# 5. Verificar que MongoDB NO cambió
curl http://localhost:5000/api/estudiantes/mongodb/by-estudiante/1 | grep "Graduado"
```

**Resultado Esperado:**

```json
{
  "success": false,
  "message": "MongoDB tiene datos más recientes. No se sincronizó.",
  "direction": "PostgreSQL→MongoDB"
}
```

**Criterio de Aceptación:**

- ✅ MongoDB mantiene "Graduado"
- ✅ success: false
- ✅ No se sobrescribió

---

### 6.3 PRC-03: Sin Conflicto - Timestamps Iguales

**Objetivo:** Verificar comportamiento cuando timestamps son idénticos.

**Pasos:**

```bash
# 1. Sincronizar
curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/1

# 2. Inmediatamente intentar sincronizar de nuevo
curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/1
```

**Resultado Esperado:**

```json
{
  "success": false,
  "message": "MongoDB tiene datos más recientes. No se sincronizó.",
  "direction": "PostgreSQL→MongoDB"
}
```

O podría ser un mensaje de "Ya sincronizado".

**Criterio de Aceptación:**

- ✅ No hay cambios innecesarios
- ✅ Respuesta apropiada

---

## 7. Pruebas de API

### 7.1 PAPI-01: Listar Estudiantes de PostgreSQL

**Endpoint:** `GET /api/estudiantes/postgres`

**Pasos:**

```bash
curl http://localhost:5000/api/estudiantes/postgres
```

**Resultado Esperado:**

```json
{
  "database": "PostgreSQL",
  "total": 7,
  "estudiantes": [
    {
      "id": 1,
      "nombreCompleto": "Juan Pérez",
      "cedula": "1234567890",
      "totalMatriculas": 3,
      "matriculas": [...]
    },
    // ... más estudiantes
  ]
}
```

**Criterio de Aceptación:**

- ✅ Status code: 200 OK
- ✅ total: 7
- ✅ Array de estudiantes con matrículas

---

### 7.2 PAPI-02: Comparar Estudiante Entre DBs

**Endpoint:** `GET /api/estudiantes/compare/{id}`

**Pasos:**

```bash
# 1. Sincronizar primero
curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/1

# 2. Comparar
curl http://localhost:5000/api/estudiantes/compare/1
```

**Resultado Esperado:**

```json
{
  "estudianteId": 1,
  "existeEnPostgres": true,
  "existeEnMongo": true,
  "postgresql": {
    "nombreCompleto": "Juan Pérez",
    "email": "juan.perez@universidad.edu",
    "totalMatriculas": 3,
    "updatedAt": "2026-01-30T15:30:00Z"
  },
  "mongodb": {
    "nombreCompleto": "Juan Pérez",
    "email": "juan.perez@universidad.edu",
    "totalMatriculas": 3,
    "ultimaActualizacion": "2026-01-30T15:30:00Z",
    "origenActualizacion": "PostgreSQL"
  },
  "sincronizado": true,
  "necesitaSincronizacion": false
}
```

**Criterio de Aceptación:**

- ✅ Ambos existen
- ✅ Datos coinciden
- ✅ sincronizado: true

---

### 7.3 PAPI-03: Obtener Logs de Sincronización

**Endpoint:** `GET /api/sync/logs`

**Pasos:**

```bash
# 1. Realizar varias sincronizaciones
curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/1
curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/2
curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/3

# 2. Obtener logs
curl http://localhost:5000/api/sync/logs?limit=10
```

**Resultado Esperado:**

```json
{
  "total": 3,
  "logs": [
    {
      "origen": "PostgreSQL",
      "destino": "MongoDB",
      "entidad": "Estudiante",
      "entidadId": "3",
      "estado": "Exitosa",
      "mensaje": "Estudiante insertado en MongoDB",
      "fechaSync": "2026-01-30T15:35:00Z",
      "duracionMs": 145
    }
    // ... más logs
  ]
}
```

**Criterio de Aceptación:**

- ✅ Logs ordenados por fecha (más recientes primero)
- ✅ Información completa
- ✅ Duración registrada

---

### 7.4 PAPI-04: Obtener Estadísticas

**Endpoint:** `GET /api/estudiantes/stats`

**Pasos:**

```bash
# Después de sincronizar todos
curl http://localhost:5000/api/estudiantes/stats
```

**Resultado Esperado:**

```json
{
  "postgresql": {
    "totalEstudiantes": 7,
    "estudiantesActivos": 6,
    "estudiantesInactivos": 1,
    "totalMatriculas": 15,
    "promedioMatriculasPorEstudiante": 2.14
  },
  "mongodb": {
    "totalDocumentos": 7,
    "documentosActivos": 6,
    "documentosInactivos": 1
  },
  "diferencias": {
    "diferenciaTotal": 0,
    "sincronizado": true
  }
}
```

**Criterio de Aceptación:**

- ✅ Números correctos
- ✅ Cálculos precisos
- ✅ sincronizado: true

---

## 8. Pruebas de Rendimiento

### 8.1 PREN-01: Tiempo de Sincronización Individual

**Objetivo:** Medir el tiempo de sincronización de un estudiante.

**Pasos:**

```bash
# Medir tiempo
time curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/1
```

**Resultado Esperado:**

- Tiempo < 500ms

**Criterio de Aceptación:**

- ✅ Completado en menos de 500ms
- ✅ durationMs en respuesta < 500

---

### 8.2 PREN-02: Tiempo de Sincronización Masiva

**Objetivo:** Medir el tiempo de sincronización de todos los estudiantes.

**Pasos:**

```bash
# Limpiar MongoDB
mongosh
use edumanage_mongo
db.estudiantes_doc.deleteMany({})

# Medir tiempo
time curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/all
```

**Resultado Esperado:**

- 7 estudiantes en < 5 segundos

**Criterio de Aceptación:**

- ✅ Completado en menos de 5 segundos
- ✅ Sin errores
- ✅ Todos los registros sincronizados

---

### 8.3 PREN-03: Carga Concurrente

**Objetivo:** Verificar comportamiento con múltiples requests simultáneos.

**Pasos:**

```bash
# Ejecutar 10 sincronizaciones en paralelo
for i in {1..10}; do
  curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/1 &
done
wait
```

**Resultado Esperado:**

- Todas las requests completadas
- Sin errores de concurrencia

**Criterio de Aceptación:**

- ✅ 10 responses exitosos
- ✅ Sin deadlocks
- ✅ Sin corruption de datos

---

## 9. Matriz de Pruebas

### 9.1 Resumen de Casos de Prueba

| ID      | Categoría      | Nombre               | Prioridad | Estado |
| ------- | -------------- | -------------------- | --------- | ------ |
| PC-01   | Conexión       | Verificar PostgreSQL | Alta      | ⬜     |
| PC-02   | Conexión       | Verificar MongoDB    | Alta      | ⬜     |
| PC-03   | Conexión       | Datos de Prueba      | Alta      | ⬜     |
| PT-01   | Transformación | PG → Mongo           | Alta      | ⬜     |
| PT-02   | Transformación | Mongo → PG           | Alta      | ⬜     |
| PT-03   | Transformación | Bidireccional        | Media     | ⬜     |
| PS-01   | Sincronización | Individual           | Alta      | ⬜     |
| PS-02   | Sincronización | Masiva               | Alta      | ⬜     |
| PS-03   | Sincronización | Bidireccional        | Alta      | ⬜     |
| PS-04   | Sincronización | Inexistente          | Media     | ⬜     |
| PRC-01  | Conflictos     | PG Gana              | Alta      | ⬜     |
| PRC-02  | Conflictos     | Mongo Gana           | Alta      | ⬜     |
| PRC-03  | Conflictos     | Sin Conflicto        | Baja      | ⬜     |
| PAPI-01 | API            | Listar Estudiantes   | Media     | ⬜     |
| PAPI-02 | API            | Comparar             | Media     | ⬜     |
| PAPI-03 | API            | Logs                 | Media     | ⬜     |
| PAPI-04 | API            | Estadísticas         | Baja      | ⬜     |
| PREN-01 | Rendimiento    | Individual           | Media     | ⬜     |
| PREN-02 | Rendimiento    | Masiva               | Media     | ⬜     |
| PREN-03 | Rendimiento    | Concurrente          | Baja      | ⬜     |

### 9.2 Plantilla de Reporte

```markdown
## Reporte de Prueba

**Caso:** [ID - Nombre]
**Fecha:** [Fecha de ejecución]
**Ejecutor:** [Nombre]

### Resultado

- [ ] ✅ Exitoso
- [ ] ❌ Fallido
- [ ] ⚠️ Con observaciones

### Detalles

**Pasos ejecutados:**

1. [Paso 1]
2. [Paso 2]
   ...

**Resultado obtenido:**
```

[Output del comando]

```

**Observaciones:**
[Cualquier nota relevante]

**Evidencia:**
[Capturas de pantalla o logs]
```

---

## 🎯 Checklist de Ejecución

```
ANTES DE PROBAR:
□ PostgreSQL corriendo
□ MongoDB corriendo
□ Backend compilado
□ Backend ejecutándose
□ Datos de prueba cargados
□ Colecciones MongoDB creadas

DURANTE LAS PRUEBAS:
□ Documentar cada resultado
□ Capturar pantallas de errores
□ Registrar tiempos de ejecución
□ Verificar logs de sincronización

DESPUÉS DE PROBAR:
□ Limpiar datos de prueba
□ Resetear bases de datos
□ Documentar issues encontrados
□ Crear reporte final
```

---

## 📊 Criterios de Aceptación Global

El sistema se considera **aprobado** si:

```
✅ Pruebas de Alta Prioridad: 100% exitosas
✅ Pruebas de Media Prioridad: >= 90% exitosas
✅ Pruebas de Baja Prioridad: >= 80% exitosas
✅ Sin errores críticos
✅ Rendimiento aceptable
✅ Auditoría completa funcionando
```

---

**Autor:** Alexander Montero
**Fecha:** Enero 2026  
**Versión:** 1.0
