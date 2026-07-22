-- ============================================
-- 1. TABLA USUARIOS
-- ============================================
CREATE TABLE usuarios (
    id_usuario INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    rol VARCHAR(20) CHECK (rol IN ('ciudadano', 'conductor', 'admin')) NOT NULL,
    telefono VARCHAR(15),
    fecha_registro DATETIME DEFAULT GETDATE(),
    activo BIT DEFAULT 1
);
-- ============================================
-- 2. TABLA CIUDADANOS
-- ============================================
CREATE TABLE ciudadanos (
    id_ciudadano INT IDENTITY(1,1) PRIMARY KEY,
    id_usuario INT UNIQUE NOT NULL REFERENCES usuarios(id_usuario),
    domicilio_lat DECIMAL(10, 8),
    domicilio_lng DECIMAL(11, 8),
    direccion_texto VARCHAR(200),
    verificado BIT DEFAULT 0
);
-- ============================================
-- 3. TABLA CONDUCTORES
-- ============================================
CREATE TABLE conductores (
    id_conductor INT IDENTITY(1,1) PRIMARY KEY,
    id_usuario INT UNIQUE NOT NULL REFERENCES usuarios(id_usuario),
    licencia VARCHAR(20) NOT NULL,
    vehiculo_placa VARCHAR(10) NOT NULL,
    disponibilidad BIT DEFAULT 1,
    zona_asignada VARCHAR(50)
);
-- ============================================
-- 4. TABLA ADMINISTRADORES
-- ============================================
CREATE TABLE administradores (
    id_admin INT IDENTITY(1,1) PRIMARY KEY,
    id_usuario INT UNIQUE NOT NULL REFERENCES usuarios(id_usuario),
    area VARCHAR(50),
    nivel_acceso INT DEFAULT 1
);
-- ============================================
-- 5. TABLA REPORTES
-- ============================================
CREATE TABLE reportes (
    id_reporte INT IDENTITY(1,1) PRIMARY KEY,
    id_ciudadano INT NOT NULL REFERENCES ciudadanos(id_ciudadano),
    latitud DECIMAL(10, 8) NOT NULL,
    longitud DECIMAL(11, 8) NOT NULL,
    descripcion VARCHAR(MAX),
    foto_url VARCHAR(255),
    fecha_hora DATETIME DEFAULT GETDATE(),
    estado VARCHAR(20) CHECK (estado IN ('pendiente', 'en_proceso', 'resuelto', 'rechazado'))
            DEFAULT 'pendiente',
    prioridad VARCHAR(10) CHECK (prioridad IN ('alta', 'media', 'baja')) DEFAULT 'media',
    direccion_aproximada VARCHAR(200)
);
CREATE INDEX idx_reportes_coords ON reportes (latitud, longitud);
CREATE INDEX idx_reportes_estado ON reportes (estado);
-- ============================================
-- 6. TABLA SERVICIOS_ESPECIALES (SIN ON DELETE)
-- ============================================
CREATE TABLE servicios_especiales (
    id_servicio INT IDENTITY(1,1) PRIMARY KEY,
    id_reporte INT NOT NULL REFERENCES reportes(id_reporte),
    tipo_residuo VARCHAR(30) CHECK (tipo_residuo IN ('escombros', 'muebles', 'electronicos', 'otros'))
            NOT NULL,
    fecha_programada DATE NOT NULL,
    franja_horaria VARCHAR(20),
    estado_servicio VARCHAR(20) CHECK (estado_servicio IN ('programado', 'en_ruta', 'completado', 'cancelado'))
            DEFAULT 'programado',
    id_conductor_asignado INT REFERENCES conductores(id_conductor),
    observaciones VARCHAR(MAX),
    fecha_creacion DATETIME DEFAULT GETDATE()
);
CREATE INDEX idx_servicios_fecha ON servicios_especiales (fecha_programada);
CREATE INDEX idx_servicios_conductor ON servicios_especiales (id_conductor_asignado);
