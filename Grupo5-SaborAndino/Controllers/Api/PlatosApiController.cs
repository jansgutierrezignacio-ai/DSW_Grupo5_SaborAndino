using Grupo5_SaborAndino.Dtos;
using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Services;
using Microsoft.AspNetCore.Mvc;

namespace Grupo5_SaborAndino.Controllers.Api
{
    [ApiController]
    [Route("api/platos")]
    [Tags("Platos")]
    [Produces("application/json")]
    public class PlatosApiController : ControllerBase
    {
        private readonly IPlatoService _platos;
        private readonly ICategoriaService _categorias;

        public PlatosApiController(IPlatoService platos, ICategoriaService categorias)
        {
            _platos = platos;
            _categorias = categorias;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<PlatoResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<PlatoResponseDto>>> GetAll()
        {
            var platos = await _platos.ListarAsync();
            return Ok(platos.Select(p => p.ToDto()).ToList());
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(PlatoResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PlatoResponseDto>> GetById(int id)
        {
            var plato = await _platos.ObtenerPorIdAsync(id);
            if (plato == null)
                return NotFound(new { mensaje = "Plato no encontrado." });

            return Ok(await ConCategoriaAsync(plato));
        }

        [HttpPost]
        [ProducesResponseType(typeof(PlatoResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PlatoResponseDto>> Create([FromBody] PlatoRequestDto dto)
        {
            if (await _categorias.ObtenerPorIdAsync(dto.IdCategoria) == null)
                return BadRequest(new { campo = "IdCategoria", mensaje = "La categoría indicada no existe." });

            var plato = new Plato
            {
                NombrePlato = dto.NombrePlato,
                Descripcion = dto.Descripcion,
                ImagenUrl = dto.ImagenUrl,
                Precio = dto.Precio,
                Stock = dto.Stock,
                IdCategoria = dto.IdCategoria,
                Estado = dto.Estado
            };

            var error = await _platos.GuardarAsync(plato);
            if (error != null)
                return BadRequest(new { mensaje = error });

            return CreatedAtAction(nameof(GetById), new { id = plato.IdPlato }, await ConCategoriaAsync(plato));
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(PlatoResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PlatoResponseDto>> Update(int id, [FromBody] PlatoRequestDto dto)
        {
            var existente = await _platos.ObtenerPorIdAsync(id);
            if (existente == null)
                return NotFound(new { mensaje = "Plato no encontrado." });

            if (await _categorias.ObtenerPorIdAsync(dto.IdCategoria) == null)
                return BadRequest(new { campo = "IdCategoria", mensaje = "La categoría indicada no existe." });

            existente.NombrePlato = dto.NombrePlato;
            existente.Descripcion = dto.Descripcion;
            existente.ImagenUrl = dto.ImagenUrl;
            existente.Precio = dto.Precio;
            existente.Stock = dto.Stock;
            existente.IdCategoria = dto.IdCategoria;
            existente.Estado = dto.Estado;

            var error = await _platos.GuardarAsync(existente);
            if (error != null)
                return BadRequest(new { mensaje = error });

            return Ok(await ConCategoriaAsync(existente));
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            if (await _platos.ObtenerPorIdAsync(id) == null)
                return NotFound(new { mensaje = "Plato no encontrado." });

            var mensaje = await _platos.EliminarAsync(id);
            if (mensaje.StartsWith("No se puede", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { mensaje });

            return NoContent();
        }

        private async Task<PlatoResponseDto> ConCategoriaAsync(Plato plato)
        {
            var dto = plato.ToDto();
            dto.NombreCategoria ??= (await _categorias.ObtenerPorIdAsync(plato.IdCategoria))?.NombreCategoria;
            return dto;
        }
    }
}
