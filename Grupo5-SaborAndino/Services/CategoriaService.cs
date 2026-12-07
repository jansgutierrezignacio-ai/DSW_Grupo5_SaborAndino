using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Repository;

namespace Grupo5_SaborAndino.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repository;

        public CategoriaService(ICategoriaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Categorium>> ListarAsync()
        {
            return await _repository.ListarAsync();
        }

        public async Task<Categorium?> ObtenerPorIdAsync(int id)
        {
            return await _repository.ObtenerPorIdAsync(id);
        }

        public async Task<(bool Exito, string? Error)> CrearAsync(Categorium categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.NombreCategoria))
                return (false, "El nombre de la categoría es obligatorio.");

            var nombreLimpio = categoria.NombreCategoria.Trim();
            if (await _repository.ExisteNombreAsync(nombreLimpio))
                return (false, "Ya existe una categoría con ese nombre.");

            categoria.NombreCategoria = nombreLimpio;
            categoria.Descripcion = categoria.Descripcion?.Trim();

            await _repository.CrearAsync(categoria);
            return (true, null);
        }

        public async Task<(bool Exito, string? Error)> ActualizarAsync(Categorium categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.NombreCategoria))
                return (false, "El nombre de la categoría es obligatorio.");

            var nombreLimpio = categoria.NombreCategoria.Trim();
            if (await _repository.ExisteNombreAsync(nombreLimpio, categoria.IdCategoria))
                return (false, "Ya existe otra categoría con ese nombre.");

            categoria.NombreCategoria = nombreLimpio;
            categoria.Descripcion = categoria.Descripcion?.Trim();

            await _repository.ActualizarAsync(categoria);
            return (true, null);
        }

        public async Task<(bool Exito, string Mensaje, string Tipo)> EliminarAsync(int id)
        {
            var categoria = await _repository.ObtenerPorIdAsync(id);
            if (categoria == null)
                return (false, "Categoría no encontrada.", "danger");

            if (await _repository.TienePlatosAsync(id))
                return (false, "No se puede eliminar la categoría porque tiene platos asociados. Puedes desactivarla desde Editar.", "warning");

            await _repository.EliminarAsync(categoria);
            return (true, "Categoría eliminada correctamente.", "success");
        }
    }
}