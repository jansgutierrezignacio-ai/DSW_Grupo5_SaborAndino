using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Services;

namespace Grupo5_SaborAndino.Repository;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly IUsuarioService _usuarioService;

    public UsuarioRepository(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    public async Task<IEnumerable<Usuario>> ListarAsync()
    {
        return await _usuarioService.ObtenerTodosAsync();
    }

    public async Task<Usuario?> BuscarPorIdAsync(int id)
    {
        if (id <= 0) return null;
        return await _usuarioService.ObtenerPorIdAsync(id);
    }

    public async Task<Usuario?> ValidarLoginAsync(string correo, string clave)
    {
        if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(clave))
            return null;

        var usuarios = await _usuarioService.ObtenerTodosAsync();
        return usuarios.FirstOrDefault(u =>
            u.Correo.Equals(correo.Trim(), StringComparison.OrdinalIgnoreCase) &&
            u.Clave == clave &&
            u.Estado);
    }

    public async Task<bool> RegistrarAsync(Usuario usuario)
    {
        usuario.Correo = usuario.Correo.Trim().ToLowerInvariant();
        if (usuario.FechaRegistro == default)
        {
            usuario.FechaRegistro = DateTime.Now;
        }
        return await _usuarioService.CrearAsync(usuario);
    }

    public async Task<bool> EditarAsync(int id, Usuario usuario)
    {
        if (id <= 0) return false;
        usuario.Correo = usuario.Correo.Trim().ToLowerInvariant();
        return await _usuarioService.ActualizarAsync(id, usuario);
    }

    public async Task<bool> BorrarAsync(int id)
    {
        if (id <= 0) return false;
        return await _usuarioService.EliminarAsync(id);
    }

    public async Task<IEnumerable<Rol>> ListarRolesAsync()
    {
        return await _usuarioService.ObtenerRolesAsync();
    }
}