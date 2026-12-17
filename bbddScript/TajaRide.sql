-- TajaRide | SQL Server
USE [master];
GO

IF DB_ID(N'TajaRide') IS NULL
    CREATE DATABASE [TajaRide];
GO

USE [TajaRide];
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;

DECLARE @InstalacionNueva bit = CASE WHEN EXISTS
    (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0) THEN 0 ELSE 1 END;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Tajamar
    IF OBJECT_ID(N'dbo.ROLESCHARLASTAJAMAR', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.ROLESCHARLASTAJAMAR(
            IDROLE int NOT NULL,
            ROLE nvarchar(50) NULL,
            CONSTRAINT PK_ROLESCHARLASTAJAMAR PRIMARY KEY CLUSTERED (IDROLE ASC)
        );
    END;

    IF OBJECT_ID(N'dbo.CURSOSTAJAMAR', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.CURSOSTAJAMAR(
            IDCURSO int NOT NULL,
            NOMBRE nvarchar(150) NULL,
            FECHAINICIO datetime NULL,
            FECHAFIN datetime NULL,
            ACTIVO bit NULL,
            CONSTRAINT PK_CURSOSTAJAMAR PRIMARY KEY CLUSTERED (IDCURSO ASC)
        );
    END;

    IF OBJECT_ID(N'dbo.USUARIOSTAJAMAR', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.USUARIOSTAJAMAR(
            IDUSUARIO int NOT NULL,
            NOMBRE nvarchar(70) NULL,
            APELLIDOS nvarchar(70) NULL,
            EMAIL nvarchar(70) NULL,
            ESTADO bit NULL,
            IMAGEN nvarchar(600) NULL,
            PASSWORD nvarchar(100) NULL,
            IDROLE int NULL,
            CONSTRAINT PK_USUARIOSTAJAMAR PRIMARY KEY CLUSTERED (IDUSUARIO ASC),
            CONSTRAINT u_mailuser UNIQUE NONCLUSTERED (EMAIL ASC),
            CONSTRAINT FK_USUARIOSTAJAMAR_ROLESCHARLASTAJAMAR FOREIGN KEY (IDROLE) REFERENCES dbo.ROLESCHARLASTAJAMAR (IDROLE)
        );
    END;

    IF OBJECT_ID(N'dbo.CURSOSUSUARIOSTAJAMAR', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.CURSOSUSUARIOSTAJAMAR(
            IDCURSOSUSUARIOS int NOT NULL,
            IDCURSO int NULL,
            IDUSUARIO int NULL,
            CONSTRAINT PK_CURSOSUSUARIOSTAJAMAR PRIMARY KEY CLUSTERED (IDCURSOSUSUARIOS ASC),
            CONSTRAINT u_idcurso_idusuario UNIQUE NONCLUSTERED (IDCURSO ASC, IDUSUARIO ASC),
            CONSTRAINT FK_CURSOSUSUARIOSTAJAMAR_CURSOSTAJAMAR FOREIGN KEY (IDCURSO) REFERENCES dbo.CURSOSTAJAMAR (IDCURSO),
            CONSTRAINT FK_CURSOSUSUARIOSTAJAMAR_USUARIOSTAJAMAR FOREIGN KEY (IDUSUARIO) REFERENCES dbo.USUARIOSTAJAMAR (IDUSUARIO)
        );
    END;

    -- Eventos y grupos
    IF OBJECT_ID(N'dbo.EVENTOS', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.EVENTOS (
            idEvento VARCHAR(255) NOT NULL,
            NombreEvento VARCHAR(255) NULL,
            CapacidadEvento VARCHAR(255) NULL,
            LocalizacionEvento VARCHAR(255) NULL,
            FechaEvento DATETIME NULL,
            OrganizadorEvento VARCHAR(255) NULL,
            CosteEvento VARCHAR(255) NULL,
            GrupoEvento BIT NULL,
            CONSTRAINT PK_EVENTOS PRIMARY KEY (idEvento)
        );
    END;

    IF OBJECT_ID(N'dbo.ASISTENTES', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.ASISTENTES (
            idAsistencia VARCHAR(255) NOT NULL,
            idEvento VARCHAR(255) NOT NULL,
            idUsuario INT NOT NULL,
            CONSTRAINT PK_ASISTENTES PRIMARY KEY (idAsistencia),
            CONSTRAINT UQ_ASISTENTES_EVENTO_USUARIO UNIQUE (idEvento, idUsuario),
            CONSTRAINT FK_ASISTENTES_EVENTOS FOREIGN KEY (idEvento) REFERENCES dbo.EVENTOS (idEvento),
            CONSTRAINT FK_ASISTENTES_USUARIOSTAJAMAR FOREIGN KEY (idUsuario) REFERENCES dbo.USUARIOSTAJAMAR (IDUSUARIO)
        );
    END;

    IF OBJECT_ID(N'dbo.GRUPOS', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.GRUPOS (
            idGrupo INT IDENTITY(1,1) NOT NULL,
            idEvento VARCHAR(255) NOT NULL,
            nombreGrupo VARCHAR(255) NULL,
            tamanoGrupo INT NULL,
            idUsuario INT NOT NULL,
            CONSTRAINT PK_GRUPOS PRIMARY KEY (idGrupo),
            CONSTRAINT FK_GRUPOS_EVENTOS FOREIGN KEY (idEvento) REFERENCES dbo.EVENTOS (idEvento),
            CONSTRAINT FK_GRUPOS_USUARIOSTAJAMAR FOREIGN KEY (idUsuario) REFERENCES dbo.USUARIOSTAJAMAR (IDUSUARIO)
        );
    END;

    IF OBJECT_ID(N'dbo.MIEMBROSGRUPO', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.MIEMBROSGRUPO (
            idMiembro INT IDENTITY(1,1) NOT NULL,
            idGrupo INT NOT NULL,
            idUsuario INT NOT NULL,
            estado VARCHAR(20) NOT NULL DEFAULT 'ACEPTADO',
            CONSTRAINT PK_MIEMBROSGRUPO PRIMARY KEY (idMiembro),
            CONSTRAINT UQ_MIEMBROSGRUPO_GRUPO_USUARIO UNIQUE (idGrupo, idUsuario),
            CONSTRAINT CK_MIEMBROSGRUPO_ESTADO CHECK (estado IN ('PENDIENTE', 'ACEPTADO')),
            CONSTRAINT FK_MIEMBROSGRUPO_GRUPOS FOREIGN KEY (idGrupo) REFERENCES dbo.GRUPOS (idGrupo),
            CONSTRAINT FK_MIEMBROSGRUPO_USUARIOSTAJAMAR FOREIGN KEY (idUsuario) REFERENCES dbo.USUARIOSTAJAMAR (IDUSUARIO)
        );
    END;

    IF COL_LENGTH('dbo.MIEMBROSGRUPO', 'estado') IS NULL
        ALTER TABLE dbo.MIEMBROSGRUPO ADD estado VARCHAR(20) NOT NULL DEFAULT 'ACEPTADO'
            CONSTRAINT CK_MIEMBROSGRUPO_ESTADO CHECK (estado IN ('PENDIENTE', 'ACEPTADO'));

    -- Viajes y reservas
    IF OBJECT_ID(N'dbo.COCHEUSUARIO', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.COCHEUSUARIO (
            idCoche INT IDENTITY(1,1) NOT NULL,
            idUsuario INT NOT NULL,
            capacidad VARCHAR(255) NULL,
            CONSTRAINT PK_COCHEUSUARIO PRIMARY KEY (idCoche),
            CONSTRAINT FK_COCHEUSUARIO_USUARIOSTAJAMAR FOREIGN KEY (idUsuario) REFERENCES dbo.USUARIOSTAJAMAR (IDUSUARIO)
        );
    END;

    IF OBJECT_ID(N'dbo.VIAJES', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.VIAJES (
            idViaje INT IDENTITY(1,1) NOT NULL,
            idCoche INT NOT NULL,
            inicio VARCHAR(255) NULL,
            destino VARCHAR(255) NULL,
            fechaViaje DATE NULL,
            horaSalida TIME NULL,
            tipoViaje VARCHAR(10) NOT NULL,
            observacionesViaje VARCHAR(255) NULL,
            CONSTRAINT PK_VIAJES PRIMARY KEY (idViaje),
            CONSTRAINT FK_VIAJES_COCHEUSUARIO FOREIGN KEY (idCoche) REFERENCES dbo.COCHEUSUARIO (idCoche)
        );
    END;

    IF OBJECT_ID(N'dbo.SOLICITUDES', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.SOLICITUDES (
            idSolicitud INT IDENTITY(1,1) NOT NULL,
            idUsuario INT NOT NULL,
            idViaje INT NOT NULL,
            estadoSolicitud VARCHAR(20) NOT NULL,
            tipoSolicitud VARCHAR(20) NOT NULL,
            mensajeSolicitud VARCHAR(255) NULL,
            CONSTRAINT PK_SOLICITUDES PRIMARY KEY (idSolicitud),
            CONSTRAINT CK_SOLICITUDES_ESTADO CHECK (estadoSolicitud IN ('PENDIENTE', 'ACEPTADA', 'CANCELADA')),
            CONSTRAINT CK_SOLICITUDES_TIPO CHECK (tipoSolicitud IN ('SOLICITUD', 'INVITACION')),
            CONSTRAINT FK_SOLICITUDES_USUARIOSTAJAMAR FOREIGN KEY (idUsuario) REFERENCES dbo.USUARIOSTAJAMAR (IDUSUARIO),
            CONSTRAINT FK_SOLICITUDES_VIAJES FOREIGN KEY (idViaje) REFERENCES dbo.VIAJES (idViaje)
        );
    END;

    IF OBJECT_ID(N'dbo.PASAJEROS', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.PASAJEROS (
            idPasajero INT IDENTITY(1,1) NOT NULL,
            idUsuario INT NOT NULL,
            idViaje INT NOT NULL,
            CONSTRAINT PK_PASAJEROS PRIMARY KEY (idPasajero),
            CONSTRAINT UQ_PASAJEROS_USUARIO_VIAJE UNIQUE (idUsuario, idViaje),
            CONSTRAINT FK_PASAJEROS_USUARIOSTAJAMAR FOREIGN KEY (idUsuario) REFERENCES dbo.USUARIOSTAJAMAR (IDUSUARIO),
            CONSTRAINT FK_PASAJEROS_VIAJES FOREIGN KEY (idViaje) REFERENCES dbo.VIAJES (idViaje)
        );
    END;

    -- Lista de espera
    IF OBJECT_ID(N'dbo.LISTA_ESPERA', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.LISTA_ESPERA (
            idListaEspera INT IDENTITY(1,1) NOT NULL,
            idViaje INT NOT NULL,
            idUsuario INT NOT NULL,
            fechaAlta DATETIME NOT NULL
            CONSTRAINT DF_LISTA_ESPERA_fechaAlta DEFAULT (GETDATE()),
            estado VARCHAR(20) NOT NULL
            CONSTRAINT DF_LISTA_ESPERA_estado DEFAULT ('EN_ESPERA'),
            CONSTRAINT PK_LISTA_ESPERA
            PRIMARY KEY CLUSTERED (idListaEspera ASC),
            CONSTRAINT UQ_LISTA_ESPERA_VIAJE_USUARIO
            UNIQUE (idViaje, idUsuario),
            CONSTRAINT CK_LISTA_ESPERA_estado
            CHECK (estado IN ('EN_ESPERA', 'ASIGNADA', 'CANCELADA')),
            CONSTRAINT FK_LISTA_ESPERA_VIAJES FOREIGN KEY (idViaje) REFERENCES dbo.VIAJES (idViaje),
            CONSTRAINT FK_LISTA_ESPERA_USUARIOSTAJAMAR FOREIGN KEY (idUsuario) REFERENCES dbo.USUARIOSTAJAMAR (IDUSUARIO)
        );
    END;

    IF OBJECT_ID(N'dbo.OFERTASESPERA', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.OFERTASESPERA (
            IdSolicitud INT NOT NULL PRIMARY KEY REFERENCES dbo.SOLICITUDES(idSolicitud),
            IdViaje INT NOT NULL REFERENCES dbo.VIAJES(idViaje),
            IdUsuario INT NOT NULL REFERENCES dbo.USUARIOSTAJAMAR(IDUSUARIO),
            VenceUtc DATETIME2 NOT NULL,
            Activa BIT NOT NULL DEFAULT 1
        );
    END;

    -- Mapas y puntos de recogida
    IF OBJECT_ID(N'dbo.UBICACIONESUSUARIO', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.UBICACIONESUSUARIO (
            idUbicacion INT IDENTITY(1,1) NOT NULL,
            idUsuario INT NOT NULL,
            latitud DECIMAL(9,6) NULL,
            longitud DECIMAL(9,6) NULL,
            CONSTRAINT PK_UBICACIONESUSUARIO PRIMARY KEY (idUbicacion),
            CONSTRAINT FK_UBICACIONESUSUARIO_USUARIOSTAJAMAR FOREIGN KEY (idUsuario) REFERENCES dbo.USUARIOSTAJAMAR (IDUSUARIO)
        );
    END;

    IF OBJECT_ID(N'dbo.PUNTOSRECOGIDA', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.PUNTOSRECOGIDA (
            idSolicitud INT NOT NULL,
            latitud DECIMAL(9,6) NOT NULL,
            longitud DECIMAL(9,6) NOT NULL,
            puntoEncuentro NVARCHAR(255) NULL,
            horaRecogida TIME(0) NULL,
            observacionesRecogida NVARCHAR(500) NULL,
            propuestoPor VARCHAR(10) NOT NULL
            CONSTRAINT DF_PUNTOSRECOGIDA_propuestoPor DEFAULT 'PASAJERO',
            CONSTRAINT PK_PUNTOSRECOGIDA PRIMARY KEY (idSolicitud),
            CONSTRAINT FK_PUNTOSRECOGIDA_SOLICITUDES FOREIGN KEY (idSolicitud)
            REFERENCES dbo.SOLICITUDES(idSolicitud) ON DELETE CASCADE,
            CONSTRAINT CK_PUNTOSRECOGIDA_latitud CHECK (latitud BETWEEN -90 AND 90),
            CONSTRAINT CK_PUNTOSRECOGIDA_longitud CHECK (longitud BETWEEN -180 AND 180),
            CONSTRAINT CK_PUNTOSRECOGIDA_propuestoPor CHECK (propuestoPor IN ('PASAJERO', 'CONDUCTOR'))
        );
    END;

    -- Notificaciones y Web Push
    IF OBJECT_ID(N'dbo.NOTIFICACIONES', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.NOTIFICACIONES (
            IdNotificacion INT IDENTITY PRIMARY KEY,
            IdUsuario INT NOT NULL REFERENCES dbo.USUARIOSTAJAMAR(IDUSUARIO),
            Titulo NVARCHAR(120) NOT NULL,
            Mensaje NVARCHAR(500) NOT NULL,
            Tipo VARCHAR(40) NOT NULL,
            FechaCreacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            Leida BIT NOT NULL DEFAULT 0,
            UrlDestino NVARCHAR(255) NOT NULL
        );
    END;

    IF OBJECT_ID(N'dbo.SUSCRIPCIONESPUSH', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.SUSCRIPCIONESPUSH (
            IdSuscripcion INT IDENTITY PRIMARY KEY,
            IdUsuario INT NOT NULL REFERENCES dbo.USUARIOSTAJAMAR(IDUSUARIO),
            Endpoint VARCHAR(1600) COLLATE Latin1_General_100_BIN2 NOT NULL UNIQUE,
            P256dh VARCHAR(100) NOT NULL,
            Auth VARCHAR(32) NOT NULL,
            FechaRegistro DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
            Activa BIT NOT NULL DEFAULT 1
        );
    END;

    -- Perfil
    IF OBJECT_ID(N'dbo.PERFILESTAJARIDE', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.PERFILESTAJARIDE (
            IdUsuario int NOT NULL PRIMARY KEY REFERENCES dbo.USUARIOSTAJAMAR(IDUSUARIO),
            Localidad nvarchar(80) NULL,
            Descripcion nvarchar(300) NULL,
            Foto varchar(max) NULL,
            Preferencias int NOT NULL DEFAULT 0 CHECK (Preferencias BETWEEN 0 AND 63 AND (Preferencias & 6) <> 6),
            Avisos int NOT NULL DEFAULT 47 CHECK ((Avisos & 47) = Avisos),
            Visibilidad int NOT NULL DEFAULT 1 CHECK (Visibilidad BETWEEN 0 AND 15)
        );
    END;

    -- Índices de consulta y unicidad filtrada
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.MIEMBROSGRUPO') AND name = N'IX_MIEMBROSGRUPO_grupo_estado')
        EXEC(N'CREATE INDEX IX_MIEMBROSGRUPO_grupo_estado ON dbo.MIEMBROSGRUPO (idGrupo, estado);');

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.NOTIFICACIONES') AND name = N'IX_Avisos_Usuario')
        CREATE INDEX IX_Avisos_Usuario ON dbo.NOTIFICACIONES(IdUsuario, IdNotificacion DESC);

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.SUSCRIPCIONESPUSH') AND name = N'IX_Push_Usuario')
        CREATE INDEX IX_Push_Usuario ON dbo.SUSCRIPCIONESPUSH(IdUsuario, Activa);

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.OFERTASESPERA') AND name = N'IX_Oferta_Activa')
        CREATE UNIQUE INDEX IX_Oferta_Activa ON dbo.OFERTASESPERA(IdViaje,IdUsuario) WHERE Activa=1;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.OFERTASESPERA') AND name = N'IX_Oferta_Vence')
        CREATE INDEX IX_Oferta_Vence ON dbo.OFERTASESPERA(Activa,VenceUtc);

    -- Datos iniciales, solo al crear el esquema desde cero.
    IF @InstalacionNueva = 1
    BEGIN
        INSERT INTO dbo.ROLESCHARLASTAJAMAR VALUES (1, N'PROFESOR');
        INSERT INTO dbo.ROLESCHARLASTAJAMAR VALUES (2, N'ALUMNO');
        INSERT INTO dbo.ROLESCHARLASTAJAMAR VALUES (3, N'ADMINISTRADOR');

        INSERT INTO dbo.CURSOSTAJAMAR ([IDCURSO], [NOMBRE], [FECHAINICIO], [FECHAFIN], [ACTIVO])
        VALUES (3597, N'Master Desarrollo 2026-2027', CAST(N'2026-10-01T00:00:00.000' AS DateTime), CAST(N'2026-06-15T00:00:00.000' AS DateTime), 1);

        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (193, N'Hugo', N'Solis Torrijos', N'hugo.solis@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (194, N'Matheus', N'Ferreira De Carvalho', N'matheus.ferreira@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/194_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (195, N'Sara', N'Ulgazi El Yaghmouri', N'sara.ulgazi@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/195_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (196, N'Bryan Jefferson', N'Rocabado Corrales', N'bryanjefferson.rocabado@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (197, N'Alvaro', N'Ortiz Villarejo', N'alvaro.ortiz@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (198, N'Naim', N'Zambrano Álvarez', N'naim.zambrano@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/198_user.gif', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (199, N'Mario', N'Mingorance Martinez', N'mario.mingorance@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/199_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (200, N'Samuel ', N'Hernandez Guerrero', N'samuel.hernandez@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (201, N'David', N'Rehak', N'david.rehak@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (202, N'Iván', N'Ruiz Carrascal', N'ivan.ruiz@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (203, N'Gabriel Mihai', N'Terente', N'gabrielmihai.terente@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (204, N'Gonzalo', N'Calvo Engelmo', N'gonzalo.calvo@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/204_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (205, N'Jose Andres', N'Marañon', N'joseandres.maranon@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (206, N'Harry', N'Floresca', N'harry.floresca@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (207, N'Iker', N'Martin Buruaga', N'iker.martin@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/207_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (208, N'José', N'Alonso', N'jose.alonso@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (209, N'Alejandro', N'Morena Rodríguez', N'alejandro.morena@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (210, N'Marcos', N'Jiménez Vázquez', N'marcos.jimenez@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (211, N'Daniel', N'Gómez de la tía De la parra', N'daniel.gomezdelatia@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/211_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (212, N'David', N'Castellanos', N'David.castellanos@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/212_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (213, N'Adriana', N'Aránguez García', N'mariaadriana.aranguez@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (214, N'Víctor', N'Armendáriz García', N'victor.armendariz@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (215, N'Alejandro', N'Garcia Hernandez', N'josealejandro.garcia@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (216, N'Ayoub', N'BenJaddi Abarnnouss', N'ayoub.benjaddi@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (217, N'Iván', N'Barreno Tejero', N'ivan.barreno@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/217_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (218, N'Zaryab', N'Ali', N'zaryab@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (219, N'Alba', N'Chacón', N'alba.chacon@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/219_user.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (220, N'Mónica ', N'Carmena Gómez', N'monica.carmena@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/220_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);
        INSERT INTO dbo.USUARIOSTAJAMAR ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (221, N'Marcos', N'López Salgado', N'Marcos.LopezSalgado@tajamar365.com', 0, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2);

        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (160, 3597, 193);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (161, 3597, 194);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (162, 3597, 195);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (163, 3597, 196);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (164, 3597, 197);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (165, 3597, 198);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (166, 3597, 199);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (167, 3597, 200);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (168, 3597, 201);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (169, 3597, 202);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (170, 3597, 203);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (171, 3597, 204);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (172, 3597, 205);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (173, 3597, 206);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (174, 3597, 207);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (175, 3597, 208);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (176, 3597, 209);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (177, 3597, 210);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (178, 3597, 211);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (179, 3597, 212);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (180, 3597, 213);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (181, 3597, 214);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (182, 3597, 215);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (183, 3597, 216);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (184, 3597, 217);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (185, 3597, 218);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (186, 3597, 219);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (187, 3597, 220);
        INSERT INTO dbo.CURSOSUSUARIOSTAJAMAR ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (188, 3597, 221);

        INSERT INTO dbo.EVENTOS (idEvento, NombreEvento, CapacidadEvento, LocalizacionEvento, FechaEvento, OrganizadorEvento, CosteEvento, GrupoEvento)
        VALUES
        ('ev-1', 'Hackathon Tajamar Invierno', '120', 'Aula Magna Tajamar', '20261204 09:30:00', 'Tajamar Tech', 'Gratis', 1),
        ('ev-2', 'Torneo Intercursos Fútbol 7', '80', 'Pistas Deportivas', '20261210 16:30:00', 'Deportes Tajamar', 'Gratis', 1),
        ('ev-3', 'Torneo de Pádel', '24', 'Club Deportivo Tajamar', '20270115 10:00:00', 'Departamento de Deportes', '5€', 0),
        ('ev-4', 'Hackathon de Programación', '50', 'Aula de Informática', '20270120 09:00:00', 'Departamento de Tecnología', 'Gratis', 1),
        ('ev-5', 'Jornada de Orientación Laboral', '100', 'Salón de Actos', '20270205 11:00:00', 'Bolsa de Empleo Tajamar', 'Gratis', 0),
        ('ev-6', 'Torneo de Fútbol 7', '40', 'Campo de Fútbol Tajamar', '20270212 16:00:00', 'Departamento de Deportes', '3€', 1),
        ('ev-7', 'Charla sobre Inteligencia Artificial', '80', 'Salón de Actos', '20270218 12:00:00', 'Departamento de Informática', 'Gratis', 0),
        ('ev-8', 'Escape Room por Equipos', '30', 'Aulas Tajamar', '20270303 17:00:00', 'Asociación de Alumnos', '4€', 1),
        ('ev-9', 'Concurso de Robótica', '35', 'Laboratorio de Tecnología', '20270310 10:30:00', 'Departamento de Tecnología', 'Gratis', 1),
        ('ev-10', 'Torneo de Ajedrez', '32', 'Biblioteca Tajamar', '20270317 16:00:00', 'Club de Ajedrez', 'Gratis', 0),
        ('ev-11', 'Jornada de Puertas Abiertas', '120', 'Salón de Actos', '20270408 10:00:00', 'Dirección Tajamar', 'Gratis', 0),
        ('ev-12', 'Gymkhana por Equipos', '60', 'Patio Tajamar', '20270422 12:00:00', 'Asociación de Alumnos', '2€', 1);

        INSERT INTO dbo.GRUPOS (idEvento, nombreGrupo, tamanoGrupo, idUsuario)
        VALUES
        ('ev-1', 'Los FullStack del Master', 4, 209),
        ('ev-1', 'Team Cafetería', 3, 193);

        INSERT INTO dbo.MIEMBROSGRUPO (idGrupo, idUsuario, estado)
        VALUES
        (1, 209, 'ACEPTADO'),
        (1, 194, 'ACEPTADO'),
        (2, 193, 'ACEPTADO');

        INSERT INTO dbo.COCHEUSUARIO
            (idUsuario, capacidad)
        VALUES
            (193, '4'),
            (194, '5'),
            (198, '4'),
            (218, '3');

        INSERT INTO dbo.VIAJES
        (idCoche, inicio, destino, fechaViaje, horaSalida, tipoViaje, observacionesViaje)
        VALUES
        (1, 'Getafe', 'Tajamar', '2026-12-04', '08:00:00', 'IDA', N'Salida desde la estación de Getafe'),
        (1, 'Tajamar', 'Getafe', '2026-12-04', '15:00:00', 'VUELTA', N'Viaje de vuelta después de clase'),
        (2, 'Getafe', 'Tajamar', '2026-12-04', '08:00:00', 'IDA', N'Salida desde la estación de Getafe'),
        (2, 'Tajamar', 'Getafe', '2026-12-04', '15:00:00', 'VUELTA', N'Viaje de vuelta después de clase'),
        (3, 'Madrid', 'Tajamar', '2026-12-04', '09:00:00', 'IDA', N'Prueba del sistema de reservas'),
        (4, 'Galapagar', 'Tajamar', '2026-12-04', '03:25:00', 'IDA', N'Viaje de prueba');
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
