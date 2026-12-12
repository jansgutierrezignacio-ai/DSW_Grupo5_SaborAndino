IF DB_ID(N'bd_saborAndino') IS NULL
BEGIN
    CREATE DATABASE [bd_saborAndino];
END
GO

USE [bd_saborAndino];
GO

-- Tablas
IF OBJECT_ID(N'[dbo].[Categoria]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Categoria](
        [IdCategoria] [int] IDENTITY(1,1) NOT NULL,
        [NombreCategoria] [varchar](80) NOT NULL,
        [Descripcion] [varchar](150) NULL,
        [Estado] [bit] NOT NULL CONSTRAINT [DF_Categoria_Estado] DEFAULT ((1)),
        CONSTRAINT [PK_Categoria] PRIMARY KEY CLUSTERED ([IdCategoria] ASC),
        CONSTRAINT [UQ_Categoria_Nombre] UNIQUE NONCLUSTERED ([NombreCategoria] ASC)
    );
END
GO

IF OBJECT_ID(N'[dbo].[Rol]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Rol](
        [IdRol] [int] IDENTITY(1,1) NOT NULL,
        [NombreRol] [varchar](50) NOT NULL,
        [Descripcion] [varchar](150) NULL,
        [Estado] [bit] NOT NULL CONSTRAINT [DF_Rol_Estado] DEFAULT ((1)),
        CONSTRAINT [PK_Rol] PRIMARY KEY CLUSTERED ([IdRol] ASC),
        CONSTRAINT [UQ_Rol_Nombre] UNIQUE NONCLUSTERED ([NombreRol] ASC)
    );
END
GO

IF OBJECT_ID(N'[dbo].[Usuario]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Usuario](
        [IdUsuario] [int] IDENTITY(1,1) NOT NULL,
        [Nombres] [varchar](80) NOT NULL,
        [Apellidos] [varchar](80) NOT NULL,
        [Correo] [varchar](100) NOT NULL,
        [Clave] [varchar](255) NOT NULL,
        [Telefono] [varchar](15) NULL,
        [IdRol] [int] NOT NULL,
        [Estado] [bit] NOT NULL CONSTRAINT [DF_Usuario_Estado] DEFAULT ((1)),
        [FechaRegistro] [datetime] NOT NULL CONSTRAINT [DF_Usuario_FechaRegistro] DEFAULT (getdate()),
        CONSTRAINT [PK_Usuario] PRIMARY KEY CLUSTERED ([IdUsuario] ASC),
        CONSTRAINT [UQ_Usuario_Correo] UNIQUE NONCLUSTERED ([Correo] ASC),
        CONSTRAINT [FK_Usuario_Rol] FOREIGN KEY([IdRol]) REFERENCES [dbo].[Rol] ([IdRol])
    );
END
GO

IF OBJECT_ID(N'[dbo].[Cliente]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Cliente](
        [IdCliente] [int] IDENTITY(1,1) NOT NULL,
        [TipoDocumento] [varchar](10) NOT NULL CONSTRAINT [DF_Cliente_TipoDocumento] DEFAULT ('DNI'),
        [NumeroDocumento] [varchar](15) NOT NULL,
        [Nombres] [varchar](80) NOT NULL,
        [Apellidos] [varchar](80) NOT NULL,
        [Telefono] [varchar](15) NULL,
        [Correo] [varchar](100) NULL,
        [Direccion] [varchar](200) NULL,
        [Estado] [bit] NOT NULL CONSTRAINT [DF_Cliente_Estado] DEFAULT ((1)),
        [FechaRegistro] [datetime] NOT NULL CONSTRAINT [DF_Cliente_FechaRegistro] DEFAULT (getdate()),
        CONSTRAINT [PK_Cliente] PRIMARY KEY CLUSTERED ([IdCliente] ASC),
        CONSTRAINT [UQ_Cliente_NumDoc] UNIQUE NONCLUSTERED ([NumeroDocumento] ASC),
        CONSTRAINT [CK_Cliente_TipoDoc] CHECK ([TipoDocumento]='Pasaporte' OR [TipoDocumento]='CE' OR [TipoDocumento]='RUC' OR [TipoDocumento]='DNI')
    );
END
GO

IF OBJECT_ID(N'[dbo].[Plato]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Plato](
        [IdPlato] [int] IDENTITY(1,1) NOT NULL,
        [NombrePlato] [varchar](120) NOT NULL,
        [Descripcion] [varchar](250) NULL,
        [Precio] [decimal](10, 2) NOT NULL,
        [Stock] [int] NOT NULL CONSTRAINT [DF_Plato_Stock] DEFAULT ((0)),
        [IdCategoria] [int] NOT NULL,
        [Estado] [bit] NOT NULL CONSTRAINT [DF_Plato_Estado] DEFAULT ((1)),
        [ImagenUrl] [varchar](200) NULL,
        CONSTRAINT [PK_Plato] PRIMARY KEY CLUSTERED ([IdPlato] ASC),
        CONSTRAINT [FK_Plato_Categoria] FOREIGN KEY([IdCategoria]) REFERENCES [dbo].[Categoria] ([IdCategoria]),
        CONSTRAINT [CK_Plato_Precio] CHECK ([Precio] > (0)),
        CONSTRAINT [CK_Plato_Stock] CHECK ([Stock] >= (0))
    );
END
GO

IF OBJECT_ID(N'[dbo].[Pedido]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Pedido](
        [IdPedido] [int] IDENTITY(1,1) NOT NULL,
        [FechaPedido] [datetime] NOT NULL CONSTRAINT [DF_Pedido_FechaPedido] DEFAULT (getdate()),
        [IdUsuario] [int] NOT NULL,
        [IdCliente] [int] NULL,
        [Total] [decimal](10, 2) NOT NULL CONSTRAINT [DF_Pedido_Total] DEFAULT ((0)),
        [EstadoPedido] [varchar](25) NOT NULL CONSTRAINT [DF_Pedido_EstadoPedido] DEFAULT ('Pendiente'),
        [DireccionEntrega] [varchar](200) NULL,
        [TelefonoContacto] [varchar](15) NULL,
        CONSTRAINT [PK_Pedido] PRIMARY KEY CLUSTERED ([IdPedido] ASC),
        CONSTRAINT [FK_Pedido_Cliente] FOREIGN KEY([IdCliente]) REFERENCES [dbo].[Cliente] ([IdCliente]),
        CONSTRAINT [FK_Pedido_Usuario] FOREIGN KEY([IdUsuario]) REFERENCES [dbo].[Usuario] ([IdUsuario]),
        CONSTRAINT [CK_Pedido_Estado] CHECK ([EstadoPedido]='Cancelado' OR [EstadoPedido]='Pagado' OR [EstadoPedido]='Entregado' OR [EstadoPedido]='En Preparación' OR [EstadoPedido]='Pendiente')
    );
END
GO

IF OBJECT_ID(N'[dbo].[DetallePedido]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DetallePedido](
        [IdDetalle] [int] IDENTITY(1,1) NOT NULL,
        [IdPedido] [int] NOT NULL,
        [IdPlato] [int] NOT NULL,
        [Cantidad] [int] NOT NULL,
        [PrecioUnitario] [decimal](10, 2) NOT NULL,
        [Subtotal] AS ([Cantidad]*[PrecioUnitario]) PERSISTED,
        CONSTRAINT [PK_DetallePedido] PRIMARY KEY CLUSTERED ([IdDetalle] ASC),
        CONSTRAINT [FK_DetallePedido_Pedido] FOREIGN KEY([IdPedido]) REFERENCES [dbo].[Pedido] ([IdPedido]),
        CONSTRAINT [FK_DetallePedido_Plato] FOREIGN KEY([IdPlato]) REFERENCES [dbo].[Plato] ([IdPlato]),
        CONSTRAINT [CK_DetallePedido_Cantidad] CHECK ([Cantidad] > (0)),
        CONSTRAINT [CK_DetallePedido_Precio] CHECK ([PrecioUnitario] > (0))
    );
END
GO

-- Datos base (solo si las tablas están vacías)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Categoria])
BEGIN
    SET IDENTITY_INSERT [dbo].[Categoria] ON;
    INSERT [dbo].[Categoria] ([IdCategoria], [NombreCategoria], [Descripcion], [Estado]) VALUES
    (1, N'Entradas', N'Platos ligeros tradicionales para iniciar', 1),
    (2, N'Platos de Fondo', N'Platos principales típicos de la gastronomía andina', 1),
    (3, N'Sopas y Caldos', N'Caldos tradicionales servidos calientes', 1),
    (4, N'Bebidas', N'Refrescos naturales, chichas e infusiones', 1),
    (5, N'Postres', N'Dulces típicos andinos', 1),
    (6, N'Desayuno', N'Opciones cerradas o armables con café o infusión, jugo, pan o bollería y huevos o proteínas.', 1);
    SET IDENTITY_INSERT [dbo].[Categoria] OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Rol])
BEGIN
    SET IDENTITY_INSERT [dbo].[Rol] ON;
    INSERT [dbo].[Rol] ([IdRol], [NombreRol], [Descripcion], [Estado]) VALUES
    (1, N'Administrador', N'Control total del sistema, usuarios, carta y reportes', 1),
    (2, N'Cajero', N'Gestión de cobros, emisión de comprobantes y cierre de caja', 1),
    (3, N'Mesero', N'Toma de pedidos en salón y asignación de mesas', 1),
    (4, N'Cocinero', N'Visualización y preparación de comandas en cocina', 1),
    (5, N'Usuario', NULL, 1);
    SET IDENTITY_INSERT [dbo].[Rol] OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Usuario])
BEGIN
    SET IDENTITY_INSERT [dbo].[Usuario] ON;
    INSERT [dbo].[Usuario] ([IdUsuario], [Nombres], [Apellidos], [Correo], [Clave], [Telefono], [IdRol], [Estado], [FechaRegistro]) VALUES
    (1, N'Carlos', N'Mendoza Ríos', N'admin@saborandino.pe', N'Admin123*', N'987654321', 1, 1, CAST(N'2026-12-03T22:42:02.353' AS DateTime)),
    (2, N'Lucía', N'Paredes Soto', N'caja@saborandino.pe', N'Caja123*', N'987654322', 2, 1, CAST(N'2026-12-03T22:42:02.353' AS DateTime)),
    (3, N'Diego', N'Huamán Quispe', N'mesero1@saborandino.pe', N'Mesero123*', N'987654323', 3, 1, CAST(N'2026-12-03T22:42:02.353' AS DateTime)),
    (4, N'Rosa', N'Chávez Condori', N'cocina@saborandino.pe', N'Cocina123*', N'987654324', 4, 1, CAST(N'2026-12-03T22:42:02.353' AS DateTime)),
    (5, N'Kevin', N'Campos', N'k@gmail.com', N'123456', N'955666888', 1, 1, CAST(N'2026-12-08T12:12:54.163' AS DateTime)),
    (6, N'Rut', N'Suares', N'rut@gmail.com', N'123456', N'966777231', 5, 1, CAST(N'2026-12-08T13:01:51.047' AS DateTime)),
    (7, N'kaz', N'Yuri', N'ky@gmail.com', N'123456', N'999999888', 5, 1, CAST(N'2026-12-11T23:57:27.400' AS DateTime)),
    (8, N'Fabian', N'Carrillo', N'Fabian@gmail.com', N'123456', N'955763655', 5, 1, CAST(N'2026-12-12T15:07:10.130' AS DateTime));
    SET IDENTITY_INSERT [dbo].[Usuario] OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Cliente])
BEGIN
    SET IDENTITY_INSERT [dbo].[Cliente] ON;
    INSERT [dbo].[Cliente] ([IdCliente], [TipoDocumento], [NumeroDocumento], [Nombres], [Apellidos], [Telefono], [Correo], [Direccion], [Estado], [FechaRegistro]) VALUES
    (1, N'DNI', N'45891234', N'Juan', N'Pérez Gómez', N'991234567', N'juan.perez@gmail.com', N'Av. Los Andes 245, Lima', 1, CAST(N'2026-12-03T22:42:02.360' AS DateTime)),
    (2, N'DNI', N'72345678', N'Valeria', N'Torres Flores', N'992345678', N'valeria.torres@gmail.com', N'Jr. Cusco 812, San Borja', 1, CAST(N'2026-12-03T22:42:02.360' AS DateTime)),
    (3, N'DNI', N'41239876', N'Marco', N'Salazar Vargas', N'993456789', N'marco.salazar@hotmail.com', N'Calle Mantaro 150, Miraflores', 1, CAST(N'2026-12-03T22:42:02.360' AS DateTime)),
    (4, N'RUC', N'20601234561', N'Inversiones Andinas S.A.C.', N'Corporativo', N'014567890', N'contacto@invandinas.pe', N'Av. Javier Prado Este 1420, Surco', 1, CAST(N'2026-12-03T22:42:02.360' AS DateTime)),
    (5, N'DNI', N'48756722', N'Luis', N'Carrillo', N'988666777', N'Luis@gmail.com', N'LT20 Cajamarca', 1, CAST(N'2026-12-08T12:23:18.223' AS DateTime));
    SET IDENTITY_INSERT [dbo].[Cliente] OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Plato])
BEGIN
    SET IDENTITY_INSERT [dbo].[Plato] ON;
    INSERT [dbo].[Plato] ([IdPlato], [NombrePlato], [Descripcion], [Precio], [Stock], [IdCategoria], [Estado], [ImagenUrl]) VALUES
    (1, N'Papa a la Huancaína', N'Papas sancochadas bañadas en crema de ají amarillo y queso fresco', CAST(16.00 AS Decimal(10, 2)), 30, 1, 1, N'/img/platos/5503aed5-4780-4244-b81a-942b54219dd1.jpg'),
    (2, N'Ocopa Arequipeña', N'Papas con salsa de huacatay, maní y queso fresco', CAST(17.00 AS Decimal(10, 2)), 23, 1, 1, N'/img/platos/aff26056-0caf-44d5-9a6f-9b10cd14e64d.jpg'),
    (3, N'Pachamanca a la Olla (3 sabores)', N'Carnes maceradas en chincho y huacatay con habas, papa y humita', CAST(38.00 AS Decimal(10, 2)), 19, 2, 1, N'/img/platos/d5e036ee-4534-4cb7-928f-1fd90b10837d.jpg'),
    (4, N'Trucha Frita con Patacones', N'Trucha fresca dorada acompañada de papas doradas y ensalada criolla', CAST(32.00 AS Decimal(10, 2)), 25, 2, 1, N'/img/platos/33b681e1-c079-4d13-9db6-08e25e41a936.jpg'),
    (5, N'Cuy Chactado', N'Cuy crocante acompañado de papas doradas, maíz tostado y salsa criolla', CAST(45.00 AS Decimal(10, 2)), 15, 2, 1, N'/img/platos/c76891ea-45e1-4189-9911-a1d9d1cb8e89.jpg'),
    (6, N'Rocoto Relleno con Pastel de Papa', N'Rocoto horneado relleno de carne picada con pastel de papa', CAST(34.00 AS Decimal(10, 2)), 18, 2, 1, N'/img/platos/6a9f1ac1-d308-4aa8-97f4-f68749abe20d.jpg'),
    (7, N'Caldo de Gallina', N'Caldo concentrado con presa de gallina, fideos, papa amarilla y huevo', CAST(22.00 AS Decimal(10, 2)), 30, 3, 1, N'/img/platos/8a6c4d01-08e8-4a08-bc46-c07f8ef8e5cc.jpg'),
    (8, N'Chicha Morada (Jarra 1L)', N'Bebida tradicional de maíz morado con piña, canela y limón', CAST(14.00 AS Decimal(10, 2)), 38, 4, 1, N'/img/platos/798446a0-e701-4cef-be7d-29c55589f186.jpg'),
    (9, N'Mate de Coca o Muña', N'Infusión caliente digestiva de hierbas andinas', CAST(6.00 AS Decimal(10, 2)), 48, 4, 1, N'/img/platos/2a194a81-a6ca-4787-97d7-a148b71cd7f2.jpg'),
    (10, N'Mazamorra de Calabaza', N'Postre tradicional andino endulzado con chancaca y especias', CAST(10.00 AS Decimal(10, 2)), 20, 5, 1, N'/img/platos/8eb205d8-c538-4aea-ae26-4c4bb7983255.jpg'),
    (11, N'Lomo Saltado', N'Es un platillo a base de carne de res', CAST(12.00 AS Decimal(10, 2)), 19, 2, 1, N'/img/platos/50e2367a-ae8b-4e79-bbbd-72f65e342824.jpg'),
    (12, N'Pan con Chicharrón', N'Sándwich emblemático con chicharrón de cerdo, camote frito y salsa criolla.', CAST(13.00 AS Decimal(10, 2)), 37, 1, 1, N'/img/platos/c315b16f-688e-49d7-a253-e7961b4c7e46.jpg');
    SET IDENTITY_INSERT [dbo].[Plato] OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Pedido])
BEGIN
    SET IDENTITY_INSERT [dbo].[Pedido] ON;
    INSERT [dbo].[Pedido] ([IdPedido], [FechaPedido], [IdUsuario], [IdCliente], [Total], [EstadoPedido], [DireccionEntrega], [TelefonoContacto]) VALUES
    (1, CAST(N'2026-12-03T22:42:02.370' AS DateTime), 3, 1, CAST(90.00 AS Decimal(10, 2)), N'En Preparación', NULL, NULL),
    (2, CAST(N'2026-12-12T08:09:28.130' AS DateTime), 1, NULL, CAST(37.00 AS Decimal(10, 2)), N'Pendiente', N'Trujillo, avenida España 1455', N'987654321'),
    (3, CAST(N'2026-12-12T08:30:07.583' AS DateTime), 1, NULL, CAST(37.00 AS Decimal(10, 2)), N'Cancelado', N'Trujillo, avenida España 1455', N'987654321'),
    (4, CAST(N'2026-12-12T10:12:25.910' AS DateTime), 7, NULL, CAST(36.00 AS Decimal(10, 2)), N'Cancelado', N'Trujillo, avenida España 1455', N'999999888'),
    (5, CAST(N'2026-12-12T13:52:56.227' AS DateTime), 7, NULL, CAST(37.00 AS Decimal(10, 2)), N'Pagado', N'Trujillo, avenida España 1455', N'999999888'),
    (6, CAST(N'2026-12-12T15:08:14.220' AS DateTime), 8, NULL, CAST(89.00 AS Decimal(10, 2)), N'Pendiente', N'Trujillo, avenida España 1455', N'955763655');
    SET IDENTITY_INSERT [dbo].[Pedido] OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[DetallePedido])
BEGIN
    SET IDENTITY_INSERT [dbo].[DetallePedido] ON;
    INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES
    (1, 1, 1, 2, CAST(16.00 AS Decimal(10, 2))),
    (2, 1, 4, 1, CAST(32.00 AS Decimal(10, 2))),
    (3, 1, 8, 1, CAST(14.00 AS Decimal(10, 2))),
    (4, 1, 9, 2, CAST(6.00 AS Decimal(10, 2))),
    (5, 2, 8, 1, CAST(14.00 AS Decimal(10, 2))),
    (6, 2, 9, 1, CAST(6.00 AS Decimal(10, 2))),
    (7, 2, 2, 1, CAST(17.00 AS Decimal(10, 2))),
    (8, 3, 8, 1, CAST(14.00 AS Decimal(10, 2))),
    (9, 3, 9, 1, CAST(6.00 AS Decimal(10, 2))),
    (10, 3, 2, 1, CAST(17.00 AS Decimal(10, 2))),
    (11, 4, 8, 1, CAST(14.00 AS Decimal(10, 2))),
    (12, 4, 9, 1, CAST(6.00 AS Decimal(10, 2))),
    (13, 4, 1, 1, CAST(16.00 AS Decimal(10, 2))),
    (14, 5, 8, 1, CAST(14.00 AS Decimal(10, 2))),
    (15, 5, 9, 1, CAST(6.00 AS Decimal(10, 2))),
    (16, 5, 2, 1, CAST(17.00 AS Decimal(10, 2))),
    (17, 6, 3, 1, CAST(38.00 AS Decimal(10, 2))),
    (18, 6, 12, 3, CAST(13.00 AS Decimal(10, 2))),
    (19, 6, 11, 1, CAST(12.00 AS Decimal(10, 2)));
    SET IDENTITY_INSERT [dbo].[DetallePedido] OFF;
END
GO