using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Repository;

namespace Grupo5_SaborAndino.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Usuario>> ListarAsync()
        {
            return await _repository.ListarAsync();
        }

        public async Task<List<Usuario>> FiltrarAsync(string? buscar, int? idRol)
        {
            var usuarios = await _repository.ListarAsync();
            IEnumerable<Usuario> consulta = usuarios;

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var texto = buscar.Trim();
                consulta = consulta.Where(u =>
                    (u.Nombres ?? string.Empty).Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    (u.Apellidos ?? string.Empty).Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    (u.Correo ?? string.Empty).Contains(texto, StringComparison.OrdinalIgnoreCase));
            }

            if (idRol.HasValue && idRol.Value > 0)
            {
                consulta = consulta.Where(u => u.IdRol == idRol.Value);
            }

            return consulta.ToList();
        }

        private const string RolCliente = "Cliente";

        // Usuarios del sistema: Administrador, Restaurante y Repartidor (sin clientes)
        public async Task<List<Usuario>> FiltrarPersonalAsync(string? buscar, int? idRol)
        {
            var lista = await FiltrarAsync(buscar, idRol);
            return lista.Where(u => u.IdRolNavigation?.NombreRol != RolCliente).ToList();
        }

        // Clientes: cuentas creadas desde "Registrarse". estado: "activo", "inactivo" o vacío
        public async Task<List<Usuario>> FiltrarClientesAsync(string? buscar, string? estado)
        {
            var lista = await FiltrarAsync(buscar, null);
            var clientes = lista.Where(u => u.IdRolNavigation?.NombreRol == RolCliente);

            if (estado == "activo") clientes = clientes.Where(u => u.Estado);
            else if (estado == "inactivo") clientes = clientes.Where(u => !u.Estado);

            return clientes.ToList();
        }

        // Roles que se pueden asignar desde Usuarios (todos menos Cliente)
        public async Task<List<Rol>> ListarRolesPersonalAsync()
        {
            var roles = await _repository.ListarRolesActivosAsync();
            return roles.Where(r => r.NombreRol != RolCliente).ToList();
        }
        public async Task<Usuario?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0) return null;
            return await _repository.ObtenerPorIdAsync(id);
        }

        public async Task<(bool Exito, string? Error, string? Campo)> CrearAsync(Usuario usuario)
        {
            var validacion = await ValidarAsync(usuario, esNuevo: true);
            if (!validacion.Exito)
                return validacion;

            Normalizar(usuario);
            usuario.FechaRegistro = DateTime.Now;

            await _repository.CrearAsync(usuario);
            return (true, null, null);
        }

        public async Task<(bool Exito, string? Error, string? Campo)> ActualizarAsync(Usuario usuario)
        {
            var existente = await _repository.ObtenerPorIdAsync(usuario.IdUsuario);
            if (existente == null)
                return (false, "Usuario no encontrado.", null);

            var validacion = await ValidarAsync(usuario, esNuevo: false);
            if (!validacion.Exito)
                return validacion;

            Normalizar(usuario);

            existente.Nombres = usuario.Nombres;
            existente.Apellidos = usuario.Apellidos;
            existente.Correo = usuario.Correo;
            existente.Telefono = usuario.Telefono;
            existente.IdRol = usuario.IdRol;
            existente.Estado = usuario.Estado;

            // Si la clave se deja en blanco, se conserva la clave actual.
            if (!string.IsNullOrWhiteSpace(usuario.Clave))
                existente.Clave = usuario.Clave;

            await _repository.ActualizarAsync(existente);
            return (true, null, null);
        }

        public async Task<(bool Exito, string Mensaje, string Tipo)> EliminarAsync(int id)
        {
            var usuario = await _repository.ObtenerPorIdAsync(id);
            if (usuario == null)
                return (false, "Usuario no encontrado.", "danger");

            if (await _repository.TienePedidosEnCursoAsync(id))
                return (false, "No se puede eliminar el usuario porque tiene pedidos en curso. Espera a que se completen o se cancelen.", "warning");

            await _repository.EliminarConPedidosAsync(usuario);
            return (true, "Usuario eliminado correctamente.", "success");
        }

        public async Task<List<Rol>> ListarRolesActivosAsync()
        {
            return await _repository.ListarRolesActivosAsync();
        }

        private async Task<(bool Exito, string? Error, string? Campo)> ValidarAsync(Usuario usuario, bool esNuevo)
        {
            if (string.IsNullOrWhiteSpace(usuario.Nombres))
                return (false, "Los nombres son obligatorios.", nameof(Usuario.Nombres));

            if (string.IsNullOrWhiteSpace(usuario.Apellidos))
                return (false, "Los apellidos son obligatorios.", nameof(Usuario.Apellidos));

            if (string.IsNullOrWhiteSpace(usuario.Correo))
                return (false, "El correo es obligatorio.", nameof(Usuario.Correo));

            if (esNuevo && string.IsNullOrWhiteSpace(usuario.Clave))
                return (false, "La clave es obligatoria.", nameof(Usuario.Clave));

            if (!string.IsNullOrWhiteSpace(usuario.Clave) && usuario.Clave.Length < 6)
                return (false, "La clave debe tener al menos 6 caracteres.", nameof(Usuario.Clave));

            if (usuario.IdRol <= 0)
                return (false, "Debe seleccionar un rol.", nameof(Usuario.IdRol));

            var roles = await _repository.ListarRolesActivosAsync();
            if (!roles.Any(r => r.IdRol == usuario.IdRol))
                return (false, "El rol seleccionado no existe o está inactivo.", nameof(Usuario.IdRol));

            var correo = usuario.Correo.Trim();
            var excluirId = esNuevo ? (int?)null : usuario.IdUsuario;
            if (await _repository.ExisteCorreoAsync(correo, excluirId))
                return (false, "Ya existe un usuario registrado con ese correo.", nameof(Usuario.Correo));

            return (true, null, null);
        }

        private static void Normalizar(Usuario usuario)
        {
            usuario.Nombres = usuario.Nombres.Trim();
            usuario.Apellidos = usuario.Apellidos.Trim();
            usuario.Correo = usuario.Correo.Trim();
            usuario.Telefono = string.IsNullOrWhiteSpace(usuario.Telefono) ? null : usuario.Telefono.Trim();
        }
    }
}
