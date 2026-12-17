using Grupo5_SaborAndino.Dtos;
using Grupo5_SaborAndino.Services;
using Microsoft.AspNetCore.Mvc;

namespace Grupo5_SaborAndino.Controllers.Api
{
    [ApiController]
    [Route("api/pedidos")]
    [Tags("Pedidos")]
    [Produces("application/json")]
    public class PedidosApiController : ControllerBase
    {
        private readonly IPedidoService _pedidos;
        private readonly IUsuarioService _usuarios;
        private readonly IClienteService _clientes;

        public PedidosApiController(IPedidoService pedidos, IUsuarioService usuarios, IClienteService clientes)
        {
            _pedidos = pedidos;
            _usuarios = usuarios;
            _clientes = clientes;
        }

        // GET /api/pedidos?estado=Pendiente&usuarioId=7
        [HttpGet]
        [ProducesResponseType(typeof(List<PedidoResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<PedidoResponseDto>>> GetAll([FromQuery] string? estado, [FromQuery] int? usuarioId)
        {
            if (usuarioId.HasValue)
            {
                var deUsuario = await _pedidos.ListarAsync(usuarioId.Value);
                var filtrados = string.IsNullOrWhiteSpace(estado)
                    ? deUsuario
                    : deUsuario.Where(p => p.EstadoPedido.Equals(estado.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
                return Ok(filtrados.Select(p => p.ToDto()).ToList());
            }

            var pedidos = await _pedidos.ListarTodosAsync(estado?.Trim());
            return Ok(pedidos.Select(p => p.ToDto()).ToList());
        }

        // GET /api/pedidos/{id}
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(PedidoResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PedidoResponseDto>> GetById(int id)
        {
            var pedido = await _pedidos.ObtenerCompletoAsync(id);
            if (pedido == null)
                return NotFound(new { mensaje = "Pedido no encontrado." });

            return Ok(pedido.ToDto());
        }

        // GET /api/pedidos/usuario/{idUsuario}
        [HttpGet("usuario/{idUsuario:int}")]
        [ProducesResponseType(typeof(List<PedidoResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<PedidoResponseDto>>> GetByUsuario(int idUsuario)
        {
            if (await _usuarios.ObtenerPorIdAsync(idUsuario) == null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            var pedidos = await _pedidos.ListarAsync(idUsuario);
            return Ok(pedidos.Select(p => p.ToDto()).ToList());
        }

        // POST /api/pedidos  (calcula total y descuenta stock)
        [HttpPost]
        [ProducesResponseType(typeof(PedidoResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PedidoResponseDto>> Create([FromBody] PedidoCreateDto dto)
        {
            if (await _usuarios.ObtenerPorIdAsync(dto.IdUsuario) == null)
                return BadRequest(new { campo = "IdUsuario", mensaje = "El usuario indicado no existe." });

            // Agrupa items repetidos del mismo plato
            var carrito = dto.Items
                .GroupBy(i => i.IdPlato)
                .ToDictionary(g => g.Key, g => g.Sum(i => i.Cantidad));

            var resultado = await _pedidos.CrearPedidoAsync(dto.IdUsuario, dto.Direccion, dto.Telefono, carrito);
            if (resultado.Error != null || resultado.IdPedido == null)
                return BadRequest(new { mensaje = resultado.Error ?? "No se pudo registrar el pedido." });

            var creado = await _pedidos.ObtenerCompletoAsync(resultado.IdPedido.Value);
            return CreatedAtAction(nameof(GetById), new { id = resultado.IdPedido.Value }, creado!.ToDto());
        }

        // PUT /api/pedidos/{id}  (dirección, teléfono, cliente y opcionalmente estado)
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(PedidoResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PedidoResponseDto>> Update(int id, [FromBody] PedidoUpdateDto dto)
        {
            var pedido = await _pedidos.ObtenerCompletoAsync(id);
            if (pedido == null)
                return NotFound(new { mensaje = "Pedido no encontrado." });

            if (dto.IdCliente is > 0 && await _clientes.ObtenerPorIdAsync(dto.IdCliente.Value) == null)
                return BadRequest(new { campo = "IdCliente", mensaje = "El cliente indicado no existe." });

            var (exito, mensaje) = await _pedidos.ActualizarDatosAsync(id, dto.Direccion, dto.Telefono, dto.IdCliente);
            if (!exito)
                return BadRequest(new { mensaje });

            if (!string.IsNullOrWhiteSpace(dto.EstadoPedido) &&
                !dto.EstadoPedido.Trim().Equals(pedido.EstadoPedido, StringComparison.OrdinalIgnoreCase))
            {
                var (okEstado, msgEstado) = await _pedidos.ActualizarEstadoAsync(id, dto.EstadoPedido);
                if (!okEstado)
                    return BadRequest(new { mensaje = msgEstado });
            }

            var actualizado = await _pedidos.ObtenerCompletoAsync(id);
            return Ok(actualizado!.ToDto());
        }

        // PATCH /api/pedidos/{id}/estado  (también acepta PUT). Restaura stock si pasa a Cancelado.
        [HttpPatch("{id:int}/estado")]
        [HttpPut("{id:int}/estado")]
        [ProducesResponseType(typeof(PedidoResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PedidoResponseDto>> UpdateEstado(int id, [FromBody] PedidoEstadoDto dto)
        {
            if (await _pedidos.ObtenerCompletoAsync(id) == null)
                return NotFound(new { mensaje = "Pedido no encontrado." });

            var (exito, mensaje) = await _pedidos.ActualizarEstadoAsync(id, dto.EstadoPedido);
            if (!exito)
                return BadRequest(new { mensaje });

            var actualizado = await _pedidos.ObtenerCompletoAsync(id);
            return Ok(actualizado!.ToDto());
        }

        // DELETE /api/pedidos/{id}
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var (exito, mensaje) = await _pedidos.EliminarAsync(id);
            if (!exito)
                return NotFound(new { mensaje });

            return NoContent();
        }
    }
}
