using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Services
{
    public interface IPlatoService
    {
        Task<List<Plato>> ListarAsync();
        Task<Plato?> ObtenerPorIdAsync(int id);
        Task<List<Categorium>> ListarCategoriasAsync();
        Task<string?> GuardarAsync(Plato plato);
        Task<string> EliminarAsync(int id);

    }
}
