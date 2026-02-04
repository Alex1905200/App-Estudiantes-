# 🎓 EduManage - Sistema de Integración PostgreSQL + MongoDB

Sistema académico de integración y transformación de datos entre bases de datos relacionales (PostgreSQL) y documentales (MongoDB) para la gestión de estudiantes y matrículas.

## 📋 Descripción del Proyecto

Este proyecto demuestra la **integración bidireccional** entre dos paradigmas de bases de datos:

- **PostgreSQL**: Base de datos relacional con datos normalizados
- **MongoDB**: Base de datos NoSQL documental con datos desnormalizados

### Objetivo Académico

Implementar un sistema que permita:

1. ✅ Transformar datos entre modelos relacionales y documentales
2. ✅ Sincronizar datos bidireccionalemente
3. ✅ Resolver conflictos mediante estrategia "última actualización gana"
4. ✅ Auditar todas las operaciones de sincronización
5. ✅ Exponer funcionalidad mediante API REST

---

## 🏗️ Arquitectura del Sistema

### Arquitectura General

```
┌─────────────────────────────────────────────────────────┐
│                   Frontend (React)                       │
│                    TypeScript + Vite                     │
└────────────────────┬────────────────────────────────────┘
                     │ HTTP/REST
                     ▼
┌─────────────────────────────────────────────────────────┐
│              Backend API (.NET 8 / C#)                   │
│  ┌─────────────────────────────────────────────────┐   │
│  │            Controllers (API REST)                │   │
│  │  • EstudiantesController                         │   │
│  │  • SyncController                                │   │
│  └──────────────────┬──────────────────────────────┘   │
│                     ▼                                    │
│  ┌─────────────────────────────────────────────────┐   │
│  │          Services (Lógica de Negocio)            │   │
│  │  • TransformationService ⭐                       │   │
│  │  • SyncService ⭐                                 │   │
│  └──────────────────┬──────────────────────────────┘   │
│                     ▼                                    │
│  ┌─────────────────────────────────────────────────┐   │
│  │      Repositories (Acceso a Datos)               │   │
│  │  • PostgreSQL: AppDbContext (EF Core)            │   │
│  │  • MongoDB: MongoDbContext                       │   │
│  └──────────────────┬──────────────────────────────┘   │
└────────────────────┼────────────────────────────────────┘
                     │
        ┌────────────┴────────────┐
        ▼                         ▼
┌──────────────┐         ┌──────────────┐
│  PostgreSQL  │◄───────►│   MongoDB    │
│  (Relacional)│  Sync   │ (Documental) │
└──────────────┘         └──────────────┘
```

### Arquitectura por Capas (Backend)

```
EduManage.API
    │
    ├── Controllers (Capa de Presentación)
    │   ├── EstudiantesController
    │   └── SyncController
    │
    ▼
EduManage.Application (Capa de Aplicación)
    │
    ├── Services
    │   ├── TransformationService
    │   └── SyncService
    │
    ▼
EduManage.Core (Capa de Dominio)
    │
    ├── Entities
    │   ├── Estudiante
    │   ├── Matricula
    │   ├── EstudianteDoc
    │   └── SyncLog
    │
    └── Interfaces
        ├── ITransformationService
        └── ISyncService
    │
    ▼
EduManage.Infrastructure (Capa de Infraestructura)
    │
    ├── Data/PostgreSQL
    │   └── AppDbContext
    │
    └── Data/MongoDB
        └── MongoDbContext
```

---

## 🔄 Transformación de Datos

### Regla 1: PostgreSQL → MongoDB (Normalizado → Desnormalizado)

**Entrada (PostgreSQL - 2 tablas):**

```sql
-- Tabla: estudiantes
┌────┬────────┬──────────┬───────────────────────────┐
│ id │ nombre │ apellido │ email                     │
├────┼────────┼──────────┼───────────────────────────┤
│ 1  │ Juan   │ Pérez    │ juan.perez@universidad.edu│
└────┴────────┴──────────┴───────────────────────────┘

-- Tabla: matriculas
┌────┬──────────────┬────────────────┬──────────┐
│ id │estudiante_id │ curso          │ creditos │
├────┼──────────────┼────────────────┼──────────┤
│ 1  │ 1            │ Matemáticas    │ 4        │
│ 2  │ 1            │ Física         │ 3        │
└────┴──────────────┴────────────────┴──────────┘
```

**Salida (MongoDB - 1 documento):**

```json
{
  "_id": "507f1f77bcf86cd799439011",
  "estudiante_id": 1,
  "nombre_completo": "Juan Pérez",
  "email": "juan.perez@universidad.edu",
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
  "ultima_actualizacion": "2026-01-30T10:30:00Z",
  "origen_actualizacion": "PostgreSQL"
}
```

### Regla 2: MongoDB → PostgreSQL (Desnormalizado → Normalizado)

**Proceso inverso**: El documento único se separa en registros relacionados en tablas.

---

## 🔁 Sincronización Bidireccional

### Estrategia: "Última Actualización Gana"

```
┌─────────────────────────────────────────────────────┐
│            PROCESO DE SINCRONIZACIÓN                │
└─────────────────────────────────────────────────────┘

1. Obtener timestamps:
   - PostgreSQL: updated_at
   - MongoDB: ultima_actualizacion

2. Comparar timestamps:

   ┌──────────────────────────────────────┐
   │ SI PostgreSQL.updated_at > MongoDB   │
   │    → Sincronizar: PostgreSQL → Mongo │
   └──────────────────────────────────────┘

   ┌──────────────────────────────────────┐
   │ SI MongoDB.ultima_act > PostgreSQL   │
   │    → Sincronizar: Mongo → PostgreSQL │
   └──────────────────────────────────────┘

   ┌──────────────────────────────────────┐
   │ SI son iguales                       │
   │    → No sincronizar (ya está sync)   │
   └──────────────────────────────────────┘

3. Ejecutar transformación correspondiente

4. Guardar en base de datos destino

5. Registrar en sync_logs (MongoDB)
```

---

## 🛠️ Tecnologías Utilizadas

### Backend

- **.NET 8** - Framework principal
- **C#** - Lenguaje de programación
- **Entity Framework Core** - ORM para PostgreSQL
- **Npgsql** - Driver de PostgreSQL
- **MongoDB.Driver** - Driver de MongoDB
- **AutoMapper** - Mapeo de objetos
- **Swashbuckle** - Documentación Swagger

### Frontend

- **React 18** - Librería UI
- **TypeScript** - Tipado estático
- **Vite** - Build tool
- **Axios** - Cliente HTTP
- **React Router** - Navegación

### Bases de Datos

- **PostgreSQL 14+** - Base de datos relacional
- **MongoDB 6+** - Base de datos NoSQL

---

## 📦 Instalación

### Prerrequisitos

- Node.js 18+
- .NET 8 SDK
- PostgreSQL 14+
- MongoDB 6+
- Git

### 1. Clonar el repositorio

```bash
git clone <url-repositorio>
cd edumanage-platform
```

### 2. Configurar Backend

```bash
cd backend

# Restaurar paquetes
dotnet restore

# Configurar cadenas de conexión en appsettings.json
# Editar: backend/EduManage.API/appsettings.json
```

**Configuración de `appsettings.json`:**

```json
{
  "ConnectionStrings": {
    "PostgreSQL": "Host=localhost;Port=5432;Database=edumanage_db;Username=postgres;Password=TU_PASSWORD",
    "MongoDB": "mongodb://localhost:27017"
  },
  "MongoDbSettings": {
    "DatabaseName": "edumanage_mongo",
    "EstudiantesCollectionName": "estudiantes_doc",
    "SyncLogsCollectionName": "sync_logs"
  }
}
```

### 3. Crear Base de Datos PostgreSQL

```bash
# Conectarse a PostgreSQL
psql -U postgres

# Crear base de datos
CREATE DATABASE edumanage_db;

# Salir
\q

# Ejecutar script SQL
psql -U postgres -d edumanage_db -f database/postgresql/01_schema.sql
```

### 4. Configurar Frontend

```bash
cd ../frontend

# Instalar dependencias
npm install

# Configurar variables de entorno
# Crear archivo .env.development
```

**Contenido de `.env.development`:**

```env
VITE_API_URL=http://localhost:5000/api
```

---

## 🚀 Ejecución

### Ejecutar Backend

```bash
cd backend/EduManage.API
dotnet run
```

La API estará disponible en:

- 🔗 API: http://localhost:5000
- 📚 Swagger: http://localhost:5000/swagger

### Ejecutar Frontend

```bash
cd frontend
npm run dev
```

La aplicación estará disponible en:

- 🌐 Frontend: http://localhost:5173

---

## 📡 Endpoints de la API

### Health Checks

- `GET /` - Estado general de la API
- `GET /health/postgresql` - Verificar conexión PostgreSQL
- `GET /health/mongodb` - Verificar conexión MongoDB

### Estudiantes

- `GET /api/estudiantes/postgres` - Listar estudiantes de PostgreSQL
- `GET /api/estudiantes/postgres/{id}` - Obtener estudiante por ID
- `GET /api/estudiantes/mongodb` - Listar documentos de MongoDB
- `GET /api/estudiantes/mongodb/{id}` - Obtener documento por ID
- `GET /api/estudiantes/compare/{id}` - Comparar datos entre DBs
- `GET /api/estudiantes/stats` - Estadísticas generales

### Sincronización

- `POST /api/sync/postgres-to-mongo/{id}` - Sincronizar un estudiante (PG→Mongo)
- `POST /api/sync/postgres-to-mongo/all` - Sincronizar todos (PG→Mongo)
- `POST /api/sync/mongo-to-postgres/{id}` - Sincronizar un documento (Mongo→PG)
- `POST /api/sync/mongo-to-postgres/all` - Sincronizar todos (Mongo→PG)
- `POST /api/sync/bidirectional/{id}` - Sincronización bidireccional
- `GET /api/sync/logs` - Obtener logs de sincronización
- `GET /api/sync/stats` - Estadísticas de sincronización

---

## 🧪 Pruebas de Sincronización

### Ejemplo 1: Sincronizar de PostgreSQL a MongoDB

```bash
# Usando curl
curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/1
```

**Respuesta esperada:**

```json
{
  "success": true,
  "message": "Estudiante insertado en MongoDB",
  "processedCount": 1,
  "direction": "PostgreSQL→MongoDB",
  "durationMs": 245
}
```

### Ejemplo 2: Sincronización Bidireccional

```bash
curl -X POST http://localhost:5000/api/sync/bidirectional/1
```

---

## 📊 Estructura de la Base de Datos

### PostgreSQL (Modelo Relacional)

```sql
estudiantes
├── id (PK)
├── nombre
├── apellido
├── cedula (UNIQUE)
├── email (UNIQUE)
├── carrera
├── semestre
├── estado
├── created_at
└── updated_at

matriculas
├── id (PK)
├── estudiante_id (FK → estudiantes)
├── curso
├── codigo_curso
├── creditos
├── periodo_academico
├── created_at
└── updated_at
```

### MongoDB (Modelo Documental)

```javascript
estudiantes_doc {
  _id: ObjectId,
  estudiante_id: Number,
  nombre_completo: String,
  cedula: String,
  email: String,
  carrera: String,
  semestre: String,
  matriculas: [
    {
      matricula_id: Number,
      curso: String,
      creditos: Number,
      periodo_academico: String
    }
  ],
  ultima_actualizacion: Date,
  origen_actualizacion: String
}

sync_logs {
  _id: ObjectId,
  origen: String,
  destino: String,
  entidad: String,
  estado: String,
  mensaje: String,
  fecha_sync: Date,
  duracion_ms: Number
}
```

---

## 👨‍💻 Autor

[Tu Nombre]  
[Tu Universidad]  
Proyecto Académico - [Año]

---

## 📄 Licencia

Proyecto Académico - Uso Educativo
