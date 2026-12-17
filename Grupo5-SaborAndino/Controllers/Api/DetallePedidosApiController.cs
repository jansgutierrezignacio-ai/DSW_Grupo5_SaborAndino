using Grupo5_SaborAndino.Dtos;
using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Services;
using Microsoft.AspNetCore.Mvc;

namespace Grupo5_SaborAndino.Controllers.Api
{
    [ApiController]
    [Route("api/detallepedidos")]
    [Tags("DetallePedidos")]
    [Produces("application/json")]
    public class DetallePedidosApiController : ControllerBase
    {
        private readonly IDetallePedidoService _detalles;
        private readonly IPedidoService _pedidos;

        public DetallePedidosApiController(IDetallePedidoService detalles, IPedidoService pedidos)
        {
            _detalles = detalles;
            _pedidos = pedidos;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<DetallePedidoResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DetallePedidoResponseDto>>> GetAll()
        {
            var detalles = await _detalles.ListarAsync();
            return Ok(detalles.Select(d => d.ToDto()).ToList());
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(DetallePedidoResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DetallePedidoResponseDto>> GetById(int id)
        {
            var detalle = await _detalles.ObtenerPorIdAsync(id);
            if (detalle == null)
                return NotFound(new { mensaje = "Detalle de pedido no encontrado." });

            return Ok(detalle.ToDto());
        }

        [HttpGet("pedido/{idPedido:int}")]
        [ProducesResponseType(typeof(List<DetallePedidoResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<DetallePedidoResponseDto>>> GetByPedido(int idPedido)
        {
            var pedido = await _pedidos.ObtenerCompletoAsync(idPedido);
            if (pedido == null)
                return NotFound(new { mensaje = "Pedido no encontrado." });

            return Ok(pedido.DetallePedidos.Select(d => d.ToDto()).ToList());
        }

        [HttpPost]
        [ProducesResponseType(typeof(DetallePedidoResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DetallePedidoResponseDto>> Create([FromBody] DetallePedidoRequestDto dto)
        {
            if (await _pedidos.ObtenerCompletoAsync(dto.IdPedido) == null)
                return BadRequest(new { campo = "IdPedido", mensaje = "El pedido indicado no existe." });

            var detalle = new DetallePedido
            {
                IdPedido = dto.IdPedido,
                IdPlato = dto.IdPlato,
                Cantidad = dto.Cantidad
            };

            var (exito, campo, error) = await _detalles.CrearAsync(detalle);
            if (!exito)
                return BadRequest(new { campo, mensaje = error });

            var creado = await _detalles.ObtenerPorIdAsync(detalle.IdDetalle);
            return CreatedAtAction(nameof(GetById), new { id = detalle.IdDetalle }, (creado ?? detalle).ToDto());
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(DetallePedidoResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DetallePedidoResponseDto>> Update(int id, [FromBody] DetallePedidoRequestDto dto)
        {
            if (await _detalles.ObtenerPorIdAsync(id) == null)
                return NotFound(new { mensaje = "Detalle de pedido no encontrado." });

            if (await _pedidos.ObtenerCompletoAsync(dto.IdPedido) == null)
                return BadRequest(new { campo = "IdPedido", mensaje = "El pedido indicado no existe." });

            var detalle = new DetallePedido
            {
                IdDetalle = id,
                IdPedido = dto.IdPedido,
                IdPlato = dto.IdPlato,
                Cantidad = dto.Cantidad
            };

            var (exito, campo, error) = await _detalles.ActualizarAsync(detalle);
            if (!exito)
                return BadRequest(new { campo, mensaje = error });

            var actualizado = await _detalles.ObtenerPorIdAsync(id);
            return Ok(actualizado!.ToDto());
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var (exito, mensaje, _) = await _detalles.EliminarAsync(id);
            if (!exito)
                return NotFound(new { mensaje });

            return NoContent();
        }
    }
}
