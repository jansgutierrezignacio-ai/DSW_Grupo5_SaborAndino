using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Services

{
    public interface IRolService
    {
        Task<List<Rol>> ObtenerTodosAsync();
        Task<Rol?> ObtenerPorIdAsync(int id);
        Task<bool> CrearAsync(Rol rol);
        Task<bool> ActualizarAsync(int id, Rol rol);
        Task<bool> EliminarAsync(int id);
    }
}
