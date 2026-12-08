using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Repository
{
    public interface IPlatoRepository
    {
        Task<List<Plato>> ListarAsync();
        Task<Plato?> ObtenerPorIdAsync(int id);
        Task<List<Categorium>> ListarCategoriasAsync();
        Task<bool> TienePedidosAsync(int id);
        Task CrearAsync(Plato plato);
        Task ActualizarAsync(Plato plato);
        Task EliminarAsync(Plato plato);
    }
}
