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
