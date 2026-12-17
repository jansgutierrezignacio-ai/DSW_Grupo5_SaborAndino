using Grupo5_SaborAndino.Dtos;
using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Services;
using Microsoft.AspNetCore.Mvc;

namespace Grupo5_SaborAndino.Controllers.Api
{
    [ApiController]
    [Route("api/categorias")]
    [Tags("Categorias")]
    [Produces("application/json")]
    public class CategoriasApiController : ControllerBase
    {
        private readonly ICategoriaService _service;

        public CategoriasApiController(ICategoriaService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<CategoriaResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<CategoriaResponseDto>>> GetAll()
        {
            var categorias = await _service.ListarAsync();
            return Ok(categorias.Select(c => c.ToDto()).ToList());
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(CategoriaResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoriaResponseDto>> GetById(int id)
        {
            var categoria = await _service.ObtenerPorIdAsync(id);
            if (categoria == null)
                return NotFound(new { mensaje = "Categoría no encontrada." });

            return Ok(categoria.ToDto());
        }

        [HttpPost]
        [ProducesResponseType(typeof(CategoriaResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CategoriaResponseDto>> Create([FromBody] CategoriaRequestDto dto)
        {
            var categoria = new Categorium
            {
                NombreCategoria = dto.NombreCategoria,
                Descripcion = dto.Descripcion,
                Estado = dto.Estado
            };

            var (exito, error) = await _service.CrearAsync(categoria);
            if (!exito)
                return BadRequest(new { mensaje = error });

            return CreatedAtAction(nameof(GetById), new { id = categoria.IdCategoria }, categoria.ToDto());
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(CategoriaResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoriaResponseDto>> Update(int id, [FromBody] CategoriaRequestDto dto)
        {
            var existente = await _service.ObtenerPorIdAsync(id);
            if (existente == null)
                return NotFound(new { mensaje = "Categoría no encontrada." });

            existente.NombreCategoria = dto.NombreCategoria;
            existente.Descripcion = dto.Descripcion;
            existente.Estado = dto.Estado;

            var (exito, error) = await _service.ActualizarAsync(existente);
            if (!exito)
                return BadRequest(new { mensaje = error });

            return Ok(existente.ToDto());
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
