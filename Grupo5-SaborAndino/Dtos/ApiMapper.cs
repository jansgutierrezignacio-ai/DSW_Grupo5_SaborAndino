using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Dtos
{
    // Conversión entidad -> DTO. Nunca se copia la Clave del usuario.
    public static class ApiMapper
    {
        public static UsuarioResponseDto ToDto(this Usuario u) => new()
        {
            IdUsuario = u.IdUsuario,
            Nombres = u.Nombres,
            Apellidos = u.Apellidos,
            Correo = u.Correo,
            Telefono = u.Telefono,
            IdRol = u.IdRol,
            NombreRol = u.IdRolNavigation?.NombreRol,
            Estado = u.Estado,
            FechaRegistro = u.FechaRegistro
        };

        public static UsuarioResumenDto ToResumenDto(this Usuario u) => new()
        {
            IdUsuario = u.IdUsuario,
            Nombres = u.Nombres,
            Apellidos = u.Apellidos,
            Correo = u.Correo
        };

        public static ClienteResponseDto ToDto(this Cliente c) => new()
        {
            IdCliente = c.IdCliente,
            TipoDocumento = c.TipoDocumento,
            NumeroDocumento = c.NumeroDocumento,
            Nombres = c.Nombres,
            Apellidos = c.Apellidos,
            Telefono = c.Telefono,
            Correo = c.Correo,
            Direccion = c.Direccion,
            Estado = c.Estado,
            FechaRegistro = c.FechaRegistro
        };

        public static CategoriaResponseDto ToDto(this Categorium c) => new()
        {
            IdCategoria = c.IdCategoria,
            NombreCategoria = c.NombreCategoria,
            Descripcion = c.Descripcion,
            Estado = c.Estado
        };

        public static PlatoResponseDto ToDto(this Plato p) => new()
        {
            IdPlato = p.IdPlato,
            NombrePlato = p.NombrePlato,
            Descripcion = p.Descripcion,
            ImagenUrl = p.ImagenUrl,
            Precio = p.Precio,
            Stock = p.Stock,
            IdCategoria = p.IdCategoria,
            NombreCategoria = p.IdCategoriaNavigation?.NombreCategoria,
            Estado = p.Estado
        };

        public static DetallePedidoResponseDto ToDto(this DetallePedido d) => new()
        {
            IdDetalle = d.IdDetalle,
            IdPedido = d.IdPedido,
            IdPlato = d.IdPlato,
            NombrePlato = d.IdPlatoNavigation?.NombrePlato,
            Cantidad = d.Cantidad,
            PrecioUnitario = d.PrecioUnitario,
            Subtotal = d.Subtotal ?? d.Cantidad * d.PrecioUnitario
        };

        public static PedidoResponseDto ToDto(this Pedido p) => new()
        {
            IdPedido = p.IdPedido,
            FechaPedido = p.FechaPedido,
            IdUsuario = p.IdUsuario,
            Usuario = p.IdUsuarioNavigation is null ? null : p.IdUsuarioNavigation.ToResumenDto(),
            IdCliente = p.IdCliente,
            Total = p.Total,
            EstadoPedido = p.EstadoPedido,
            DireccionEntrega = p.DireccionEntrega,
            TelefonoContacto = p.TelefonoContacto,
            Detalles = p.DetallePedidos.Select(d => d.ToDto()).ToList()
        };
    }
}
