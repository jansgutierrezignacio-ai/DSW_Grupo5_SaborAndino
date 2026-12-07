using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Repository
{
    public interface IUsuarioRepository
    {
        Task<IEnumerable<Usuario>> ListarAsync();
        Task<Usuario?> BuscarPorIdAsync(int id);
        Task<Usuario?> ValidarLoginAsync(string correo, string clave);
        Task<bool> RegistrarAsync(Usuario usuario);
        Task<bool> EditarAsync(int id, Usuario usuario);
        Task<bool> BorrarAsync(int id);
        Task<IEnumerable<Rol>> ListarRolesAsync();
    }
}
