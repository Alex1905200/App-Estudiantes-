# 🔄 TRANSFORMACIÓN DE DATOS - EduManage

Documento técnico que explica las reglas de transformación entre modelos de datos relacionales (PostgreSQL) y documentales (MongoDB).

---

## 📋 Tabla de Contenidos

1. [Introducción](#introducción)
2. [Paradigmas de Bases de Datos](#paradigmas-de-bases-de-datos)
3. [Transformación: PostgreSQL → MongoDB](#transformación-postgresql--mongodb)
4. [Transformación: MongoDB → PostgreSQL](#transformación-mongodb--postgresql)
5. [Reglas de Mapeo](#reglas-de-mapeo)
6. [Casos Especiales](#casos-especiales)
7. [Ejemplos Prácticos](#ejemplos-prácticos)

---

## 1. Introducción

### ¿Qué es la Transformación de Datos?

La transformación de datos es el proceso de convertir información entre diferentes estructuras y paradigmas de almacenamiento, manteniendo la **integridad semántica** de los datos.

### Objetivo del Proyecto

Demostrar cómo transformar datos entre:

- **Modelo Relacional**: Datos normalizados en múltiples tablas relacionadas
- **Modelo Documental**: Datos desnormalizados en documentos autocontenidos

---

## 2. Paradigmas de Bases de Datos

### 2.1 Modelo Relacional (PostgreSQL)

#### Características

```
✓ Normalización: Reducir redundancia
✓ Relaciones: Claves foráneas (FK)
✓ Integridad: Constraints y triggers
✓ ACID: Transacciones garantizadas
✓ Consultas: SQL con JOINs
```

#### Ejemplo: Estudiante + Matrículas

```sql
-- TABLA 1: estudiantes
┌────┬────────┬──────────┬──────────────┬──────────────────────┐
│ id │ nombre │ apellido │   cedula     │        email         │
├────┼────────┼──────────┼──────────────┼──────────────────────┤
│ 1  │ Juan   │ Pérez    │ 1234567890   │ juan.perez@mail.com  │
└────┴────────┴──────────┴──────────────┴──────────────────────┘

-- TABLA 2: matriculas (relacionada por FK)
┌────┬──────────────┬──────────────┬──────────┬────────────────────┐
│ id │estudiante_id │    curso     │ creditos │  periodo_academico │
├────┼──────────────┼──────────────┼──────────┼────────────────────┤
│ 1  │      1       │ Matemáticas  │    4     │    2024-1          │
│ 2  │      1       │ Física       │    3     │    2024-1          │
│ 3  │      1       │ Programación │    5     │    2024-1          │
└────┴──────────────┴──────────────┴──────────┴────────────────────┘

RELACIÓN: estudiantes.id = matriculas.estudiante_id
```

**Ventajas:**

- ✅ Sin redundancia de datos
- ✅ Integridad referencial garantizada
- ✅ Consultas complejas con JOINs
- ✅ Actualizaciones atómicas

**Desventajas:**

- ❌ Requiere JOINs para consultas completas
- ❌ Puede ser lento con muchas relaciones
- ❌ Esquema rígido

### 2.2 Modelo Documental (MongoDB)

#### Características

```
✓ Desnormalización: Datos embebidos
✓ Flexibilidad: Esquema dinámico
✓ Rendimiento: Menos consultas
✓ Escalabilidad: Sharding nativo
✓ Consultas: Aggregation Pipeline
```

#### Ejemplo: Documento Completo

```json
{
  "_id": ObjectId("507f1f77bcf86cd799439011"),
  "estudiante_id": 1,
  "nombre_completo": "Juan Pérez",
  "cedula": "1234567890",
  "email": "juan.perez@mail.com",
  "carrera": "Ingeniería en Sistemas",
  "semestre": "5to",
  "estado": "Activo",
  "matriculas": [
    {
      "matricula_id": 1,
      "curso": "Matemáticas",
      "codigo_curso": "MAT-101",
      "creditos": 4,
      "periodo_academico": "2024-1",
      "estado": "Completada"
    },
    {
      "matricula_id": 2,
      "curso": "Física",
      "codigo_curso": "FIS-101",
      "creditos": 3,
      "periodo_academico": "2024-1",
      "estado": "Completada"
    },
    {
      "matricula_id": 3,
      "curso": "Programación",
      "codigo_curso": "PROG-101",
      "creditos": 5,
      "periodo_academico": "2024-1",
      "estado": "En Curso"
    }
  ],
  "ultima_actualizacion": ISODate("2026-01-30T10:30:00Z"),
  "origen_actualizacion": "PostgreSQL"
}
```

**Ventajas:**

- ✅ Consulta rápida (todo en un documento)
- ✅ Sin JOINs necesarios
- ✅ Esquema flexible
- ✅ Fácil de escalar horizontalmente

**Desventajas:**

- ❌ Redundancia de datos
- ❌ Actualizaciones pueden ser complejas
- ❌ Tamaño de documento limitado (16MB)

---

## 3. Transformación: PostgreSQL → MongoDB

### 3.1 Proceso General

```
┌─────────────────────────────────────────────────────────┐
│                PASO 1: OBTENER DATOS                     │
│                                                          │
│  PostgreSQL Query (con JOIN):                            │
│  SELECT e.*, m.*                                         │
│  FROM estudiantes e                                      │
│  LEFT JOIN matriculas m ON m.estudiante_id = e.id        │
│  WHERE e.id = 1                                          │
└─────────────────────────────────────────────────────────┘
                          │
                          ▼
┌─────────────────────────────────────────────────────────┐
│            PASO 2: TRANSFORMAR ESTRUCTURA                │
│                                                          │
│  1. Combinar nombre + apellido → nombre_completo        │
│  2. Agrupar matrículas en array                         │
│  3. Agregar metadatos de sincronización                 │
└─────────────────────────────────────────────────────────┘
                          │
                          ▼
┌─────────────────────────────────────────────────────────┐
│              PASO 3: CREAR DOCUMENTO                     │
│                                                          │
│  Documento MongoDB con estructura desnormalizada        │
└─────────────────────────────────────────────────────────┘
```

### 3.2 Reglas de Transformación

#### Regla 1: Concatenación de Campos

```
PostgreSQL (2 campos):
├── nombre: "Juan"
└── apellido: "Pérez"

            │ TRANSFORMACIÓN
            ▼

MongoDB (1 campo):
└── nombre_completo: "Juan Pérez"
```

**Implementación:**

```csharp
estudianteDoc.NombreCompleto = $"{estudiante.Nombre} {estudiante.Apellido}";
```

#### Regla 2: Relación 1:N → Array Embebido

```
PostgreSQL (2 tablas relacionadas):

estudiantes (1)
├── id: 1
├── nombre: "Juan"
└── apellido: "Pérez"

matriculas (N)
├── { id: 1, estudiante_id: 1, curso: "Matemáticas" }
├── { id: 2, estudiante_id: 1, curso: "Física" }
└── { id: 3, estudiante_id: 1, curso: "Programación" }

            │ TRANSFORMACIÓN
            ▼

MongoDB (1 documento con array embebido):
{
  estudiante_id: 1,
  nombre_completo: "Juan Pérez",
  matriculas: [
    { matricula_id: 1, curso: "Matemáticas" },
    { matricula_id: 2, curso: "Física" },
    { matricula_id: 3, curso: "Programación" }
  ]
}
```

**Implementación:**

```csharp
estudianteDoc.Matriculas = estudiante.Matriculas
    .Select(m => new EstudianteDoc.MatriculaEmbebida
    {
        MatriculaId = m.Id,
        Curso = m.Curso,
        CodigoCurso = m.CodigoCurso,
        Creditos = m.Creditos,
        FechaMatricula = m.FechaMatricula,
        PeriodoAcademico = m.PeriodoAcademico,
        Estado = m.Estado
    })
    .ToList();
```

#### Regla 3: Metadatos de Sincronización

```
Agregar campos de auditoría:

MongoDB:
├── ultima_actualizacion: DateTime (timestamp de PostgreSQL)
├── origen_actualizacion: "PostgreSQL"
└── created_at: DateTime.UtcNow
```

**Implementación:**

```csharp
estudianteDoc.UltimaActualizacion = estudiante.UpdatedAt;
estudianteDoc.OrigenActualizacion = "PostgreSQL";
estudianteDoc.CreatedAt = DateTime.UtcNow;
```

### 3.3 Código Completo de Transformación

```csharp
public EstudianteDoc TransformPostgresToMongo(Estudiante estudiante)
{
    // Validar entrada
    if (estudiante == null)
        throw new ArgumentNullException(nameof(estudiante));

    // Crear documento
    var estudianteDoc = new EstudianteDoc
    {
        // Referencia al ID de PostgreSQL
        EstudianteId = estudiante.Id,

        // REGLA 1: Concatenar nombres
        NombreCompleto = $"{estudiante.Nombre} {estudiante.Apellido}",

        // Campos directos (mapeo 1:1)
        Cedula = estudiante.Cedula,
        Email = estudiante.Email,
        Carrera = estudiante.Carrera,
        Semestre = estudiante.Semestre,
        Estado = estudiante.Estado,
        FechaNacimiento = estudiante.FechaNacimiento,
        FechaIngreso = estudiante.FechaIngreso,

        // REGLA 3: Metadatos de sincronización
        UltimaActualizacion = estudiante.UpdatedAt,
        OrigenActualizacion = "PostgreSQL",
        CreatedAt = DateTime.UtcNow
    };

    // REGLA 2: Transformar matrículas (relación → array)
    if (estudiante.Matriculas != null && estudiante.Matriculas.Any())
    {
        estudianteDoc.Matriculas = estudiante.Matriculas
            .Select(m => TransformMatriculaToEmbedded(m))
            .ToList();
    }
    else
    {
        estudianteDoc.Matriculas = new List<EstudianteDoc.MatriculaEmbebida>();
    }

    return estudianteDoc;
}
```

---

## 4. Transformación: MongoDB → PostgreSQL

### 4.1 Proceso General

```
┌─────────────────────────────────────────────────────────┐
│             PASO 1: OBTENER DOCUMENTO                    │
│                                                          │
│  MongoDB Query:                                          │
│  db.estudiantes_doc.findOne({ estudiante_id: 1 })       │
└─────────────────────────────────────────────────────────┘
                          │
                          ▼
┌─────────────────────────────────────────────────────────┐
│           PASO 2: SEPARAR DOCUMENTO                      │
│                                                          │
│  1. Separar nombre_completo → nombre + apellido         │
│  2. Extraer datos del estudiante                        │
│  3. Extraer array de matrículas                         │
└─────────────────────────────────────────────────────────┘
                          │
                          ▼
┌─────────────────────────────────────────────────────────┐
│        PASO 3: CREAR ENTIDADES RELACIONALES              │
│                                                          │
│  1. Crear entidad Estudiante                            │
│  2. Crear entidades Matricula (una por cada elemento)   │
│  3. Establecer relaciones (FK)                          │
└─────────────────────────────────────────────────────────┘
```

### 4.2 Reglas de Transformación

#### Regla 1: Separación de Campos

```
MongoDB (1 campo):
└── nombre_completo: "Juan Pérez"

            │ TRANSFORMACIÓN
            ▼

PostgreSQL (2 campos):
├── nombre: "Juan"
└── apellido: "Pérez"
```

**Implementación:**

```csharp
var nombrePartes = estudianteDoc.NombreCompleto.Split(' ', 2);
var nombre = nombrePartes.Length > 0 ? nombrePartes[0] : "";
var apellido = nombrePartes.Length > 1 ? nombrePartes[1] : "";
```

#### Regla 2: Array Embebido → Relación 1:N

```
MongoDB (1 documento con array):
{
  estudiante_id: 1,
  nombre_completo: "Juan Pérez",
  matriculas: [
    { matricula_id: 1, curso: "Matemáticas" },
    { matricula_id: 2, curso: "Física" },
    { matricula_id: 3, curso: "Programación" }
  ]
}

            │ TRANSFORMACIÓN
            ▼

PostgreSQL (2 tablas):

estudiantes (1)
├── id: 1
├── nombre: "Juan"
└── apellido: "Pérez"

matriculas (N)
├── { id: 1, estudiante_id: 1, curso: "Matemáticas" }
├── { id: 2, estudiante_id: 1, curso: "Física" }
└── { id: 3, estudiante_id: 1, curso: "Programación" }
```

**Implementación:**

```csharp
var matriculas = new List<Matricula>();

foreach (var matriculaEmbebida in estudianteDoc.Matriculas)
{
    var matricula = new Matricula
    {
        Id = matriculaEmbebida.MatriculaId,
        EstudianteId = estudianteDoc.EstudianteId, // ← FK
        Curso = matriculaEmbebida.Curso,
        CodigoCurso = matriculaEmbebida.CodigoCurso,
        Creditos = matriculaEmbebida.Creditos,
        FechaMatricula = matriculaEmbebida.FechaMatricula,
        PeriodoAcademico = matriculaEmbebida.PeriodoAcademico,
        Estado = matriculaEmbebida.Estado
    };

    matriculas.Add(matricula);
}
```

### 4.3 Código Completo de Transformación

```csharp
public (Estudiante estudiante, List<Matricula> matriculas)
    TransformMongoToPostgres(EstudianteDoc estudianteDoc)
{
    // Validar entrada
    if (estudianteDoc == null)
        throw new ArgumentNullException(nameof(estudianteDoc));

    // REGLA 1: Separar nombre completo
    var nombrePartes = estudianteDoc.NombreCompleto.Split(' ', 2);
    var nombre = nombrePartes.Length > 0 ? nombrePartes[0] : "";
    var apellido = nombrePartes.Length > 1 ? nombrePartes[1] : "";

    // Crear entidad Estudiante
    var estudiante = new Estudiante
    {
        Id = estudianteDoc.EstudianteId,
        Nombre = nombre,
        Apellido = apellido,
        Cedula = estudianteDoc.Cedula,
        Email = estudianteDoc.Email,
        Carrera = estudianteDoc.Carrera,
        Semestre = estudianteDoc.Semestre,
        Estado = estudianteDoc.Estado,
        FechaNacimiento = estudianteDoc.FechaNacimiento,
        FechaIngreso = estudianteDoc.FechaIngreso,
        CreatedAt = estudianteDoc.CreatedAt,
        UpdatedAt = estudianteDoc.UltimaActualizacion
    };

    // REGLA 2: Transformar array a entidades relacionadas
    var matriculas = new List<Matricula>();

    if (estudianteDoc.Matriculas != null && estudianteDoc.Matriculas.Any())
    {
        foreach (var matriculaEmbebida in estudianteDoc.Matriculas)
        {
            var matricula = TransformEmbeddedToMatricula(
                matriculaEmbebida,
                estudianteDoc.EstudianteId
            );
            matriculas.Add(matricula);
        }
    }

    return (estudiante, matriculas);
}
```

---

## 5. Reglas de Mapeo

### 5.1 Tabla de Mapeo de Campos

| PostgreSQL (Estudiante) | MongoDB (EstudianteDoc) | Transformación       |
| ----------------------- | ----------------------- | -------------------- |
| `id`                    | `estudiante_id`         | Directo              |
| `nombre + apellido`     | `nombre_completo`       | Concatenar ↔ Separar |
| `cedula`                | `cedula`                | Directo              |
| `email`                 | `email`                 | Directo              |
| `carrera`               | `carrera`               | Directo              |
| `semestre`              | `semestre`              | Directo              |
| `estado`                | `estado`                | Directo              |
| `fecha_nacimiento`      | `fecha_nacimiento`      | Directo              |
| `fecha_ingreso`         | `fecha_ingreso`         | Directo              |
| `updated_at`            | `ultima_actualizacion`  | Directo              |
| _(no existe)_           | `origen_actualizacion`  | Agregar              |
| `created_at`            | `created_at`            | Directo              |

### 5.2 Tabla de Mapeo de Matrículas

| PostgreSQL (Matricula) | MongoDB (MatriculaEmbebida) | Transformación      |
| ---------------------- | --------------------------- | ------------------- |
| `id`                   | `matricula_id`              | Directo             |
| `estudiante_id` (FK)   | _(en documento padre)_      | Relación → Embebido |
| `curso`                | `curso`                     | Directo             |
| `codigo_curso`         | `codigo_curso`              | Directo             |
| `creditos`             | `creditos`                  | Directo             |
| `fecha_matricula`      | `fecha_matricula`           | Directo             |
| `periodo_academico`    | `periodo_academico`         | Directo             |
| `estado`               | `estado`                    | Directo             |

---

## 6. Casos Especiales

### 6.1 Estudiante sin Matrículas

**PostgreSQL:**

```sql
-- Estudiante existe, pero no tiene matrículas
SELECT * FROM estudiantes WHERE id = 1;
-- Resultado: 1 registro

SELECT * FROM matriculas WHERE estudiante_id = 1;
-- Resultado: 0 registros
```

**MongoDB:**

```json
{
  "estudiante_id": 1,
  "nombre_completo": "Juan Pérez",
  "matriculas": [] // ← Array vacío
}
```

**Manejo:**

```csharp
estudianteDoc.Matriculas = estudiante.Matriculas?.Any() == true
    ? estudiante.Matriculas.Select(m => TransformMatriculaToEmbedded(m)).ToList()
    : new List<EstudianteDoc.MatriculaEmbebida>();
```

### 6.2 Nombre con Múltiples Palabras

**Ejemplo:** "Juan Carlos De La Cruz"

**Problema:** Al separar por espacio, ¿cómo determinar nombre vs apellido?

**Solución Actual:**

```csharp
var nombrePartes = estudianteDoc.NombreCompleto.Split(' ', 2);
// nombrePartes[0] = "Juan"
// nombrePartes[1] = "Carlos De La Cruz"
```

**Resultado:**

- Nombre: "Juan"
- Apellido: "Carlos De La Cruz"

**Mejora Futura:** Agregar campos separados en MongoDB para evitar ambigüedad.

### 6.3 Campos Null o Vacíos

**Manejo:**

```csharp
// Validar antes de transformar
if (string.IsNullOrWhiteSpace(estudiante.Nombre))
    throw new InvalidOperationException("El nombre no puede estar vacío");

// Valores por defecto
estudianteDoc.Semestre = estudiante.Semestre ?? "Sin especificar";
```

---

## 7. Ejemplos Prácticos

### Ejemplo 1: Transformación Completa PG → Mongo

**Entrada (PostgreSQL):**

```sql
-- estudiantes
id | nombre  | apellido | cedula     | email
1  | María   | García   | 9876543210 | maria.garcia@mail.com

-- matriculas
id | estudiante_id | curso              | creditos
5  | 1             | Cálculo Diferencial| 5
6  | 1             | Álgebra Lineal     | 4
```

**Proceso de Transformación:**

```csharp
var estudiante = await _postgresContext.Estudiantes
    .Include(e => e.Matriculas)
    .FirstOrDefaultAsync(e => e.Id == 1);

var estudianteDoc = _transformationService
    .TransformPostgresToMongo(estudiante);
```

**Salida (MongoDB):**

```json
{
  "_id": ObjectId("..."),
  "estudiante_id": 1,
  "nombre_completo": "María García",
  "cedula": "9876543210",
  "email": "maria.garcia@mail.com",
  "matriculas": [
    {
      "matricula_id": 5,
      "curso": "Cálculo Diferencial",
      "creditos": 5
    },
    {
      "matricula_id": 6,
      "curso": "Álgebra Lineal",
      "creditos": 4
    }
  ],
  "ultima_actualizacion": ISODate("2026-01-30T15:45:00Z"),
  "origen_actualizacion": "PostgreSQL"
}
```

### Ejemplo 2: Transformación Completa Mongo → PG

**Entrada (MongoDB):**

```json
{
  "estudiante_id": 2,
  "nombre_completo": "Carlos Rodríguez",
  "cedula": "1122334455",
  "email": "carlos.rodriguez@mail.com",
  "matriculas": [
    {
      "matricula_id": 10,
      "curso": "Bases de Datos",
      "creditos": 4
    }
  ]
}
```

**Proceso de Transformación:**

```csharp
var estudianteDoc = await _mongoContext.EstudiantesDoc
    .Find(e => e.EstudianteId == 2)
    .FirstOrDefaultAsync();

var (estudiante, matriculas) = _transformationService
    .TransformMongoToPostgres(estudianteDoc);
```

**Salida (PostgreSQL):**

```sql
-- Tabla: estudiantes
INSERT INTO estudiantes (id, nombre, apellido, cedula, email)
VALUES (2, 'Carlos', 'Rodríguez', '1122334455', 'carlos.rodriguez@mail.com');

-- Tabla: matriculas
INSERT INTO matriculas (id, estudiante_id, curso, creditos)
VALUES (10, 2, 'Bases de Datos', 4);
```

---

## 📊 Resumen de Transformaciones

```
┌─────────────────────────────────────────────────────────┐
│              RESUMEN DE TRANSFORMACIONES                 │
└─────────────────────────────────────────────────────────┘

PostgreSQL → MongoDB:
├── Normalizado → Desnormalizado
├── 2+ tablas → 1 documento
├── JOINs → Arrays embebidos
├── Campos separados → Campos concatenados
└── FK → Referencias embebidas

MongoDB → PostgreSQL:
├── Desnormalizado → Normalizado
├── 1 documento → 2+ tablas
├── Arrays embebidos → Registros relacionados
├── Campos concatenados → Campos separados
└── Referencias embebidas → FK
```

---

## 🎯 Conclusiones

### Ventajas de la Transformación Bidireccional

1. ✅ **Flexibilidad**: Usar el mejor paradigma según necesidad
2. ✅ **Rendimiento**: Consultas rápidas en MongoDB, integridad en PostgreSQL
3. ✅ **Redundancia Controlada**: Datos disponibles en ambos formatos
4. ✅ **Aprendizaje**: Entender ambos paradigmas profundamente

### Consideraciones Importantes

1. ⚠️ **Pérdida de Información**: Al concatenar/separar nombres
2. ⚠️ **Sincronización**: Mantener ambas DBs actualizadas
3. ⚠️ **Tamaño**: Documentos grandes en MongoDB
4. ⚠️ **Complejidad**: Más código para mantener

---

**Autor:** Alexander Montero
**Fecha:** Enero 2026  
**Versión:** 1.0
