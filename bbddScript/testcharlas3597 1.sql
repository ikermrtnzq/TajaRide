CREATE DATABASE TajaRide;
GO

USE TajaRide;
GO

/****** Object:  Table [dbo].[CURSOSTAJAMAR]    Script Date: 18/11/2026 14:07:58 ******/
CREATE TABLE ROLESCHARLASTAJAMAR
(IDROLE INT NOT NULL PRIMARY KEY,
ROLE NVARCHAR(50))
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CURSOSTAJAMAR](
	[IDCURSO] [int] NOT NULL,
	[NOMBRE] [nvarchar](150) NULL,
	[FECHAINICIO] [datetime] NULL,
	[FECHAFIN] [datetime] NULL,
	[ACTIVO] [bit] NULL,
 CONSTRAINT [PK_CURSOSTAJAMAR] PRIMARY KEY CLUSTERED 
(
	[IDCURSO] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CURSOSUSUARIOSTAJAMAR]    Script Date: 18/11/2026 14:07:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CURSOSUSUARIOSTAJAMAR](
	[IDCURSOSUSUARIOS] [int] NOT NULL,
	[IDCURSO] [int] NULL,
	[IDUSUARIO] [int] NULL,
 CONSTRAINT [PK_CURSOSUSUARIOSTAJAMAR] PRIMARY KEY CLUSTERED 
(
	[IDCURSOSUSUARIOS] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[USUARIOSTAJAMAR]    Script Date: 18/11/2026 14:07:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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
 CONSTRAINT [PK_USUARIOSTAJAMAR] PRIMARY KEY CLUSTERED 
(
	[IDUSUARIO] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
INSERT [dbo].[CURSOSTAJAMAR] ([IDCURSO], [NOMBRE], [FECHAINICIO], [FECHAFIN], [ACTIVO]) VALUES (3597, N'Master Desarrollo 2026-2027', CAST(N'2026-10-01T00:00:00.000' AS DateTime), CAST(N'2026-06-15T00:00:00.000' AS DateTime), 1)
GO
INSERT INTO ROLESCHARLASTAJAMAR VALUES (1, 'PROFESOR')
INSERT INTO ROLESCHARLASTAJAMAR VALUES (2, 'ALUMNO')
INSERT INTO ROLESCHARLASTAJAMAR VALUES (3, 'ADMINISTRADOR')
GO
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (193, N'Hugo', N'Solis Torrijos', N'hugo.solis@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (194, N'Matheus', N'Ferreira De Carvalho', N'matheus.ferreira@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/194_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (195, N'Sara', N'Ulgazi El Yaghmouri', N'sara.ulgazi@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/195_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (196, N'Bryan Jefferson', N'Rocabado Corrales', N'bryanjefferson.rocabado@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (197, N'Alvaro', N'Ortiz Villarejo', N'alvaro.ortiz@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (198, N'Naim', N'Zambrano Álvarez', N'naim.zambrano@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/198_user.gif', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (199, N'Mario', N'Mingorance Martinez', N'mario.mingorance@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/199_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (200, N'Samuel ', N'Hernandez Guerrero', N'samuel.hernandez@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (201, N'David', N'Rehak', N'david.rehak@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (202, N'Iván', N'Ruiz Carrascal', N'ivan.ruiz@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (203, N'Gabriel Mihai', N'Terente', N'gabrielmihai.terente@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (204, N'Gonzalo', N'Calvo Engelmo', N'gonzalo.calvo@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/204_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (205, N'Jose Andres', N'Marañon', N'joseandres.maranon@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (206, N'Harry', N'Floresca', N'harry.floresca@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (207, N'Iker', N'Martin Buruaga', N'iker.martin@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/207_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (208, N'José', N'Alonso', N'jose.alonso@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (209, N'Alejandro', N'Morena Rodríguez', N'alejandro.morena@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (210, N'Marcos', N'Jiménez Vázquez', N'marcos.jimenez@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (211, N'Daniel', N'Gómez de la tía De la parra', N'daniel.gomezdelatia@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/211_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (212, N'David', N'Castellanos', N'David.castellanos@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/212_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (213, N'Adriana', N'Aránguez García', N'mariaadriana.aranguez@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (214, N'Víctor', N'Armendáriz García', N'victor.armendariz@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (215, N'Alejandro', N'Garcia Hernandez', N'josealejandro.garcia@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (216, N'Ayoub', N'BenJaddi Abarnnouss', N'ayoub.benjaddi@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (217, N'Iván', N'Barreno Tejero', N'ivan.barreno@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/217_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (218, N'Zaryab', N'Ali', N'zaryab@tajamar365.com', 1, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (219, N'Alba', N'Chacón', N'alba.chacon@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/219_user.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (220, N'Mónica ', N'Carmena Gómez', N'monica.carmena@tajamar365.com', 1, N'https://apicharlasalumnotajamar.azurewebsites.net/images/users/220_user.jpg', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
INSERT [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO], [NOMBRE], [APELLIDOS], [EMAIL], [ESTADO], [IMAGEN], [PASSWORD], [IDROLE]) VALUES (221, N'Marcos', N'López Salgado', N'Marcos.LopezSalgado@tajamar365.com', 0, N'https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png', N'OFi9W3uf5kGsaxyTqF1ZFQ==', 2)
GO
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (160, 3597, 193)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (161, 3597, 194)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (162, 3597, 195)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (163, 3597, 196)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (164, 3597, 197)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (165, 3597, 198)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (166, 3597, 199)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (167, 3597, 200)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (168, 3597, 201)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (169, 3597, 202)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (170, 3597, 203)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (171, 3597, 204)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (172, 3597, 205)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (173, 3597, 206)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (174, 3597, 207)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (175, 3597, 208)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (176, 3597, 209)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (177, 3597, 210)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (178, 3597, 211)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (179, 3597, 212)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (180, 3597, 213)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (181, 3597, 214)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (182, 3597, 215)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (183, 3597, 216)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (184, 3597, 217)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (185, 3597, 218)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (186, 3597, 219)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (187, 3597, 220)
INSERT [dbo].[CURSOSUSUARIOSTAJAMAR] ([IDCURSOSUSUARIOS], [IDCURSO], [IDUSUARIO]) VALUES (188, 3597, 221)
INSERT INTO EVENTOS (idEvento, NombreEvento, CapacidadEvento, LocalizacionEvento, FechaEvento, OrganizadorEvento, CosteEvento, GrupoEvento)
VALUES 
('ev-1', 'Hackathon Tajamar Invierno', '120', 'Aula Magna Tajamar', '2026-12-04T09:30:00', 'Tajamar Tech', 'Gratis', 1), 
('ev-2', 'Torneo Intercursos Fútbol 7', '80', 'Pistas Deportivas', '2026-12-10T16:30:00', 'Deportes Tajamar', 'Gratis', 1); 


GO
/****** Object:  Index [u_idcurso_idusuario]    Script Date: 18/11/2026 14:07:59 ******/
ALTER TABLE [dbo].[CURSOSUSUARIOSTAJAMAR] ADD  CONSTRAINT [u_idcurso_idusuario] UNIQUE NONCLUSTERED 
(
	[IDCURSO] ASC,
	[IDUSUARIO] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [u_mailuser]    Script Date: 18/11/2026 14:07:59 ******/
ALTER TABLE [dbo].[USUARIOSTAJAMAR] ADD  CONSTRAINT [u_mailuser] UNIQUE NONCLUSTERED 
(
	[EMAIL] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[CURSOSUSUARIOSTAJAMAR]  WITH CHECK ADD  CONSTRAINT [FK_CURSOSUSUARIOSTAJAMAR_CURSOSTAJAMAR] FOREIGN KEY([IDCURSO])
REFERENCES [dbo].[CURSOSTAJAMAR] ([IDCURSO])
GO
ALTER TABLE [dbo].[CURSOSUSUARIOSTAJAMAR] CHECK CONSTRAINT [FK_CURSOSUSUARIOSTAJAMAR_CURSOSTAJAMAR]
GO
ALTER TABLE [dbo].[CURSOSUSUARIOSTAJAMAR]  WITH CHECK ADD  CONSTRAINT [FK_CURSOSUSUARIOSTAJAMAR_USUARIOSTAJAMAR] FOREIGN KEY([IDUSUARIO])
REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO])
GO
ALTER TABLE [dbo].[CURSOSUSUARIOSTAJAMAR] CHECK CONSTRAINT [FK_CURSOSUSUARIOSTAJAMAR_USUARIOSTAJAMAR]
GO
ALTER TABLE [dbo].[USUARIOSTAJAMAR]  WITH CHECK ADD  CONSTRAINT [FK_USUARIOSTAJAMAR_ROLESCHARLASTAJAMAR] FOREIGN KEY([IDROLE])
REFERENCES [dbo].[ROLESCHARLASTAJAMAR] ([IDROLE])
GO
ALTER TABLE [dbo].[USUARIOSTAJAMAR] CHECK CONSTRAINT [FK_USUARIOSTAJAMAR_ROLESCHARLASTAJAMAR]
GO




/********************************************************************
 TABLAS AÑADIDAS PARA TAJARIDE
********************************************************************/

-- ================================================================
-- 1. EVENTOS
-- ================================================================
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

-- ================================================================
-- 2. ASISTENTES
-- ================================================================
CREATE TABLE [dbo].[ASISTENTES] (
    [idAsistencia] VARCHAR(255) NOT NULL,
    [idEvento] VARCHAR(255) NOT NULL,
    [idUsuario] INT NOT NULL,

    CONSTRAINT [PK_ASISTENTES] PRIMARY KEY ([idAsistencia]),

    CONSTRAINT [FK_ASISTENTES_EVENTOS]
        FOREIGN KEY ([idEvento])
        REFERENCES [dbo].[EVENTOS] ([idEvento]),

    CONSTRAINT [FK_ASISTENTES_USUARIOSTAJAMAR]
        FOREIGN KEY ([idUsuario])
        REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]),

    CONSTRAINT [UQ_ASISTENTES_EVENTO_USUARIO]
        UNIQUE ([idEvento], [idUsuario])
);
GO

-- ================================================================
-- 3. GRUPOS
-- idUsuario identifica al usuario que ha creado el grupo.
-- ================================================================
CREATE TABLE [dbo].[GRUPOS] (
    [idGrupo] INT IDENTITY(1,1) NOT NULL,
    [idEvento] VARCHAR(255) NOT NULL,
    [nombreGrupo] VARCHAR(255) NULL,
    [tamañoGrupo] INT NULL,
    [idUsuario] INT NOT NULL,

    CONSTRAINT [PK_GRUPOS] PRIMARY KEY ([idGrupo]),

    CONSTRAINT [FK_GRUPOS_EVENTOS]
        FOREIGN KEY ([idEvento])
        REFERENCES [dbo].[EVENTOS] ([idEvento]),

    CONSTRAINT [FK_GRUPOS_USUARIOSTAJAMAR]
        FOREIGN KEY ([idUsuario])
        REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO])
);
GO

-- ================================================================
-- 4. COCHEUSUARIO
-- ================================================================
CREATE TABLE [dbo].[COCHEUSUARIO] (
    [idCoche] INT IDENTITY(1,1) NOT NULL,
    [idUsuario] INT NOT NULL,
    [capacidad] VARCHAR(255) NULL,

    CONSTRAINT [PK_COCHEUSUARIO] PRIMARY KEY ([idCoche]),

    CONSTRAINT [FK_COCHEUSUARIO_USUARIOSTAJAMAR]
        FOREIGN KEY ([idUsuario])
        REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO])
);
GO

-- ================================================================
-- 5. VIAJES
-- ================================================================
CREATE TABLE [dbo].[VIAJES] (
    [idViaje] INT IDENTITY(1,1) NOT NULL,
    [idCoche] INT NOT NULL,
    [inicio] VARCHAR(255) NULL,
    [destino] VARCHAR(255) NULL,
    [horaSalida] TIME NULL,
    [observacionesViaje] VARCHAR(255) NULL,

    CONSTRAINT [PK_VIAJES] PRIMARY KEY ([idViaje]),

    CONSTRAINT [FK_VIAJES_COCHEUSUARIO]
        FOREIGN KEY ([idCoche])
        REFERENCES [dbo].[COCHEUSUARIO] ([idCoche])
);
GO

-- ================================================================
-- 6. SOLICITUDES
-- ================================================================
CREATE TABLE [dbo].[SOLICITUDES] (
    [idSolicitud] INT IDENTITY(1,1) NOT NULL,
    [idUsuario] INT NOT NULL,
    [idViaje] INT NOT NULL,
    [estadoSolicitud] VARCHAR(20) NOT NULL,
    [tipoSolicitud] VARCHAR(20) NOT NULL,
    [mensajeSolicitud] VARCHAR(255) NULL,

    CONSTRAINT [PK_SOLICITUDES] PRIMARY KEY ([idSolicitud]),

    CONSTRAINT [FK_SOLICITUDES_USUARIOSTAJAMAR]
        FOREIGN KEY ([idUsuario])
        REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]),

    CONSTRAINT [FK_SOLICITUDES_VIAJES]
        FOREIGN KEY ([idViaje])
        REFERENCES [dbo].[VIAJES] ([idViaje]),

    CONSTRAINT [CK_SOLICITUDES_ESTADO]
        CHECK ([estadoSolicitud] IN ('PENDIENTE', 'ACEPTADA', 'CANCELADA')),

    CONSTRAINT [CK_SOLICITUDES_TIPO]
        CHECK ([tipoSolicitud] IN ('SOLICITUD', 'INVITACION'))
);
GO

-- ================================================================
-- 7. PASAJEROS
-- Almacena únicamente pasajeros con invitaciones aceptadas.
-- ================================================================
CREATE TABLE [dbo].[PASAJEROS] (
    [idPasajero] INT IDENTITY(1,1) NOT NULL,
    [idUsuario] INT NOT NULL,
    [idViaje] INT NOT NULL,

    CONSTRAINT [PK_PASAJEROS] PRIMARY KEY ([idPasajero]),

    CONSTRAINT [FK_PASAJEROS_USUARIOSTAJAMAR]
        FOREIGN KEY ([idUsuario])
        REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO]),

    CONSTRAINT [FK_PASAJEROS_VIAJES]
        FOREIGN KEY ([idViaje])
        REFERENCES [dbo].[VIAJES] ([idViaje]),

    CONSTRAINT [UQ_PASAJEROS_USUARIO_VIAJE]
        UNIQUE ([idUsuario], [idViaje])
);
GO

-- ================================================================
-- 8. UBICACIONESUSUARIO
-- ================================================================
CREATE TABLE [dbo].[UBICACIONESUSUARIO] (
    [idUbicacion] INT IDENTITY(1,1) NOT NULL,
    [idUsuario] INT NOT NULL,
    [latitud] DECIMAL(9,6) NULL,
    [longitud] DECIMAL(9,6) NULL,

    CONSTRAINT [PK_UBICACIONESUSUARIO] PRIMARY KEY ([idUbicacion]),

    CONSTRAINT [FK_UBICACIONESUSUARIO_USUARIOSTAJAMAR]
        FOREIGN KEY ([idUsuario])
        REFERENCES [dbo].[USUARIOSTAJAMAR] ([IDUSUARIO])
);
GO
