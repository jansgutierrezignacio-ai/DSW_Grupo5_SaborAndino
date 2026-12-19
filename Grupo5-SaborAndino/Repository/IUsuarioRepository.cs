using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Repository
{
    public interface IUsuarioRepository
    {
        Task<List<Usuario>> ListarAsync();
        Task<Usuario?> ObtenerPorIdAsync(int id);
        Task<bool> ExisteCorreoAsync(string correo, int? excluirId = null);
        Task<bool> TienePedidosAsync(int idUsuario);
        Task CrearAsync(Usuario usuario);
        Task ActualizarAsync(Usuario usuario);
        Task EliminarAsync(Usuario usuario);
        Task<List<Rol>> ListarRolesActivosAsync();
        Task<bool> TienePedidosEnCursoAsync(int idUsuario);
        Task EliminarConPedidosAsync(Usuario usuario);
    }
}
