USE master;
GO

CREATE DATABASE BancoUH_Final;
GO

USE [BancoUH_Final];
GO
/****** Objeto: Table [dbo].[AccesosSistema] Fecha de script: 30/11/2026 15:23:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AccesosSistema](
	[AccesoID] [int] NOT NULL,
	[Nombre] [varchar](100) NOT NULL,
	[CorreoElectronico] [varchar](100) NOT NULL,
	[ContrasenaHash] [varchar](255) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[AccesoID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Asignaciones] Fecha de script: 30/11/2026 15:23:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Asignaciones](
	[AsignacionID] [int] NOT NULL,
	[ReparacionID] [int] NOT NULL,
	[TecnicoID] [int] NOT NULL,
	[FechaAsignacion] [date] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[AsignacionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[DetallesReparacion] Fecha de script: 30/11/2026 15:23:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DetallesReparacion](
	[DetalleID] [int] NOT NULL,
	[ReparacionID] [int] NOT NULL,
	[Descripcion] [varchar](500) NOT NULL,
	[FechaInicio] [date] NOT NULL,
	[FechaFin] [date] NULL,
PRIMARY KEY CLUSTERED 
(
	[DetalleID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Equipos] Fecha de script: 30/11/2026 15:23:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Equipos](
	[EquipoID] [int] NOT NULL,
	[TipoEquipo] [varchar](100) NULL,
	[Modelo] [varchar](100) NULL,
	[UsuarioID] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[EquipoID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Reparaciones] Fecha de script: 30/11/2026 15:23:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Reparaciones](
	[ReparacionID] [int] NOT NULL,
	[EquipoID] [int] NOT NULL,
	[FechaSolicitud] [date] NOT NULL,
	[Estado] [varchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ReparacionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Tecnicos] Fecha de script: 30/11/2026 15:23:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Tecnicos](
	[TecnicoID] [int] NOT NULL,
	[Nombre] [varchar](100) NULL,
	[Especialidad] [varchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[TecnicoID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Usuarios] Fecha de script: 30/11/2026 15:23:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Usuarios](
	[UsuarioID] [int] NOT NULL,
	[Nombre] [varchar](100) NULL,
	[CorreoElectronico] [varchar](100) NULL,
	[Telefono] [varchar](20) NULL,
PRIMARY KEY CLUSTERED 
(
	[UsuarioID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
INSERT [dbo].[Equipos] ([EquipoID], [TipoEquipo], [Modelo], [UsuarioID]) VALUES (1, N'Laptop', N'HP Pavilion 15', 1)
GO
INSERT [dbo].[Tecnicos] ([TecnicoID], [Nombre], [Especialidad]) VALUES (2, N'Juan Perez', N'Reparacion de computadoras')
GO
INSERT [dbo].[Usuarios] ([UsuarioID], [Nombre], [CorreoElectronico], [Telefono]) VALUES (1, N'Carlos Ramirez', N'carlos@gmail.com', N'88888888')
GO
SET ANSI_PADDING ON
GO
/****** Objeto: Index [UQ__AccesosS__531402F3F2611422] Fecha de script: 30/11/2026 15:23:29 ******/
ALTER TABLE [dbo].[AccesosSistema] ADD UNIQUE NONCLUSTERED 
(
	[CorreoElectronico] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Asignaciones]  WITH CHECK ADD FOREIGN KEY([ReparacionID])
REFERENCES [dbo].[Reparaciones] ([ReparacionID])
GO
ALTER TABLE [dbo].[Asignaciones]  WITH CHECK ADD FOREIGN KEY([TecnicoID])
REFERENCES [dbo].[Tecnicos] ([TecnicoID])
GO
ALTER TABLE [dbo].[DetallesReparacion]  WITH CHECK ADD FOREIGN KEY([ReparacionID])
REFERENCES [dbo].[Reparaciones] ([ReparacionID])
GO
ALTER TABLE [dbo].[Equipos]  WITH CHECK ADD  CONSTRAINT [FK_Equipos_Usuarios] FOREIGN KEY([UsuarioID])
REFERENCES [dbo].[Usuarios] ([UsuarioID])
GO
ALTER TABLE [dbo].[Equipos] CHECK CONSTRAINT [FK_Equipos_Usuarios]
GO
ALTER TABLE [dbo].[Reparaciones]  WITH CHECK ADD FOREIGN KEY([EquipoID])
REFERENCES [dbo].[Equipos] ([EquipoID])
GO
/****** Objeto: StoredProcedure [dbo].[AgregarAcceso] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[AgregarAcceso]
    @AccesoID INT,
    @Nombre VARCHAR(100),
    @CorreoElectronico VARCHAR(100),
    @ContrasenaHash VARCHAR(255)
AS
BEGIN
    INSERT INTO AccesosSistema
        (AccesoID, Nombre, CorreoElectronico, ContrasenaHash)
    VALUES
        (@AccesoID, @Nombre, @CorreoElectronico, @ContrasenaHash);
END;

GO
/****** Objeto: StoredProcedure [dbo].[AgregarAsignacion] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[AgregarAsignacion]
    @AsignacionID INT,
    @ReparacionID INT,
    @TecnicoID INT,
    @FechaAsignacion DATE
AS
BEGIN
    INSERT INTO Asignaciones
        (AsignacionID, ReparacionID, TecnicoID, FechaAsignacion)
    VALUES
        (@AsignacionID, @ReparacionID, @TecnicoID, @FechaAsignacion);
END;

GO
/****** Objeto: StoredProcedure [dbo].[AgregarDetalleReparacion] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[AgregarDetalleReparacion]
    @DetalleID INT,
    @ReparacionID INT,
    @Descripcion VARCHAR(500),
    @FechaInicio DATE,
    @FechaFin DATE
AS
BEGIN
    INSERT INTO DetallesReparacion
        (DetalleID, ReparacionID, Descripcion, FechaInicio, FechaFin)
    VALUES
        (@DetalleID, @ReparacionID, @Descripcion, @FechaInicio, @FechaFin);
END;

GO
/****** Objeto: StoredProcedure [dbo].[AgregarEquipo] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[AgregarEquipo]
    @EquipoID INT,
    @TipoEquipo VARCHAR(100),
    @Modelo VARCHAR(100),
    @UsuarioID INT
AS
BEGIN
    INSERT INTO Equipos
        (EquipoID, TipoEquipo, Modelo, UsuarioID)
    VALUES
        (@EquipoID, @TipoEquipo, @Modelo, @UsuarioID);
END;

GO
/****** Objeto: StoredProcedure [dbo].[AgregarReparacion] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[AgregarReparacion]
    @ReparacionID INT,
    @EquipoID INT,
    @FechaSolicitud DATE,
    @Estado VARCHAR(50)
AS
BEGIN
    INSERT INTO Reparaciones
        (ReparacionID, EquipoID, FechaSolicitud, Estado)
    VALUES
        (@ReparacionID, @EquipoID, @FechaSolicitud, @Estado);
END;

GO
/****** Objeto: StoredProcedure [dbo].[AgregarTecnico] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[AgregarTecnico]
    @TecnicoID INT,
    @Nombre VARCHAR(100),
    @Especialidad VARCHAR(100)
AS
BEGIN
    INSERT INTO Tecnicos
        (TecnicoID, Nombre, Especialidad)
    VALUES
        (@TecnicoID, @Nombre, @Especialidad);
END;

GO
/****** Objeto: StoredProcedure [dbo].[AgregarUsuario] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[AgregarUsuario]
    @UsuarioID INT,
    @Nombre VARCHAR(100),
    @CorreoElectronico VARCHAR(100),
    @Telefono VARCHAR(20)
AS
BEGIN
    INSERT INTO Usuarios
        (UsuarioID, Nombre, CorreoElectronico, Telefono)
    VALUES
        (@UsuarioID, @Nombre, @CorreoElectronico, @Telefono);
END;

GO
/****** Objeto: StoredProcedure [dbo].[ConsultarAsignaciones] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[ConsultarAsignaciones]
AS
BEGIN
    SELECT * FROM Asignaciones;
END;

GO
/****** Objeto: StoredProcedure [dbo].[ConsultarDetallesReparacion] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[ConsultarDetallesReparacion]
AS
BEGIN
    SELECT * FROM DetallesReparacion;
END;

GO
/****** Objeto: StoredProcedure [dbo].[ConsultarEquipos] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[ConsultarEquipos]
AS
BEGIN
    SELECT * FROM Equipos;
END;

GO
/****** Objeto: StoredProcedure [dbo].[ConsultarReparaciones] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[ConsultarReparaciones]
AS
BEGIN
    SELECT * FROM Reparaciones;
END;

GO
/****** Objeto: StoredProcedure [dbo].[ConsultarTecnicos] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[ConsultarTecnicos]
AS
BEGIN
    SELECT * FROM Tecnicos;
END;

GO
/****** Objeto: StoredProcedure [dbo].[ConsultarUsuarios] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[ConsultarUsuarios]
AS
BEGIN
    SELECT * FROM Usuarios;
END;

GO
/****** Objeto: StoredProcedure [dbo].[EliminarAsignacion] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[EliminarAsignacion]
    @AsignacionID INT
AS
BEGIN
    DELETE FROM Asignaciones
    WHERE AsignacionID = @AsignacionID;
END;

GO
/****** Objeto: StoredProcedure [dbo].[EliminarDetalleReparacion] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[EliminarDetalleReparacion]
    @DetalleID INT
AS
BEGIN
    DELETE FROM DetallesReparacion
    WHERE DetalleID = @DetalleID;
END;

GO
/****** Objeto: StoredProcedure [dbo].[EliminarEquipo] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[EliminarEquipo]
    @EquipoID INT
AS
BEGIN
    DELETE FROM Equipos
    WHERE EquipoID = @EquipoID;
END;

GO
/****** Objeto: StoredProcedure [dbo].[EliminarReparacion] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[EliminarReparacion]
    @ReparacionID INT
AS
BEGIN
    DELETE FROM Reparaciones
    WHERE ReparacionID = @ReparacionID;
END;

GO
/****** Objeto: StoredProcedure [dbo].[EliminarTecnico] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[EliminarTecnico]
    @TecnicoID INT
AS
BEGIN
    DELETE FROM Tecnicos
    WHERE TecnicoID = @TecnicoID;
END;

GO
/****** Objeto: StoredProcedure [dbo].[EliminarUsuario] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[EliminarUsuario]
    @UsuarioID INT
AS
BEGIN
    DELETE FROM Usuarios
    WHERE UsuarioID = @UsuarioID;
END;

GO
/****** Objeto: StoredProcedure [dbo].[ModificarAsignacion] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[ModificarAsignacion]
    @AsignacionID INT,
    @ReparacionID INT,
    @TecnicoID INT,
    @FechaAsignacion DATE
AS
BEGIN
    UPDATE Asignaciones
    SET ReparacionID = @ReparacionID,
        TecnicoID = @TecnicoID,
        FechaAsignacion = @FechaAsignacion
    WHERE AsignacionID = @AsignacionID;
END;

GO
/****** Objeto: StoredProcedure [dbo].[ModificarDetalleReparacion] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[ModificarDetalleReparacion]
    @DetalleID INT,
    @ReparacionID INT,
    @Descripcion VARCHAR(500),
    @FechaInicio DATE,
    @FechaFin DATE
AS
BEGIN
    UPDATE DetallesReparacion
    SET ReparacionID = @ReparacionID,
        Descripcion = @Descripcion,
        FechaInicio = @FechaInicio,
        FechaFin = @FechaFin
    WHERE DetalleID = @DetalleID;
END;

GO
/****** Objeto: StoredProcedure [dbo].[ModificarEquipo] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[ModificarEquipo]
    @EquipoID INT,
    @TipoEquipo VARCHAR(100),
    @Modelo VARCHAR(100),
    @UsuarioID INT
AS
BEGIN
    UPDATE Equipos
    SET TipoEquipo = @TipoEquipo,
        Modelo = @Modelo,
        UsuarioID = @UsuarioID
    WHERE EquipoID = @EquipoID;
END;

GO
/****** Objeto: StoredProcedure [dbo].[ModificarReparacion] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[ModificarReparacion]
    @ReparacionID INT,
    @EquipoID INT,
    @FechaSolicitud DATE,
    @Estado VARCHAR(50)
AS
BEGIN
    UPDATE Reparaciones
    SET EquipoID = @EquipoID,
        FechaSolicitud = @FechaSolicitud,
        Estado = @Estado
    WHERE ReparacionID = @ReparacionID;
END;

GO
/****** Objeto: StoredProcedure [dbo].[ModificarTecnico] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[ModificarTecnico]
    @TecnicoID INT,
    @Nombre VARCHAR(100),
    @Especialidad VARCHAR(100)
AS
BEGIN
    UPDATE Tecnicos
    SET Nombre = @Nombre,
        Especialidad = @Especialidad
    WHERE TecnicoID = @TecnicoID;
END;

GO
/****** Objeto: StoredProcedure [dbo].[ModificarUsuario] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[ModificarUsuario]
    @UsuarioID INT,
    @Nombre VARCHAR(100),
    @CorreoElectronico VARCHAR(100),
    @Telefono VARCHAR(20)
AS
BEGIN
    UPDATE Usuarios
    SET Nombre = @Nombre,
        CorreoElectronico = @CorreoElectronico,
        Telefono = @Telefono
    WHERE UsuarioID = @UsuarioID;
END;

GO
/****** Objeto: StoredProcedure [dbo].[ObtenerCredenciales] Fecha de script: 30/11/2026 15:23:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[ObtenerCredenciales]
    @CorreoElectronico VARCHAR(100)
AS
BEGIN
    SELECT AccesoID, Nombre, CorreoElectronico, ContrasenaHash
    FROM AccesosSistema
    WHERE CorreoElectronico = @CorreoElectronico;
END;

GO
