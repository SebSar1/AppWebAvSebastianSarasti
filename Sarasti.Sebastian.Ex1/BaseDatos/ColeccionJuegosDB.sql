/* ============================================================
   Examen Práctico - Sarasti Sebastian
   Base de datos: ColeccionJuegosDB
   Ejecutar en SQL Server Management Studio (con permisos de sysadmin)
   ============================================================ */

/* 1. Crear la base de datos si no existe */
IF DB_ID('ColeccionJuegosDB') IS NULL
BEGIN
    EXEC('CREATE DATABASE ColeccionJuegosDB');
END
GO

USE ColeccionJuegosDB;
GO

/* 2. Crear la tabla TBL_VIDEOJUEGOS */
IF OBJECT_ID('dbo.TBL_VIDEOJUEGOS', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TBL_VIDEOJUEGOS
    (
        ID               INT IDENTITY(1,1) NOT NULL,
        TITULO           VARCHAR(100)      NOT NULL,
        PLATAFORMA       VARCHAR(50)       NOT NULL,
        ANO_LANZAMIENTO  INT               NOT NULL,
        HORAS_JUGADAS    INT               NOT NULL,
        TERMINADO        VARCHAR(2)        NOT NULL,
        CONSTRAINT PK_TBL_VIDEOJUEGOS PRIMARY KEY (ID),
        CONSTRAINT CK_TBL_VIDEOJUEGOS_TERMINADO CHECK (TERMINADO IN ('SI','NO'))
    );
END
GO

/* 3. Crear el login y el usuario que usa la cadena de conexión */
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'Sarasti.Sebastian.Ex1')
BEGIN
    CREATE LOGIN [Sarasti.Sebastian.Ex1]
        WITH PASSWORD = 'Password123!', CHECK_POLICY = OFF, CHECK_EXPIRATION = OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'Sarasti.Sebastian.Ex1')
BEGIN
    CREATE USER [Sarasti.Sebastian.Ex1] FOR LOGIN [Sarasti.Sebastian.Ex1];
END
GO

EXEC sp_addrolemember 'db_owner', 'Sarasti.Sebastian.Ex1';
GO

/* 4. Datos de prueba (opcionales) */
IF NOT EXISTS (SELECT 1 FROM dbo.TBL_VIDEOJUEGOS)
BEGIN
    INSERT INTO dbo.TBL_VIDEOJUEGOS (TITULO, PLATAFORMA, ANO_LANZAMIENTO, HORAS_JUGADAS, TERMINADO)
    VALUES ('Fortnite',          'PC',             2017, 320, 'NO'),
           ('God of War',        'PlayStation 5',  2018,  45, 'SI'),
           ('Hollow Knight',     'Nintendo Switch',2017,  60, 'SI'),
           ('Elden Ring',        'PC',             2022, 110, 'NO');
END
GO

/* 5. Verificación */
SELECT * FROM dbo.TBL_VIDEOJUEGOS;
GO
