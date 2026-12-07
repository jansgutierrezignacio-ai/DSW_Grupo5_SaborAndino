using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Repository
{
    public interface ICategoriaRepository
    {
        Task<List<Categorium>> ListarAsync();
        Task<Categorium?> ObtenerPorIdAsync(int id);
        Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null);
        Task<bool> TienePlatosAsync(int idCategoria);
        Task CrearAsync(Categorium categoria);
        Task ActualizarAsync(Categorium categoria);
        Task EliminarAsync(Categorium categoria);
    }
}