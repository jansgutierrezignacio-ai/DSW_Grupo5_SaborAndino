using Grupo5_SaborAndino.Dtos;
using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Services;
using Microsoft.AspNetCore.Mvc;

namespace Grupo5_SaborAndino.Controllers.Api
{
    [ApiController]
    [Route("api/clientes")]
    [Tags("Clientes")]
    [Produces("application/json")]
    public class ClientesApiController : ControllerBase
    {
        private readonly IClienteService _service;

        public ClientesApiController(IClienteService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<ClienteResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ClienteResponseDto>>> GetAll()
        {
            var clientes = await _service.ListarAsync();
            return Ok(clientes.Select(c => c.ToDto()).ToList());
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClienteResponseDto>> GetById(int id)
        {
            var cliente = await _service.ObtenerPorIdAsync(id);
            if (cliente == null)
                return NotFound(new { mensaje = "Cliente no encontrado." });

            return Ok(cliente.ToDto());
        }

        [HttpPost]
        [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClienteResponseDto>> Create([FromBody] ClienteRequestDto dto)
        {
            var cliente = new Cliente
            {
                TipoDocumento = dto.TipoDocumento,
                NumeroDocumento = dto.NumeroDocumento,
                Nombres = dto.Nombres,
                Apellidos = dto.Apellidos,
                Telefono = dto.Telefono,
                Correo = dto.Correo,
                Direccion = dto.Direccion,
                Estado = dto.Estado
            };

            var (exito, campo, error) = await _service.CrearAsync(cliente);
            if (!exito)
                return BadRequest(new { campo, mensaje = error });

            return CreatedAtAction(nameof(GetById), new { id = cliente.IdCliente }, cliente.ToDto());
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClienteResponseDto>> Update(int id, [FromBody] ClienteRequestDto dto)
        {
            if (await _service.ObtenerPorIdAsync(id) == null)
                return NotFound(new { mensaje = "Cliente no encontrado." });

            var cliente = new Cliente
            {
                IdCliente = id,
                TipoDocumento = dto.TipoDocumento,
                NumeroDocumento = dto.NumeroDocumento,
                Nombres = dto.Nombres,
                Apellidos = dto.Apellidos,
                Telefono = dto.Telefono,
                Correo = dto.Correo,
                Direccion = dto.Direccion,
                Estado = dto.Estado
            };

            var (exito, campo, error) = await _service.ActualizarAsync(cliente);
            if (!exito)
                return BadRequest(new { campo, mensaje = error });

            var actualizado = await _service.ObtenerPorIdAsync(id);
            return Ok(actualizado!.ToDto());
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var (exito, mensaje, tipo) = await _service.EliminarAsync(id);
            if (!exito)
                return tipo == "danger" ? NotFound(new { mensaje }) : BadRequest(new { mensaje });

            return NoContent();
        }
    }
}
