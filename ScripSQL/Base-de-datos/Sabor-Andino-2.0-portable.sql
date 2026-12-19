/* =====================================================================
   Sabor Andino - Base de datos completa (version 2.0)
   Grupo 5 - DSW

   COMO USARLO (en SQL Server Management Studio):
     1. Abre este archivo y pulsa "Ejecutar" (F5). No hace falta elegir base.
     2. Se BORRA y se vuelve a crear la base "bd_saborAndino" desde cero,
        con los mismos datos de prueba para todo el grupo.
        (Si tenias datos propios en esa base, se pierden.)
     3. Al final se muestran los conteos para comprobar que quedo bien.

   Cuentas de prueba (clave en texto plano, solo para pruebas):
     Administrador : admin@gmail.com       / Admin123*
     Restaurante   : cocina@gmail.com      / 123456
     Repartidor    : repartidor@gmail.com  / 123456
     Cliente       : kevin@gmail.com       / 123456

   Incluye: 4 roles, estados de pedido (Pendiente, En Preparacion, Listo,
   En camino, Entregado, Pagado, Cancelado) y la columna Pedido.IdRepartidor.
   ===================================================================== */

USE [master]
GO

IF DB_ID(N'bd_saborAndino') IS NOT NULL
BEGIN
    ALTER DATABASE [bd_saborAndino] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [bd_saborAndino];
END
GO

-- Sin rutas de archivos: SQL Server usa la carpeta de datos de cada equipo
CREATE DATABASE [bd_saborAndino]
GO

USE [bd_saborAndino]
GO
/****** Objeto: Table [dbo].[Categoria] Fecha de script: 19/12/2026 01:19:48 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Categoria](
	[IdCategoria] [int] IDENTITY(1,1) NOT NULL,
	[NombreCategoria] [varchar](80) NOT NULL,
	[Descripcion] [varchar](150) NULL,
	[Estado] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdCategoria] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Cliente] Fecha de script: 19/12/2026 01:19:48 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Cliente](
	[IdCliente] [int] IDENTITY(1,1) NOT NULL,
	[TipoDocumento] [varchar](10) NOT NULL,
	[NumeroDocumento] [varchar](15) NOT NULL,
	[Nombres] [varchar](80) NOT NULL,
	[Apellidos] [varchar](80) NOT NULL,
	[Telefono] [varchar](15) NULL,
	[Correo] [varchar](100) NULL,
	[Direccion] [varchar](200) NULL,
	[Estado] [bit] NOT NULL,
	[FechaRegistro] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdCliente] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[DetallePedido] Fecha de script: 19/12/2026 01:19:48 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DetallePedido](
	[IdDetalle] [int] IDENTITY(1,1) NOT NULL,
	[IdPedido] [int] NOT NULL,
	[IdPlato] [int] NOT NULL,
	[Cantidad] [int] NOT NULL,
	[PrecioUnitario] [decimal](10, 2) NOT NULL,
	[Subtotal]  AS ([Cantidad]*[PrecioUnitario]) PERSISTED,
PRIMARY KEY CLUSTERED 
(
	[IdDetalle] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Pedido] Fecha de script: 19/12/2026 01:19:48 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Pedido](
	[IdPedido] [int] IDENTITY(1,1) NOT NULL,
	[FechaPedido] [datetime] NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[IdCliente] [int] NULL,
	[Total] [decimal](10, 2) NOT NULL,
	[EstadoPedido] [varchar](25) NOT NULL,
	[DireccionEntrega] [varchar](200) NULL,
	[TelefonoContacto] [varchar](15) NULL,
	[IdRepartidor] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[IdPedido] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Plato] Fecha de script: 19/12/2026 01:19:48 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Plato](
	[IdPlato] [int] IDENTITY(1,1) NOT NULL,
	[NombrePlato] [varchar](120) NOT NULL,
	[Descripcion] [varchar](250) NULL,
	[Precio] [decimal](10, 2) NOT NULL,
	[Stock] [int] NOT NULL,
	[IdCategoria] [int] NOT NULL,
	[Estado] [bit] NOT NULL,
	[ImagenUrl] [varchar](200) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdPlato] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Rol] Fecha de script: 19/12/2026 01:19:48 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Rol](
	[IdRol] [int] IDENTITY(1,1) NOT NULL,
	[NombreRol] [varchar](50) NOT NULL,
	[Descripcion] [varchar](150) NULL,
	[Estado] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdRol] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Usuario] Fecha de script: 19/12/2026 01:19:48 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Usuario](
	[IdUsuario] [int] IDENTITY(1,1) NOT NULL,
	[Nombres] [varchar](80) NOT NULL,
	[Apellidos] [varchar](80) NOT NULL,
	[Correo] [varchar](100) NOT NULL,
	[Clave] [varchar](255) NOT NULL,
	[Telefono] [varchar](15) NULL,
	[IdRol] [int] NOT NULL,
	[Estado] [bit] NOT NULL,
	[FechaRegistro] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdUsuario] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Categoria] ON 

INSERT [dbo].[Categoria] ([IdCategoria], [NombreCategoria], [Descripcion], [Estado]) VALUES (1, N'Entradas', N'Platos ligeros tradicionales para iniciar', 1)
INSERT [dbo].[Categoria] ([IdCategoria], [NombreCategoria], [Descripcion], [Estado]) VALUES (2, N'Platos de Fondo', N'Platos principales típicos de la gastronomía andina', 1)
INSERT [dbo].[Categoria] ([IdCategoria], [NombreCategoria], [Descripcion], [Estado]) VALUES (3, N'Sopas y Caldos', N'Caldos tradicionales servidos calientes', 1)
INSERT [dbo].[Categoria] ([IdCategoria], [NombreCategoria], [Descripcion], [Estado]) VALUES (4, N'Bebidas', N'Refrescos naturales, chichas e infusiones', 1)
INSERT [dbo].[Categoria] ([IdCategoria], [NombreCategoria], [Descripcion], [Estado]) VALUES (5, N'Postres', N'Dulces típicos andinos', 1)
INSERT [dbo].[Categoria] ([IdCategoria], [NombreCategoria], [Descripcion], [Estado]) VALUES (6, N'Desayuno', N'opciones cerradas o armables con café o infusión, jugo, pan o bollería, y huevos o proteínas.', 1)
SET IDENTITY_INSERT [dbo].[Categoria] OFF
GO
SET IDENTITY_INSERT [dbo].[Cliente] ON 

INSERT [dbo].[Cliente] ([IdCliente], [TipoDocumento], [NumeroDocumento], [Nombres], [Apellidos], [Telefono], [Correo], [Direccion], [Estado], [FechaRegistro]) VALUES (1, N'DNI', N'45891234', N'Juan', N'Pérez Gómez', N'991234567', N'juan.perez@gmail.com', N'Av. Los Andes 245, Lima', 1, CAST(N'2026-12-03T22:42:02.360' AS DateTime))
INSERT [dbo].[Cliente] ([IdCliente], [TipoDocumento], [NumeroDocumento], [Nombres], [Apellidos], [Telefono], [Correo], [Direccion], [Estado], [FechaRegistro]) VALUES (2, N'DNI', N'72345678', N'Valeria', N'Torres Flores', N'992345678', N'valeria.torres@gmail.com', N'Jr. Cusco 812, San Borja', 1, CAST(N'2026-12-03T22:42:02.360' AS DateTime))
INSERT [dbo].[Cliente] ([IdCliente], [TipoDocumento], [NumeroDocumento], [Nombres], [Apellidos], [Telefono], [Correo], [Direccion], [Estado], [FechaRegistro]) VALUES (3, N'DNI', N'41239876', N'Marco', N'Salazar Vargas', N'993456789', N'marco.salazar@hotmail.com', N'Calle Mantaro 150, Miraflores', 1, CAST(N'2026-12-03T22:42:02.360' AS DateTime))
INSERT [dbo].[Cliente] ([IdCliente], [TipoDocumento], [NumeroDocumento], [Nombres], [Apellidos], [Telefono], [Correo], [Direccion], [Estado], [FechaRegistro]) VALUES (4, N'RUC', N'20601234561', N'Inversiones Andinas S.A.C.', N'Corporativo', N'014567890', N'contacto@invandinas.pe', N'Av. Javier Prado Este 1420, Surco', 1, CAST(N'2026-12-03T22:42:02.360' AS DateTime))
INSERT [dbo].[Cliente] ([IdCliente], [TipoDocumento], [NumeroDocumento], [Nombres], [Apellidos], [Telefono], [Correo], [Direccion], [Estado], [FechaRegistro]) VALUES (5, N'DNI', N'48756722', N'Luis', N'Carrillo', N'988666777', N'Luis@gmail.com', N'LT20 Cajamarca', 1, CAST(N'2026-12-08T12:23:18.223' AS DateTime))
SET IDENTITY_INSERT [dbo].[Cliente] OFF
GO
SET IDENTITY_INSERT [dbo].[DetallePedido] ON 

INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (5, 2, 8, 1, CAST(14.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (6, 2, 9, 1, CAST(6.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (7, 2, 2, 1, CAST(17.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (8, 3, 8, 1, CAST(14.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (9, 3, 9, 1, CAST(6.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (10, 3, 2, 1, CAST(17.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (20, 7, 8, 6, CAST(14.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (21, 7, 9, 1, CAST(6.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (22, 7, 2, 1, CAST(17.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (23, 7, 1, 2, CAST(16.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (24, 8, 8, 1, CAST(14.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (25, 8, 9, 1, CAST(6.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (26, 9, 1, 1, CAST(16.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (27, 9, 12, 1, CAST(13.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (28, 10, 2, 2, CAST(17.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (29, 10, 5, 1, CAST(45.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (30, 11, 8, 1, CAST(14.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (31, 11, 9, 2, CAST(6.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (32, 11, 2, 1, CAST(17.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (33, 12, 3, 9, CAST(38.00 AS Decimal(10, 2)))
INSERT [dbo].[DetallePedido] ([IdDetalle], [IdPedido], [IdPlato], [Cantidad], [PrecioUnitario]) VALUES (34, 13, 2, 1, CAST(17.00 AS Decimal(10, 2)))
SET IDENTITY_INSERT [dbo].[DetallePedido] OFF
GO
SET IDENTITY_INSERT [dbo].[Pedido] ON 

INSERT [dbo].[Pedido] ([IdPedido], [FechaPedido], [IdUsuario], [IdCliente], [Total], [EstadoPedido], [DireccionEntrega], [TelefonoContacto], [IdRepartidor]) VALUES (2, CAST(N'2026-12-12T08:09:28.130' AS DateTime), 1, NULL, CAST(37.00 AS Decimal(10, 2)), N'Pagado', N'Trujillo, avenida España 1455', N'987654321', 10)
INSERT [dbo].[Pedido] ([IdPedido], [FechaPedido], [IdUsuario], [IdCliente], [Total], [EstadoPedido], [DireccionEntrega], [TelefonoContacto], [IdRepartidor]) VALUES (3, CAST(N'2026-12-12T08:30:07.583' AS DateTime), 1, NULL, CAST(37.00 AS Decimal(10, 2)), N'Cancelado', N'Trujillo, avenida España 1455', N'987654321', NULL)
INSERT [dbo].[Pedido] ([IdPedido], [FechaPedido], [IdUsuario], [IdCliente], [Total], [EstadoPedido], [DireccionEntrega], [TelefonoContacto], [IdRepartidor]) VALUES (7, CAST(N'2026-12-12T15:43:07.893' AS DateTime), 1, NULL, CAST(139.00 AS Decimal(10, 2)), N'Pagado', N'Trujillo, avenida España 1455', N'987654321', NULL)
INSERT [dbo].[Pedido] ([IdPedido], [FechaPedido], [IdUsuario], [IdCliente], [Total], [EstadoPedido], [DireccionEntrega], [TelefonoContacto], [IdRepartidor]) VALUES (8, CAST(N'2026-12-18T20:55:19.033' AS DateTime), 9, NULL, CAST(20.00 AS Decimal(10, 2)), N'Pagado', N'Trujillo, avenida España 1455', N'955797299', 10)
INSERT [dbo].[Pedido] ([IdPedido], [FechaPedido], [IdUsuario], [IdCliente], [Total], [EstadoPedido], [DireccionEntrega], [TelefonoContacto], [IdRepartidor]) VALUES (9, CAST(N'2026-12-18T21:47:06.050' AS DateTime), 9, NULL, CAST(29.00 AS Decimal(10, 2)), N'Cancelado', N'Trujillo, avenida España 1455', N'955797299', NULL)
INSERT [dbo].[Pedido] ([IdPedido], [FechaPedido], [IdUsuario], [IdCliente], [Total], [EstadoPedido], [DireccionEntrega], [TelefonoContacto], [IdRepartidor]) VALUES (10, CAST(N'2026-12-18T23:12:48.847' AS DateTime), 9, NULL, CAST(79.00 AS Decimal(10, 2)), N'Pagado', N'Trujillo, avenida España 1455', N'955797299', 10)
INSERT [dbo].[Pedido] ([IdPedido], [FechaPedido], [IdUsuario], [IdCliente], [Total], [EstadoPedido], [DireccionEntrega], [TelefonoContacto], [IdRepartidor]) VALUES (11, CAST(N'2026-12-18T23:46:55.173' AS DateTime), 9, NULL, CAST(43.00 AS Decimal(10, 2)), N'Pagado', N'Trujillo, avenida España 1455', N'955797299', 10)
INSERT [dbo].[Pedido] ([IdPedido], [FechaPedido], [IdUsuario], [IdCliente], [Total], [EstadoPedido], [DireccionEntrega], [TelefonoContacto], [IdRepartidor]) VALUES (12, CAST(N'2026-12-19T00:56:41.473' AS DateTime), 13, NULL, CAST(342.00 AS Decimal(10, 2)), N'Pagado', N'Alto Trujillo B1A', N'944444444', 10)
INSERT [dbo].[Pedido] ([IdPedido], [FechaPedido], [IdUsuario], [IdCliente], [Total], [EstadoPedido], [DireccionEntrega], [TelefonoContacto], [IdRepartidor]) VALUES (13, CAST(N'2026-12-19T01:00:58.420' AS DateTime), 13, NULL, CAST(17.00 AS Decimal(10, 2)), N'Cancelado', N'Alto Trujillo B1A', N'944444444', NULL)
SET IDENTITY_INSERT [dbo].[Pedido] OFF
GO
SET IDENTITY_INSERT [dbo].[Plato] ON 

INSERT [dbo].[Plato] ([IdPlato], [NombrePlato], [Descripcion], [Precio], [Stock], [IdCategoria], [Estado], [ImagenUrl]) VALUES (1, N'Papa a la Huancaína', N'Papas sancochadas bañadas en crema de ají amarillo y queso fresco', CAST(16.00 AS Decimal(10, 2)), 28, 1, 1, N'/img/platos/5503aed5-4780-4244-b81a-942b54219dd1.jpg')
INSERT [dbo].[Plato] ([IdPlato], [NombrePlato], [Descripcion], [Precio], [Stock], [IdCategoria], [Estado], [ImagenUrl]) VALUES (2, N'Ocopa Arequipeña', N'Papas con salsa de huacatay, maní y queso fresco', CAST(17.00 AS Decimal(10, 2)), 19, 1, 1, N'/img/platos/aff26056-0caf-44d5-9a6f-9b10cd14e64d.jpg')
INSERT [dbo].[Plato] ([IdPlato], [NombrePlato], [Descripcion], [Precio], [Stock], [IdCategoria], [Estado], [ImagenUrl]) VALUES (3, N'Pachamanca a la Olla (3 sabores)', N'Carnes maceradas en chincho y huacatay con habas, papa y humita', CAST(38.00 AS Decimal(10, 2)), 11, 2, 1, N'/img/platos/d5e036ee-4534-4cb7-928f-1fd90b10837d.jpg')
INSERT [dbo].[Plato] ([IdPlato], [NombrePlato], [Descripcion], [Precio], [Stock], [IdCategoria], [Estado], [ImagenUrl]) VALUES (4, N'Trucha Frita con Patacones', N'Trucha fresca dorada acompañada de papas doradas y ensalada criolla', CAST(32.00 AS Decimal(10, 2)), 25, 2, 1, N'/img/platos/33b681e1-c079-4d13-9db6-08e25e41a936.jpg')
INSERT [dbo].[Plato] ([IdPlato], [NombrePlato], [Descripcion], [Precio], [Stock], [IdCategoria], [Estado], [ImagenUrl]) VALUES (5, N'Cuy Chactado', N'Cuy crocante acompañado de papas doradas, maíz tostado y salsa criolla', CAST(45.00 AS Decimal(10, 2)), 14, 2, 1, N'/img/platos/c76891ea-45e1-4189-9911-a1d9d1cb8e89.jpg')
INSERT [dbo].[Plato] ([IdPlato], [NombrePlato], [Descripcion], [Precio], [Stock], [IdCategoria], [Estado], [ImagenUrl]) VALUES (6, N'Rocoto Relleno con Pastel de Papa', N'Rocoto horneado relleno de carne picada con pastel de papa', CAST(34.00 AS Decimal(10, 2)), 18, 2, 1, N'/img/platos/6a9f1ac1-d308-4aa8-97f4-f68749abe20d.jpg')
INSERT [dbo].[Plato] ([IdPlato], [NombrePlato], [Descripcion], [Precio], [Stock], [IdCategoria], [Estado], [ImagenUrl]) VALUES (7, N'Caldo de Gallina', N'Caldo concentrado con presa de gallina, fideos, papa amarilla y huevo', CAST(22.00 AS Decimal(10, 2)), 30, 3, 1, N'/img/platos/8a6c4d01-08e8-4a08-bc46-c07f8ef8e5cc.jpg')
INSERT [dbo].[Plato] ([IdPlato], [NombrePlato], [Descripcion], [Precio], [Stock], [IdCategoria], [Estado], [ImagenUrl]) VALUES (8, N'Chicha Morada (Jarra 1L)', N'Bebida tradicional de maíz morado con piña, canela y limón', CAST(14.00 AS Decimal(10, 2)), 30, 4, 1, N'/img/platos/798446a0-e701-4cef-be7d-29c55589f186.jpg')
INSERT [dbo].[Plato] ([IdPlato], [NombrePlato], [Descripcion], [Precio], [Stock], [IdCategoria], [Estado], [ImagenUrl]) VALUES (9, N'Mate de Coca o Muña', N'Infusión caliente digestiva de hierbas andinas', CAST(6.00 AS Decimal(10, 2)), 44, 4, 1, N'/img/platos/2a194a81-a6ca-4787-97d7-a148b71cd7f2.jpg')
INSERT [dbo].[Plato] ([IdPlato], [NombrePlato], [Descripcion], [Precio], [Stock], [IdCategoria], [Estado], [ImagenUrl]) VALUES (10, N'Mazamorra de Calabaza', N'Postre tradicional andino endulzado con chancaca y especias', CAST(10.00 AS Decimal(10, 2)), 20, 5, 1, N'/img/platos/8eb205d8-c538-4aea-ae26-4c4bb7983255.jpg')
INSERT [dbo].[Plato] ([IdPlato], [NombrePlato], [Descripcion], [Precio], [Stock], [IdCategoria], [Estado], [ImagenUrl]) VALUES (11, N'Lomo Saltado', N'Es un platillo a base de carne de baca', CAST(12.00 AS Decimal(10, 2)), 20, 2, 1, N'/img/platos/50e2367a-ae8b-4e79-bbbd-72f65e342824.jpg')
INSERT [dbo].[Plato] ([IdPlato], [NombrePlato], [Descripcion], [Precio], [Stock], [IdCategoria], [Estado], [ImagenUrl]) VALUES (12, N'Pan con Chicharrón', N'El pan con chicharrón es un sándwich emblemático de la gastronomía peruana que combina tres elementos Chicharrón de cerdo, Camote frito, Salsa criolla.', CAST(13.00 AS Decimal(10, 2)), 40, 1, 1, N'/img/platos/c315b16f-688e-49d7-a253-e7961b4c7e46.jpg')
INSERT [dbo].[Plato] ([IdPlato], [NombrePlato], [Descripcion], [Precio], [Stock], [IdCategoria], [Estado], [ImagenUrl]) VALUES (14, N'Pollito a la Braza', N'es rico y sabroson', CAST(80.00 AS Decimal(10, 2)), 20, 2, 1, N'/img/platos/358cf621-cbd8-430e-8e6c-8a70d4fc6a04.jpg')
SET IDENTITY_INSERT [dbo].[Plato] OFF
GO
SET IDENTITY_INSERT [dbo].[Rol] ON 

INSERT [dbo].[Rol] ([IdRol], [NombreRol], [Descripcion], [Estado]) VALUES (1, N'Administrador', N'Control total del sistema: usuarios, carta, pedidos y reportes', 1)
INSERT [dbo].[Rol] ([IdRol], [NombreRol], [Descripcion], [Estado]) VALUES (2, N'Restaurante', N'Gestiona platos y categorías, recibe y prepara los pedidos', 1)
INSERT [dbo].[Rol] ([IdRol], [NombreRol], [Descripcion], [Estado]) VALUES (3, N'Repartidor', N'Entrega los pedidos a domicilio y registra el cobro', 1)
INSERT [dbo].[Rol] ([IdRol], [NombreRol], [Descripcion], [Estado]) VALUES (5, N'Cliente', N'Consulta la carta, realiza pedidos de delivery y ve sus pedidos', 1)
SET IDENTITY_INSERT [dbo].[Rol] OFF
GO
SET IDENTITY_INSERT [dbo].[Usuario] ON 

INSERT [dbo].[Usuario] ([IdUsuario], [Nombres], [Apellidos], [Correo], [Clave], [Telefono], [IdRol], [Estado], [FechaRegistro]) VALUES (1, N'Carlos', N'Mendoza Ríos', N'admin@gmail.com', N'Admin123*', N'987654321', 1, 1, CAST(N'2026-12-03T22:42:02.353' AS DateTime))
INSERT [dbo].[Usuario] ([IdUsuario], [Nombres], [Apellidos], [Correo], [Clave], [Telefono], [IdRol], [Estado], [FechaRegistro]) VALUES (4, N'Rosa', N'Chávez Condori', N'cocina@gmail.com', N'123456', N'987654324', 2, 1, CAST(N'2026-12-03T22:42:02.353' AS DateTime))
INSERT [dbo].[Usuario] ([IdUsuario], [Nombres], [Apellidos], [Correo], [Clave], [Telefono], [IdRol], [Estado], [FechaRegistro]) VALUES (9, N'Kevin', N'Campos', N'kevin@gmail.com', N'123456', N'955797299', 5, 1, CAST(N'2026-12-18T20:54:28.077' AS DateTime))
INSERT [dbo].[Usuario] ([IdUsuario], [Nombres], [Apellidos], [Correo], [Clave], [Telefono], [IdRol], [Estado], [FechaRegistro]) VALUES (10, N'Fernandes', N'Hamani', N'repartidor@gmail.com', N'123456', N'988555671', 3, 1, CAST(N'2026-12-18T22:17:34.033' AS DateTime))
INSERT [dbo].[Usuario] ([IdUsuario], [Nombres], [Apellidos], [Correo], [Clave], [Telefono], [IdRol], [Estado], [FechaRegistro]) VALUES (11, N'Gael', N'Quispe', N'gael@gmail.com', N'123456', N'983332323', 5, 1, CAST(N'2026-12-19T00:11:49.997' AS DateTime))
INSERT [dbo].[Usuario] ([IdUsuario], [Nombres], [Apellidos], [Correo], [Clave], [Telefono], [IdRol], [Estado], [FechaRegistro]) VALUES (12, N'Juan', N'Quispe', N'juan@gmail.com', N'123456', N'953333333', 5, 1, CAST(N'2026-12-19T00:40:54.963' AS DateTime))
INSERT [dbo].[Usuario] ([IdUsuario], [Nombres], [Apellidos], [Correo], [Clave], [Telefono], [IdRol], [Estado], [FechaRegistro]) VALUES (13, N'Raul', N'Quispe', N'raul@gmail.com', N'123456', N'944444444', 5, 1, CAST(N'2026-12-19T00:51:42.240' AS DateTime))
INSERT [dbo].[Usuario] ([IdUsuario], [Nombres], [Apellidos], [Correo], [Clave], [Telefono], [IdRol], [Estado], [FechaRegistro]) VALUES (14, N'Medali', N'Campos', N'meda@gmail.com', N'123456', N'978657776', 5, 1, CAST(N'2026-12-19T01:09:26.980' AS DateTime))
SET IDENTITY_INSERT [dbo].[Usuario] OFF
GO
SET ANSI_PADDING ON
GO
/****** Objeto: Index [UQ__Categori__A21FBE9F675523D8] Fecha de script: 19/12/2026 01:19:48 ******/
ALTER TABLE [dbo].[Categoria] ADD UNIQUE NONCLUSTERED 
(
	[NombreCategoria] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Objeto: Index [UQ__Cliente__A42025881A7529AE] Fecha de script: 19/12/2026 01:19:48 ******/
ALTER TABLE [dbo].[Cliente] ADD UNIQUE NONCLUSTERED 
(
	[NumeroDocumento] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Objeto: Index [UQ__Rol__4F0B537FFAA1B2E0] Fecha de script: 19/12/2026 01:19:48 ******/
ALTER TABLE [dbo].[Rol] ADD UNIQUE NONCLUSTERED 
(
	[NombreRol] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Objeto: Index [UQ__Usuario__60695A19EA990A86] Fecha de script: 19/12/2026 01:19:48 ******/
ALTER TABLE [dbo].[Usuario] ADD UNIQUE NONCLUSTERED 
(
	[Correo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Categoria] ADD  DEFAULT ((1)) FOR [Estado]
GO
ALTER TABLE [dbo].[Cliente] ADD  DEFAULT ('DNI') FOR [TipoDocumento]
GO
ALTER TABLE [dbo].[Cliente] ADD  DEFAULT ((1)) FOR [Estado]
GO
ALTER TABLE [dbo].[Cliente] ADD  DEFAULT (getdate()) FOR [FechaRegistro]
GO
ALTER TABLE [dbo].[Pedido] ADD  DEFAULT (getdate()) FOR [FechaPedido]
GO
ALTER TABLE [dbo].[Pedido] ADD  DEFAULT ((0)) FOR [Total]
GO
ALTER TABLE [dbo].[Pedido] ADD  DEFAULT ('Pendiente') FOR [EstadoPedido]
GO
ALTER TABLE [dbo].[Plato] ADD  DEFAULT ((0)) FOR [Stock]
GO
ALTER TABLE [dbo].[Plato] ADD  DEFAULT ((1)) FOR [Estado]
GO
ALTER TABLE [dbo].[Rol] ADD  DEFAULT ((1)) FOR [Estado]
GO
ALTER TABLE [dbo].[Usuario] ADD  DEFAULT ((1)) FOR [Estado]
GO
ALTER TABLE [dbo].[Usuario] ADD  DEFAULT (getdate()) FOR [FechaRegistro]
GO
ALTER TABLE [dbo].[DetallePedido]  WITH CHECK ADD  CONSTRAINT [FK_DetallePedido_Pedido] FOREIGN KEY([IdPedido])
REFERENCES [dbo].[Pedido] ([IdPedido])
GO
ALTER TABLE [dbo].[DetallePedido] CHECK CONSTRAINT [FK_DetallePedido_Pedido]
GO
ALTER TABLE [dbo].[DetallePedido]  WITH CHECK ADD  CONSTRAINT [FK_DetallePedido_Plato] FOREIGN KEY([IdPlato])
REFERENCES [dbo].[Plato] ([IdPlato])
GO
ALTER TABLE [dbo].[DetallePedido] CHECK CONSTRAINT [FK_DetallePedido_Plato]
GO
ALTER TABLE [dbo].[Pedido]  WITH CHECK ADD  CONSTRAINT [FK_Pedido_Cliente] FOREIGN KEY([IdCliente])
REFERENCES [dbo].[Cliente] ([IdCliente])
GO
ALTER TABLE [dbo].[Pedido] CHECK CONSTRAINT [FK_Pedido_Cliente]
GO
ALTER TABLE [dbo].[Pedido]  WITH CHECK ADD  CONSTRAINT [FK_Pedido_Repartidor] FOREIGN KEY([IdRepartidor])
REFERENCES [dbo].[Usuario] ([IdUsuario])
GO
ALTER TABLE [dbo].[Pedido] CHECK CONSTRAINT [FK_Pedido_Repartidor]
GO
ALTER TABLE [dbo].[Pedido]  WITH CHECK ADD  CONSTRAINT [FK_Pedido_Usuario] FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[Usuario] ([IdUsuario])
GO
ALTER TABLE [dbo].[Pedido] CHECK CONSTRAINT [FK_Pedido_Usuario]
GO
ALTER TABLE [dbo].[Plato]  WITH CHECK ADD  CONSTRAINT [FK_Plato_Categoria] FOREIGN KEY([IdCategoria])
REFERENCES [dbo].[Categoria] ([IdCategoria])
GO
ALTER TABLE [dbo].[Plato] CHECK CONSTRAINT [FK_Plato_Categoria]
GO
ALTER TABLE [dbo].[Usuario]  WITH CHECK ADD  CONSTRAINT [FK_Usuario_Rol] FOREIGN KEY([IdRol])
REFERENCES [dbo].[Rol] ([IdRol])
GO
ALTER TABLE [dbo].[Usuario] CHECK CONSTRAINT [FK_Usuario_Rol]
GO
ALTER TABLE [dbo].[Cliente]  WITH CHECK ADD CHECK  (([TipoDocumento]='Pasaporte' OR [TipoDocumento]='CE' OR [TipoDocumento]='RUC' OR [TipoDocumento]='DNI'))
GO
ALTER TABLE [dbo].[DetallePedido]  WITH CHECK ADD CHECK  (([Cantidad]>(0)))
GO
ALTER TABLE [dbo].[DetallePedido]  WITH CHECK ADD CHECK  (([PrecioUnitario]>(0)))
GO
ALTER TABLE [dbo].[Pedido]  WITH CHECK ADD  CONSTRAINT [CK_Pedido_Estado] CHECK  (([EstadoPedido]='Cancelado' OR [EstadoPedido]='Pagado' OR [EstadoPedido]='Entregado' OR [EstadoPedido]='En camino' OR [EstadoPedido]='Listo' OR [EstadoPedido]='En Preparación' OR [EstadoPedido]='Pendiente'))
GO
ALTER TABLE [dbo].[Pedido] CHECK CONSTRAINT [CK_Pedido_Estado]
GO
ALTER TABLE [dbo].[Plato]  WITH CHECK ADD CHECK  (([Precio]>(0)))
GO
ALTER TABLE [dbo].[Plato]  WITH CHECK ADD CHECK  (([Stock]>=(0)))
GO

/* ---- Comprobacion rapida ---- */
SELECT 'Rol' AS Tabla, COUNT(*) AS Filas FROM dbo.Rol
UNION ALL SELECT 'Usuario', COUNT(*) FROM dbo.Usuario
UNION ALL SELECT 'Categoria', COUNT(*) FROM dbo.Categoria
UNION ALL SELECT 'Plato', COUNT(*) FROM dbo.Plato
UNION ALL SELECT 'Pedido', COUNT(*) FROM dbo.Pedido
UNION ALL SELECT 'DetallePedido', COUNT(*) FROM dbo.DetallePedido;
GO
