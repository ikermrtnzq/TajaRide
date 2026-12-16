-- TajaRide | Instalación y actualización en SQL Server Management Studio
-- Ejecutar el archivo completo. En una base vacía se incluyen ejemplos ficticios.
-- En una instalación existente se conservan los datos y se añaden las ampliaciones.
IF DB_ID(N'TajaRide') IS NULL CREATE DATABASE [TajaRide];
GO
USE [TajaRide];
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
BEGIN
BEGIN TRANSACTION;
/********************************************************************
 1. CREACIÓN DE TABLAS BASE (TAJAMAR)
********************************************************************/

CREATE TABLE [dbo].[ROLESCHARLASTAJAMAR](
	[IDROLE] [int] NOT NULL,
	[ROLE] [nvarchar](50) NULL,
 CONSTRAINT [PK_ROLESCHARLASTAJAMAR] PRIMARY KEY CLUSTERED ([IDROLE] ASC)
) ON [PRIMARY]

CREATE TABLE [dbo].[CURSOSTAJAMAR](
	[IDCURSO] [int] NOT NULL,
	[NOMBRE] [nvarchar](150) NULL,
	[FECHAINICIO] [datetime] NULL,
	[FECHAFIN] [datetime] NULL,
	[ACTIVO] [bit] NULL,
 CONSTRAINT [PK_CURSOSTAJAMAR] PRIMARY KEY CLUSTERED ([IDCURSO] ASC)
) ON [PRIMARY]

CREATE TABLE [dbo].[USUARIOSTAJAMAR](
	[IDUSUARIO] [int] NOT NULL,
	[NOMBRE] [nvarchar](70) NULL,
	[APELLIDOS] [nvarchar](70) NULL,
	[EMAIL] [nvarchar](70) NULL,
	[ESTADO] [bit] NULL,
	[IMAGEN] [nvarchar](600) NULL,
	[PASSWORD] [nvarchar](100) NULL,
	[IDROLE] [int] NULL,
 CONSTRAINT [PK_USUARIOSTAJAMAR] PRIMARY KEY CLUSTERED ([IDUSUARIO] ASC)
) ON [PRIMARY]

CREATE TABLE [dbo].[CURSOSUSUARIOSTAJAMAR](
	[IDCURSOSUSUARIOS] [int] NOT NULL,
	[IDCURSO] [int] NULL,
	[IDUSUARIO] [int] NULL,
 CONSTRAINT [PK_CURSOSUSUARIOSTAJAMAR] PRIMARY KEY CLUSTERED ([IDCURSOSUSUARIOS] ASC)
) ON [PRIMARY]

/********************************************************************
 2. CREACIÓN DE TABLAS TAJARIDE
********************************************************************/

CREATE TABLE [dbo].[EVENTOS] (
    [idEvento] VARCHAR(255) NOT NULL,
    [NombreEvento] VARCHAR(255) NULL,
    [CapacidadEvento] VARCHAR(255) NULL,
    [LocalizacionEvento] VARCHAR(255) NULL,
    [FechaEvento] DATETIME NULL,
    [OrganizadorEvento] VARCHAR(255) NULL,
    [CosteEvento] VARCHAR(255) NULL,
    [GrupoEvento] BIT NULL,
    CONSTRAINT [PK_EVENTOS] PRIMARY KEY ([idEvento])
);

CREATE TABLE [dbo].[ASISTENTES] (
    [idAsistencia] VARCHAR(255) NOT NULL,
    [idEvento] VARCHAR(255) NOT NULL,
    [idUsuario] INT NOT NULL,
    CONSTRAINT [PK_ASISTENTES] PRIMARY KEY ([idAsistencia]),
    CONSTRAINT [UQ_ASISTENTES_EVENTO_USUARIO] UNIQUE ([idEvento], [idUsuario])
);

CREATE TABLE [dbo].[GRUPOS] (
    [idGrupo] INT IDENTITY(1,1) NOT NULL,
    [idEvento] VARCHAR(255) NOT NULL,
    [nombreGrupo] VARCHAR(255) NULL,
    [tamanoGrupo] INT NULL, -- Evitamos la 'ñ' para prevenir errores en código/ORM
    [idUsuario] INT NOT NULL,
    CONSTRAINT [PK_GRUPOS] PRIMARY KEY ([idGrupo])
);

CREATE TABLE [dbo].[MIEMBROSGRUPO] (
    [idMiembro] INT IDENTITY(1,1) NOT NULL,
    [idGrupo] INT NOT NULL,
    [idUsuario] INT NOT NULL,
    [estado] VARCHAR(20) NOT NULL DEFAULT 'ACEPTADO',
    CONSTRAINT [PK_MIEMBROSGRUPO] PRIMARY KEY ([idMiembro]),
    CONSTRAINT [UQ_MIEMBROSGRUPO_GRUPO_USUARIO] UNIQUE ([idGrupo], [idUsuario]),
    CONSTRAINT [CK_MIEMBROSGRUPO_ESTADO] CHECK ([estado] IN ('PENDIENTE', 'ACEPTADO'))
);

CREATE TABLE [dbo].[COCHEUSUARIO] (
    [idCoche] INT IDENTITY(1,1) NOT NULL,
    [idUsuario] INT NOT NULL,
    [capacidad] VARCHAR(255) NULL,
    CONSTRAINT [PK_COCHEUSUARIO] PRIMARY KEY ([idCoche])
);

CREATE TABLE [dbo].[LISTA_ESPERA] (
    [idListaEspera] INT IDENTITY(1,1) NOT NULL,
    [idViaje] INT NOT NULL,
    [idUsuario] INT NOT NULL,
    [fechaAlta] DATETIME NOT NULL
        CONSTRAINT [DF_LISTA_ESPERA_fechaAlta] DEFAULT (GETDATE()),
    [estado] VARCHAR(20) NOT NULL
        CONSTRAINT [DF_LISTA_ESPERA_estado] DEFAULT ('EN_ESPERA'),

    CONSTRAINT [PK_LISTA_ESPERA]
        PRIMARY KEY CLUSTERED ([idListaEspera] ASC),

    CONSTRAINT [UQ_LISTA_ESPERA_VIAJE_USUARIO]
        UNIQUE ([idViaje], [idUsuario]),

    CONSTRAINT [CK_LISTA_ESPERA_estado]
        CHECK ([estado] IN ('EN_ESPERA', 'ASIGNADA', 'CANCELADA'))
);

CREATE TABLE [dbo].[VIAJES] (
    [idViaje] INT IDENTITY(1,1) NOT NULL,
    [idCoche] INT NOT NULL,
    [inicio] VARCHAR(255) NULL,
    [destino] VARCHAR(255) NULL,
    [fechaViaje] DATE NULL,
    [horaSalida] TIME NULL,
    [tipoViaje] VARCHAR(10) NOT NULL,
    [observacionesViaje] VARCHAR(255) NULL,
    CONSTRAINT [PK_VIAJES] PRIMARY KEY ([idViaje])
);

CREATE TABLE [dbo].[SOLICITUDES] (
    [idSolicitud] INT IDENTITY(1,1) NOT NULL,
    [idUsuario] INT NOT NULL,

    [idViaje] INT NOT NULL,
    [estadoSolicitud] VARCHAR(20) NOT NULL,
    [tipoSolicitud] VARCHAR(20) NOT NULL,
    [mensajeSolicitud] VARCHAR(255) NULL,
    CONSTRAINT [PK_SOLICITUDES] PRIMARY KEY ([idSolicitud]),
    CONSTRAINT [CK_SOLICITUDES_ESTADO] CHECK ([estadoSolicitud] IN ('PENDIENTE', 'ACEPTADA', 'CANCELADA')),
    CONSTRAINT [CK_SOLICITUDES_TIPO] CHECK ([tipoSolicitud] IN ('SOLICITUD', 'INVITACION'))
);


CREATE TABLE [dbo].[PASAJEROS] (
    [idPasajero] INT IDENTITY(1,1) NOT NULL,
    [idUsuario] INT NOT NULL,
    [idViaje] INT NOT NULL,
    CONSTRAINT [PK_PASAJEROS] PRIMARY KEY ([idPasajero]),
    CONSTRAINT [UQ_PASAJEROS_USUARIO_VIAJE] UNIQUE ([idUsuario], [idViaje])
);

CREATE TABLE [dbo].[UBICACIONESUSUARIO] (
    [idUbicacion] INT IDENTITY(1,1) NOT NULL,
    [idUsuario] INT NOT NULL,
    [latitud] DECIMAL(9,6) NULL,
    [longitud] DECIMAL(9,6) NULL,
    CONSTRAINT [PK_UBICACIONESUSUARIO] PRIMARY KEY ([idUbicacion])
);

/********************************************************************
 3. ÍNDICES Y CLAVES FORÁNEAS (RELACIONES)
********************************************************************/

-- Tablas Base
ALTER TABLE [dbo].[CURSOSUSUARIOSTAJAMAR] ADD CONSTRAINT [u_idcurso_idusuario] UNIQUE NONCLUSTERED ([IDCURSO] ASC, [IDUSUARIO] ASC);

ALTER TABLE [dbo].[USUARIOSTAJAMAR] ADD CONSTRAINT [u_mailuser] UNIQUE NONCLUSTERED ([EMAIL] ASC);

ALTER TABLE [dbo].[CURSOSUSUARIOSTAJAMAR] WITH CHECK ADD CONSTRAINT [FK_CURSOSUSUARIOSTAJAMAR_CURSOSTAJAMAR] FOREIGN KEY([IDCURSO]) REFERENCES [dbo].[CURSOSTAJAMAR] ([IDCURSO]);

ALTER TABLE [dbo].[CURSOSUSUARIOSTAJAMAR] WITH CHECK ADD CONSTRAINT [FK_CURSOSUSUARIOSTAJAMAR_USUARIOSTAJAMAR] FOREIGN KEY([IDUSUARIO]) REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]);

ALTER TABLE [dbo].[USUARIOSTAJAMAR] WITH CHECK ADD CONSTRAINT [FK_USUARIOSTAJAMAR_ROLESCHARLASTAJAMAR] FOREIGN KEY([IDROLE]) REFERENCES [dbo].[ROLESCHARLASTAJAMAR] ([IDROLE]);

-- Tablas TajaRide
ALTER TABLE [dbo].[ASISTENTES] WITH CHECK ADD CONSTRAINT [FK_ASISTENTES_EVENTOS] FOREIGN KEY ([idEvento]) REFERENCES [dbo].[EVENTOS] ([idEvento]);

ALTER TABLE [dbo].[ASISTENTES] WITH CHECK ADD CONSTRAINT [FK_ASISTENTES_USUARIOSTAJAMAR] FOREIGN KEY ([idUsuario]) REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]);

ALTER TABLE [dbo].[GRUPOS] WITH CHECK ADD CONSTRAINT [FK_GRUPOS_EVENTOS] FOREIGN KEY ([idEvento]) REFERENCES [dbo].[EVENTOS] ([idEvento]);

ALTER TABLE [dbo].[GRUPOS] WITH CHECK ADD CONSTRAINT [FK_GRUPOS_USUARIOSTAJAMAR] FOREIGN KEY ([idUsuario]) REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]);

ALTER TABLE [dbo].[MIEMBROSGRUPO] WITH CHECK ADD CONSTRAINT [FK_MIEMBROSGRUPO_GRUPOS] FOREIGN KEY ([idGrupo]) REFERENCES [dbo].[GRUPOS] ([idGrupo]);

ALTER TABLE [dbo].[MIEMBROSGRUPO] WITH CHECK ADD CONSTRAINT [FK_MIEMBROSGRUPO_USUARIOSTAJAMAR] FOREIGN KEY ([idUsuario]) REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]);

ALTER TABLE [dbo].[COCHEUSUARIO] WITH CHECK ADD CONSTRAINT [FK_COCHEUSUARIO_USUARIOSTAJAMAR] FOREIGN KEY ([idUsuario]) REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]);

ALTER TABLE [dbo].[VIAJES] WITH CHECK ADD CONSTRAINT [FK_VIAJES_COCHEUSUARIO] FOREIGN KEY ([idCoche]) REFERENCES [dbo].[COCHEUSUARIO] ([idCoche]);

ALTER TABLE [dbo].[SOLICITUDES] WITH CHECK ADD CONSTRAINT [FK_SOLICITUDES_USUARIOSTAJAMAR] FOREIGN KEY ([idUsuario]) REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]);

ALTER TABLE [dbo].[SOLICITUDES] WITH CHECK ADD CONSTRAINT [FK_SOLICITUDES_VIAJES] FOREIGN KEY ([idViaje]) REFERENCES [dbo].[VIAJES] ([idViaje]);

ALTER TABLE [dbo].[PASAJEROS] WITH CHECK ADD CONSTRAINT [FK_PASAJEROS_USUARIOSTAJAMAR] FOREIGN KEY ([idUsuario]) REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]);

ALTER TABLE [dbo].[PASAJEROS] WITH CHECK ADD CONSTRAINT [FK_PASAJEROS_VIAJES] FOREIGN KEY ([idViaje]) REFERENCES [dbo].[VIAJES] ([idViaje]);

ALTER TABLE [dbo].[UBICACIONESUSUARIO] WITH CHECK ADD CONSTRAINT [FK_UBICACIONESUSUARIO_USUARIOSTAJAMAR] FOREIGN KEY ([idUsuario]) REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]);

-- Lista de espera
ALTER TABLE [dbo].[LISTA_ESPERA] WITH CHECK
ADD CONSTRAINT [FK_LISTA_ESPERA_VIAJES]
FOREIGN KEY ([idViaje])
REFERENCES [dbo].[VIAJES] ([idViaje]);

ALTER TABLE [dbo].[LISTA_ESPERA] WITH CHECK
ADD CONSTRAINT [FK_LISTA_ESPERA_USUARIOSTAJAMAR]
FOREIGN KEY ([idUsuario])
REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]);

/********************************************************************
 4. INSERCIÓN DE DATOS INICIALES
********************************************************************/

INSERT INTO [dbo].[ROLESCHARLASTAJAMAR] ([IDROLE], [ROLE]) VALUES
(1, N'PROFESOR'),
(2, N'ALUMNO'),
(3, N'ADMINISTRADOR');

INSERT INTO [dbo].[CURSOSTAJAMAR] ([IDCURSO], [NOMBRE], [FECHAINICIO], [FECHAFIN], [ACTIVO]) VALUES
(3597, N'Master Desarrollo 2026-2027', CAST(N'20261001 00:00:00.000' AS DateTime), CAST(N'20260615 00:00:00.000' AS DateTime), 1);

INSERT INTO [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES
(193, N'Usuario 193', N'Demo', N'usuario193@example.invalid', 1, NULL, NULL, 2),
(194, N'Usuario 194', N'Demo', N'usuario194@example.invalid', 1, NULL, NULL, 2),
(195, N'Usuario 195', N'Demo', N'usuario195@example.invalid', 1, NULL, NULL, 2),
(196, N'Usuario 196', N'Demo', N'usuario196@example.invalid', 1, NULL, NULL, 2),
(197, N'Usuario 197', N'Demo', N'usuario197@example.invalid', 1, NULL, NULL, 2),
(198, N'Usuario 198', N'Demo', N'usuario198@example.invalid', 1, NULL, NULL, 2),
(199, N'Usuario 199', N'Demo', N'usuario199@example.invalid', 1, NULL, NULL, 2),
(200, N'Usuario 200', N'Demo', N'usuario200@example.invalid', 1, NULL, NULL, 2),
(201, N'Usuario 201', N'Demo', N'usuario201@example.invalid', 1, NULL, NULL, 2),
(202, N'Usuario 202', N'Demo', N'usuario202@example.invalid', 1, NULL, NULL, 2),
(203, N'Usuario 203', N'Demo', N'usuario203@example.invalid', 1, NULL, NULL, 2),
(204, N'Usuario 204', N'Demo', N'usuario204@example.invalid', 1, NULL, NULL, 2),
(205, N'Usuario 205', N'Demo', N'usuario205@example.invalid', 1, NULL, NULL, 2),
(206, N'Usuario 206', N'Demo', N'usuario206@example.invalid', 1, NULL, NULL, 2),
(207, N'Usuario 207', N'Demo', N'usuario207@example.invalid', 1, NULL, NULL, 2),
(208, N'Usuario 208', N'Demo', N'usuario208@example.invalid', 1, NULL, NULL, 2),
(209, N'Usuario 209', N'Demo', N'usuario209@example.invalid', 1, NULL, NULL, 2),
(210, N'Usuario 210', N'Demo', N'usuario210@example.invalid', 1, NULL, NULL, 2),
(211, N'Usuario 211', N'Demo', N'usuario211@example.invalid', 1, NULL, NULL, 2),
(212, N'Usuario 212', N'Demo', N'usuario212@example.invalid', 1, NULL, NULL, 2),
(213, N'Usuario 213', N'Demo', N'usuario213@example.invalid', 1, NULL, NULL, 2),
(214, N'Usuario 214', N'Demo', N'usuario214@example.invalid', 1, NULL, NULL, 2),
(215, N'Usuario 215', N'Demo', N'usuario215@example.invalid', 1, NULL, NULL, 2),
(216, N'Usuario 216', N'Demo', N'usuario216@example.invalid', 1, NULL, NULL, 2),
(217, N'Usuario 217', N'Demo', N'usuario217@example.invalid', 1, NULL, NULL, 2),
(218, N'Usuario 218', N'Demo', N'usuario218@example.invalid', 1, NULL, NULL, 2),
(219, N'Usuario 219', N'Demo', N'usuario219@example.invalid', 1, NULL, NULL, 2),
(220, N'Usuario 220', N'Demo', N'usuario220@example.invalid', 1, NULL, NULL, 2),
(221, N'Usuario 221', N'Demo', N'usuario221@example.invalid', 1, NULL, NULL, 2);

INSERT INTO [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES
(160, 3597, 193), (161, 3597, 194), (162, 3597, 195), (163, 3597, 196),
(164, 3597, 197), (165, 3597, 198), (166, 3597, 199), (167, 3597, 200),
(168, 3597, 201), (169, 3597, 202), (170, 3597, 203), (171, 3597, 204),
(172, 3597, 205), (173, 3597, 206), (174, 3597, 207), (175, 3597, 208),
(176, 3597, 209), (177, 3597, 210), (178, 3597, 211), (179, 3597, 212),
(180, 3597, 213), (181, 3597, 214), (182, 3597, 215), (183, 3597, 216),
(184, 3597, 217), (185, 3597, 218), (186, 3597, 219), (187, 3597, 220),
(188, 3597, 221);

INSERT INTO [dbo].[EVENTOS] ([idEvento], [NombreEvento], [CapacidadEvento], [LocalizacionEvento], [FechaEvento], [OrganizadorEvento], [CosteEvento], [GrupoEvento])
VALUES
('ev-1', 'Hackathon Tajamar Invierno', '120', 'Aula Magna Tajamar', '20261204 09:30:00', 'Organización demo', 'Gratis', 1),
('ev-2', 'Torneo Intercursos Fútbol 7', '80', 'Pistas Deportivas', '20261210 16:30:00', 'Organización demo', 'Gratis', 1),
('ev-3', 'Torneo de Pádel', '24', 'Club Deportivo Tajamar', '20270115 10:00:00', 'Organización demo', '5€', 0),
('ev-4', 'Hackathon de Programación', '50', 'Aula de Informática', '20270120 09:00:00', 'Organización demo', 'Gratis', 1),
('ev-5', 'Jornada de Orientación Laboral', '100', 'Salón de Actos', '20270205 11:00:00', 'Organización demo', 'Gratis', 0),
('ev-6', 'Torneo de Fútbol 7', '40', 'Campo de Fútbol Tajamar', '20270212 16:00:00', 'Organización demo', '3€', 1),
('ev-7', 'Charla sobre Inteligencia Artificial', '80', 'Salón de Actos', '20270218 12:00:00', 'Organización demo', 'Gratis', 0),
('ev-8', 'Escape Room por Equipos', '30', 'Aulas Tajamar', '20270303 17:00:00', 'Organización demo', '4€', 1),
('ev-9', 'Concurso de Robótica', '35', 'Laboratorio de Tecnología', '20270310 10:30:00', 'Organización demo', 'Gratis', 1),
('ev-10', 'Torneo de Ajedrez', '32', 'Biblioteca Tajamar', '20270317 16:00:00', 'Organización demo', 'Gratis', 0),
('ev-11', 'Jornada de Puertas Abiertas', '120', 'Salón de Actos', '20270408 10:00:00', 'Organización demo', 'Gratis', 0),
('ev-12', 'Gymkhana por Equipos', '60', 'Patio Tajamar', '20270422 12:00:00', 'Organización demo', '2€', 1);

INSERT INTO [dbo].[GRUPOS] ([idEvento], [nombreGrupo], [tamanoGrupo], [idUsuario])
VALUES
('ev-1', 'Los FullStack del Master', 4, 209),
('ev-1', 'Team Cafetería', 3, 193);

INSERT INTO [dbo].[MIEMBROSGRUPO] ([idGrupo], [idUsuario], [estado])
VALUES
(1, 209, 'ACEPTADO'),
(1, 194, 'ACEPTADO'),
(2, 193, 'ACEPTADO');

/* Insert de los coches de los usuarios */
INSERT INTO [dbo].[COCHEUSUARIO]
    ([idUsuario], [capacidad])
VALUES
    (193, '4'),
    (194, '5'),
    (198, '4'),
    (218, '3');

/* Insert de los viajes */
INSERT INTO [dbo].[VIAJES]
([idCoche], [inicio], [destino], [fechaViaje], [horaSalida], [tipoViaje], [observacionesViaje])
VALUES
(1, 'Getafe', 'Tajamar', '2026-12-04', '08:00:00', 'IDA', N'Salida desde la estación de Getafe'),
(1, 'Tajamar', 'Getafe', '2026-12-04', '15:00:00', 'VUELTA', N'Viaje de vuelta después de clase'),
(2, 'Getafe', 'Tajamar', '2026-12-04', '08:00:00', 'IDA', N'Salida desde la estación de Getafe'),
(2, 'Tajamar', 'Getafe', '2026-12-04', '15:00:00', 'VUELTA', N'Viaje de vuelta después de clase'),
(3, 'Madrid', 'Tajamar', '2026-12-04', '09:00:00', 'IDA', N'Prueba del sistema de reservas'),
(4, 'Galapagar', 'Tajamar', '2026-12-04', '03:25:00', 'IDA', N'Viaje de prueba');

COMMIT;
END;
GO
USE [TajaRide];
-- 002 - Solicitudes de grupo
IF COL_LENGTH('dbo.MIEMBROSGRUPO','estado') IS NULL
    ALTER TABLE dbo.MIEMBROSGRUPO ADD estado VARCHAR(20) NOT NULL DEFAULT 'ACEPTADO';
GO
USE [TajaRide];
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.MIEMBROSGRUPO') AND name = 'IX_MIEMBROSGRUPO_grupo_estado')
    CREATE INDEX IX_MIEMBROSGRUPO_grupo_estado ON dbo.MIEMBROSGRUPO (idGrupo, estado);
GO

USE [TajaRide];
-- 003 - Puntos de recogida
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
GO

USE [TajaRide];
-- 004 - Notificaciones y Web Push
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID('dbo.NOTIFICACIONES','U') IS NULL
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
    CREATE INDEX IX_Avisos_Usuario ON dbo.NOTIFICACIONES(IdUsuario, IdNotificacion DESC);
END;
IF OBJECT_ID('dbo.SUSCRIPCIONESPUSH','U') IS NULL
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
    CREATE INDEX IX_Push_Usuario ON dbo.SUSCRIPCIONESPUSH(IdUsuario, Activa);
END;
COMMIT;
GO

USE [TajaRide];
-- 005 - Ofertas de lista de espera
IF OBJECT_ID('dbo.OFERTASESPERA','U') IS NULL
BEGIN
    CREATE TABLE dbo.OFERTASESPERA (
        IdSolicitud INT NOT NULL PRIMARY KEY REFERENCES dbo.SOLICITUDES(idSolicitud),
        IdViaje INT NOT NULL REFERENCES dbo.VIAJES(idViaje),
        IdUsuario INT NOT NULL REFERENCES dbo.USUARIOSTAJAMAR(IDUSUARIO),
        VenceUtc DATETIME2 NOT NULL,
        Activa BIT NOT NULL DEFAULT 1
    );
    CREATE UNIQUE INDEX IX_Oferta_Activa ON dbo.OFERTASESPERA(IdViaje,IdUsuario) WHERE Activa=1;
    CREATE INDEX IX_Oferta_Vence ON dbo.OFERTASESPERA(Activa,VenceUtc);
END;
GO

USE [TajaRide];
-- 006 - Chat privado
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID('dbo.CONVERSACIONES','U') IS NULL
BEGIN
    CREATE TABLE dbo.CONVERSACIONES (
        IdConversacion int IDENTITY PRIMARY KEY,
        IdViaje int NULL REFERENCES dbo.VIAJES(idViaje) ON DELETE SET NULL,
        IdConductor int NOT NULL REFERENCES dbo.USUARIOSTAJAMAR(IDUSUARIO),
        IdPasajero int NOT NULL REFERENCES dbo.USUARIOSTAJAMAR(IDUSUARIO),
        Viaje nvarchar(540) NOT NULL,
        FechaCreacion datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CHECK (IdConductor <> IdPasajero)
    );
    CREATE UNIQUE INDEX UX_ChatViaje ON dbo.CONVERSACIONES(IdViaje,IdConductor,IdPasajero) WHERE IdViaje IS NOT NULL;
    CREATE INDEX IX_ChatConductor ON dbo.CONVERSACIONES(IdConductor);
    CREATE INDEX IX_ChatPasajero ON dbo.CONVERSACIONES(IdPasajero);
END;
IF OBJECT_ID('dbo.MENSAJES','U') IS NULL
BEGIN
    CREATE TABLE dbo.MENSAJES (
        IdMensaje int IDENTITY PRIMARY KEY,
        IdConversacion int NOT NULL REFERENCES dbo.CONVERSACIONES(IdConversacion),
        IdEmisor int NOT NULL REFERENCES dbo.USUARIOSTAJAMAR(IDUSUARIO),
        Contenido nvarchar(1500) NOT NULL CHECK (LEN(TRIM(Contenido)) > 0),
        FechaEnvio datetime2 NOT NULL DEFAULT SYSUTCDATETIME(),
        FechaLectura datetime2 NULL,
        CHECK (FechaLectura IS NULL OR FechaLectura >= FechaEnvio)
    );
    CREATE INDEX IX_ChatHistorial ON dbo.MENSAJES(IdConversacion,IdMensaje DESC) INCLUDE(IdEmisor,FechaLectura);
    CREATE INDEX IX_ChatFrecuencia ON dbo.MENSAJES(IdEmisor,FechaEnvio);
END;
COMMIT;
GO
