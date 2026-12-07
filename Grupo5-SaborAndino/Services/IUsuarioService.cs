using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Services
{
    public interface IUsuarioService
    {
        Task<List<Usuario>> ObtenerTodosAsync();
        Task<Usuario?> ObtenerPorIdAsync(int id);
        Task<bool> CrearAsync(Usuario usuario);
        Task<bool> ActualizarAsync(int id, Usuario usuario);
        Task<bool> EliminarAsync(int id);
        Task<List<Rol>> ObtenerRolesAsync();
    }
}
