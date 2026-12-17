using Grupo5_SaborAndino.Dtos;
using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Services;
using Microsoft.AspNetCore.Mvc;

namespace Grupo5_SaborAndino.Controllers.Api
{
    [ApiController]
    [Route("api/usuarios")]
    [Tags("Usuarios")]
    [Produces("application/json")]
    public class UsuariosApiController : ControllerBase
    {
        private readonly IUsuarioService _usuarios;
        private readonly IPedidoService _pedidos;

        public UsuariosApiController(IUsuarioService usuarios, IPedidoService pedidos)
        {
            _usuarios = usuarios;
            _pedidos = pedidos;
        }

        // GET /api/usuarios
        [HttpGet]
        [ProducesResponseType(typeof(List<UsuarioResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<UsuarioResponseDto>>> GetAll()
        {
            var usuarios = await _usuarios.ListarAsync();
            return Ok(usuarios.Select(u => u.ToDto()).ToList());
        }

        // GET /api/usuarios/{id}
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(UsuarioResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UsuarioResponseDto>> GetById(int id)
        {
            var usuario = await _usuarios.ObtenerPorIdAsync(id);
            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            return Ok(usuario.ToDto());
        }

        // GET /api/usuarios/buscar?termino=cuy
        [HttpGet("buscar")]
        [ProducesResponseType(typeof(List<UsuarioResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<UsuarioResponseDto>>> Buscar([FromQuery] string? termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
                return BadRequest(new { mensaje = "Debe indicar el parámetro 'termino'." });

            var usuarios = await _usuarios.FiltrarAsync(termino, null);
            return Ok(usuarios.Select(u => u.ToDto()).ToList());
        }

        // GET /api/usuarios/{id}/pedidos
        [HttpGet("{id:int}/pedidos")]
        [ProducesResponseType(typeof(List<PedidoResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<PedidoResponseDto>>> GetPedidosPorId(int id)
        {
            var usuario = await _usuarios.ObtenerPorIdAsync(id);
            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            var pedidos = await _pedidos.ListarAsync(id);
            return Ok(pedidos.Select(p => p.ToDto()).ToList());
        }

        // GET /api/usuarios/nombre/{nombre}/pedidos
        [HttpGet("nombre/{nombre}/pedidos")]
        [ProducesResponseType(typeof(List<PedidoResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<PedidoResponseDto>>> GetPedidosPorNombre(string nombre)
        {
            var texto = nombre.Trim();
            var usuarios = (await _usuarios.FiltrarAsync(texto, null))
                .Where(u => $"{u.Nombres} {u.Apellidos}".Contains(texto, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (usuarios.Count == 0)
                return NotFound(new { mensaje = $"No se encontró ningún usuario con el nombre '{texto}'." });

            var resultado = new List<PedidoResponseDto>();
            foreach (var u in usuarios)
            {
                var pedidos = await _pedidos.ListarAsync(u.IdUsuario);
                resultado.AddRange(pedidos.Select(p => p.ToDto()));
            }

            return Ok(resultado.OrderByDescending(p => p.FechaPedido).ToList());
        }

        // POST /api/usuarios
        [HttpPost]
        [ProducesResponseType(typeof(UsuarioResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UsuarioResponseDto>> Create([FromBody] UsuarioCreateDto dto)
        {
            var usuario = new Usuario
            {
                Nombres = dto.Nombres,
                Apellidos = dto.Apellidos,
                Correo = dto.Correo,
                Clave = dto.Clave,
                Telefono = dto.Telefono,
                IdRol = dto.IdRol,
                Estado = dto.Estado
            };

            var (exito, error, campo) = await _usuarios.CrearAsync(usuario);
            if (!exito)
                return BadRequest(new { campo, mensaje = error });

            var creado = await _usuarios.ObtenerPorIdAsync(usuario.IdUsuario);
            return CreatedAtAction(nameof(GetById), new { id = usuario.IdUsuario }, (creado ?? usuario).ToDto());
        }

        // PUT /api/usuarios/{id}
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(UsuarioResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UsuarioResponseDto>> Update(int id, [FromBody] UsuarioUpdateDto dto)
        {
            if (await _usuarios.ObtenerPorIdAsync(id) == null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            var usuario = new Usuario
            {
                IdUsuario = id,
                Nombres = dto.Nombres,
                Apellidos = dto.Apellidos,
                Correo = dto.Correo,
                Clave = dto.Clave ?? string.Empty, // vacía => el servicio conserva la clave actual
                Telefono = dto.Telefono,
                IdRol = dto.IdRol,
                Estado = dto.Estado
            };

            var (exito, error, campo) = await _usuarios.ActualizarAsync(usuario);
            if (!exito)
                return BadRequest(new { campo, mensaje = error });

            var actualizado = await _usuarios.ObtenerPorIdAsync(id);
            return Ok(actualizado!.ToDto());
        }

        // DELETE /api/usuarios/{id}
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var (exito, mensaje, tipo) = await _usuarios.EliminarAsync(id);
            if (!exito)
                return tipo == "danger" ? NotFound(new { mensaje }) : BadRequest(new { mensaje });

            return NoContent();
        }
    }
}
