using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Services
{
    public interface IUsuarioService
    {
        Task<List<Usuario>> ListarAsync();
        Task<List<Usuario>> FiltrarAsync(string? buscar, int? idRol);
        Task<Usuario?> ObtenerPorIdAsync(int id);
        Task<(bool Exito, string? Error, string? Campo)> CrearAsync(Usuario usuario);
        Task<(bool Exito, string? Error, string? Campo)> ActualizarAsync(Usuario usuario);
        Task<(bool Exito, string Mensaje, string Tipo)> EliminarAsync(int id);
        Task<List<Rol>> ListarRolesActivosAsync();
        Task<List<Usuario>> FiltrarPersonalAsync(string? buscar, int? idRol);
        Task<List<Usuario>> FiltrarClientesAsync(string? buscar, string? estado);
        Task<List<Rol>> ListarRolesPersonalAsync();
    }
}
