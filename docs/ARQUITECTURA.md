# 🏗️ ARQUITECTURA DEL SISTEMA - EduManage

Documento técnico que describe la arquitectura completa del sistema de integración PostgreSQL + MongoDB.

---

## 📋 Tabla de Contenidos

1. [Arquitectura General](#arquitectura-general)
2. [Arquitectura por Capas](#arquitectura-por-capas)
3. [Flujo de Datos](#flujo-de-datos)
4. [Componentes del Sistema](#componentes-del-sistema)
5. [Patrones de Diseño](#patrones-de-diseño)
6. [Decisiones de Arquitectura](#decisiones-de-arquitectura)

---

## 1. Arquitectura General

### Diagrama de Alto Nivel

```
┌─────────────────────────────────────────────────────────────────┐
│                         FRONTEND LAYER                           │
│                                                                  │
│   ┌──────────────────────────────────────────────────────┐     │
│   │              React Application                        │     │
│   │  ┌────────────┐  ┌────────────┐  ┌────────────┐     │     │
│   │  │   Pages    │  │ Components │  │  Services  │     │     │
│   │  └────────────┘  └────────────┘  └────────────┘     │     │
│   └──────────────────────────────────────────────────────┘     │
│                              │                                   │
│                              │ HTTP/REST (Axios)                │
│                              ▼                                   │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                          API LAYER                               │
│                                                                  │
│   ┌──────────────────────────────────────────────────────┐     │
│   │              ASP.NET Core Web API                    │     │
│   │                                                       │     │
│   │  ┌────────────┐  ┌────────────┐  ┌────────────┐     │     │
│   │  │Controllers │  │ Middleware │  │   Swagger  │     │     │
│   │  └────────────┘  └────────────┘  └────────────┘     │     │
│   └──────────────────────────────────────────────────────┘     │
│                              │                                   │
│                              ▼                                   │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                      APPLICATION LAYER                           │
│                                                                  │
│   ┌──────────────────────────────────────────────────────┐     │
│   │               Business Logic Services                │     │
│   │                                                       │     │
│   │  ┌─────────────────────┐  ┌──────────────────┐      │     │
│   │  │TransformationService│  │   SyncService    │      │     │
│   │  │                     │  │                  │      │     │
│   │  │ • PG → Mongo        │  │ • Bidirectional  │      │     │
│   │  │ • Mongo → PG        │  │ • Conflict Res.  │      │     │
│   │  │ • Mapping Rules     │  │ • Audit Logs     │      │     │
│   │  └─────────────────────┘  └──────────────────┘      │     │
│   └──────────────────────────────────────────────────────┘     │
│                              │                                   │
│                              ▼                                   │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                       DOMAIN LAYER                               │
│                                                                  │
│   ┌──────────────────────────────────────────────────────┐     │
│   │              Domain Entities & Interfaces            │     │
│   │                                                       │     │
│   │  ┌────────────┐  ┌─────────────┐  ┌─────────────┐   │     │
│   │  │ Estudiante │  │  Matricula  │  │EstudianteDoc│   │     │
│   │  └────────────┘  └─────────────┘  └─────────────┘   │     │
│   │                                                       │     │
│   │  ┌────────────┐  ┌─────────────┐                    │     │
│   │  │  SyncLog   │  │ Interfaces  │                    │     │
│   │  └────────────┘  └─────────────┘                    │     │
│   └──────────────────────────────────────────────────────┘     │
│                              │                                   │
│                              ▼                                   │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                   INFRASTRUCTURE LAYER                           │
│                                                                  │
│   ┌───────────────────────┐      ┌───────────────────────┐     │
│   │   PostgreSQL Layer    │      │    MongoDB Layer      │     │
│   │                       │      │                       │     │
│   │  ┌─────────────────┐ │      │  ┌─────────────────┐  │     │
│   │  │  AppDbContext   │ │      │  │ MongoDbContext  │  │     │
│   │  │                 │ │      │  │                 │  │     │
│   │  │  • EF Core      │ │      │  │  • MongoDB      │  │     │
│   │  │  • Migrations   │ │      │  │    Driver       │  │     │
│   │  │  • Configs      │ │      │  │  • Collections  │  │     │
│   │  └─────────────────┘ │      │  └─────────────────┘  │     │
│   └───────────────────────┘      └───────────────────────┘     │
│              │                              │                   │
│              ▼                              ▼                   │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                       DATA LAYER                                 │
│                                                                  │
│   ┌───────────────────────┐      ┌───────────────────────┐     │
│   │     PostgreSQL        │◄────►│      MongoDB          │     │
│   │    (Relational)       │ Sync │    (Document)         │     │
│   │                       │      │                       │     │
│   │  • estudiantes        │      │  • estudiantes_doc    │     │
│   │  • matriculas         │      │  • sync_logs          │     │
│   └───────────────────────┘      └───────────────────────┘     │
└─────────────────────────────────────────────────────────────────┘
```

---

## 2. Arquitectura por Capas

### Diagrama de Proyectos .NET

```
┌─────────────────────────────────────────────────────────────┐
│                    EduManage Solution                        │
└─────────────────────────────────────────────────────────────┘
                            │
        ┌───────────────────┼───────────────────┐
        │                   │                   │
        ▼                   ▼                   ▼
┌──────────────┐   ┌──────────────┐   ┌──────────────┐
│EduManage.API │   │EduManage.Core│   │EduManage.    │
│              │   │              │   │Application   │
│ • Controllers│   │ • Entities   │   │              │
│ • Middleware │   │ • Interfaces │   │ • Services   │
│ • Program.cs │   │ • DTOs       │   │ • Validators │
└──────┬───────┘   └──────┬───────┘   └──────┬───────┘
       │                  │                  │
       │                  │                  │
       └──────────────────┼──────────────────┘
                          │
                          ▼
              ┌──────────────────────┐
              │EduManage.            │
              │Infrastructure        │
              │                      │
              │ • Data/PostgreSQL    │
              │ • Data/MongoDB       │
              │ • Configurations     │
              └──────────────────────┘
```

### Responsabilidades por Capa

#### 🎯 EduManage.API (Presentation Layer)

```
Responsabilidades:
├── Exponer endpoints HTTP
├── Validar requests
├── Manejar excepciones HTTP
├── Documentar API (Swagger)
├── Configurar middleware
└── Inyección de dependencias
```

#### 🧠 EduManage.Application (Application Layer)

```
Responsabilidades:
├── Lógica de negocio
├── Orquestación de operaciones
├── Transformación de datos
├── Sincronización
├── Validaciones de negocio
└── Coordinación entre capas
```

#### 💎 EduManage.Core (Domain Layer)

```
Responsabilidades:
├── Definir entidades de dominio
├── Reglas de negocio del dominio
├── Interfaces de servicios
├── Objetos de valor
├── Excepciones de dominio
└── Lógica de dominio pura
```

#### 🔌 EduManage.Infrastructure (Infrastructure Layer)

```
Responsabilidades:
├── Acceso a PostgreSQL (EF Core)
├── Acceso a MongoDB (Driver)
├── Configuración de entidades
├── Migraciones
├── Manejo de conexiones
└── Implementación de repositorios
```

---

## 3. Flujo de Datos

### Flujo de Sincronización: PostgreSQL → MongoDB

```
┌─────────────────────────────────────────────────────────────┐
│                    INICIO: Sincronización                    │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│  1. Controller recibe request                                │
│     POST /api/sync/postgres-to-mongo/{id}                   │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│  2. SyncService.SyncPostgresToMongoAsync(id)                │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│  3. Obtener estudiante de PostgreSQL                         │
│     AppDbContext.Estudiantes                                 │
│       .Include(e => e.Matriculas)                            │
│       .FirstOrDefaultAsync(e => e.Id == id)                  │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│  4. Verificar existencia en MongoDB                          │
│     MongoDbContext.EstudiantesDoc                            │
│       .Find(e => e.EstudianteId == id)                       │
└─────────────────────────────────────────────────────────────┘
                            │
            ┌───────────────┴───────────────┐
            │                               │
    ¿Existe en MongoDB?             ¿No existe?
            │                               │
            ▼                               ▼
┌────────────────────────┐    ┌────────────────────────┐
│ 5a. Comparar Timestamps│    │ 5b. Insertar Nuevo     │
│                        │    │                        │
│ IF PG.updated_at >     │    │ • Transformar          │
│    Mongo.ultima_act    │    │ • InsertOneAsync       │
│ THEN                   │    │                        │
│   • Transformar        │    └────────────────────────┘
│   • ReplaceOneAsync    │                │
│ ELSE                   │                │
│   • No sincronizar     │                │
└────────────────────────┘                │
            │                             │
            └─────────────┬───────────────┘
                          ▼
┌─────────────────────────────────────────────────────────────┐
│  6. TransformationService.TransformPostgresToMongo()        │
│                                                              │
│     Estudiante (Relacional)  →  EstudianteDoc (Documental) │
│                                                              │
│     • Concatenar nombre + apellido                          │
│     • Embeber matrículas en array                           │
│     • Agregar metadatos de sincronización                   │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│  7. Guardar en MongoDB                                       │
│     MongoDbContext.EstudiantesDoc.InsertOneAsync() o         │
│     MongoDbContext.EstudiantesDoc.ReplaceOneAsync()          │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│  8. Registrar en sync_logs                                   │
│     MongoDbContext.SyncLogs.InsertOneAsync()                │
│                                                              │
│     Log: {                                                   │
│       origen: "PostgreSQL",                                  │
│       destino: "MongoDB",                                    │
│       estado: "Exitosa",                                     │
│       duracion_ms: 245                                       │
│     }                                                        │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│  9. Retornar SyncResult al Controller                        │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│  10. Controller retorna HTTP 200 OK con resultado           │
└─────────────────────────────────────────────────────────────┘
```

### Flujo de Transformación de Datos

```
┌──────────────────────────────────────────────────────────────┐
│              TRANSFORMACIÓN: PostgreSQL → MongoDB            │
└──────────────────────────────────────────────────────────────┘

Entrada (PostgreSQL):
─────────────────────
estudiantes {
  id: 1,
  nombre: "Juan",
  apellido: "Pérez",
  cedula: "1234567890",
  email: "juan.perez@mail.com"
}

matriculas {
  { id: 1, estudiante_id: 1, curso: "Matemáticas", creditos: 4 },
  { id: 2, estudiante_id: 1, curso: "Física", creditos: 3 }
}

                    │
                    ▼
        ┌────────────────────────┐
        │ TransformationService  │
        │                        │
        │ 1. Concatenar nombres  │
        │ 2. Mapear campos       │
        │ 3. Embeber matrículas  │
        └────────────────────────┘
                    │
                    ▼

Salida (MongoDB):
─────────────────
{
  "_id": ObjectId("..."),
  "estudiante_id": 1,
  "nombre_completo": "Juan Pérez",
  "cedula": "1234567890",
  "email": "juan.perez@mail.com",
  "matriculas": [
    {
      "matricula_id": 1,
      "curso": "Matemáticas",
      "creditos": 4
    },
    {
      "matricula_id": 2,
      "curso": "Física",
      "creditos": 3
    }
  ],
  "ultima_actualizacion": ISODate("2026-01-30T10:30:00Z"),
  "origen_actualizacion": "PostgreSQL"
}
```

---

## 4. Componentes del Sistema

### 4.1 Controllers (API Endpoints)

#### SyncController

```csharp
Responsabilidades:
├── POST /api/sync/postgres-to-mongo/{id}
│   └── Sincronizar un estudiante (PG → Mongo)
│
├── POST /api/sync/postgres-to-mongo/all
│   └── Sincronizar todos los estudiantes (PG → Mongo)
│
├── POST /api/sync/mongo-to-postgres/{id}
│   └── Sincronizar un documento (Mongo → PG)
│
├── POST /api/sync/mongo-to-postgres/all
│   └── Sincronizar todos los documentos (Mongo → PG)
│
├── POST /api/sync/bidirectional/{id}
│   └── Sincronización bidireccional (última gana)
│
├── GET /api/sync/logs
│   └── Obtener logs de sincronización
│
└── GET /api/sync/stats
    └── Estadísticas de sincronización
```

#### EstudiantesController

```csharp
Responsabilidades:
├── GET /api/estudiantes/postgres
│   └── Listar todos los estudiantes (PostgreSQL)
│
├── GET /api/estudiantes/postgres/{id}
│   └── Obtener un estudiante específico (PostgreSQL)
│
├── GET /api/estudiantes/mongodb
│   └── Listar todos los documentos (MongoDB)
│
├── GET /api/estudiantes/mongodb/{id}
│   └── Obtener un documento específico (MongoDB)
│
├── GET /api/estudiantes/compare/{id}
│   └── Comparar datos entre ambas DBs
│
└── GET /api/estudiantes/stats
    └── Estadísticas generales
```

### 4.2 Services (Lógica de Negocio)

#### TransformationService

```csharp
public class TransformationService : ITransformationService
{
    Métodos:
    ├── TransformPostgresToMongo(Estudiante)
    │   └── Convierte modelo relacional → documental
    │
    ├── TransformMongoToPostgres(EstudianteDoc)
    │   └── Convierte modelo documental → relacional
    │
    ├── TransformMatriculaToEmbedded(Matricula)
    │   └── Convierte matrícula en subdocumento
    │
    └── TransformEmbeddedToMatricula(MatriculaEmbebida)
        └── Convierte subdocumento en entidad
}
```

#### SyncService

```csharp
public class SyncService : ISyncService
{
    Métodos:
    ├── SyncPostgresToMongoAsync(int id)
    │   └── Sincroniza PG → Mongo
    │
    ├── SyncAllPostgresToMongoAsync()
    │   └── Sincroniza todos PG → Mongo
    │
    ├── SyncMongoToPostgresAsync(string mongoId)
    │   └── Sincroniza Mongo → PG
    │
    ├── SyncAllMongoToPostgresAsync()
    │   └── Sincroniza todos Mongo → PG
    │
    ├── SyncBidirectionalAsync(int id)
    │   └── Sincronización bidireccional
    │
    ├── GetSyncLogsAsync(int limit)
    │   └── Obtener logs
    │
    └── Métodos privados auxiliares:
        ├── SincronizarMatriculasAsync()
        └── RegistrarLogAsync()
}
```

### 4.3 Entities (Modelos de Dominio)

#### PostgreSQL Entities

```csharp
Estudiante
├── Id: int (PK)
├── Nombre: string
├── Apellido: string
├── Cedula: string (Unique)
├── Email: string (Unique)
├── Carrera: string
├── Semestre: string
├── Estado: string
├── FechaNacimiento: DateTime
├── FechaIngreso: DateTime
├── CreatedAt: DateTime
├── UpdatedAt: DateTime
└── Matriculas: List<Matricula> (Navigation)

Matricula
├── Id: int (PK)
├── EstudianteId: int (FK)
├── Curso: string
├── CodigoCurso: string
├── Creditos: int
├── FechaMatricula: DateTime
├── PeriodoAcademico: string
├── Estado: string
├── CreatedAt: DateTime
├── UpdatedAt: DateTime
└── Estudiante: Estudiante (Navigation)
```

#### MongoDB Entities

```csharp
EstudianteDoc
├── Id: string (ObjectId)
├── EstudianteId: int
├── NombreCompleto: string
├── Cedula: string
├── Email: string
├── Carrera: string
├── Semestre: string
├── Estado: string
├── FechaNacimiento: DateTime
├── FechaIngreso: DateTime
├── Matriculas: List<MatriculaEmbebida>
├── UltimaActualizacion: DateTime
├── OrigenActualizacion: string
└── CreatedAt: DateTime

SyncLog
├── Id: string (ObjectId)
├── Origen: string
├── Destino: string
├── TipoOperacion: string
├── Entidad: string
├── EntidadId: string
├── Estado: string
├── Mensaje: string
├── ErrorDetalle: string?
├── RegistrosProcesados: int
├── RegistrosFallidos: int
├── DuracionMs: long
├── FechaSync: DateTime
└── IniciadoPor: string
```

---

## 5. Patrones de Diseño

### 5.1 Repository Pattern

```
Contexto: Abstracción del acceso a datos

Implementación:
├── AppDbContext (PostgreSQL)
│   └── Encapsula acceso a PostgreSQL
│
└── MongoDbContext (MongoDB)
    └── Encapsula acceso a MongoDB
```

### 5.2 Dependency Injection

```
Contexto: Inversión de control

Configuración en Program.cs:
├── builder.Services.AddScoped<ITransformationService, TransformationService>()
├── builder.Services.AddScoped<ISyncService, SyncService>()
├── builder.Services.AddDbContext<AppDbContext>()
└── builder.Services.AddSingleton<MongoDbContext>()
```

### 5.3 Service Layer Pattern

```
Contexto: Separación de lógica de negocio

Capas:
├── Controllers (Presentación)
│   └── Delegan a Services
│
└── Services (Negocio)
    └── Contienen la lógica
```

### 5.4 Strategy Pattern

```
Contexto: Diferentes estrategias de sincronización

Estrategias:
├── PostgreSQL → MongoDB
├── MongoDB → PostgreSQL
└── Bidireccional (última gana)
```

---

## 6. Decisiones de Arquitectura

### 6.1 ¿Por qué arquitectura en capas?

**Ventajas:**

- ✅ Separación de responsabilidades
- ✅ Facilita pruebas unitarias
- ✅ Código mantenible
- ✅ Bajo acoplamiento
- ✅ Alta cohesión

### 6.2 ¿Por qué Entity Framework Core?

**Para PostgreSQL:**

- ✅ ORM maduro y confiable
- ✅ LINQ para consultas
- ✅ Migraciones automáticas
- ✅ Change tracking
- ✅ Lazy/Eager loading

### 6.3 ¿Por qué MongoDB Driver directo?

**Para MongoDB:**

- ✅ Flexibilidad con documentos
- ✅ No necesita ORM pesado
- ✅ API nativa de MongoDB
- ✅ Mejor rendimiento
- ✅ Control total sobre queries

### 6.4 ¿Por qué sincronización por timestamps?

**Estrategia "última actualización gana":**

- ✅ Simple de implementar
- ✅ Fácil de entender
- ✅ Resolución automática de conflictos
- ✅ No requiere versioning complejo

### 6.5 ¿Por qué logs en MongoDB?

**Logs de sincronización:**

- ✅ MongoDB es rápido para escrituras
- ✅ Esquema flexible para logs
- ✅ Fácil consulta de auditoría
- ✅ No sobrecarga PostgreSQL

---

## 📊 Resumen de Tecnologías por Capa

```
┌─────────────────────┬──────────────────────────────────┐
│       Capa          │          Tecnologías             │
├─────────────────────┼──────────────────────────────────┤
│ Presentación        │ ASP.NET Core, Swagger            │
│ Aplicación          │ C#, AutoMapper                   │
│ Dominio             │ C# (POCOs)                       │
│ Infraestructura     │ EF Core, Npgsql, MongoDB.Driver  │
│ Base de Datos       │ PostgreSQL, MongoDB              │
└─────────────────────┴──────────────────────────────────┘
```

---

## 🎯 Conclusión

Esta arquitectura proporciona:

1. ✅ **Modularidad** - Componentes independientes
2. ✅ **Escalabilidad** - Fácil agregar nuevas funcionalidades
3. ✅ **Mantenibilidad** - Código organizado y documentado
4. ✅ **Testabilidad** - Capas aisladas para pruebas
5. ✅ **Flexibilidad** - Fácil cambiar implementaciones

---

**Autor:** Alexander Montero
**Fecha:** Enero 2026  
**Versión:** 1.0
