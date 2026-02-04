-- =====================================================
-- SCRIPT DE INICIALIZACION - EDUMANAGE
-- Base de Datos: PostgreSQL
-- =====================================================

-- Eliminar tablas si existen (para reejecutar el script)
DROP TABLE IF EXISTS matriculas CASCADE;
DROP TABLE IF EXISTS estudiantes CASCADE;

-- =====================================================
-- TABLA: estudiantes
-- =====================================================
CREATE TABLE estudiantes (
    id SERIAL PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    apellido VARCHAR(100) NOT NULL,
    cedula VARCHAR(20) UNIQUE NOT NULL,
    email VARCHAR(150) UNIQUE NOT NULL,
    carrera VARCHAR(200) NOT NULL,
    semestre VARCHAR(10) NOT NULL,
    fecha_nacimiento DATE NOT NULL,
    fecha_ingreso DATE NOT NULL,
    estado VARCHAR(20) NOT NULL DEFAULT 'Activo',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Indices para estudiantes
CREATE INDEX idx_estudiantes_estado ON estudiantes(estado);
CREATE INDEX idx_estudiantes_carrera ON estudiantes(carrera);
CREATE UNIQUE INDEX idx_estudiantes_cedula ON estudiantes(cedula);
CREATE UNIQUE INDEX idx_estudiantes_email ON estudiantes(email);

-- =====================================================
-- TABLA: matriculas
-- =====================================================
CREATE TABLE matriculas (
    id SERIAL PRIMARY KEY,
    estudiante_id INTEGER NOT NULL,
    curso VARCHAR(200) NOT NULL,
    codigo_curso VARCHAR(20) NOT NULL,
    creditos INTEGER NOT NULL,
    fecha_matricula DATE NOT NULL,
    periodo_academico VARCHAR(20) NOT NULL,
    estado VARCHAR(20) NOT NULL DEFAULT 'En Curso',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (estudiante_id) REFERENCES estudiantes(id) ON DELETE CASCADE
);

-- Indices para matriculas
CREATE INDEX idx_matriculas_estudiante ON matriculas(estudiante_id);
CREATE INDEX idx_matriculas_curso ON matriculas(codigo_curso);
CREATE INDEX idx_matriculas_periodo ON matriculas(periodo_academico);
CREATE INDEX idx_matriculas_estado ON matriculas(estado);
CREATE UNIQUE INDEX idx_matriculas_unique ON matriculas(estudiante_id, codigo_curso, periodo_academico);

-- =====================================================
-- TRIGGER: Actualizar updated_at automaticamente
-- =====================================================
CREATE OR REPLACE FUNCTION update_updated_at_column()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = CURRENT_TIMESTAMP;
    RETURN NEW;
END;
$$ language 'plpgsql';

CREATE TRIGGER update_estudiantes_updated_at BEFORE UPDATE ON estudiantes
    FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();

CREATE TRIGGER update_matriculas_updated_at BEFORE UPDATE ON matriculas
    FOR EACH ROW EXECUTE FUNCTION update_updated_at_column();

-- =====================================================
-- DATOS DE PRUEBA
-- =====================================================

-- Insertar estudiantes
INSERT INTO estudiantes (nombre, apellido, cedula, email, carrera, semestre, fecha_nacimiento, fecha_ingreso, estado) VALUES
('Juan', 'Perez', '1234567890', 'juan.perez@universidad.edu', 'Ingenieria en Sistemas', '5to', '2002-03-15', '2020-09-01', 'Activo'),
('Maria', 'Garcia', '2345678901', 'maria.garcia@universidad.edu', 'Medicina', '3er', '2003-07-22', '2022-09-01', 'Activo'),
('Carlos', 'Rodriguez', '3456789012', 'carlos.rodriguez@universidad.edu', 'Derecho', '7mo', '2001-11-08', '2019-09-01', 'Activo'),
('Ana', 'Martinez', '4567890123', 'ana.martinez@universidad.edu', 'Arquitectura', '4to', '2002-05-30', '2021-09-01', 'Activo'),
('Luis', 'Hernandez', '5678901234', 'luis.hernandez@universidad.edu', 'Ingenieria Civil', '6to', '2001-09-12', '2020-03-01', 'Activo'),
('Sofia', 'Lopez', '6789012345', 'sofia.lopez@universidad.edu', 'Psicologia', '2do', '2004-01-25', '2023-09-01', 'Activo'),
('Pedro', 'Sanchez', '7890123456', 'pedro.sanchez@universidad.edu', 'Administracion', '8vo', '2000-12-03', '2018-09-01', 'Inactivo');

-- Insertar matriculas
INSERT INTO matriculas (estudiante_id, curso, codigo_curso, creditos, fecha_matricula, periodo_academico, estado) VALUES
-- Estudiante 1 (Juan Perez)
(1, 'Matematicas Avanzadas', 'MAT-301', 4, '2024-09-01', '2024-2', 'En Curso'),
(1, 'Bases de Datos', 'SIS-402', 5, '2024-09-01', '2024-2', 'En Curso'),
(1, 'Ingenieria de Software', 'SIS-403', 4, '2024-09-01', '2024-2', 'En Curso'),

-- Estudiante 2 (Maria Garcia)
(2, 'Anatomia Humana', 'MED-201', 6, '2024-09-01', '2024-2', 'En Curso'),
(2, 'Fisiologia', 'MED-202', 5, '2024-09-01', '2024-2', 'En Curso'),

-- Estudiante 3 (Carlos Rodriguez)
(3, 'Derecho Constitucional', 'DER-501', 4, '2024-09-01', '2024-2', 'Completada'),
(3, 'Derecho Penal', 'DER-502', 5, '2024-09-01', '2024-2', 'En Curso'),

-- Estudiante 4 (Ana Martinez)
(4, 'Diseno Arquitectonico', 'ARQ-301', 5, '2024-09-01', '2024-2', 'En Curso'),
(4, 'Estructuras', 'ARQ-302', 4, '2024-09-01', '2024-2', 'En Curso'),

-- Estudiante 5 (Luis Hernandez)
(5, 'Mecanica de Suelos', 'CIV-401', 5, '2024-09-01', '2024-2', 'En Curso'),
(5, 'Hidraulica', 'CIV-402', 4, '2024-09-01', '2024-2', 'En Curso'),

-- Estudiante 6 (Sofia Lopez)
(6, 'Psicologia General', 'PSI-101', 4, '2024-09-01', '2024-2', 'En Curso'),
(6, 'Neurociencias', 'PSI-102', 5, '2024-09-01', '2024-2', 'En Curso'),

-- Estudiante 7 (Pedro Sanchez)
(7, 'Gestion Empresarial', 'ADM-501', 4, '2024-03-01', '2024-1', 'Completada'),
(7, 'Marketing', 'ADM-502', 3, '2024-03-01', '2024-1', 'Completada');

-- =====================================================
-- COMENTARIOS FINALES
-- =====================================================
COMMENT ON TABLE estudiantes IS 'Tabla principal de estudiantes';
COMMENT ON TABLE matriculas IS 'Tabla de matriculas de los estudiantes';
COMMENT ON COLUMN estudiantes.estado IS 'Estado del estudiante: Activo o Inactivo';
COMMENT ON COLUMN matriculas.estado IS 'Estado de la matricula: En Curso, Completada, Cancelada';cd C:\Users\alexa\Documents\Proyectos\Web-Simple\edumanage-platform