using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Repository;

namespace Grupo5_SaborAndino.Services
{
    public class PlatoService : IPlatoService
    {
        private readonly IPlatoRepository _repo;
        public PlatoService(IPlatoRepository repo) => _repo = repo;

        public Task<List<Plato>> ListarAsync() => _repo.ListarAsync();
        public Task<Plato?> ObtenerPorIdAsync(int id) => _repo.ObtenerPorIdAsync(id);
        public Task<List<Categorium>> ListarCategoriasAsync() => _repo.ListarCategoriasAsync();

        // Devuelve null si se guardó, o el mensaje de error
        public async Task<string?> GuardarAsync(Plato plato)
        {
            if (string.IsNullOrWhiteSpace(plato.NombrePlato)) return "El nombre es obligatorio.";
            if (plato.Precio <= 0) return "El precio debe ser mayor que 0.";
            if (plato.Stock < 0) return "El stock no puede ser negativo.";
            if (plato.IdCategoria <= 0) return "Seleccione una categoría.";

            plato.NombrePlato = plato.NombrePlato.Trim();
            plato.Descripcion = plato.Descripcion?.Trim();

            if (plato.IdPlato == 0) await _repo.CrearAsync(plato);
            else await _repo.ActualizarAsync(plato);
            return null;
        }

        public async Task<string> EliminarAsync(int id)
        {
            var plato = await _repo.ObtenerPorIdAsync(id);
            if (plato == null) return "Plato no encontrado.";
            if (await _repo.TienePedidosAsync(id))
                return "No se puede eliminar: el plato tiene pedidos. Desactívelo desde Editar.";
            await _repo.EliminarAsync(plato);
            return "Plato eliminado correctamente.";
        }
    }
}

