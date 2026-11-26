/* =========================================================================================
   SCRIPT INTEGRAL E IDEMPOTENTE: bd_instituto (Compatible con el backup bd_instituto.bak)
   PROYECTO: Tareagrupopal_modulo05 - IESTP Argentina (Sesiones 08, 09, 10 y 11)
   ========================================================================================= */

IF DB_ID(N'bd_instituto') IS NULL
BEGIN
    CREATE DATABASE [bd_instituto];
END
GO

USE [bd_instituto];
GO

-- 1. TABLA: dbo.personas
IF OBJECT_ID(N'dbo.personas', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.personas (
        id_persona INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_personas PRIMARY KEY,
        tipo_documento NVARCHAR(10) NOT NULL,
        numero_documento NVARCHAR(20) NOT NULL CONSTRAINT uq_personas_documento UNIQUE,
        nombres NVARCHAR(100) NOT NULL,
        apellidos NVARCHAR(100) NOT NULL,
        CONSTRAINT ck_personas_tipo_doc CHECK (tipo_documento IN ('DNI', 'CE', 'PASAPORTE'))
    );
END
GO

-- 2. TABLA: dbo.usuarios
IF OBJECT_ID(N'dbo.usuarios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.usuarios (
        id_usuario INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_usuarios PRIMARY KEY,
        id_persona INT NOT NULL CONSTRAINT UQ_usuarios_persona UNIQUE,
        dni_login NVARCHAR(20) NOT NULL CONSTRAINT UQ_usuarios_dni UNIQUE,
        correo NVARCHAR(100) NOT NULL CONSTRAINT UQ_usuarios_correo UNIQUE,
        clave_cifrada NVARCHAR(255) NULL,
        estado NVARCHAR(15) NOT NULL CONSTRAINT DF_usuarios_estado DEFAULT ('Activo'),
        ultimo_acceso DATETIME2 NULL,
        creado_el DATETIME2 NULL CONSTRAINT DF_usuarios_creado DEFAULT (SYSDATETIME()),
        actualizado_el DATETIME2 NULL CONSTRAINT DF_usuarios_actualizado DEFAULT (SYSDATETIME()),
        CONSTRAINT fk_usuarios_persona FOREIGN KEY (id_persona) REFERENCES dbo.personas(id_persona),
        CONSTRAINT ck_usuarios_estado CHECK (estado IN ('Activo', 'Inactivo', 'Bloqueado'))
    );
END
GO

-- 3. TABLA: dbo.roles
IF OBJECT_ID(N'dbo.roles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.roles (
        id_rol INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_roles PRIMARY KEY,
        nombre NVARCHAR(50) NOT NULL CONSTRAINT UQ_roles_nombre UNIQUE,
        descripcion NVARCHAR(MAX) NULL,
        estado NVARCHAR(15) NOT NULL CONSTRAINT DF_roles_estado DEFAULT ('Activo'),
        creado_el DATETIME2 NULL CONSTRAINT DF_roles_creado DEFAULT (SYSDATETIME()),
        CONSTRAINT ck_roles_estado CHECK (estado IN ('Activo', 'Inactivo'))
    );
END
GO

-- 4. TABLA: dbo.permisos_modulos
IF OBJECT_ID(N'dbo.permisos_modulos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.permisos_modulos (
        id_permiso INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_permisos_modulos PRIMARY KEY,
        nombre_modulo NVARCHAR(100) NOT NULL CONSTRAINT UQ_permisos_modulo UNIQUE,
        nivel_acceso NVARCHAR(20) NOT NULL,
        descripcion NVARCHAR(MAX) NULL
    );
END
GO

-- 5. TABLA: dbo.roles_permisos
IF OBJECT_ID(N'dbo.roles_permisos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.roles_permisos (
        id_rol INT NOT NULL,
        id_permiso INT NOT NULL,
        CONSTRAINT PK_roles_permisos PRIMARY KEY (id_rol, id_permiso),
        CONSTRAINT fk_rp_rol FOREIGN KEY (id_rol) REFERENCES dbo.roles(id_rol) ON DELETE CASCADE,
        CONSTRAINT fk_rp_permiso FOREIGN KEY (id_permiso) REFERENCES dbo.permisos_modulos(id_permiso) ON DELETE CASCADE
    );
END
GO

-- 6. TABLA: dbo.usuarios_roles
IF OBJECT_ID(N'dbo.usuarios_roles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.usuarios_roles (
        id_usuario INT NOT NULL,
        id_rol INT NOT NULL,
        estado NVARCHAR(15) NOT NULL CONSTRAINT DF_ur_estado DEFAULT ('Activo'),
        fecha_asignacion DATETIME2 NULL CONSTRAINT DF_ur_fecha DEFAULT (SYSDATETIME()),
        CONSTRAINT PK_usuarios_roles PRIMARY KEY (id_usuario, id_rol),
        CONSTRAINT fk_ur_usuario FOREIGN KEY (id_usuario) REFERENCES dbo.usuarios(id_usuario) ON DELETE CASCADE,
        CONSTRAINT fk_ur_rol FOREIGN KEY (id_rol) REFERENCES dbo.roles(id_rol) ON DELETE CASCADE,
        CONSTRAINT ck_ur_estado CHECK (estado IN ('Activo', 'Revocado'))
    );
END
GO

-- 7. TABLA: dbo.sesiones_login
IF OBJECT_ID(N'dbo.sesiones_login', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.sesiones_login (
        id_sesion UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_sesiones_id DEFAULT (NEWID()) CONSTRAINT PK_sesiones_login PRIMARY KEY,
        id_usuario INT NOT NULL,
        metodo_autenticacion NVARCHAR(20) NOT NULL,
        ip_origen NVARCHAR(45) NULL,
        fecha_inicio DATETIME2 NOT NULL CONSTRAINT DF_sesiones_inicio DEFAULT (SYSDATETIME()),
        fecha_expiracion DATETIME2 NOT NULL,
        estado NVARCHAR(15) NOT NULL CONSTRAINT DF_sesiones_estado DEFAULT ('Activa'),
        CONSTRAINT fk_sesiones_usuario FOREIGN KEY (id_usuario) REFERENCES dbo.usuarios(id_usuario) ON DELETE CASCADE,
        CONSTRAINT ck_sesiones_metodo CHECK (metodo_autenticacion IN ('DNI_LOCAL', 'GOOGLE_SSO')),
        CONSTRAINT ck_sesiones_estado CHECK (estado IN ('Activa', 'Expirada', 'Cerrada'))
    );
END
GO

-- 8. TABLA: dbo.especialidad
IF OBJECT_ID(N'dbo.especialidad', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.especialidad (
        id_especialidad INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_especialidad PRIMARY KEY,
        nombre NVARCHAR(100) NOT NULL,
        estado NVARCHAR(10) NOT NULL CONSTRAINT DF_especialidad_estado DEFAULT ('Activo'),
        CONSTRAINT ck_especialidad_estado CHECK (estado IN ('Activo', 'Inactivo'))
    );
END
GO

-- 9. TABLA: dbo.almacen
IF OBJECT_ID(N'dbo.almacen', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.almacen (
        id_almacen INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_almacen PRIMARY KEY,
        id_especialidad INT NOT NULL,
        nombre NVARCHAR(100) NOT NULL,
        ubicacion NVARCHAR(150) NULL,
        responsable NVARCHAR(100) NULL,
        estado NVARCHAR(10) NOT NULL CONSTRAINT DF_almacen_estado DEFAULT ('Activo'),
        CONSTRAINT fk_almacen_especialidad FOREIGN KEY (id_especialidad) REFERENCES dbo.especialidad(id_especialidad),
        CONSTRAINT ck_almacen_estado CHECK (estado IN ('Activo', 'Inactivo'))
    );
END
GO

-- 10. TABLA: dbo.ambiente
IF OBJECT_ID(N'dbo.ambiente', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ambiente (
        id_ambiente INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ambiente PRIMARY KEY,
        id_especialidad INT NOT NULL,
        nombre NVARCHAR(100) NOT NULL,
        estado NVARCHAR(10) NOT NULL CONSTRAINT DF_ambiente_estado DEFAULT ('Activo'),
        CONSTRAINT fk_ambiente_especialidad FOREIGN KEY (id_especialidad) REFERENCES dbo.especialidad(id_especialidad),
        CONSTRAINT ck_ambiente_estado CHECK (estado IN ('Activo', 'Inactivo'))
    );
END
GO

-- 11. TABLA: dbo.bien
IF OBJECT_ID(N'dbo.bien', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.bien (
        id_bien INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_bien PRIMARY KEY,
        id_almacen INT NOT NULL,
        cbi NVARCHAR(30) NULL CONSTRAINT UQ_bien_cbi UNIQUE,
        descripcion NVARCHAR(150) NOT NULL,
        tipo_bien NVARCHAR(50) NOT NULL,
        marca NVARCHAR(50) NULL,
        modelo NVARCHAR(50) NULL,
        serie NVARCHAR(50) NULL CONSTRAINT UQ_bien_serie UNIQUE,
        procedencia NVARCHAR(50) NULL,
        fecha_ingreso DATE NOT NULL CONSTRAINT DF_bien_fecha DEFAULT (CONVERT(DATE, GETDATE())),
        estado NVARCHAR(20) NOT NULL CONSTRAINT DF_bien_estado DEFAULT ('Bueno'),
        observacion NVARCHAR(MAX) NULL,
        CONSTRAINT fk_bien_almacen FOREIGN KEY (id_almacen) REFERENCES dbo.almacen(id_almacen),
        CONSTRAINT ck_bien_estado CHECK (estado IN ('Bueno', 'Regular', 'Malo', N'En reparación', 'De baja'))
    );
END
GO

-- 12. TABLA: dbo.incidencias
IF OBJECT_ID(N'dbo.incidencias', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.incidencias (
        id_incidencia INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_incidencias PRIMARY KEY,
        id_bien INT NOT NULL,
        reportador_id INT NOT NULL,
        tecnico_id INT NULL,
        fecha_reporte DATETIME2 NOT NULL CONSTRAINT DF_incidencias_fecha DEFAULT (SYSDATETIME()),
        fecha_cierre DATETIME2 NULL,
        tipo_falla NVARCHAR(100) NOT NULL,
        gravedad NVARCHAR(20) NULL CONSTRAINT DF_incidencias_gravedad DEFAULT ('Media'),
        descripcion NVARCHAR(MAX) NOT NULL,
        solucion_aplicada NVARCHAR(MAX) NULL,
        estado NVARCHAR(30) NULL CONSTRAINT DF_incidencias_estado DEFAULT ('Abierta'),
        CONSTRAINT fk_incidencias_bien FOREIGN KEY (id_bien) REFERENCES dbo.bien(id_bien),
        CONSTRAINT fk_incidencias_reportador FOREIGN KEY (reportador_id) REFERENCES dbo.usuarios(id_usuario),
        CONSTRAINT fk_incidencias_tecnico FOREIGN KEY (tecnico_id) REFERENCES dbo.usuarios(id_usuario),
        CONSTRAINT ck_incidencias_gravedad CHECK (gravedad IN ('Baja', 'Media', 'Alta', N'Crítica')),
        CONSTRAINT ck_incidencias_estado CHECK (estado IN ('Abierta', N'En diagnóstico', 'En espera de repuesto', 'Reparado', 'Baja Definitiva'))
    );
END
GO

-- 13. TABLA: dbo.requerimientos
IF OBJECT_ID(N'dbo.requerimientos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.requerimientos (
        id_requerimiento INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_requerimientos PRIMARY KEY,
        solicitante_id INT NOT NULL,
        tecnico_id INT NULL,
        id_ambiente INT NULL,
        tipo_servicio NVARCHAR(50) NOT NULL,
        prioridad NVARCHAR(20) NOT NULL CONSTRAINT DF_req_prioridad DEFAULT ('Media'),
        descripcion NVARCHAR(MAX) NOT NULL,
        fecha_solicitud DATETIME2 NOT NULL CONSTRAINT DF_req_fecha DEFAULT (SYSDATETIME()),
        fecha_atencion DATETIME2 NULL,
        estado NVARCHAR(30) NOT NULL CONSTRAINT DF_req_estado DEFAULT ('Pendiente'),
        observacion_resolucion NVARCHAR(MAX) NULL,
        CONSTRAINT fk_req_solicitante FOREIGN KEY (solicitante_id) REFERENCES dbo.usuarios(id_usuario),
        CONSTRAINT fk_req_tecnico FOREIGN KEY (tecnico_id) REFERENCES dbo.usuarios(id_usuario),
        CONSTRAINT fk_req_ambiente FOREIGN KEY (id_ambiente) REFERENCES dbo.ambiente(id_ambiente),
        CONSTRAINT ck_req_prioridad CHECK (prioridad IN ('Baja', 'Media', 'Alta', 'Urgente')),
        CONSTRAINT ck_req_estado CHECK (estado IN ('Pendiente', N'En revisión', 'Aprobado', 'Atendido', 'Rechazado'))
    );
END
GO

-- 14. TABLA: dbo.botica_medicamentos
IF OBJECT_ID(N'dbo.botica_medicamentos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.botica_medicamentos (
        id_medicamento INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_botica_medicamentos PRIMARY KEY,
        nombre NVARCHAR(100) NOT NULL,
        presentacion NVARCHAR(50) NOT NULL,
        stock_actual INT NOT NULL CONSTRAINT DF_botica_stock DEFAULT (0),
        fecha_vencimiento DATE NOT NULL,
        estado NVARCHAR(20) NULL CONSTRAINT DF_botica_estado DEFAULT ('Disponible'),
        CONSTRAINT ck_botica_stock CHECK (stock_actual >= 0),
        CONSTRAINT ck_botica_estado CHECK (estado IN ('Disponible', 'Por vencer', 'Agotado'))
    );
END
GO

-- 15. TABLA: dbo.atenciones_topico
IF OBJECT_ID(N'dbo.atenciones_topico', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.atenciones_topico (
        id_atencion_top INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_atenciones_topico PRIMARY KEY,
        persona_id INT NOT NULL,
        atendido_por_id INT NOT NULL,
        fecha_hora DATETIME2 NOT NULL CONSTRAINT DF_topico_fecha DEFAULT (SYSDATETIME()),
        motivo NVARCHAR(250) NOT NULL,
        medicamento_id INT NULL,
        es_alergico BIT NOT NULL CONSTRAINT DF_topico_alergico DEFAULT (0),
        detalle_alergia NVARCHAR(250) NULL,
        seguro_salud NVARCHAR(20) NULL CONSTRAINT DF_topico_seguro DEFAULT ('NINGUNO'),
        observacion NVARCHAR(MAX) NULL,
        CONSTRAINT fk_topico_persona FOREIGN KEY (persona_id) REFERENCES dbo.personas(id_persona),
        CONSTRAINT fk_topico_usuario FOREIGN KEY (atendido_por_id) REFERENCES dbo.usuarios(id_usuario),
        CONSTRAINT fk_topico_medicamento FOREIGN KEY (medicamento_id) REFERENCES dbo.botica_medicamentos(id_medicamento),
        CONSTRAINT ck_topico_seguro CHECK (seguro_salud IN ('SIS', 'ESSALUD', 'EPS', 'NINGUNO'))
    );
END
GO

-- 16. TABLA: dbo.atenciones_psicologia
IF OBJECT_ID(N'dbo.atenciones_psicologia', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.atenciones_psicologia (
        id_atencion_psico INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_atenciones_psicologia PRIMARY KEY,
        persona_id INT NOT NULL,
        psicologo_id INT NOT NULL,
        fecha_hora DATETIME2 NOT NULL CONSTRAINT DF_psico_fecha DEFAULT (SYSDATETIME()),
        motivo_consulta NVARCHAR(250) NOT NULL,
        observacion_notas NVARCHAR(MAX) NULL,
        estado_atencion NVARCHAR(30) NULL CONSTRAINT DF_psico_estado DEFAULT ('Pendiente'),
        CONSTRAINT fk_psico_persona FOREIGN KEY (persona_id) REFERENCES dbo.personas(id_persona),
        CONSTRAINT fk_psico_usuario FOREIGN KEY (psicologo_id) REFERENCES dbo.usuarios(id_usuario),
        CONSTRAINT ck_psico_estado CHECK (estado_atencion IN ('Pendiente', 'En proceso', 'Dado de Alta', 'Derivado externamente'))
    );
END
GO

/* =========================================================================================
   POBLACIÓN DE DATOS SEMILLA (Se ejecuta de forma segura sobre bd_instituto.bak restaurada)
   ========================================================================================= */

-- Roles Institucionales
IF NOT EXISTS (SELECT 1 FROM dbo.roles WHERE nombre = N'Administrador')
    INSERT INTO dbo.roles (nombre, descripcion, estado) VALUES (N'Administrador', N'Control total del sistema y gestión de usuarios', N'Activo');
IF NOT EXISTS (SELECT 1 FROM dbo.roles WHERE nombre = N'Docente')
    INSERT INTO dbo.roles (nombre, descripcion, estado) VALUES (N'Docente', N'Personal pedagógico de la institución', N'Activo');
IF NOT EXISTS (SELECT 1 FROM dbo.roles WHERE nombre = N'Enfermería (Tópico)')
    INSERT INTO dbo.roles (nombre, descripcion, estado) VALUES (N'Enfermería (Tópico)', N'Personal de salud encargado de tópico y botica', N'Activo');
IF NOT EXISTS (SELECT 1 FROM dbo.roles WHERE nombre = N'Psicología')
    INSERT INTO dbo.roles (nombre, descripcion, estado) VALUES (N'Psicología', N'Personal encargado del bienestar psicológico', N'Activo');
IF NOT EXISTS (SELECT 1 FROM dbo.roles WHERE nombre = N'Alumno')
    INSERT INTO dbo.roles (nombre, descripcion, estado) VALUES (N'Alumno', N'Estudiante matriculado en el instituto', N'Activo');

-- Actualizar contraseña del usuario semilla 12345678 de bd_instituto.bak
UPDATE dbo.usuarios SET clave_cifrada = N'123456' WHERE dni_login = N'12345678' AND clave_cifrada IS NULL;

-- Especialidades (Sesión 09)
IF NOT EXISTS (SELECT 1 FROM dbo.especialidad)
BEGIN
    INSERT INTO dbo.especialidad (nombre, estado) VALUES
    (N'COMPUTACIÓN E INFORMÁTICA', N'Activo'),
    (N'DESARROLLO DE SISTEMAS DE INFORMACIÓN', N'Activo'),
    (N'CONTABILIDAD', N'Activo'),
    (N'ADMINISTRACIÓN DE EMPRESAS', N'Activo'),
    (N'GESTIÓN ADMINISTRATIVA', N'Activo');
END

-- Medicamentos de Botica
IF NOT EXISTS (SELECT 1 FROM dbo.botica_medicamentos)
BEGIN
    INSERT INTO dbo.botica_medicamentos (nombre, presentacion, stock_actual, fecha_vencimiento, estado) VALUES
    (N'Paracetamol 500mg', N'Tableta Blíster x 10', 120, DATEADD(MONTH, 18, GETDATE()), N'Disponible'),
    (N'Ibuprofeno 400mg', N'Tableta Recubierta', 85, DATEADD(MONTH, 14, GETDATE()), N'Disponible'),
    (N'Loratadina 10mg', N'Tableta Antihistamínica', 45, DATEADD(MONTH, 12, GETDATE()), N'Disponible'),
    (N'Bismutol / Subsalicilato', N'Suspensión Oral 150ml', 15, DATEADD(MONTH, 2, GETDATE()), N'Por vencer'),
    (N'Alcohol Medicinal 70°', N'Frasco 500ml', 30, DATEADD(MONTH, 24, GETDATE()), N'Disponible');
END
GO
