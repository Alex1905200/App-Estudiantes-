-- =====================================================
-- SCRIPT DE CREACIÓN DE BASE DE DATOS POSTGRESQL
-- Sistema: EduManage - Gestión Académica
-- Propósito: Crear tablas para estudiantes y matrículas
-- Autor: [Tu Nombre]
-- Fecha: Enero 2026
-- =====================================================

-- =====================================================
-- 1. ELIMINAR TABLAS SI EXISTEN (para desarrollo)
-- =====================================================
DROP TABLE IF EXISTS matriculas CASCADE;
DROP TABLE IF EXISTS estudiantes CASCADE;

-- =====================================================
-- 2. CREAR TABLA: estudiantes
-- Almacena información básica de los estudiantes
-- =====================================================
CREATE TABLE estudiantes (
    -- Identificador único del estudiante (clave primaria)
    id SERIAL PRIMARY KEY,
    
    -- Nombre completo del estudiante (obligatorio)
    nombre VARCHAR(100) NOT NULL,
    
    -- Apellido del estudiante (obligatorio)
    apellido VARCHAR(100) NOT NULL,
    
    -- Cédula o documento de identidad (único, obligatorio)
    cedula VARCHAR(20) NOT NULL UNIQUE,
    
    -- Correo electrónico institucional (único, obligatorio)
    email VARCHAR(150) NOT NULL UNIQUE,
    
    -- Carrera en la que está inscrito
    carrera VARCHAR(100) NOT NULL,
    
    -- Semestre actual (1ro, 2do, 3ro, etc.)
    semestre VARCHAR(10) NOT NULL,
    
    -- Fecha de nacimiento
    fecha_nacimiento DATE NOT NULL,
    
    -- Fecha de ingreso a la institución
    fecha_ingreso DATE NOT NULL DEFAULT CURRENT_DATE,
    
    -- Estado del estudiante (Activo/Inactivo)
    estado VARCHAR(20) NOT NULL DEFAULT 'Activo',
    
    -- Timestamp de creación del registro (automático)
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    
    -- Timestamp de última actualización (automático)
    updated_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    
    -- Constraint para validar el estado
    CONSTRAINT chk_estado CHECK (estado IN ('Activo', 'Inactivo'))
);

-- =====================================================
-- 3. CREAR TABLA: matriculas
-- Almacena las matrículas de estudiantes en cursos
-- =====================================================
CREATE TABLE matriculas (
    -- Identificador único de la matrícula (clave primaria)
    id SERIAL PRIMARY KEY,
    
    -- Referencia al estudiante (clave foránea)
    -- CASCADE: si se elimina el estudiante, se eliminan sus matrículas
    estudiante_id INTEGER NOT NULL,
    CONSTRAINT fk_estudiante
        FOREIGN KEY (estudiante_id)
        REFERENCES estudiantes(id)
        ON DELETE CASCADE
        ON UPDATE CASCADE,
    
    -- Nombre del curso
    curso VARCHAR(100) NOT NULL,
    
    -- Código del curso (ej: MAT-101)
    codigo_curso VARCHAR(20) NOT NULL,
    
    -- Número de créditos del curso
    creditos INTEGER NOT NULL,
    
    -- Fecha de matrícula
    fecha_matricula DATE NOT NULL DEFAULT CURRENT_DATE,
    
    -- Semestre en el que se tomó el curso
    periodo_academico VARCHAR(20) NOT NULL,
    
    -- Estado de la matrícula
    estado VARCHAR(20) NOT NULL DEFAULT 'Activa',
    
    -- Timestamp de creación del registro
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    
    -- Timestamp de última actualización
    updated_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    
    -- Constraint para validar créditos positivos
    CONSTRAINT chk_creditos CHECK (creditos > 0),
    
    -- Constraint para validar el estado de matrícula
    CONSTRAINT chk_estado_matricula CHECK (estado IN ('Activa', 'Completada', 'Cancelada'))
);

-- =====================================================
-- 4. CREAR ÍNDICES PARA OPTIMIZAR CONSULTAS
-- =====================================================

-- Índice para búsquedas por cédula
CREATE INDEX idx_estudiantes_cedula ON estudiantes(cedula);

-- Índice para búsquedas por email
CREATE INDEX idx_estudiantes_email ON estudiantes(email);

-- Índice para búsquedas por estado
CREATE INDEX idx_estudiantes_estado ON estudiantes(estado);

-- Índice para búsquedas por estudiante en matrículas
CREATE INDEX idx_matriculas_estudiante ON matriculas(estudiante_id);

-- Índice para búsquedas por código de curso
CREATE INDEX idx_matriculas_codigo ON matriculas(codigo_curso);

-- Índice para búsquedas por periodo académico
CREATE INDEX idx_matriculas_periodo ON matriculas(periodo_academico);

-- =====================================================
-- 5. FUNCIÓN PARA ACTUALIZAR updated_at AUTOMÁTICAMENTE
-- Esta función se ejecuta antes de cada UPDATE
-- =====================================================
CREATE OR REPLACE FUNCTION actualizar_updated_at()
RETURNS TRIGGER AS $$
BEGIN
    -- Establece updated_at con la fecha/hora actual
    NEW.updated_at = CURRENT_TIMESTAMP;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

-- =====================================================
-- 6. CREAR TRIGGERS PARA updated_at
-- Estos triggers llaman a la función antes de cada UPDATE
-- =====================================================

-- Trigger para tabla estudiantes
CREATE TRIGGER trigger_estudiantes_updated_at
    BEFORE UPDATE ON estudiantes
    FOR EACH ROW
    EXECUTE FUNCTION actualizar_updated_at();

-- Trigger para tabla matriculas
CREATE TRIGGER trigger_matriculas_updated_at
    BEFORE UPDATE ON matriculas
    FOR EACH ROW
    EXECUTE FUNCTION actualizar_updated_at();

-- =====================================================
-- 7. INSERTAR DATOS DE PRUEBA
-- =====================================================

-- Insertar estudiantes de ejemplo
INSERT INTO estudiantes (nombre, apellido, cedula, email, carrera, semestre, fecha_nacimiento, fecha_ingreso, estado)
VALUES
    ('Carlos Eduardo', 'Méndez', '1002345678', 'carlos.mendez@universidad.edu', 'Ingeniería de Sistemas', '7mo', '1998-05-15', '2021-02-10', 'Activo'),
    ('Ana María', 'Rodríguez', '1005678123', 'ana.rodriguez@universidad.edu', 'Medicina', '4to', '2000-08-22', '2022-09-01', 'Activo'),
    ('Juan Pablo', 'Duarte', '1009876543', 'juan.duarte@universidad.edu', 'Derecho', '2do', '2002-03-10', '2023-02-15', 'Inactivo'),
    ('Luisa Fernanda', 'López', '1001239876', 'luisa.lopez@universidad.edu', 'Arquitectura', '9no', '1997-11-30', '2020-08-20', 'Activo'),
    ('Roberto Carlos', 'Díaz', '1007654321', 'roberto.diaz@universidad.edu', 'Psicología', '5to', '1999-06-18', '2021-09-05', 'Activo'),
    ('Sofía Isabel', 'Castro', '1004321987', 'sofia.castro@universidad.edu', 'Ingeniería Industrial', '6to', '1998-12-25', '2021-02-10', 'Activo'),
    ('Miguel Ángel', 'Torres', '1008765432', 'miguel.torres@universidad.edu', 'Economía', '3ro', '2001-04-14', '2023-02-20', 'Inactivo');

-- Insertar matrículas de ejemplo
INSERT INTO matriculas (estudiante_id, curso, codigo_curso, creditos, fecha_matricula, periodo_academico, estado)
VALUES
    -- Matrículas para Carlos Eduardo Méndez
    (1, 'Bases de Datos Avanzadas', 'BD-401', 4, '2024-09-01', '2024-2', 'Activa'),
    (1, 'Ingeniería de Software', 'SW-402', 3, '2024-09-01', '2024-2', 'Activa'),
    (1, 'Inteligencia Artificial', 'IA-403', 4, '2024-09-01', '2024-2', 'Activa'),
    
    -- Matrículas para Ana María Rodríguez
    (2, 'Anatomía Humana II', 'MED-201', 5, '2024-09-01', '2024-2', 'Activa'),
    (2, 'Fisiología', 'MED-202', 4, '2024-09-01', '2024-2', 'Activa'),
    
    -- Matrículas para Juan Pablo Duarte
    (3, 'Derecho Civil I', 'DER-101', 3, '2024-02-15', '2024-1', 'Completada'),
    (3, 'Derecho Constitucional', 'DER-102', 4, '2024-02-15', '2024-1', 'Completada'),
    
    -- Matrículas para Luisa Fernanda López
    (4, 'Diseño Arquitectónico V', 'ARQ-501', 6, '2024-09-01', '2024-2', 'Activa'),
    (4, 'Urbanismo', 'ARQ-502', 4, '2024-09-01', '2024-2', 'Activa'),
    
    -- Matrículas para Roberto Carlos Díaz
    (5, 'Psicología Clínica', 'PSI-301', 4, '2024-09-01', '2024-2', 'Activa'),
    (5, 'Neuropsicología', 'PSI-302', 3, '2024-09-01', '2024-2', 'Activa'),
    
    -- Matrículas para Sofía Isabel Castro
    (6, 'Gestión de Producción', 'IND-301', 4, '2024-09-01', '2024-2', 'Activa'),
    (6, 'Control de Calidad', 'IND-302', 3, '2024-09-01', '2024-2', 'Activa'),
    
    -- Matrículas para Miguel Ángel Torres
    (7, 'Microeconomía', 'ECO-201', 4, '2024-02-20', '2024-1', 'Cancelada'),
    (7, 'Macroeconomía', 'ECO-202', 4, '2024-02-20', '2024-1', 'Cancelada');

-- =====================================================
-- 8. COMENTARIOS EN LAS TABLAS (Documentación)
-- =====================================================
COMMENT ON TABLE estudiantes IS 'Tabla que almacena la información de los estudiantes matriculados';
COMMENT ON TABLE matriculas IS 'Tabla que almacena las matrículas de estudiantes en cursos';

COMMENT ON COLUMN estudiantes.id IS 'Identificador único del estudiante';
COMMENT ON COLUMN estudiantes.cedula IS 'Documento de identidad único del estudiante';
COMMENT ON COLUMN estudiantes.updated_at IS 'Fecha y hora de la última actualización (automático)';

COMMENT ON COLUMN matriculas.estudiante_id IS 'Referencia al estudiante matriculado';
COMMENT ON COLUMN matriculas.creditos IS 'Número de créditos académicos del curso';

-- =====================================================
-- FIN DEL SCRIPT
-- =====================================================