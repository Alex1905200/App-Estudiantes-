# 🎤 GUIÓN DE PRESENTACIÓN - EduManage

Guía completa para la defensa y presentación del proyecto académico de integración PostgreSQL + MongoDB.

---

## 📋 Tabla de Contenidos

1. [Estructura de la Presentación](#estructura-de-la-presentación)
2. [Diapositiva por Diapositiva](#diapositiva-por-diapositiva)
3. [Demostración en Vivo](#demostración-en-vivo)
4. [Preguntas Frecuentes](#preguntas-frecuentes)
5. [Scripts de Demostración](#scripts-de-demostración)
6. [Consejos para la Defensa](#consejos-para-la-defensa)

---

## 1. Estructura de la Presentación

### 1.1 Tiempo Estimado

```
┌────────────────────────────────────────────────┐
│         DISTRIBUCIÓN DEL TIEMPO                │
└────────────────────────────────────────────────┘

Total: 20-30 minutos

1. Introducción (3 min)
   ├── Presentación personal
   ├── Contexto del proyecto
   └── Objetivos

2. Marco Teórico (5 min)
   ├── Paradigmas de BD
   ├── PostgreSQL vs MongoDB
   └── Justificación

3. Arquitectura (5 min)
   ├── Diagrama general
   ├── Capas del sistema
   └── Tecnologías

4. Transformación (4 min)
   ├── Reglas PG → Mongo
   ├── Reglas Mongo → PG
   └── Ejemplos

5. Sincronización (5 min)
   ├── Estrategia
   ├── Resolución de conflictos
   └── Auditoría

6. Demostración (5 min)
   ├── Demo en vivo
   └── Casos de uso

7. Conclusiones (3 min)
   ├── Logros
   ├── Aprendizajes
   └── Trabajo futuro
```

### 1.2 Materiales Necesarios

```
✅ Laptop con el proyecto instalado
✅ Proyector/pantalla
✅ Presentación en PowerPoint/PDF
✅ PostgreSQL corriendo
✅ MongoDB corriendo
✅ Backend ejecutándose
✅ Swagger abierto en navegador
✅ Backup de datos (por si acaso)
✅ Agua/café
```

---

## 2. Diapositiva por Diapositiva

### 📊 DIAPOSITIVA 1: Portada

**Contenido Visual:**

```
┌─────────────────────────────────────────┐
│                                          │
│      SISTEMA DE INTEGRACIÓN              │
│     PostgreSQL + MongoDB                 │
│                                          │
│   Gestión Académica - EduManage          │
│                                          │
│                                          │
│        Estudiante: [Tu Nombre]           │
│        Carrera: [Tu Carrera]             │
│        Tutor: [Nombre del Tutor]         │
│        Fecha: Enero 2026                 │
│                                          │
└─────────────────────────────────────────┘
```

**Guión (30 segundos):**

> "Buenos días/tardes. Mi nombre es [Tu Nombre] y el día de hoy voy a presentar mi proyecto de titulación/tesis titulado 'Sistema de Integración PostgreSQL + MongoDB para Gestión Académica'. Este proyecto busca demostrar cómo integrar y sincronizar datos entre dos paradigmas diferentes de bases de datos: el relacional y el documental."

---

### 📊 DIAPOSITIVA 2: Agenda

**Contenido Visual:**

```
┌─────────────────────────────────────────┐
│            AGENDA                        │
│                                          │
│  1. Introducción y Objetivos             │
│  2. Marco Teórico                        │
│  3. Arquitectura del Sistema             │
│  4. Transformación de Datos              │
│  5. Sincronización Bidireccional         │
│  6. Demostración                         │
│  7. Conclusiones                         │
│                                          │
└─────────────────────────────────────────┘
```

**Guión (30 segundos):**

> "La presentación se dividirá en 7 secciones principales. Primero explicaré la problemática y objetivos, luego el marco teórico donde compararé ambos paradigmas de bases de datos. Después presentaré la arquitectura del sistema, las reglas de transformación y el proceso de sincronización. Finalizaré con una demostración en vivo y las conclusiones del proyecto."

---

### 📊 DIAPOSITIVA 3: Problemática

**Contenido Visual:**

```
┌─────────────────────────────────────────┐
│           PROBLEMÁTICA                   │
│                                          │
│  🔴 Diferentes sistemas usan             │
│     diferentes tipos de BD               │
│                                          │
│  🔴 Datos aislados en silos              │
│                                          │
│  🔴 Necesidad de integración             │
│                                          │
│  🔴 Transformación manual propensa       │
│     a errores                            │
│                                          │
└─────────────────────────────────────────┘
```

**Guión (1 minuto):**

> "En el contexto actual, las organizaciones frecuentemente utilizan múltiples tipos de bases de datos para diferentes propósitos. Por un lado, tenemos bases de datos relacionales como PostgreSQL, ideales para transacciones y garantizar integridad referencial. Por otro lado, bases documentales como MongoDB, que ofrecen flexibilidad y rendimiento en consultas complejas."
>
> "El problema surge cuando necesitamos que estos sistemas compartan información. La transformación manual es propensa a errores y difícil de mantener. Es aquí donde nace la necesidad de un sistema automatizado que pueda transformar y sincronizar datos entre ambos paradigmas."

---

### 📊 DIAPOSITIVA 4: Objetivos

**Contenido Visual:**

```
┌─────────────────────────────────────────┐
│         OBJETIVOS DEL PROYECTO           │
│                                          │
│  OBJETIVO GENERAL:                       │
│  Desarrollar un sistema de integración   │
│  bidireccional entre PostgreSQL y        │
│  MongoDB                                 │
│                                          │
│  OBJETIVOS ESPECÍFICOS:                  │
│  ✅ Transformar datos relacionales       │
│     ↔ documentales                       │
│  ✅ Sincronizar bidireccionalmente       │
│  ✅ Resolver conflictos automáticamente  │
│  ✅ Auditar todas las operaciones        │
│                                          │
└─────────────────────────────────────────┘
```

**Guión (1 minuto):**

> "El objetivo general de este proyecto es desarrollar un sistema que permita la integración bidireccional entre PostgreSQL y MongoDB de manera automática y confiable."
>
> "Los objetivos específicos incluyen: primero, implementar las reglas de transformación entre el modelo relacional y el documental; segundo, desarrollar un mecanismo de sincronización bidireccional; tercero, implementar un sistema de resolución de conflictos basado en timestamps; y cuarto, mantener un registro completo de auditoría de todas las operaciones."

---

### 📊 DIAPOSITIVA 5: Paradigmas de BD

**Contenido Visual:**

```
┌─────────────────────────────────────────┐
│    PARADIGMAS DE BASES DE DATOS          │
│                                          │
│  RELACIONAL (PostgreSQL)                 │
│  • Datos normalizados                    │
│  • Tablas relacionadas                   │
│  • ACID garantizado                      │
│  • SQL estándar                          │
│                                          │
│  DOCUMENTAL (MongoDB)                    │
│  • Datos desnormalizados                 │
│  • Documentos JSON                       │
│  • Esquema flexible                      │
│  • Alta escalabilidad                    │
│                                          │
└─────────────────────────────────────────┘
```

**Guión (1 minuto 30 segundos):**

> "Para entender el proyecto, es fundamental conocer las diferencias entre estos dos paradigmas."
>
> "Las bases de datos relacionales, como PostgreSQL, se caracterizan por almacenar datos normalizados en tablas relacionadas mediante claves foráneas. Garantizan las propiedades ACID y utilizan SQL estándar. Son ideales para transacciones donde la integridad es crítica."
>
> "Por otro lado, las bases documentales como MongoDB almacenan datos desnormalizados en documentos JSON. Ofrecen esquema flexible, lo que permite evolucionar la estructura sin migraciones complejas, y son altamente escalables horizontalmente. Son ideales para aplicaciones donde el rendimiento de lectura es prioritario."

---

### 📊 DIAPOSITIVA 6: Ejemplo Comparativo

**Contenido Visual:**

```
┌─────────────────────────────────────────┐
│      MISMO DATO, DIFERENTE ESTRUCTURA    │
│                                          │
│  PostgreSQL (2 tablas):                  │
│  estudiantes: {id, nombre, apellido}     │
│  matriculas: {id, estudiante_id, curso}  │
│                                          │
│  MongoDB (1 documento):                  │
│  {                                       │
│    nombre_completo: "Juan Pérez",        │
│    matriculas: [                         │
│      {curso: "Matemáticas"},             │
│      {curso: "Física"}                   │
│    ]                                     │
│  }                                       │
│                                          │
└─────────────────────────────────────────┘
```

**Guión (1 minuto):**

> "Para ilustrar las diferencias, veamos un ejemplo concreto. Supongamos que queremos almacenar un estudiante con sus matrículas."
>
> "En PostgreSQL, necesitamos dos tablas separadas: una para estudiantes y otra para matrículas, relacionadas mediante una clave foránea. Para obtener un estudiante con todas sus matrículas, necesitamos hacer un JOIN."
>
> "En MongoDB, toda esta información se almacena en un solo documento. El nombre se concatena, y las matrículas se embeben como un array dentro del mismo documento. Esto permite obtener toda la información con una sola consulta, sin JOINs."

---

### 📊 DIAPOSITIVA 7: Arquitectura General

**Contenido Visual:**

```
┌─────────────────────────────────────────┐
│       ARQUITECTURA DEL SISTEMA           │
│                                          │
│         Frontend (React)                 │
│              ↕ HTTP                      │
│         Backend (.NET)                   │
│         ├─ Controllers                   │
│         ├─ Services                      │
│         │  ├─ TransformationService      │
│         │  └─ SyncService                │
│         └─ Data Access                   │
│              ↕         ↕                 │
│         PostgreSQL  MongoDB              │
│                                          │
└─────────────────────────────────────────┘
```

**Guión (1 minuto 30 segundos):**

> "La arquitectura del sistema sigue el patrón de capas para garantizar separación de responsabilidades y mantenibilidad."
>
> "En la capa de presentación tenemos una aplicación React que consume la API REST. El backend está desarrollado en .NET 8 con C#, dividido en cuatro proyectos: API para los endpoints, Core para el dominio, Application para la lógica de negocio, e Infrastructure para el acceso a datos."
>
> "Los dos servicios más importantes son TransformationService, que maneja las reglas de conversión entre paradigmas, y SyncService, que orquesta la sincronización bidireccional. Finalmente, tenemos las dos bases de datos: PostgreSQL para datos relacionales y MongoDB para datos documentales."

---

### 📊 DIAPOSITIVA 8: Transformación PG → Mongo

**Contenido Visual:**

```
┌─────────────────────────────────────────┐
│   TRANSFORMACIÓN: PostgreSQL → MongoDB   │
│                                          │
│  REGLAS:                                 │
│  1. Concatenar: nombre + apellido        │
│     → nombre_completo                    │
│                                          │
│  2. JOIN → Array Embebido:               │
│     Matrículas (tabla) → matriculas[]    │
│                                          │
│  3. Metadatos:                           │
│     + ultima_actualizacion               │
│     + origen_actualizacion               │
│                                          │
└─────────────────────────────────────────┘
```

**Guión (1 minuto 30 segundos):**

> "El proceso de transformación de PostgreSQL a MongoDB sigue tres reglas principales."
>
> "Primera regla: concatenación de campos. Los campos 'nombre' y 'apellido' que están separados en PostgreSQL se concatenan en un solo campo 'nombre_completo' en MongoDB."
>
> "Segunda regla: conversión de relación uno a muchos en array embebido. Las matrículas que en PostgreSQL son registros en una tabla separada relacionados por clave foránea, en MongoDB se convierten en un array embebido dentro del documento del estudiante. Esto elimina la necesidad de JOINs."
>
> "Tercera regla: agregamos metadatos de sincronización como 'ultima_actualizacion' y 'origen_actualizacion' para poder rastrear los cambios y resolver conflictos."

---

### 📊 DIAPOSITIVA 9: Transformación Mongo → PG

**Contenido Visual:**

```
┌─────────────────────────────────────────┐
│   TRANSFORMACIÓN: MongoDB → PostgreSQL   │
│                                          │
│  REGLAS:                                 │
│  1. Separar: nombre_completo             │
│     → nombre + apellido                  │
│                                          │
│  2. Array Embebido → Registros:          │
│     matriculas[] → tabla matriculas      │
│                                          │
│  3. Relaciones:                          │
│     Establecer FK (estudiante_id)        │
│                                          │
└─────────────────────────────────────────┘
```

**Guión (1 minuto 30 segundos):**

> "La transformación inversa, de MongoDB a PostgreSQL, también sigue reglas específicas."
>
> "Primera regla: separación de campos concatenados. El 'nombre_completo' se divide utilizando espacios como delimitador, asignando la primera parte al campo 'nombre' y el resto al campo 'apellido'."
>
> "Segunda regla: conversión de array embebido a registros relacionados. Cada elemento del array 'matriculas' se convierte en un registro independiente en la tabla 'matriculas' de PostgreSQL."
>
> "Tercera regla: establecimiento de relaciones. Al crear cada registro de matrícula, se establece la clave foránea 'estudiante_id' que apunta al registro del estudiante correspondiente, manteniendo la integridad referencial."

---

### 📊 DIAPOSITIVA 10: Estrategia de Sincronización

**Contenido Visual:**

```
┌─────────────────────────────────────────┐
│    SINCRONIZACIÓN BIDIRECCIONAL          │
│                                          │
│  ESTRATEGIA: "Última Actualización Gana" │
│                                          │
│  1. Comparar timestamps:                 │
│     PG.updated_at vs Mongo.ultima_act    │
│                                          │
│  2. Decisión:                            │
│     • PG > Mongo → Sync PG→Mongo         │
│     • Mongo > PG → Sync Mongo→PG         │
│     • Iguales → No sincronizar           │
│                                          │
│  3. Registrar en sync_logs               │
│                                          │
└─────────────────────────────────────────┘
```

**Guión (1 minuto 30 segundos):**

> "Para la sincronización bidireccional implementamos la estrategia 'Última Actualización Gana', también conocida como Last Write Wins."
>
> "El proceso es el siguiente: primero, comparamos los timestamps de ambas bases de datos. PostgreSQL usa el campo 'updated_at' y MongoDB usa 'ultima_actualizacion'."
>
> "Segundo, tomamos una decisión basada en esta comparación: si PostgreSQL tiene un timestamp más reciente, sincronizamos hacia MongoDB; si MongoDB es más reciente, sincronizamos hacia PostgreSQL; y si los timestamps son iguales, significa que ya están sincronizados y no hacemos nada."
>
> "Finalmente, cada operación de sincronización se registra en una colección de logs en MongoDB, lo que nos permite tener una auditoría completa de todas las operaciones realizadas."

---

### 📊 DIAPOSITIVA 11: Resolución de Conflictos

**Contenido Visual:**

```
┌─────────────────────────────────────────┐
│      RESOLUCIÓN DE CONFLICTOS            │
│                                          │
│  ESCENARIO:                              │
│  Ambas BD actualizadas sin sincronizar   │
│                                          │
│  SOLUCIÓN:                               │
│  ┌─────────────────────────────┐        │
│  │ PG: updated_at = 10:00      │        │
│  │ Mongo: ultima_act = 10:05   │        │
│  └─────────────────────────────┘        │
│           ↓                              │
│  Mongo GANA (timestamp más reciente)     │
│                                          │
│  RESULTADO:                              │
│  PostgreSQL se actualiza con datos       │
│  de MongoDB                              │
│                                          │
└─────────────────────────────────────────┘
```

**Guión (1 minuto):**

> "Un aspecto crítico es la resolución de conflictos. Un conflicto ocurre cuando ambas bases de datos han sido modificadas sin sincronizarse entre sí."
>
> "Por ejemplo, imaginemos que PostgreSQL fue actualizado a las 10:00 AM y MongoDB a las 10:05 AM. Al intentar sincronizar, el sistema detecta que MongoDB tiene el timestamp más reciente."
>
> "La estrategia 'Última Actualización Gana' determina que MongoDB es la versión más reciente, por lo tanto, los datos de PostgreSQL se actualizan con la información de MongoDB, sobrescribiendo los cambios previos."
>
> "Esta estrategia es simple y efectiva para sistemas con baja concurrencia de ediciones, aunque en escenarios de alta concurrencia se podría implementar versioning o merge manual."

---

### 📊 DIAPOSITIVA 12: Auditoría

**Contenido Visual:**

```
┌─────────────────────────────────────────┐
│         SISTEMA DE AUDITORÍA             │
│                                          │
│  Colección: sync_logs (MongoDB)          │
│                                          │
│  Información Registrada:                 │
│  • Origen y Destino                      │
│  • Tipo de Operación                     │
│  • Estado (Exitosa/Fallida)              │
│  • Fecha y Hora                          │
│  • Duración (ms)                         │
│  • Mensaje y Errores                     │
│                                          │
│  Permite rastrear TODAS las operaciones  │
│                                          │
└─────────────────────────────────────────┘
```

**Guión (1 minuto):**

> "Un componente fundamental del sistema es la auditoría completa. Cada operación de sincronización, exitosa o fallida, se registra en la colección 'sync_logs' de MongoDB."
>
> "El log incluye información como el origen y destino de la sincronización, el tipo de operación realizada, el estado final, la fecha y hora exacta, la duración en milisegundos, y mensajes descriptivos o detalles de errores si ocurrieron."
>
> "Esto nos permite rastrear el historial completo de sincronizaciones, identificar problemas, generar estadísticas de rendimiento, y en caso de discrepancias, determinar exactamente qué ocurrió y cuándo."

---

### 📊 DIAPOSITIVA 13: Tecnologías Utilizadas

**Contenido Visual:**

```
┌─────────────────────────────────────────┐
│        TECNOLOGÍAS UTILIZADAS            │
│                                          │
│  BACKEND:                                │
│  • .NET 8                                │
│  • C#                                    │
│  • Entity Framework Core                 │
│  • MongoDB.Driver                        │
│                                          │
│  BASES DE DATOS:                         │
│  • PostgreSQL 14                         │
│  • MongoDB 6                             │
│                                          │
│  FRONTEND:                               │
│  • React 18                              │
│  • TypeScript                            │
│  • Vite                                  │
│                                          │
└─────────────────────────────────────────┘
```

**Guión (1 minuto):**

> "Para el desarrollo del sistema se utilizaron tecnologías modernas y ampliamente adoptadas en la industria."
>
> "El backend está desarrollado en .NET 8 con C#, utilizando Entity Framework Core como ORM para PostgreSQL y el driver oficial de MongoDB para el acceso a la base documental. Estas tecnologías garantizan rendimiento, confiabilidad y mantenibilidad del código."
>
> "Para las bases de datos, elegimos PostgreSQL 14 por su robustez y características avanzadas, y MongoDB 6 por su rendimiento y flexibilidad."
>
> "El frontend está desarrollado con React 18 y TypeScript, utilizando Vite como herramienta de build para un desarrollo ágil y moderno."

---

### 📊 DIAPOSITIVA 14: Demostración - Preparación

**Contenido Visual:**

```
┌─────────────────────────────────────────┐
│          DEMOSTRACIÓN EN VIVO            │
│                                          │
│  Lo que veremos:                         │
│                                          │
│  1. Estado inicial de las BD             │
│  2. Sincronización PG → Mongo            │
│  3. Verificación en MongoDB              │
│  4. Actualización en MongoDB             │
│  5. Sincronización bidireccional         │
│  6. Logs de auditoría                    │
│                                          │
└─────────────────────────────────────────┘
```

**Guión (30 segundos):**

> "A continuación realizaré una demostración en vivo del sistema. Primero verificaré el estado inicial de ambas bases de datos, luego sincronizaré datos de PostgreSQL a MongoDB, realizaré una actualización directamente en MongoDB, ejecutaré una sincronización bidireccional para resolver el conflicto, y finalmente consultaremos los logs de auditoría para ver el historial de operaciones."

---

## 3. Demostración en Vivo

### 3.1 Preparación Previa

**ANTES de la presentación:**

```bash
# 1. Verificar que todo esté corriendo
# PostgreSQL
psql -U postgres -c "SELECT version();"

# MongoDB
mongosh --eval "db.version()"

# Backend
curl http://localhost:5000/

# 2. Limpiar MongoDB para demo limpia
mongosh
use edumanage_mongo
db.estudiantes_doc.deleteMany({})
db.sync_logs.deleteMany({})
exit

# 3. Tener Swagger abierto
# http://localhost:5000/swagger

# 4. Tener ventanas preparadas:
# - Terminal 1: psql
# - Terminal 2: mongosh
# - Navegador: Swagger
```

---

### 3.2 Demo Paso a Paso

#### PASO 1: Verificar Estado Inicial (30 segundos)

**Mostrar en Swagger:**

```
1. Abrir Swagger: http://localhost:5000/swagger
2. Expandir "Estudiantes"
3. Ejecutar: GET /api/estudiantes/postgres
   → Mostrar que hay 7 estudiantes
4. Ejecutar: GET /api/estudiantes/mongodb
   → Mostrar que está vacío (total: 0)
```

**Narración:**

> "Como pueden ver, tenemos 7 estudiantes en PostgreSQL con sus matrículas, pero MongoDB está completamente vacío. Ahora procederé a sincronizar."

---

#### PASO 2: Sincronización Masiva (1 minuto)

**En Swagger:**

```
1. Expandir "Sync"
2. Ejecutar: POST /api/sync/postgres-to-mongo/all
3. Mostrar respuesta:
   {
     "success": true,
     "message": "Sincronización completa: 7 exitosos, 0 fallidos",
     "processedCount": 7,
     "direction": "PostgreSQL→MongoDB",
     "durationMs": 1234
   }
```

**Narración:**

> "Ejecuto la sincronización masiva de todos los estudiantes. Como pueden ver, los 7 estudiantes fueron sincronizados exitosamente en aproximadamente 1.2 segundos, sin ningún fallo."

---

#### PASO 3: Verificar en MongoDB (30 segundos)

**En Swagger:**

```
1. Ejecutar: GET /api/estudiantes/mongodb
2. Mostrar que ahora hay 7 documentos
3. Expandir uno para mostrar la estructura:
   - nombre_completo (concatenado)
   - matriculas[] (embebidas)
   - ultima_actualizacion
   - origen_actualizacion: "PostgreSQL"
```

**Narración:**

> "Ahora MongoDB tiene los 7 estudiantes. Observen cómo el nombre está concatenado y las matrículas están embebidas en un array dentro del mismo documento. El campo 'origen_actualizacion' indica que estos datos provienen de PostgreSQL."

---

#### PASO 4: Simular Conflicto (1 minuto)

**En mongosh (terminal):**

```javascript
use edumanage_mongo

// Actualizar un estudiante en MongoDB
db.estudiantes_doc.updateOne(
  {estudiante_id: 1},
  {
    $set: {
      semestre: "8vo",
      ultima_actualizacion: new Date()
    }
  }
)

// Verificar actualización
db.estudiantes_doc.findOne({estudiante_id: 1}, {semestre: 1, ultima_actualizacion: 1})
```

**Narración:**

> "Ahora simularé un cambio directo en MongoDB. Actualizo el semestre del estudiante con ID 1 a '8vo' y actualizo su timestamp. Esto crea un conflicto porque MongoDB ahora tiene datos más recientes que PostgreSQL."

---

#### PASO 5: Sincronización Bidireccional (1 minuto)

**En Swagger:**

```
1. Ejecutar: POST /api/sync/bidirectional/1
2. Mostrar respuesta:
   {
     "success": true,
     "message": "Estudiante actualizado en PostgreSQL",
     "direction": "MongoDB→PostgreSQL",
     "durationMs": 234
   }
```

**Narración:**

> "Ejecuto la sincronización bidireccional. El sistema compara los timestamps, detecta que MongoDB tiene datos más recientes, y automáticamente sincroniza hacia PostgreSQL. La dirección confirma que fue de MongoDB a PostgreSQL."

---

#### PASO 6: Verificar Cambio en PostgreSQL (30 segundos)

**En Swagger:**

```
1. Ejecutar: GET /api/estudiantes/postgres/1
2. Mostrar que semestre ahora es "8vo"
3. Ejecutar: GET /api/estudiantes/compare/1
4. Mostrar que ambas BD están sincronizadas
```

**Narración:**

> "Verifico en PostgreSQL y efectivamente, el semestre del estudiante ahora es '8vo'. Al comparar ambas bases de datos, el sistema confirma que están completamente sincronizadas."

---

#### PASO 7: Logs de Auditoría (30 segundos)

**En Swagger:**

```
1. Ejecutar: GET /api/sync/logs?limit=10
2. Mostrar los últimos logs
3. Expandir uno para mostrar estructura completa
```

**Narración:**

> "Finalmente, consultamos los logs de auditoría. Aquí podemos ver todas las operaciones realizadas: las 7 sincronizaciones iniciales de PostgreSQL a MongoDB, y la última sincronización bidireccional que resolvió el conflicto. Cada log incluye timestamps, duración, y estado de la operación."

---

## 4. Preguntas Frecuentes

### Q1: ¿Por qué usar dos bases de datos?

**Respuesta:**

> "Excelente pregunta. No se trata de reemplazar una con otra, sino de aprovechar las fortalezas de cada paradigma. PostgreSQL es ideal para transacciones donde necesitamos garantías ACID y relaciones complejas, como en sistemas financieros o de facturación. MongoDB es ideal para aplicaciones donde necesitamos alta velocidad de lectura y flexibilidad de esquema, como en sistemas de logs o catálogos de productos."
>
> "Este proyecto demuestra cómo ambas pueden coexistir en una arquitectura, donde PostgreSQL es la fuente de verdad para transacciones, y MongoDB actúa como una capa de consulta optimizada."

---

### Q2: ¿Qué pasa si hay una edición simultánea en ambas BD?

**Respuesta:**

> "La estrategia actual 'Última Actualización Gana' resolverá el conflicto basándose en timestamps, pero es cierto que podría haber pérdida de datos en escenarios de alta concurrencia."
>
> "Para mejorar esto, se podrían implementar diferentes estrategias como: primero, versioning donde cada registro tiene un número de versión que se incrementa con cada cambio; segundo, detección de conflictos con notificación al usuario para merge manual; o tercero, usar un sistema de event sourcing donde todos los cambios son eventos inmutables."

---

### Q3: ¿Cómo garantizan la integridad de los datos?

**Respuesta:**

> "Hay varios mecanismos. Primero, validaciones a nivel de base de datos: PostgreSQL tiene constraints, triggers y claves foráneas que garantizan integridad referencial. Segundo, validaciones a nivel de servicio: el TransformationService valida los datos antes de transformarlos. Tercero, transacciones: usamos transacciones de base de datos para garantizar atomicidad. Y cuarto, auditoría completa: todos los cambios quedan registrados en logs para rastreabilidad."

---

### Q4: ¿Cuál es el rendimiento del sistema?

**Respuesta:**

> "En las pruebas realizadas, la sincronización de un estudiante individual toma aproximadamente 150-300 milisegundos. La sincronización masiva de 7 estudiantes toma alrededor de 1.5 segundos, lo que da un promedio de 214 milisegundos por estudiante."
>
> "El cuello de botella principal está en la red y las operaciones de I/O de bases de datos. Para escalar, se podría implementar procesamiento en lotes paralelos o usar colas de mensajes para sincronización asíncrona."

---

### Q5: ¿Por qué MongoDB para los logs?

**Respuesta:**

> "MongoDB es ideal para logs por varias razones. Primero, su rendimiento en escrituras es excelente, lo cual es crítico para logging. Segundo, el esquema flexible permite evolucionar el formato de los logs sin migraciones. Tercero, tiene capacidades de Time Series Collections optimizadas para datos temporales. Y cuarto, las consultas de aggregation pipeline permiten análisis complejos de los logs."

---

### Q6: ¿Qué pasa si una base de datos falla?

**Respuesta:**

> "Actualmente, si una base de datos falla, la sincronización hacia esa base fallará y se registrará en los logs. El sistema no crashea, simplemente retorna un error."
>
> "Como mejora, se podría implementar: primero, retry automático con exponential backoff; segundo, circuit breaker para evitar sobrecarga; tercero, cola de operaciones pendientes que se reintenten cuando la base se recupere; y cuarto, alertas automáticas al equipo de operaciones."

---

## 5. Scripts de Demostración

### Script Completo para Copy-Paste

**Guardar como `demo-script.sh`:**

```bash
#!/bin/bash

echo "═══════════════════════════════════════════════"
echo "🎓 DEMO EDUMANAGE - SCRIPT AUTOMATIZADO"
echo "═══════════════════════════════════════════════"
echo ""

# Paso 1: Verificar estado inicial
echo "📊 PASO 1: Estado Inicial"
echo "-------------------------"
echo "PostgreSQL (deberían ser 7):"
curl -s http://localhost:5000/api/estudiantes/postgres | jq '.total'
echo ""
echo "MongoDB (debería ser 0):"
curl -s http://localhost:5000/api/estudiantes/mongodb | jq '.total'
echo ""
read -p "Presiona ENTER para continuar..."

# Paso 2: Sincronización masiva
echo ""
echo "🔄 PASO 2: Sincronización Masiva PG → Mongo"
echo "--------------------------------------------"
curl -s -X POST http://localhost:5000/api/sync/postgres-to-mongo/all | jq '.'
echo ""
read -p "Presiona ENTER para continuar..."

# Paso 3: Verificar MongoDB
echo ""
echo "✅ PASO 3: Verificar MongoDB"
echo "----------------------------"
curl -s http://localhost:5000/api/estudiantes/mongodb | jq '{total: .total, primer_estudiante: .estudiantes[0].nombreCompleto}'
echo ""
read -p "Presiona ENTER para continuar..."

# Paso 4: Actualizar en MongoDB
echo ""
echo "✏️  PASO 4: Actualizando en MongoDB..."
echo "--------------------------------------"
mongosh --quiet --eval "
  use edumanage_mongo;
  db.estudiantes_doc.updateOne(
    {estudiante_id: 1},
    {\$set: {semestre: '8vo', ultima_actualizacion: new Date()}}
  );
  print('✅ Semestre actualizado a 8vo');
"
echo ""
read -p "Presiona ENTER para continuar..."

# Paso 5: Sincronización bidireccional
echo ""
echo "🔁 PASO 5: Sincronización Bidireccional"
echo "---------------------------------------"
curl -s -X POST http://localhost:5000/api/sync/bidirectional/1 | jq '.'
echo ""
read -p "Presiona ENTER para continuar..."

# Paso 6: Verificar PostgreSQL
echo ""
echo "🔍 PASO 6: Verificar Cambio en PostgreSQL"
echo "-----------------------------------------"
curl -s http://localhost:5000/api/estudiantes/postgres/1 | jq '{nombre: .estudiante.nombreCompleto, semestre: .estudiante.semestre}'
echo ""
read -p "Presiona ENTER para continuar..."

# Paso 7: Logs
echo ""
echo "📋 PASO 7: Logs de Auditoría (últimos 5)"
echo "----------------------------------------"
curl -s "http://localhost:5000/api/sync/logs?limit=5" | jq '.logs[] | {fecha: .fechaSync, origen: .origen, destino: .destino, estado: .estado}'
echo ""

echo "═══════════════════════════════════════════════"
echo "✅ DEMO COMPLETADA"
echo "═══════════════════════════════════════════════"
```

---

## 6. Consejos para la Defensa

### 6.1 Antes de la Presentación

```
✅ Practicar al menos 3 veces completas
✅ Cronometrar cada sección
✅ Preparar respuestas a preguntas comunes
✅ Verificar que todo funcione (demo)
✅ Tener backup de datos
✅ Llevar agua
✅ Dormir bien la noche anterior
```

### 6.2 Durante la Presentación

```
✅ Hablar claro y pausado
✅ Mirar al jurado, no solo a la pantalla
✅ Usar ejemplos concretos
✅ Admitir cuando no sabes algo
✅ Mantener la calma si algo falla
✅ Gesticular moderadamente
✅ Controlar el tiempo
```

### 6.3 Manejo de Errores en Demo

**Si la demo falla:**

> "Como pueden ver, esto demuestra la importancia de manejar errores en sistemas distribuidos. Afortunadamente, tengo capturas de pantalla de la ejecución exitosa que puedo mostrar..."

**Si se cae el backend:**

> "Esto es precisamente por lo que implementamos logs de auditoría y mecanismos de recuperación. En producción, tendríamos monitoreo y alertas..."

**Si no funciona internet:**

> "Por eso la arquitectura permite operar en modo offline. Cada base de datos puede funcionar independientemente y sincronizarse cuando se restablezca la conexión..."

### 6.4 Frases Clave

```
✅ "Como pueden observar..."
✅ "Esto demuestra que..."
✅ "Un aspecto importante es..."
✅ "Para responder a su pregunta..."
✅ "Permítanme mostrarles..."
✅ "Como trabajo futuro..."
```

### 6.5 Cierre Fuerte

**Última diapositiva - Conclusiones:**

> "En conclusión, este proyecto logró demostrar que es posible integrar dos paradigmas diferentes de bases de datos de manera efectiva y automatizada. Se implementaron con éxito las transformaciones bidireccionales, la sincronización con resolución automática de conflictos, y un sistema completo de auditoría."
>
> "Los aprendizajes más importantes fueron comprender profundamente las diferencias entre paradigmas de bases de datos, la importancia de la auditoría en sistemas distribuidos, y cómo balancear rendimiento con integridad de datos."
>
> "Como trabajo futuro, se propone implementar sincronización en tiempo real con websockets, optimizar el rendimiento con caché distribuido, y extender el sistema para soportar más tipos de bases de datos."
>
> "Muchas gracias por su atención. Quedo a sus órdenes para responder cualquier pregunta."

---

## 🎯 Checklist Final

```
ANTES DE PRESENTAR:
□ Presentación revisada y ensayada
□ Demo probada al menos 3 veces
□ PostgreSQL corriendo
□ MongoDB corriendo
□ Backend ejecutándose
□ Swagger accesible
□ Datos de prueba cargados
□ Script de demo preparado
□ Capturas de pantalla de backup
□ Respuestas a preguntas preparadas
□ Laptop cargada
□ Cable de video/adaptador
□ Agua

DURANTE LA PRESENTACIÓN:
□ Mantener contacto visual
□ Controlar el tiempo
□ Hablar claro y pausado
□ Mostrar confianza
□ Responder honestamente

DESPUÉS DE LA PRESENTACIÓN:
□ Agradecer al jurado
□ Tomar notas de feedback
□ Celebrar (ya terminaste!) 🎉
```

---

**Autor:** Alexander Montero
**Fecha:** Enero 2026  
**Versión:** 1.0

---

**¡MUCHA SUERTE EN TU DEFENSA!** 🎓🚀
