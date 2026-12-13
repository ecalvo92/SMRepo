USE [master]
GO

CREATE DATABASE [SM_BD]
GO

USE [SM_BD]
GO

CREATE TABLE [dbo].[Error](
	[IdError] [bigint] IDENTITY(1,1) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[Error] [nvarchar](max) NOT NULL,
	[FechaHora] [datetime] NOT NULL,
	[Origen] [nvarchar](100) NOT NULL,
 CONSTRAINT [PK_Error] PRIMARY KEY CLUSTERED 
(
	[IdError] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

CREATE TABLE [dbo].[Mensaje](
	[IdMensaje] [int] IDENTITY(1,1) NOT NULL,
	[Mensaje] [nvarchar](max) NOT NULL,
	[FechaHora] [datetime] NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[IdSolicitud] [int] NOT NULL,
 CONSTRAINT [PK_Mensaje] PRIMARY KEY CLUSTERED 
(
	[IdMensaje] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

CREATE TABLE [dbo].[Rol](
	[IdRol] [smallint] IDENTITY(1,1) NOT NULL,
	[NombreRol] [nvarchar](100) NOT NULL,
 CONSTRAINT [PK_Rol] PRIMARY KEY CLUSTERED 
(
	[IdRol] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Solicitud](
	[IdSolicitud] [int] IDENTITY(1,1) NOT NULL,
	[Titulo] [varchar](200) NOT NULL,
	[Descripcion] [varchar](5000) NOT NULL,
	[FechaRegistro] [datetime] NOT NULL,
	[FechaFinalizacion] [datetime] NULL,
	[IdUsuarioRegular] [int] NOT NULL,
	[IdUsuarioAdmin] [int] NOT NULL,
	[IdEstado] [int] NOT NULL,
	[Solucion] [varchar](5000) NULL,
 CONSTRAINT [PK_Solicitud] PRIMARY KEY CLUSTERED 
(
	[IdSolicitud] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[SolicitudEstado](
	[IdEstado] [int] IDENTITY(1,1) NOT NULL,
	[NombreEstado] [varchar](200) NOT NULL,
 CONSTRAINT [PK_SolicitudEstado] PRIMARY KEY CLUSTERED 
(
	[IdEstado] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Usuario](
	[IdUsuario] [int] IDENTITY(1,1) NOT NULL,
	[Identificacion] [nvarchar](20) NOT NULL,
	[NombreCompleto] [nvarchar](250) NOT NULL,
	[CorreoElectronico] [nvarchar](100) NOT NULL,
	[Contrasenna] [nvarchar](100) NOT NULL,
	[Estado] [bit] NOT NULL,
	[IdRol] [smallint] NOT NULL,
 CONSTRAINT [PK_Usuario] PRIMARY KEY CLUSTERED 
(
	[IdUsuario] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

SET IDENTITY_INSERT [dbo].[Rol] ON 
GO
INSERT [dbo].[Rol] ([IdRol], [NombreRol]) VALUES (1, N'Cliente')
GO
INSERT [dbo].[Rol] ([IdRol], [NombreRol]) VALUES (2, N'Soporte')
GO
SET IDENTITY_INSERT [dbo].[Rol] OFF
GO

SET IDENTITY_INSERT [dbo].[Solicitud] ON 
GO
INSERT [dbo].[Solicitud] ([IdSolicitud], [Titulo], [Descripcion], [FechaRegistro], [FechaFinalizacion], [IdUsuarioRegular], [IdUsuarioAdmin], [IdEstado], [Solucion]) VALUES (1, N'Se dañó el mouse', N'Estaba trabajando normalmente y el mouse dejó de funcionar, ocupo cambio de baterías.', CAST(N'2026-11-28T10:55:46.630' AS DateTime), CAST(N'2026-12-12T08:20:59.027' AS DateTime), 1, 2, 3, N'Solicitud cancelada por el usuario')
GO
INSERT [dbo].[Solicitud] ([IdSolicitud], [Titulo], [Descripcion], [FechaRegistro], [FechaFinalizacion], [IdUsuarioRegular], [IdUsuarioAdmin], [IdEstado], [Solucion]) VALUES (2, N'Se dañó el cargador de la PC', N'asdasdasdasdas', CAST(N'2026-12-12T08:21:31.400' AS DateTime), CAST(N'2026-12-12T08:53:44.317' AS DateTime), 1, 2, 2, N'Se atendió lo necesario y tuvimos que escalar la solicitud al departamento de proveedores.')
GO
INSERT [dbo].[Solicitud] ([IdSolicitud], [Titulo], [Descripcion], [FechaRegistro], [FechaFinalizacion], [IdUsuarioRegular], [IdUsuarioAdmin], [IdEstado], [Solucion]) VALUES (3, N'Se dañó el cargador de la PC', N'sadasdasdasdas', CAST(N'2026-12-12T08:21:49.763' AS DateTime), NULL, 1, 4, 1, NULL)
GO
INSERT [dbo].[Solicitud] ([IdSolicitud], [Titulo], [Descripcion], [FechaRegistro], [FechaFinalizacion], [IdUsuarioRegular], [IdUsuarioAdmin], [IdEstado], [Solucion]) VALUES (4, N'Se dañó el cargador de la PC', N'sdasdasdasdas', CAST(N'2026-12-12T08:22:01.180' AS DateTime), NULL, 1, 3, 1, NULL)
GO
INSERT [dbo].[Solicitud] ([IdSolicitud], [Titulo], [Descripcion], [FechaRegistro], [FechaFinalizacion], [IdUsuarioRegular], [IdUsuarioAdmin], [IdEstado], [Solucion]) VALUES (5, N'Se dañó el cargador de la PC', N'asdasdsadas', CAST(N'2026-12-12T08:22:13.390' AS DateTime), NULL, 1, 3, 1, NULL)
GO
SET IDENTITY_INSERT [dbo].[Solicitud] OFF
GO

SET IDENTITY_INSERT [dbo].[SolicitudEstado] ON 
GO
INSERT [dbo].[SolicitudEstado] ([IdEstado], [NombreEstado]) VALUES (1, N'Abierto')
GO
INSERT [dbo].[SolicitudEstado] ([IdEstado], [NombreEstado]) VALUES (2, N'Atendido')
GO
INSERT [dbo].[SolicitudEstado] ([IdEstado], [NombreEstado]) VALUES (3, N'Cancelado')
GO
SET IDENTITY_INSERT [dbo].[SolicitudEstado] OFF
GO

SET IDENTITY_INSERT [dbo].[Usuario] ON 
GO
INSERT [dbo].[Usuario] ([IdUsuario], [Identificacion], [NombreCompleto], [CorreoElectronico], [Contrasenna], [Estado], [IdRol]) VALUES (1, N'304590415', N'EDUARDO JOSE CALVO CASTILLO', N'ecalvo90415@ufide.ac.cr', N'$2a$11$I1lbsrI75P38BS7grfURiukCFtKWCfq/HCYvoV2RWYQE3e9cDcQGC', 1, 1)
GO
INSERT [dbo].[Usuario] ([IdUsuario], [Identificacion], [NombreCompleto], [CorreoElectronico], [Contrasenna], [Estado], [IdRol]) VALUES (2, N'603700873', N'FLOR DE LIZ MARTINEZ GARCIA', N'flordelismg07@gmail.com', N'$2a$11$YDQKwTpbQMvWF5RR5OJXT.3FdYRTk5aHXDlKetL7DmNKMcVPUlwHi', 1, 2)
GO
INSERT [dbo].[Usuario] ([IdUsuario], [Identificacion], [NombreCompleto], [CorreoElectronico], [Contrasenna], [Estado], [IdRol]) VALUES (3, N'118110028', N'HERMES JOSUE QUESADA MONTERO', N'hquesada10028@ufide.ac.cr', N'$2a$11$RZri2u8f9zWoppBTFfLcsu869JzJEZHk6W2BQN9hrOP1Ycninx91.', 1, 2)
GO
INSERT [dbo].[Usuario] ([IdUsuario], [Identificacion], [NombreCompleto], [CorreoElectronico], [Contrasenna], [Estado], [IdRol]) VALUES (4, N'117470918', N'JOSE ANDRES SEQUEIRA JIMENEZ', N'jsequeira70918@ufide.ac.cr', N'$2a$11$TWibCqMiqosAFZRAWKo9au0tLgIVvdtrnN4StbOnwtneD4YvAKgEq', 1, 2)
GO
SET IDENTITY_INSERT [dbo].[Usuario] OFF
GO

ALTER TABLE [dbo].[Usuario] ADD  CONSTRAINT [UK_Usuario_CorreoElectronico] UNIQUE NONCLUSTERED 
(
	[CorreoElectronico] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Usuario] ADD  CONSTRAINT [UK_Usuario_Identificacion] UNIQUE NONCLUSTERED 
(
	[Identificacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Mensaje]  WITH CHECK ADD  CONSTRAINT [FK_Mensaje_Solicitud] FOREIGN KEY([IdSolicitud])
REFERENCES [dbo].[Solicitud] ([IdSolicitud])
GO
ALTER TABLE [dbo].[Mensaje] CHECK CONSTRAINT [FK_Mensaje_Solicitud]
GO

ALTER TABLE [dbo].[Mensaje]  WITH CHECK ADD  CONSTRAINT [FK_Mensaje_Usuario] FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[Usuario] ([IdUsuario])
GO
ALTER TABLE [dbo].[Mensaje] CHECK CONSTRAINT [FK_Mensaje_Usuario]
GO

ALTER TABLE [dbo].[Solicitud]  WITH CHECK ADD  CONSTRAINT [FK_Solicitud_SolicitudEstado] FOREIGN KEY([IdEstado])
REFERENCES [dbo].[SolicitudEstado] ([IdEstado])
GO
ALTER TABLE [dbo].[Solicitud] CHECK CONSTRAINT [FK_Solicitud_SolicitudEstado]
GO

ALTER TABLE [dbo].[Usuario]  WITH CHECK ADD  CONSTRAINT [FK_Usuario_Rol] FOREIGN KEY([IdRol])
REFERENCES [dbo].[Rol] ([IdRol])
GO
ALTER TABLE [dbo].[Usuario] CHECK CONSTRAINT [FK_Usuario_Rol]
GO

CREATE PROCEDURE [dbo].[sp_ActualizarContrasenna] 
	@UsuarioId		int,
	@Contrasenna	nvarchar(100)
AS
BEGIN
	
	UPDATE Usuario
	SET	Contrasenna = @Contrasenna
	WHERE IdUsuario = @UsuarioId

END
GO

CREATE PROCEDURE [dbo].[sp_ActualizarDatosPersonales] 
	@UsuarioId			int,
	@CorreoElectronico	nvarchar(100),
	@Identificacion		nvarchar(20),
	@NombreCompleto		nvarchar(250)
AS
BEGIN
	
	UPDATE Usuario
	SET	CorreoElectronico = @CorreoElectronico,
		Identificacion = @Identificacion,
		NombreCompleto = @NombreCompleto
	WHERE IdUsuario = @UsuarioId

END
GO

CREATE PROCEDURE [dbo].[sp_AtenderSolicitud] 
	@IdSolicitud int,
    @IdUsuarioAdmin int,
	@Solucion NVARCHAR(MAX)
AS
BEGIN
	
   UPDATE	Solicitud
   SET		IdEstado = 2,
			FechaFinalizacion = GETDATE(),
			Solucion = @Solucion
	WHERE	IdSolicitud = @IdSolicitud
		AND IdUsuarioAdmin = @IdUsuarioAdmin
		AND IdEstado = 1

END
GO

CREATE PROCEDURE [dbo].[sp_CancelarSolicitud] 
	@IdSolicitud int,
    @IdUsuarioRegular int
AS
BEGIN
	
   UPDATE	Solicitud
   SET		IdEstado = 3,
			FechaFinalizacion = GETDATE(),
			Solucion = 'Solicitud cancelada por el usuario'
	WHERE	IdSolicitud = @IdSolicitud
		AND IdUsuarioRegular = @IdUsuarioRegular
		AND IdEstado = 1

END
GO

CREATE PROCEDURE [dbo].[sp_ConsultarIdentificacion]
	@Identificacion	nvarchar(20)
AS
BEGIN
	
	DECLARE @EstadoActivo BIT = 1

	SELECT	IdUsuario,Identificacion,NombreCompleto,CorreoElectronico,Estado
	FROM	dbo.Usuario
	WHERE	Identificacion = @Identificacion
		AND Estado = 1

END
GO

CREATE PROCEDURE [dbo].[sp_ConsultarIdUsuario]
	@IdUsuario	INT
AS
BEGIN

	SELECT	IdUsuario,Identificacion,NombreCompleto,CorreoElectronico,
			Estado,Contrasenna, R.IdRol, NombreRol
	FROM	dbo.Usuario U
	INNER JOIN dbo.Rol R ON U.IdRol = R.IdRol
	WHERE	IdUsuario = @IdUsuario

END
GO

CREATE PROCEDURE [dbo].[sp_ConsultarMensajes]
	@IdSolicitud	INT
AS
BEGIN

    SELECT  IdMensaje,
            Mensaje,
            FechaHora,
            M.IdUsuario,
            U.NombreCompleto 'NombreUsuario'
      FROM  Mensaje M
      INNER JOIN Usuario U ON M.IdUsuario = U.IdUsuario
      WHERE IdSolicitud = @IdSolicitud
      ORDER BY FechaHora

END
GO

CREATE PROCEDURE [dbo].[sp_ConsultarSolicitudesAbiertas]
	@IdUsuario	INT,
    @IdRol      INT
AS
BEGIN

    IF(@IdRol = 1)
    BEGIN

        SELECT  IdSolicitud,
                Titulo,
                U.NombreCompleto 'NombreInterlocutor'
        FROM  Solicitud S
        INNER JOIN Usuario U ON S.IdUsuarioAdmin = U.IdUsuario
        WHERE   IdUsuarioRegular = @IdUsuario
            AND IdEstado = 1

    END
    ELSE
    BEGIN

        SELECT  IdSolicitud,
                Titulo,
                U.NombreCompleto 'NombreInterlocutor'
        FROM  Solicitud S
        INNER JOIN Usuario U ON S.IdUsuarioRegular = U.IdUsuario
        WHERE   IdUsuarioAdmin = @IdUsuario
            AND IdEstado = 1

    END

END
GO

CREATE PROCEDURE [dbo].[sp_ConsultarSolicitudesAdmin]
	@IdUsuario	INT
AS
BEGIN

    SELECT  IdSolicitud,
            Titulo,
            Descripcion,
            FechaRegistro,
            FechaFinalizacion,
            U.NombreCompleto 'NombreUsuario',
            SE.NombreEstado  'NombreEstado'
      FROM  Solicitud S
      INNER JOIN Usuario U ON S.IdUsuarioRegular = U.IdUsuario
      INNER JOIN SolicitudEstado SE ON S.IdEstado = SE.IdEstado
    WHERE  IdUsuarioAdmin = @IdUsuario

END
GO

CREATE PROCEDURE [dbo].[sp_ConsultarSolicitudesUsuario]
	@IdUsuario	INT
AS
BEGIN

    SELECT  IdSolicitud,
            Titulo,
            Descripcion,
            FechaRegistro,
            FechaFinalizacion,
            U.NombreCompleto 'NombreAdmin',
            SE.NombreEstado  'NombreEstado'
      FROM  Solicitud S
      INNER JOIN Usuario U ON S.IdUsuarioAdmin = U.IdUsuario
      INNER JOIN SolicitudEstado SE ON S.IdEstado = SE.IdEstado
    WHERE  IdUsuarioRegular = @IdUsuario

END
GO

CREATE PROCEDURE [dbo].[sp_IniciarSesionUsuario]
	@CorreoElectronico	nvarchar(100)
AS
BEGIN
	
	DECLARE @EstadoActivo BIT = 1

	SELECT	IdUsuario,Identificacion,NombreCompleto,CorreoElectronico,
			Estado,Contrasenna, R.IdRol, NombreRol
	FROM	dbo.Usuario U
	INNER JOIN dbo.Rol R ON U.IdRol = R.IdRol
	WHERE	CorreoElectronico = @CorreoElectronico
		AND Estado = 1

END
GO

CREATE PROCEDURE [dbo].[sp_ObtenerInterlocutorSolicitud]
	@IdSolicitud	INT,
    @IdUsuario      INT
AS
BEGIN

    SELECT  CASE WHEN IdUsuarioRegular = @IdUsuario 
                 THEN IdUsuarioAdmin
                 ELSE IdUsuarioRegular 
            END
    FROM    Solicitud S
    WHERE   IdSolicitud = @IdSolicitud
       
END
GO

CREATE PROCEDURE [dbo].[sp_RegistrarMensaje] 
	@Mensaje nvarchar(max),
    @IdUsuario int,
    @IdSolicitud int
AS
BEGIN
	
    INSERT INTO Mensaje (Mensaje,FechaHora,IdUsuario,IdSolicitud)
    VALUES (@Mensaje,GETDATE(),@IdUsuario,@IdSolicitud)

    SELECT SCOPE_IDENTITY() AS 'IdMensaje'
	
END
GO

CREATE PROCEDURE [dbo].[sp_RegistroErrores] 
	@IdUsuario int, 
	@Error     nvarchar(max), 
	@Origen	   nvarchar(100)
AS
BEGIN
	
    INSERT INTO dbo.Error (IdUsuario,Error,FechaHora,Origen)
    VALUES (@IdUsuario, @Error, GETDATE(), @Origen)
	
END
GO

CREATE PROCEDURE [dbo].[sp_RegistroSolicitud] 
	@Titulo varchar(200),
	@Descripcion varchar(5000),
    @IdUsuarioRegular int
AS
BEGIN
	
    DECLARE @IdUsuarioAdmin INT

    SELECT  TOP 1 @IdUsuarioAdmin = U.IdUsuario
    FROM    Usuario U
    LEFT    JOIN Solicitud S ON U.IdUsuario = S.IdUsuarioAdmin
                            AND S.IdEstado = 1
    WHERE   U.IdRol = 2
    GROUP BY U.IdUsuario
    ORDER BY COUNT(S.IdSolicitud), NEWID()

    INSERT INTO Solicitud (Titulo,Descripcion,FechaRegistro,FechaFinalizacion
           ,IdUsuarioRegular,IdUsuarioAdmin,IdEstado,Solucion)
    VALUES (@Titulo,@Descripcion,GETDATE(),NULL,
            @IdUsuarioRegular,@IdUsuarioAdmin,1,NULL)

    SELECT SCOPE_IDENTITY() AS 'IdSolicitud'

END
GO

CREATE PROCEDURE [dbo].[sp_RegistroUsuarios] 
	@Identificacion		nvarchar(20),
	@NombreCompleto		nvarchar(250),
	@CorreoElectronico	nvarchar(100),
	@Contrasenna		nvarchar(100)
AS
BEGIN
	
	DECLARE @EstadoActivo BIT = 1
	DECLARE @RolUsuario INT = 1

	IF NOT EXISTS(
		SELECT	1 FROM dbo.Usuario
		WHERE	Identificacion = @Identificacion
			OR	CorreoElectronico = @CorreoElectronico)
	BEGIN

		INSERT INTO dbo.Usuario(Identificacion,NombreCompleto,CorreoElectronico,Contrasenna,Estado,IdRol)
		VALUES(@Identificacion,@NombreCompleto,@CorreoElectronico,@Contrasenna,@EstadoActivo,@RolUsuario)

	END
END
GO

CREATE PROCEDURE [dbo].[sp_ValidarAccesoSolicitud]
	@IdSolicitud	INT,
    @IdUsuario  INT
AS
BEGIN

    SELECT  COUNT(1)
    FROM  Solicitud S
    WHERE   IdSolicitud = @IdSolicitud
        AND (IdUsuarioRegular = @IdUsuario
            OR IdUsuarioAdmin = @IdUsuario)

END
GO