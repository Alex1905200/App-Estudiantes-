# 📦 GUÍA DE INSTALACIÓN - EduManage

Guía completa paso a paso para instalar y configurar el sistema EduManage en tu entorno local.

---

## 📋 Tabla de Contenidos

1. [Requisitos Previos](#requisitos-previos)
2. [Instalación de PostgreSQL](#instalación-de-postgresql)
3. [Instalación de MongoDB](#instalación-de-mongodb)
4. [Configuración del Backend](#configuración-del-backend)
5. [Configuración del Frontend](#configuración-del-frontend)
6. [Verificación de la Instalación](#verificación-de-la-instalación)
7. [Problemas Comunes](#problemas-comunes)

---

## 1. Requisitos Previos

### 1.1 Software Necesario

Antes de comenzar, asegúrate de tener instalado:

```
✅ Sistema Operativo:
   ├── Windows 10/11
   ├── Linux (Ubuntu 20.04+)
   └── macOS 11+

✅ Herramientas de Desarrollo:
   ├── Git 2.30+
   ├── Node.js 18+ (incluye npm)
   ├── .NET 8 SDK
   ├── Visual Studio Code (recomendado)
   └── Postman o similar (opcional)

✅ Bases de Datos:
   ├── PostgreSQL 14+
   └── MongoDB 6+
```

### 1.2 Enlaces de Descarga

| Software   | Enlace de Descarga                             |
| ---------- | ---------------------------------------------- |
| Git        | https://git-scm.com/downloads                  |
| Node.js    | https://nodejs.org/                            |
| .NET 8 SDK | https://dotnet.microsoft.com/download          |
| VS Code    | https://code.visualstudio.com/                 |
| PostgreSQL | https://www.postgresql.org/download/           |
| MongoDB    | https://www.mongodb.com/try/download/community |

### 1.3 Verificar Instalaciones

```bash
# Verificar Git
git --version
# Salida esperada: git version 2.x.x

# Verificar Node.js y npm
node --version
# Salida esperada: v18.x.x

npm --version
# Salida esperada: 9.x.x

# Verificar .NET
dotnet --version
# Salida esperada: 8.0.x

# Verificar PostgreSQL
psql --version
# Salida esperada: psql (PostgreSQL) 14.x

# Verificar MongoDB
mongod --version
# Salida esperada: db version v6.x.x
```

---

## 2. Instalación de PostgreSQL

### 2.1 Instalación en Windows

#### Paso 1: Descargar Instalador

1. Ir a https://www.postgresql.org/download/windows/
2. Descargar el instalador de PostgreSQL 14+
3. Ejecutar el instalador

#### Paso 2: Configurar durante la instalación

```
1. Componentes a instalar:
   ✅ PostgreSQL Server
   ✅ pgAdmin 4
   ✅ Command Line Tools
   ❌ Stack Builder (opcional)

2. Directorio de instalación:
   └── C:\Program Files\PostgreSQL\14

3. Directorio de datos:
   └── C:\Program Files\PostgreSQL\14\data

4. Puerto:
   └── 5432 (por defecto)

5. Contraseña del superusuario (postgres):
   └── [TU_CONTRASEÑA_SEGURA]
   ⚠️ IMPORTANTE: Recordar esta contraseña
```

#### Paso 3: Verificar instalación

```powershell
# Abrir PowerShell o CMD
psql --version

# Conectarse a PostgreSQL
psql -U postgres

# Deberías ver:
# Password for user postgres: [ingresar contraseña]
# psql (14.x)
# Type "help" for help.
# postgres=#
```

### 2.2 Crear Base de Datos

```sql
-- Conectarse a PostgreSQL
psql -U postgres

-- Crear la base de datos
CREATE DATABASE edumanage_db;

-- Verificar creación
\l

-- Conectarse a la base de datos
\c edumanage_db

-- Salir
\q
```

### 2.3 Ejecutar Script SQL

```powershell
# Navegar a la carpeta del proyecto
cd C:\Users\TU_USUARIO\edumanage-platform

# Ejecutar el script de inicialización
psql -U postgres -d edumanage_db -f database/postgresql/01_schema.sql

# Deberías ver mensajes como:
# CREATE TABLE
# CREATE INDEX
# CREATE TRIGGER
# INSERT 0 7
# INSERT 0 15
```

### 2.4 Verificar Datos de Prueba

```sql
-- Conectarse a la base de datos
psql -U postgres -d edumanage_db

-- Verificar estudiantes
SELECT id, nombre, apellido, email FROM estudiantes;

-- Verificar matrículas
SELECT id, estudiante_id, curso, creditos FROM matriculas;

-- Deberías ver 7 estudiantes y 15 matrículas
```

---

## 3. Instalación de MongoDB

### 3.1 Instalación en Windows

#### Paso 1: Descargar Instalador

1. Ir a https://www.mongodb.com/try/download/community
2. Seleccionar:
   - Version: 6.0 (o superior)
   - Platform: Windows
   - Package: MSI
3. Descargar y ejecutar

#### Paso 2: Configurar durante la instalación

```
1. Tipo de instalación:
   └── Complete

2. Service Configuration:
   ✅ Install MongoDB as a Service
   └── Service Name: MongoDB
   └── Data Directory: C:\Program Files\MongoDB\Server\6.0\data
   └── Log Directory: C:\Program Files\MongoDB\Server\6.0\log

3. MongoDB Compass:
   ✅ Install MongoDB Compass (GUI)
```

#### Paso 3: Agregar a PATH (si no se hizo automáticamente)

```powershell
# Agregar a las variables de entorno
# 1. Abrir "Variables de entorno del sistema"
# 2. En "Variables del sistema", buscar "Path"
# 3. Agregar: C:\Program Files\MongoDB\Server\6.0\bin
```

#### Paso 4: Verificar instalación

```powershell
# Verificar MongoDB
mongod --version

# Debería mostrar:
# db version v6.x.x

# Verificar cliente
mongosh --version

# Debería mostrar:
# 1.x.x
```

### 3.2 Iniciar MongoDB

#### Opción 1: Como Servicio (Recomendado)

```powershell
# Iniciar servicio
net start MongoDB

# Verificar estado
sc query MongoDB

# Detener servicio (cuando sea necesario)
net stop MongoDB
```

#### Opción 2: Manualmente

```powershell
# Crear carpeta de datos (si no existe)
mkdir C:\data\db

# Iniciar MongoDB
mongod --dbpath C:\data\db

# Mantener esta ventana abierta
```

### 3.3 Conectarse a MongoDB

```powershell
# Abrir nueva terminal
mongosh

# Deberías ver:
# Current Mongosh Log ID: ...
# Connecting to: mongodb://127.0.0.1:27017
# test>
```

### 3.4 Crear Base de Datos y Colecciones

```javascript
// En mongosh

// Usar/crear la base de datos
use edumanage_mongo

// Crear colección de estudiantes
db.createCollection("estudiantes_doc")

// Crear colección de logs
db.createCollection("sync_logs")

// Verificar colecciones
show collections

// Salir
exit
```

### 3.5 MongoDB Compass (Opcional - GUI)

1. Abrir MongoDB Compass
2. Conectar a: `mongodb://localhost:27017`
3. Deberías ver la base de datos `edumanage_mongo`
4. Con las colecciones `estudiantes_doc` y `sync_logs`

---

## 4. Configuración del Backend

### 4.1 Clonar el Repositorio

```bash
# Navegar a tu carpeta de proyectos
cd C:\Users\TU_USUARIO\Documents\Proyectos

# Clonar (o copiar si ya lo tienes)
# git clone <URL_REPOSITORIO>
# cd edumanage-platform
```

### 4.2 Configurar Cadenas de Conexión

```powershell
# Navegar a la carpeta del backend
cd backend\EduManage.API

# Editar appsettings.json
code appsettings.json
```

Actualiza las cadenas de conexión:

```json
{
  "ConnectionStrings": {
    "PostgreSQL": "Host=localhost;Port=5432;Database=edumanage_db;Username=postgres;Password=TU_PASSWORD_POSTGRES",
    "MongoDB": "mongodb://localhost:27017"
  },
  "MongoDbSettings": {
    "DatabaseName": "edumanage_mongo",
    "EstudiantesCollectionName": "estudiantes_doc",
    "SyncLogsCollectionName": "sync_logs"
  },
  "Cors": {
    "AllowedOrigins": ["http://localhost:5173", "http://localhost:3000"]
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

⚠️ **IMPORTANTE:** Reemplaza `TU_PASSWORD_POSTGRES` con la contraseña que configuraste en PostgreSQL.

### 4.3 Restaurar Paquetes

```powershell
# Volver a la carpeta backend
cd ..

# Restaurar paquetes NuGet
dotnet restore

# Deberías ver:
# Determining projects to restore...
# Restored ...
```

### 4.4 Compilar el Proyecto

```powershell
# Compilar
dotnet build

# Deberías ver:
# Build succeeded.
```

### 4.5 Ejecutar el Backend

```powershell
# Navegar a EduManage.API
cd EduManage.API

# Ejecutar
dotnet run

# Deberías ver:
# ═══════════════════════════════════════════════════
# 🎓 EduManage API iniciando...
# 📅 Fecha: ...
# 🌍 Entorno: Development
# 🔗 URL: http://localhost:5000
# 📚 Swagger: http://localhost:5000/swagger
# ═══════════════════════════════════════════════════
# info: Microsoft.Hosting.Lifetime[14]
#       Now listening on: http://localhost:5000
```

### 4.6 Verificar Backend

Abre tu navegador en:

- **Swagger UI:** http://localhost:5000/swagger
- **Health Check:** http://localhost:5000/
- **PostgreSQL Health:** http://localhost:5000/health/postgresql
- **MongoDB Health:** http://localhost:5000/health/mongodb

Todos deberían retornar estado "healthy".

---

## 5. Configuración del Frontend

### 5.1 Navegar a Frontend

```bash
# Abrir nueva terminal (dejar backend corriendo)
cd C:\Users\TU_USUARIO\Documents\Proyectos\edumanage-platform\frontend
```

### 5.2 Instalar Dependencias

```bash
# Instalar paquetes npm
npm install

# Deberías ver:
# added XXX packages
```

### 5.3 Configurar Variables de Entorno

```bash
# Crear archivo .env.development
code .env.development
```

Agregar:

```env
VITE_API_URL=http://localhost:5000/api
```

### 5.4 Ejecutar el Frontend

```bash
# Iniciar servidor de desarrollo
npm run dev

# Deberías ver:
# VITE v5.x.x ready in XXX ms
#
# ➜  Local:   http://localhost:5173/
# ➜  Network: use --host to expose
```

### 5.5 Verificar Frontend

Abre tu navegador en:

- **Frontend:** http://localhost:5173

---

## 6. Verificación de la Instalación

### 6.1 Health Checks

#### Verificar PostgreSQL

```bash
# Usando curl (Git Bash o PowerShell con curl)
curl http://localhost:5000/health/postgresql

# Respuesta esperada:
# {
#   "status": "healthy",
#   "database": "PostgreSQL",
#   "message": "Conexión exitosa a la base de datos"
# }
```

#### Verificar MongoDB

```bash
curl http://localhost:5000/health/mongodb

# Respuesta esperada:
# {
#   "status": "healthy",
#   "database": "MongoDB",
#   "message": "Conexión exitosa a la base de datos"
# }
```

### 6.2 Probar Sincronización

#### Paso 1: Ver estudiantes en PostgreSQL

```bash
curl http://localhost:5000/api/estudiantes/postgres

# Deberías ver la lista de 7 estudiantes
```

#### Paso 2: Ver estudiantes en MongoDB (debería estar vacío)

```bash
curl http://localhost:5000/api/estudiantes/mongodb

# Respuesta:
# {
#   "database": "MongoDB",
#   "total": 0,
#   "estudiantes": []
# }
```

#### Paso 3: Sincronizar TODOS de PostgreSQL a MongoDB

```bash
curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/all

# Respuesta esperada:
# {
#   "success": true,
#   "message": "Sincronización completa: 7 exitosos, 0 fallidos",
#   "processedCount": 7,
#   "failedCount": 0,
#   "direction": "PostgreSQL→MongoDB"
# }
```

#### Paso 4: Verificar en MongoDB

```bash
curl http://localhost:5000/api/estudiantes/mongodb

# Ahora deberías ver 7 estudiantes
```

#### Paso 5: Ver logs de sincronización

```bash
curl http://localhost:5000/api/sync/logs

# Deberías ver los logs de las 7 sincronizaciones
```

### 6.3 Probar desde Swagger

1. Abrir http://localhost:5000/swagger
2. Expandir `Estudiantes`
3. Probar `GET /api/estudiantes/postgres`
4. Probar `GET /api/estudiantes/mongodb`
5. Expandir `Sync`
6. Probar `POST /api/sync/postgres-to-mongo/1`
7. Ver el resultado de la sincronización

---

## 7. Problemas Comunes

### 7.1 PostgreSQL

#### Problema: "psql: error: connection to server failed"

**Solución:**

```powershell
# Verificar que el servicio esté corriendo
# Windows:
net start postgresql-x64-14

# Verificar puerto
netstat -an | findstr :5432
```

#### Problema: "password authentication failed"

**Solución:**

```powershell
# Verificar archivo pg_hba.conf
# Ubicación: C:\Program Files\PostgreSQL\14\data\pg_hba.conf

# Cambiar:
# host    all             all             127.0.0.1/32            scram-sha-256

# A:
# host    all             all             127.0.0.1/32            md5

# Reiniciar servicio
net stop postgresql-x64-14
net start postgresql-x64-14
```

#### Problema: "database does not exist"

**Solución:**

```sql
-- Conectarse a postgres
psql -U postgres

-- Crear la base de datos
CREATE DATABASE edumanage_db;

-- Salir y ejecutar script
\q
psql -U postgres -d edumanage_db -f database/postgresql/01_schema.sql
```

### 7.2 MongoDB

#### Problema: "mongod: command not found"

**Solución:**

```powershell
# Agregar a PATH
# Panel de Control > Sistema > Configuración avanzada del sistema
# Variables de entorno > Path > Agregar:
# C:\Program Files\MongoDB\Server\6.0\bin
```

#### Problema: "Failed to connect to 127.0.0.1:27017"

**Solución:**

```powershell
# Iniciar el servicio
net start MongoDB

# O manualmente:
mongod --dbpath C:\data\db
```

#### Problema: "Access denied" al crear carpetas

**Solución:**

```powershell
# Ejecutar PowerShell como Administrador
mkdir C:\data\db

# O usar otra ubicación:
mkdir C:\Users\TU_USUARIO\mongodata
mongod --dbpath C:\Users\TU_USUARIO\mongodata
```

### 7.3 Backend

#### Problema: "Unable to connect to any of the specified MySQL hosts"

Este error aparece cuando hay un typo en la configuración.

**Solución:**

```json
// Verificar appsettings.json
// Debe decir PostgreSQL, no MySQL
{
  "ConnectionStrings": {
    "PostgreSQL": "Host=localhost;Port=5432;..."
  }
}
```

#### Problema: "The certificate chain was issued by an authority that is not trusted"

**Solución:**

```json
// Agregar a la cadena de conexión:
"PostgreSQL": "Host=localhost;Port=5432;Database=edumanage_db;Username=postgres;Password=TU_PASSWORD;Trust Server Certificate=true"
```

#### Problema: Puerto 5000 ya está en uso

**Solución:**

```powershell
# Encontrar proceso usando el puerto
netstat -ano | findstr :5000

# Matar el proceso (reemplazar PID)
taskkill /F /PID <PID>

# O cambiar puerto en launchSettings.json
```

### 7.4 Frontend

#### Problema: "npm install" falla

**Solución:**

```bash
# Limpiar caché
npm cache clean --force

# Eliminar node_modules
rm -rf node_modules
rm package-lock.json

# Reinstalar
npm install
```

#### Problema: "CORS policy" error

**Solución:**

```json
// Verificar appsettings.json en backend
{
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:5173" // ← Debe coincidir con el puerto del frontend
    ]
  }
}
```

#### Problema: "Network request failed"

**Solución:**

```env
# Verificar .env.development
VITE_API_URL=http://localhost:5000/api

# NO usar:
# https://localhost:5000/api (sin https en desarrollo)
```

---

## 🎯 Siguiente Paso: Ejecutar Pruebas

Una vez instalado todo, puedes:

1. **Probar sincronización completa:**

```bash
   curl -X POST http://localhost:5000/api/sync/postgres-to-mongo/all
```

2. **Ver estadísticas:**

```bash
   curl http://localhost:5000/api/estudiantes/stats
   curl http://localhost:5000/api/sync/stats
```

3. **Comparar un estudiante:**

```bash
   curl http://localhost:5000/api/estudiantes/compare/1
```

---

## 📚 Recursos Adicionales

- **Documentación PostgreSQL:** https://www.postgresql.org/docs/
- **Documentación MongoDB:** https://www.mongodb.com/docs/
- **Documentación .NET:** https://learn.microsoft.com/dotnet/
- **Documentación React:** https://react.dev/

---

## ✅ Checklist de Instalación

```
□ PostgreSQL instalado y corriendo
□ Base de datos edumanage_db creada
□ Script SQL ejecutado (7 estudiantes, 15 matrículas)
□ MongoDB instalado y corriendo
□ Base de datos edumanage_mongo creada
□ Backend compila sin errores
□ Backend ejecutándose en http://localhost:5000
□ Swagger accesible en http://localhost:5000/swagger
□ Health checks retornan "healthy"
□ Frontend instalado (npm install completado)
□ Frontend ejecutándose en http://localhost:5173
□ Primera sincronización exitosa
```

---

**Autor:** Alexander Montero
**Fecha:** Enero 2026  
**Versión:** 1.0
