using System.ComponentModel.DataAnnotations;

namespace Grupo5_SaborAndino.Dtos
{
    // ===================== USUARIOS =====================
    public class UsuarioResponseDto
    {
        public int IdUsuario { get; set; }
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public int IdRol { get; set; }
        public string? NombreRol { get; set; }
        public bool Estado { get; set; }
        public DateTime FechaRegistro { get; set; }
    }

    public class UsuarioResumenDto
    {
        public int IdUsuario { get; set; }
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
    }

    public class UsuarioCreateDto
    {
        [Required, StringLength(80)] public string Nombres { get; set; } = string.Empty;
        [Required, StringLength(80)] public string Apellidos { get; set; } = string.Empty;
        [Required, EmailAddress, StringLength(100)] public string Correo { get; set; } = string.Empty;
        [Required, StringLength(255, MinimumLength = 6)] public string Clave { get; set; } = string.Empty;
        [StringLength(15)] public string? Telefono { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un rol válido.")] public int IdRol { get; set; }
        public bool Estado { get; set; } = true;
    }

    public class UsuarioUpdateDto
    {
        [Required, StringLength(80)] public string Nombres { get; set; } = string.Empty;
        [Required, StringLength(80)] public string Apellidos { get; set; } = string.Empty;
        [Required, EmailAddress, StringLength(100)] public string Correo { get; set; } = string.Empty;
        /// <summary>Opcional: si se envía vacía o null se conserva la clave actual.</summary>
        [StringLength(255)] public string? Clave { get; set; }
        [StringLength(15)] public string? Telefono { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un rol válido.")] public int IdRol { get; set; }
        public bool Estado { get; set; } = true;
    }

    // ===================== CLIENTES =====================
    public class ClienteResponseDto
    {
        public int IdCliente { get; set; }
        public string TipoDocumento { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string? Direccion { get; set; }
        public bool Estado { get; set; }
        public DateTime FechaRegistro { get; set; }
    }

    public class ClienteRequestDto
    {
        [Required, RegularExpression("^(DNI|RUC|CE|Pasaporte)$", ErrorMessage = "TipoDocumento debe ser DNI, RUC, CE o Pasaporte.")]
        public string TipoDocumento { get; set; } = "DNI";
        [Required, StringLength(15)] public string NumeroDocumento { get; set; } = string.Empty;
        [Required, StringLength(80)] public string Nombres { get; set; } = string.Empty;
        [Required, StringLength(80)] public string Apellidos { get; set; } = string.Empty;
        [StringLength(15)] public string? Telefono { get; set; }
        [EmailAddress, StringLength(100)] public string? Correo { get; set; }
        [StringLength(200)] public string? Direccion { get; set; }
        public bool Estado { get; set; } = true;
    }

    // ===================== CATEGORÍAS =====================
    public class CategoriaResponseDto
    {
        public int IdCategoria { get; set; }
        public string NombreCategoria { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public bool Estado { get; set; }
    }

    public class CategoriaRequestDto
    {
        [Required, StringLength(80)] public string NombreCategoria { get; set; } = string.Empty;
        [StringLength(150)] public string? Descripcion { get; set; }
        public bool Estado { get; set; } = true;
    }

    // ===================== PLATOS =====================
    public class PlatoResponseDto
    {
        public int IdPlato { get; set; }
        public string NombrePlato { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? ImagenUrl { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int IdCategoria { get; set; }
        public string? NombreCategoria { get; set; }
        public bool Estado { get; set; }
    }

    public class PlatoRequestDto
    {
        [Required, StringLength(120)] public string NombrePlato { get; set; } = string.Empty;
        [StringLength(250)] public string? Descripcion { get; set; }
        [StringLength(200)] public string? ImagenUrl { get; set; }
        [Range(0.01, 999999.99, ErrorMessage = "El precio debe ser mayor que 0.")] public decimal Precio { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")] public int Stock { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una categoría válida.")] public int IdCategoria { get; set; }
        public bool Estado { get; set; } = true;
    }

    // ===================== PEDIDOS =====================
    public class PedidoResponseDto
    {
        public int IdPedido { get; set; }
        public DateTime FechaPedido { get; set; }
        public int IdUsuario { get; set; }
        public UsuarioResumenDto? Usuario { get; set; }
        public int? IdCliente { get; set; }
        public decimal Total { get; set; }
        public string EstadoPedido { get; set; } = string.Empty;
        public string? DireccionEntrega { get; set; }
        public string? TelefonoContacto { get; set; }
        public List<DetallePedidoResponseDto> Detalles { get; set; } = new();
    }

    public class PedidoItemDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "IdPlato inválido.")] public int IdPlato { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que 0.")] public int Cantidad { get; set; }
    }

    public class PedidoCreateDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "IdUsuario inválido.")] public int IdUsuario { get; set; }
        [Required, StringLength(200)] public string Direccion { get; set; } = string.Empty;
        [StringLength(15)] public string? Telefono { get; set; }
        [Required, MinLength(1, ErrorMessage = "Debe enviar al menos un item.")]
        public List<PedidoItemDto> Items { get; set; } = new();
    }

    public class PedidoUpdateDto
    {
        [StringLength(200)] public string? Direccion { get; set; }
        [StringLength(15)] public string? Telefono { get; set; }
        /// <summary>Opcional. Enviar 0 para quitar el cliente asociado.</summary>
        public int? IdCliente { get; set; }
        /// <summary>Opcional: Pendiente, En Preparación, Entregado, Pagado o Cancelado.</summary>
        public string? EstadoPedido { get; set; }
    }

    public class PedidoEstadoDto
    {
        [Required] public string EstadoPedido { get; set; } = string.Empty;
    }

    // ===================== DETALLE PEDIDOS =====================
    public class DetallePedidoResponseDto
    {
        public int IdDetalle { get; set; }
        public int IdPedido { get; set; }
        public int IdPlato { get; set; }
        public string? NombrePlato { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class DetallePedidoRequestDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "IdPedido inválido.")] public int IdPedido { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "IdPlato inválido.")] public int IdPlato { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que 0.")] public int Cantidad { get; set; }
    }
}
