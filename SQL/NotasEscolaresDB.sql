/* ============================================================
   Sistema de Registro de Notas Escolares - SQL Server
   Ejecute este script PRIMERO en SSMS: la aplicación se conecta a esta base.
   Atención: si ya existe, borra y recrea las tablas (se pierden los datos).
   ============================================================ */
IF DB_ID('NotasEscolaresDB') IS NULL CREATE DATABASE NotasEscolaresDB;
GO
USE NotasEscolaresDB;
GO

IF OBJECT_ID('dbo.Notas') IS NOT NULL DROP TABLE dbo.Notas;
IF OBJECT_ID('dbo.Materias') IS NOT NULL DROP TABLE dbo.Materias;
IF OBJECT_ID('dbo.Estudiantes') IS NOT NULL DROP TABLE dbo.Estudiantes;
GO

CREATE TABLE dbo.Estudiantes (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    Cedula          NVARCHAR(10)  NOT NULL,
    Nombres         NVARCHAR(80)  NOT NULL,
    Apellidos       NVARCHAR(80)  NOT NULL,
    Email           NVARCHAR(120) NULL,
    FechaNacimiento DATETIME2     NOT NULL,
    Activo          BIT           NOT NULL DEFAULT 1
);
CREATE UNIQUE INDEX IX_Estudiantes_Cedula ON dbo.Estudiantes(Cedula);

CREATE TABLE dbo.Materias (
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    Codigo   NVARCHAR(10)  NOT NULL,
    Nombre   NVARCHAR(100) NOT NULL,
    Docente  NVARCHAR(100) NULL,
    Creditos INT           NOT NULL DEFAULT 1
);
CREATE UNIQUE INDEX IX_Materias_Codigo ON dbo.Materias(Codigo);

CREATE TABLE dbo.Notas (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    EstudianteId INT           NOT NULL,
    MateriaId    INT           NOT NULL,
    Periodo      NVARCHAR(30)  NOT NULL,
    Valor        DECIMAL(4,2)  NOT NULL,
    Fecha        DATETIME2     NOT NULL,
    Observacion  NVARCHAR(250) NULL,
    CONSTRAINT FK_Notas_Estudiantes FOREIGN KEY (EstudianteId) REFERENCES dbo.Estudiantes(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Notas_Materias    FOREIGN KEY (MateriaId)    REFERENCES dbo.Materias(Id),
    CONSTRAINT CK_Nota_Valor CHECK (Valor >= 0 AND Valor <= 10)
);
CREATE UNIQUE INDEX IX_Notas_Est_Mat_Per ON dbo.Notas(EstudianteId, MateriaId, Periodo);
GO

/* ---------- Datos de prueba ---------- */
INSERT INTO dbo.Estudiantes (Cedula, Nombres, Apellidos, Email, FechaNacimiento) VALUES
('1710000001', N'Ana María',   N'Andrade Loor',   'ana.andrade@colegio.edu.ec',      '2009-03-14'),
('1710000002', N'Luis Felipe', N'Barrera Mena',   'luis.barrera@colegio.edu.ec',     '2009-07-22'),
('1710000003', N'Carla',       N'Cevallos Paz',   'carla.cevallos@colegio.edu.ec',   '2008-11-05'),
('1710000004', N'Diego',       N'Espinosa Rivas', 'diego.espinosa@colegio.edu.ec',   '2009-01-30'),
('1710000005', N'Valentina',   N'Flores Játiva',  'valentina.flores@colegio.edu.ec', '2009-09-09'),
('1710000006', N'Mateo',       N'Guerrero Tapia', 'mateo.guerrero@colegio.edu.ec',   '2008-05-18'),
('1710000007', N'Sofía',       N'Herrera Núñez',  'sofia.herrera@colegio.edu.ec',    '2009-12-02'),
('1710000008', N'Javier',      N'Iza Quishpe',    'javier.iza@colegio.edu.ec',       '2008-08-27');

INSERT INTO dbo.Materias (Codigo, Nombre, Docente, Creditos) VALUES
('MAT-101', N'Matemática',          N'Lic. Carlos Mena',    5),
('LEN-101', N'Lengua y Literatura', N'Lcda. Rosa Villacís', 4),
('CNA-101', N'Ciencias Naturales',  N'Ing. Marcelo Torres', 4),
('SOC-101', N'Estudios Sociales',   N'Lcda. Patricia Ruiz', 3),
('ING-101', N'Inglés',              N'Mgs. Daniel Ortiz',   3);

-- 3 notas (Parcial 1, Parcial 2, Examen Final) por estudiante y materia, entre 5.00 y 10.00
INSERT INTO dbo.Notas (EstudianteId, MateriaId, Periodo, Valor, Fecha)
SELECT e.Id, m.Id, p.Periodo,
       CAST(5 + (ABS(CHECKSUM(e.Id * 100 + m.Id * 10 + p.Orden)) % 501) / 100.0 AS DECIMAL(4,2)),
       DATEADD(DAY, -(4 - p.Orden) * 20, CAST(GETDATE() AS DATE))
FROM dbo.Estudiantes e
CROSS JOIN dbo.Materias m
CROSS JOIN (VALUES (N'Parcial 1',1), (N'Parcial 2',2), (N'Examen Final',3)) p(Periodo, Orden);
GO

/* ============================================================
   PROCEDIMIENTOS ALMACENADOS (CRUD)
   ============================================================ */

/* ---------------- ESTUDIANTES ---------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Estudiante_Listar @Filtro NVARCHAR(80) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Cedula, Nombres, Apellidos, Email, FechaNacimiento, Activo
    FROM dbo.Estudiantes
    WHERE @Filtro IS NULL
       OR Cedula LIKE '%' + @Filtro + '%'
       OR Nombres LIKE '%' + @Filtro + '%'
       OR Apellidos LIKE '%' + @Filtro + '%'
    ORDER BY Apellidos, Nombres;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Estudiante_Insertar
    @Cedula NVARCHAR(10), @Nombres NVARCHAR(80), @Apellidos NVARCHAR(80),
    @Email NVARCHAR(120) = NULL, @FechaNacimiento DATETIME2, @Activo BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Estudiantes WHERE Cedula = @Cedula)
        THROW 50001, 'Ya existe un estudiante con esa cédula.', 1;

    INSERT INTO dbo.Estudiantes (Cedula, Nombres, Apellidos, Email, FechaNacimiento, Activo)
    VALUES (@Cedula, @Nombres, @Apellidos, @Email, @FechaNacimiento, @Activo);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Estudiante_Actualizar
    @Id INT, @Cedula NVARCHAR(10), @Nombres NVARCHAR(80), @Apellidos NVARCHAR(80),
    @Email NVARCHAR(120) = NULL, @FechaNacimiento DATETIME2, @Activo BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Estudiantes WHERE Id = @Id)
        THROW 50002, 'El estudiante no existe.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Estudiantes WHERE Cedula = @Cedula AND Id <> @Id)
        THROW 50001, 'Ya existe un estudiante con esa cédula.', 1;

    UPDATE dbo.Estudiantes
    SET Cedula = @Cedula, Nombres = @Nombres, Apellidos = @Apellidos,
        Email = @Email, FechaNacimiento = @FechaNacimiento, Activo = @Activo
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Estudiante_Eliminar @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Estudiantes WHERE Id = @Id;   -- sus notas se eliminan en cascada
END
GO

/* ---------------- MATERIAS ---------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Materia_Listar @Filtro NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Codigo, Nombre, Docente, Creditos
    FROM dbo.Materias
    WHERE @Filtro IS NULL
       OR Codigo LIKE '%' + @Filtro + '%'
       OR Nombre LIKE '%' + @Filtro + '%'
       OR Docente LIKE '%' + @Filtro + '%'
    ORDER BY Nombre;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Materia_Insertar
    @Codigo NVARCHAR(10), @Nombre NVARCHAR(100), @Docente NVARCHAR(100) = NULL, @Creditos INT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Materias WHERE Codigo = @Codigo)
        THROW 50003, 'Ya existe una materia con ese código.', 1;

    INSERT INTO dbo.Materias (Codigo, Nombre, Docente, Creditos)
    VALUES (@Codigo, @Nombre, @Docente, @Creditos);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Materia_Actualizar
    @Id INT, @Codigo NVARCHAR(10), @Nombre NVARCHAR(100), @Docente NVARCHAR(100) = NULL, @Creditos INT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Materias WHERE Id = @Id)
        THROW 50004, 'La materia no existe.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Materias WHERE Codigo = @Codigo AND Id <> @Id)
        THROW 50003, 'Ya existe una materia con ese código.', 1;

    UPDATE dbo.Materias
    SET Codigo = @Codigo, Nombre = @Nombre, Docente = @Docente, Creditos = @Creditos
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Materia_Eliminar @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Notas WHERE MateriaId = @Id)
        THROW 50005, 'No se puede eliminar: la materia tiene notas registradas.', 1;

    DELETE FROM dbo.Materias WHERE Id = @Id;
END
GO

/* ---------------- NOTAS ---------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Nota_Listar @MateriaId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT n.Id, n.EstudianteId, n.MateriaId,
           e.Apellidos + ' ' + e.Nombres AS Estudiante,
           m.Nombre AS Materia, n.Periodo, n.Valor, n.Fecha, n.Observacion
    FROM dbo.Notas n
    JOIN dbo.Estudiantes e ON e.Id = n.EstudianteId
    JOIN dbo.Materias    m ON m.Id = n.MateriaId
    WHERE @MateriaId IS NULL OR @MateriaId = 0 OR n.MateriaId = @MateriaId
    ORDER BY m.Nombre, e.Apellidos, n.Periodo;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Nota_Insertar
    @EstudianteId INT, @MateriaId INT, @Periodo NVARCHAR(30),
    @Valor DECIMAL(4,2), @Fecha DATETIME2 = NULL, @Observacion NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Valor < 0 OR @Valor > 10
        THROW 50006, 'La nota debe estar entre 0 y 10.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Notas WHERE EstudianteId = @EstudianteId AND MateriaId = @MateriaId AND Periodo = @Periodo)
        THROW 50007, 'Ese estudiante ya tiene una nota en esa materia y periodo.', 1;

    INSERT INTO dbo.Notas (EstudianteId, MateriaId, Periodo, Valor, Fecha, Observacion)
    VALUES (@EstudianteId, @MateriaId, @Periodo, @Valor, ISNULL(@Fecha, SYSDATETIME()), @Observacion);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Nota_Actualizar
    @Id INT, @EstudianteId INT, @MateriaId INT, @Periodo NVARCHAR(30),
    @Valor DECIMAL(4,2), @Fecha DATETIME2, @Observacion NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Notas WHERE Id = @Id)
        THROW 50008, 'La nota no existe.', 1;
    IF @Valor < 0 OR @Valor > 10
        THROW 50006, 'La nota debe estar entre 0 y 10.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Notas WHERE Id <> @Id AND EstudianteId = @EstudianteId AND MateriaId = @MateriaId AND Periodo = @Periodo)
        THROW 50007, 'Ese estudiante ya tiene una nota en esa materia y periodo.', 1;

    UPDATE dbo.Notas
    SET EstudianteId = @EstudianteId, MateriaId = @MateriaId, Periodo = @Periodo,
        Valor = @Valor, Fecha = @Fecha, Observacion = @Observacion
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Nota_Eliminar @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Notas WHERE Id = @Id;
END
GO

/* ============================================================
   REPORTE DE NOTAS POR MATERIA
   Devuelve 2 resultados: (1) detalle por estudiante, (2) resumen.
   Aprueba con promedio >= 7. "Pendiente" si faltan notas de algún periodo.
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_ReporteNotasPorMateria @Codigo NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Materias WHERE Codigo = @Codigo)
        THROW 50004, 'La materia no existe.', 1;

    SELECT  e.Cedula,
            e.Apellidos + ' ' + e.Nombres AS Estudiante,
            MAX(CASE WHEN n.Periodo = 'Parcial 1'    THEN n.Valor END) AS Parcial1,
            MAX(CASE WHEN n.Periodo = 'Parcial 2'    THEN n.Valor END) AS Parcial2,
            MAX(CASE WHEN n.Periodo = 'Examen Final' THEN n.Valor END) AS ExamenFinal,
            CAST(AVG(n.Valor) AS DECIMAL(4,2)) AS Promedio,
            CASE WHEN COUNT(*) < 3 THEN 'Pendiente'
                 WHEN AVG(n.Valor) >= 7 THEN 'Aprobado'
                 ELSE 'Reprobado' END AS Estado
    INTO #Reporte
    FROM dbo.Notas n
    JOIN dbo.Estudiantes e ON e.Id = n.EstudianteId
    JOIN dbo.Materias    m ON m.Id = n.MateriaId
    WHERE m.Codigo = @Codigo
    GROUP BY e.Cedula, e.Apellidos, e.Nombres;

    -- 1) Detalle
    SELECT * FROM #Reporte ORDER BY Estudiante;

    -- 2) Resumen
    SELECT  @Codigo AS Materia,
            COUNT(*) AS Estudiantes,
            CAST(AVG(Promedio) AS DECIMAL(4,2)) AS PromedioGeneral,
            MAX(Promedio) AS NotaMaxima,
            MIN(Promedio) AS NotaMinima,
            SUM(CASE WHEN Estado = 'Aprobado'  THEN 1 ELSE 0 END) AS Aprobados,
            SUM(CASE WHEN Estado = 'Reprobado' THEN 1 ELSE 0 END) AS Reprobados,
            SUM(CASE WHEN Estado = 'Pendiente' THEN 1 ELSE 0 END) AS Pendientes
    FROM #Reporte;

    DROP TABLE #Reporte;
END
GO

/* ---------- Ejemplos de uso ---------- */
EXEC dbo.sp_ReporteNotasPorMateria @Codigo = 'MAT-101';
-- EXEC dbo.sp_ReporteNotasPorMateria @Codigo = 'ING-101';
-- EXEC dbo.sp_Estudiante_Listar;
-- EXEC dbo.sp_Nota_Listar @MateriaId = 1;
GO
