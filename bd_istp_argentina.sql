/* =====================================================================
   BASE DE DATOS GENERAL - ISTP ARGENTINA (sin login por ahora)
   Tablas actuales: carreras, ciclos, secciones, personas, atenciones_topico
   (se irán agregando más tablas según las próximas tareas)
   ===================================================================== */

-- Si ya ejecutaste la versión anterior y quieres empezar limpio,
-- quita los comentarios de este bloque (BORRA la base bd_istp_argentina):
/*
USE master;
IF DB_ID(N'bd_istp_argentina') IS NOT NULL
BEGIN
    ALTER DATABASE bd_istp_argentina SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE bd_istp_argentina;
END
GO
*/

IF DB_ID(N'bd_istp_argentina') IS NULL
    CREATE DATABASE bd_istp_argentina;
GO
USE bd_istp_argentina;
GO

/* ---------- CATÁLOGOS (para los desplegables) ---------- */

CREATE TABLE dbo.carreras (
    id_carrera INT IDENTITY(1,1) NOT NULL,
    nombre     NVARCHAR(80) NOT NULL,
    CONSTRAINT pk_carreras PRIMARY KEY (id_carrera),
    CONSTRAINT uq_carreras_nombre UNIQUE (nombre)
);
GO

CREATE TABLE dbo.ciclos (
    id_ciclo INT          NOT NULL,          -- 1 a 5 (sin IDENTITY: el id es el número de ciclo)
    nombre   NVARCHAR(20) NOT NULL,
    CONSTRAINT pk_ciclos PRIMARY KEY (id_ciclo),
    CONSTRAINT uq_ciclos_nombre UNIQUE (nombre)
);
GO

CREATE TABLE dbo.secciones (
    id_seccion CHAR(1) NOT NULL,             -- A, B, C
    CONSTRAINT pk_secciones PRIMARY KEY (id_seccion)
);
GO

/* ---------- PERSONAS (a quien se atiende) ---------- */

CREATE TABLE dbo.personas (
    id_persona INT IDENTITY(1,1) NOT NULL,
    dni        CHAR(8)       NOT NULL,
    nombres    NVARCHAR(100) NOT NULL,
    apellidos  NVARCHAR(100) NOT NULL,
    id_carrera INT           NOT NULL,
    id_ciclo   INT           NOT NULL,
    id_seccion CHAR(1)       NOT NULL,
    CONSTRAINT pk_personas PRIMARY KEY (id_persona),
    CONSTRAINT uq_personas_dni UNIQUE (dni),
    CONSTRAINT fk_personas_carrera FOREIGN KEY (id_carrera) REFERENCES dbo.carreras(id_carrera),
    CONSTRAINT fk_personas_ciclo   FOREIGN KEY (id_ciclo)   REFERENCES dbo.ciclos(id_ciclo),
    CONSTRAINT fk_personas_seccion FOREIGN KEY (id_seccion) REFERENCES dbo.secciones(id_seccion)
);
GO

/* ---------- TÓPICO ---------- */

CREATE TABLE dbo.atenciones_topico (
    id_atencion     INT IDENTITY(1,1) NOT NULL,
    id_persona      INT           NOT NULL,
    fecha_hora      DATETIME2     NOT NULL CONSTRAINT df_topico_fecha DEFAULT SYSDATETIME(),
    motivo          NVARCHAR(250) NOT NULL,
    medicamento     NVARCHAR(100) NULL,
    es_alergico     BIT           NOT NULL CONSTRAINT df_topico_alergico DEFAULT 0,
    detalle_alergia NVARCHAR(250) NULL,
    seguro_salud    NVARCHAR(20)  NOT NULL CONSTRAINT df_topico_seguro DEFAULT 'NINGUNO',
    observacion     NVARCHAR(MAX) NULL,
    CONSTRAINT pk_atenciones_topico PRIMARY KEY (id_atencion),
    CONSTRAINT chk_topico_seguro CHECK (seguro_salud IN ('SIS','ESSALUD','EPS','NINGUNO')),
    CONSTRAINT fk_topico_persona FOREIGN KEY (id_persona) REFERENCES dbo.personas(id_persona)
);
GO

/* ---------- VISTA PARA LISTAR (GridView / Repeater / DataList) ---------- */

CREATE VIEW dbo.vw_atenciones_topico
AS
SELECT a.id_atencion,
       p.dni,
       p.nombres + N' ' + p.apellidos AS nombre_completo,
       c.nombre     AS carrera,
       ci.nombre    AS ciclo,
       p.id_seccion AS seccion,
       a.fecha_hora,
       a.motivo,
       a.medicamento,
       a.es_alergico,
       a.detalle_alergia,
       a.seguro_salud,
       a.observacion
  FROM dbo.atenciones_topico a
  INNER JOIN dbo.personas p  ON p.id_persona = a.id_persona
  INNER JOIN dbo.carreras c  ON c.id_carrera = p.id_carrera
  INNER JOIN dbo.ciclos   ci ON ci.id_ciclo  = p.id_ciclo;
GO

/* ---------- DATOS DE LOS CATÁLOGOS ---------- */

INSERT INTO dbo.carreras (nombre) VALUES
 (N'Computación e Informática'),
 (N'Administración'),
 (N'Contabilidad');

INSERT INTO dbo.ciclos (id_ciclo, nombre) VALUES
 (1, N'Primero'), (2, N'Segundo'), (3, N'Tercero'), (4, N'Cuarto'), (5, N'Quinto');

INSERT INTO dbo.secciones (id_seccion) VALUES ('A'), ('B'), ('C');
GO

/* ---------- DATOS DE PRUEBA ---------- */

INSERT INTO dbo.personas (dni, nombres, apellidos, id_carrera, id_ciclo, id_seccion) VALUES
 ('12345678', N'Juan Carlos',  N'Pérez Rojas',   1, 3, 'A'),
 ('87654321', N'María Elena',  N'Quispe Flores', 2, 1, 'B'),
 ('45612378', N'Luis Alberto', N'Mamani Torres', 3, 5, 'C');

INSERT INTO dbo.atenciones_topico (id_persona, motivo, medicamento, es_alergico, detalle_alergia, seguro_salud, observacion) VALUES
 (1, N'Dolor de cabeza',  N'Paracetamol 500 mg', 0, NULL,         'SIS',     N'Reposo 30 minutos'),
 (2, N'Dolor estomacal',  N'Buscapina',          1, N'Penicilina', 'ESSALUD', NULL),
 (3, N'Torcedura de pie', N'Ibuprofeno 400 mg',  0, NULL,         'NINGUNO', N'Se aplicó venda elástica');
GO

-- Consultas para llenar los desplegables:
-- SELECT id_carrera, nombre FROM dbo.carreras ORDER BY nombre;
-- SELECT id_ciclo,   nombre FROM dbo.ciclos   ORDER BY id_ciclo;
-- SELECT id_seccion         FROM dbo.secciones ORDER BY id_seccion;
