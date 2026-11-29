CREATE DATABASE TajaRide;
GO

USE TajaRide;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/********************************************************************
 1. CREACIÓN DE TABLAS BASE (TAJAMAR)
********************************************************************/

CREATE TABLE [dbo].[ROLESCHARLASTAJAMAR](
	[IDROLE] [int] NOT NULL,
	[ROLE] [nvarchar](50) NULL,
 CONSTRAINT [PK_ROLESCHARLASTAJAMAR] PRIMARY KEY CLUSTERED ([IDROLE] ASC)
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[CURSOSTAJAMAR](
	[IDCURSO] [int] NOT NULL,
	[NOMBRE] [nvarchar](150) NULL,
	[FECHAINICIO] [datetime] NULL,
	[FECHAFIN] [datetime] NULL,
	[ACTIVO] [bit] NULL,
 CONSTRAINT [PK_CURSOSTAJAMAR] PRIMARY KEY CLUSTERED ([IDCURSO] ASC)
) ON [PRIMARY]
GO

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
GO

CREATE TABLE [dbo].[CURSOSUSUARIOSTAJAMAR](
	[IDCURSOSUSUARIOS] [int] NOT NULL,
	[IDCURSO] [int] NULL,
	[IDUSUARIO] [int] NULL,
 CONSTRAINT [PK_CURSOSUSUARIOSTAJAMAR] PRIMARY KEY CLUSTERED ([IDCURSOSUSUARIOS] ASC)
) ON [PRIMARY]
GO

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
GO

CREATE TABLE [dbo].[ASISTENTES] (
    [idAsistencia] VARCHAR(255) NOT NULL,
    [idEvento] VARCHAR(255) NOT NULL,
    [idUsuario] INT NOT NULL,
    CONSTRAINT [PK_ASISTENTES] PRIMARY KEY ([idAsistencia]),
    CONSTRAINT [UQ_ASISTENTES_EVENTO_USUARIO] UNIQUE ([idEvento], [idUsuario])
);
GO

CREATE TABLE [dbo].[GRUPOS] (
    [idGrupo] INT IDENTITY(1,1) NOT NULL,
    [idEvento] VARCHAR(255) NOT NULL,
    [nombreGrupo] VARCHAR(255) NULL,
    [tamanoGrupo] INT NULL, -- Evitamos la 'ñ' para prevenir errores en código/ORM
    [idUsuario] INT NOT NULL,
    CONSTRAINT [PK_GRUPOS] PRIMARY KEY ([idGrupo])
);
GO

CREATE TABLE [dbo].[COCHEUSUARIO] (
    [idCoche] INT IDENTITY(1,1) NOT NULL,
    [idUsuario] INT NOT NULL,
    [capacidad] VARCHAR(255) NULL,
    CONSTRAINT [PK_COCHEUSUARIO] PRIMARY KEY ([idCoche])
);
GO

CREATE TABLE [dbo].[VIAJES] (
    [idViaje] INT IDENTITY(1,1) NOT NULL,
    [idCoche] INT NOT NULL,
    [inicio] VARCHAR(255) NULL,
    [destino] VARCHAR(255) NULL,
    [horaSalida] TIME NULL,
    [observacionesViaje] VARCHAR(255) NULL,
    CONSTRAINT [PK_VIAJES] PRIMARY KEY ([idViaje])
);
GO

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
GO

CREATE TABLE [dbo].[PASAJEROS] (
    [idPasajero] INT IDENTITY(1,1) NOT NULL,
    [idUsuario] INT NOT NULL,
    [idViaje] INT NOT NULL,
    CONSTRAINT [PK_PASAJEROS] PRIMARY KEY ([idPasajero]),
    CONSTRAINT [UQ_PASAJEROS_USUARIO_VIAJE] UNIQUE ([idUsuario], [idViaje])
);
GO

CREATE TABLE [dbo].[UBICACIONESUSUARIO] (
    [idUbicacion] INT IDENTITY(1,1) NOT NULL,
    [idUsuario] INT NOT NULL,
    [latitud] DECIMAL(9,6) NULL,
    [longitud] DECIMAL(9,6) NULL,
    CONSTRAINT [PK_UBICACIONESUSUARIO] PRIMARY KEY ([idUbicacion])
);
GO

/********************************************************************
 3. ÍNDICES Y CLAVES FORÁNEAS (RELACIONES)
********************************************************************/

-- Tablas Base
ALTER TABLE [dbo].[CURSOSUSUARIOSTAJAMAR] ADD CONSTRAINT [u_idcurso_idusuario] UNIQUE NONCLUSTERED ([IDCURSO] ASC, [IDUSUARIO] ASC);
GO
ALTER TABLE [dbo].[USUARIOSTAJAMAR] ADD CONSTRAINT [u_mailuser] UNIQUE NONCLUSTERED ([EMAIL] ASC);
GO

ALTER TABLE [dbo].[CURSOSUSUARIOSTAJAMAR] WITH CHECK ADD CONSTRAINT [FK_CURSOSUSUARIOSTAJAMAR_CURSOSTAJAMAR] FOREIGN KEY([IDCURSO]) REFERENCES [dbo].[CURSOSTAJAMAR] ([IDCURSO]);
GO
ALTER TABLE [dbo].[CURSOSUSUARIOSTAJAMAR] WITH CHECK ADD CONSTRAINT [FK_CURSOSUSUARIOSTAJAMAR_USUARIOSTAJAMAR] FOREIGN KEY([IDUSUARIO]) REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]);
GO
ALTER TABLE [dbo].[USUARIOSTAJAMAR] WITH CHECK ADD CONSTRAINT [FK_USUARIOSTAJAMAR_ROLESCHARLASTAJAMAR] FOREIGN KEY([IDROLE]) REFERENCES [dbo].[ROLESCHARLASTAJAMAR] ([IDROLE]);
GO

-- Tablas TajaRide
ALTER TABLE [dbo].[ASISTENTES] WITH CHECK ADD CONSTRAINT [FK_ASISTENTES_EVENTOS] FOREIGN KEY ([idEvento]) REFERENCES [dbo].[EVENTOS] ([idEvento]);
GO
ALTER TABLE [dbo].[ASISTENTES] WITH CHECK ADD CONSTRAINT [FK_ASISTENTES_USUARIOSTAJAMAR] FOREIGN KEY ([idUsuario]) REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]);
GO

ALTER TABLE [dbo].[GRUPOS] WITH CHECK ADD CONSTRAINT [FK_GRUPOS_EVENTOS] FOREIGN KEY ([idEvento]) REFERENCES [dbo].[EVENTOS] ([idEvento]);
GO
ALTER TABLE [dbo].[GRUPOS] WITH CHECK ADD CONSTRAINT [FK_GRUPOS_USUARIOSTAJAMAR] FOREIGN KEY ([idUsuario]) REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]);
GO

ALTER TABLE [dbo].[COCHEUSUARIO] WITH CHECK ADD CONSTRAINT [FK_COCHEUSUARIO_USUARIOSTAJAMAR] FOREIGN KEY ([idUsuario]) REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]);
GO

ALTER TABLE [dbo].[VIAJES] WITH CHECK ADD CONSTRAINT [FK_VIAJES_COCHEUSUARIO] FOREIGN KEY ([idCoche]) REFERENCES [dbo].[COCHEUSUARIO] ([idCoche]);
GO

ALTER TABLE [dbo].[SOLICITUDES] WITH CHECK ADD CONSTRAINT [FK_SOLICITUDES_USUARIOSTAJAMAR] FOREIGN KEY ([idUsuario]) REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]);
GO
ALTER TABLE [dbo].[SOLICITUDES] WITH CHECK ADD CONSTRAINT [FK_SOLICITUDES_VIAJES] FOREIGN KEY ([idViaje]) REFERENCES [dbo].[VIAJES] ([idViaje]);
GO

ALTER TABLE [dbo].[PASAJEROS] WITH CHECK ADD CONSTRAINT [FK_PASAJEROS_USUARIOSTAJAMAR] FOREIGN KEY ([idUsuario]) REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]);
GO
ALTER TABLE [dbo].[PASAJEROS] WITH CHECK ADD CONSTRAINT [FK_PASAJEROS_VIAJES] FOREIGN KEY ([idViaje]) REFERENCES [dbo].[VIAJES] ([idViaje]);
GO

ALTER TABLE [dbo].[UBICACIONESUSUARIO] WITH CHECK ADD CONSTRAINT [FK_UBICACIONESUSUARIO_USUARIOSTAJAMAR] FOREIGN KEY ([idUsuario]) REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]);
GO

/********************************************************************
 4. INSERCIÓN DE DATOS INICIALES
********************************************************************/

INSERT INTO [dbo].[ROLESCHARLASTAJAMAR] ([IDROLE], [ROLE]) VALUES 
(1, N'PROFESOR'),
(2, N'ALUMNO'),
(3, N'ADMINISTRADOR');
GO

INSERT INTO [dbo].[CURSOSTAJAMAR] ([IDCURSO], [NOMBRE], [FECHAINICIO], [FECHAFIN], [ACTIVO]) VALUES 
(3597, N'Master Desarrollo 2026-2027', CAST(N'20261001 00:00:00.000' AS DateTime), CAST(N'20260615 00:00:00.000' AS DateTime), 1);
GO

INSERT INTO [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES 
(193, N'Hugo', N'Solis Torrijos', N'hugo.solis@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(194, N'Matheus', N'Ferreira De Carvalho', N'matheus.ferreira@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/194_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(195, N'Sara', N'Ulgazi El Yaghmouri', N'sara.ulgazi@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/195_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(196, N'Bryan Jefferson', N'Rocabado Corrales', N'bryanjefferson.rocabado@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(197, N'Alvaro', N'Ortiz Villarejo', N'alvaro.ortiz@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(198, N'Naim', N'Zambrano Álvarez', N'naim.zambrano@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/198_user.gif', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(199, N'Mario', N'Mingorance Martinez', N'mario.mingorance@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/199_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(200, N'Samuel ', N'Hernandez Guerrero', N'samuel.hernandez@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(201, N'David', N'Rehak', N'david.rehak@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(202, N'Iván', N'Ruiz Carrascal', N'ivan.ruiz@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(203, N'Gabriel Mihai', N'Terente', N'gabrielmihai.terente@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(204, N'Gonzalo', N'Calvo Engelmo', N'gonzalo.calvo@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/204_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(205, N'Jose Andres', N'Marañon', N'joseandres.maranon@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(206, N'Harry', N'Floresca', N'harry.floresca@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(207, N'Iker', N'Martin Buruaga', N'iker.martin@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/207_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(208, N'José', N'Alonso', N'jose.alonso@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(209, N'Alejandro', N'Morena Rodríguez', N'alejandro.morena@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(210, N'Marcos', N'Jiménez Vázquez', N'marcos.jimenez@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(211, N'Daniel', N'Gómez de la tía De la parra', N'daniel.gomezdelatia@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/211_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(212, N'David', N'Castellanos', N'David.castellanos@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/212_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2),
(213, N'Adriana', N'Aránguez García', N'maria
