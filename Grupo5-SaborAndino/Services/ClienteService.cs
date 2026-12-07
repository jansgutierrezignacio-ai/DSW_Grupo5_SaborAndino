using Grupo5_SaborAndino.Models;
using Grupo5_SaborAndino.Repository;

namespace Grupo5_SaborAndino.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _repository;

        public ClienteService(IClienteRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Cliente>> ListarAsync()
        {
            return await _repository.ListarAsync();
        }

        public async Task<Cliente?> ObtenerPorIdAsync(int id)
        {
            return await _repository.ObtenerPorIdAsync(id);
        }

        public async Task<(bool Exito, string? Campo, string? Error)> CrearAsync(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.NumeroDocumento))
                return (false, "NumeroDocumento", "El número de documento es obligatorio.");

            var docLimpio = cliente.NumeroDocumento.Trim();
            if (await _repository.ExisteDocumentoAsync(docLimpio))
                return (false, "NumeroDocumento", "Ya existe un cliente registrado con ese número de documento.");

            if (string.IsNullOrWhiteSpace(cliente.Nombres))
                return (false, "Nombres", "Los nombres son obligatorios.");

            if (string.IsNullOrWhiteSpace(cliente.Apellidos))
                return (false, "Apellidos", "Los apellidos son obligatorios.");

            cliente.NumeroDocumento = docLimpio;
            cliente.Nombres = cliente.Nombres.Trim();
            cliente.Apellidos = cliente.Apellidos.Trim();
            cliente.Telefono = cliente.Telefono?.Trim();
            cliente.Correo = cliente.Correo?.Trim();
            cliente.Direccion = cliente.Direccion?.Trim();
            cliente.FechaRegistro = DateTime.Now;

            await _repository.CrearAsync(cliente);
            return (true, null, null);
        }

        public async Task<(bool Exito, string? Campo, string? Error)> ActualizarAsync(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.NumeroDocumento))
                return (false, "NumeroDocumento", "El número de documento es obligatorio.");

            var docLimpio = cliente.NumeroDocumento.Trim();
            if (await _repository.ExisteDocumentoAsync(docLimpio, cliente.IdCliente))
                return (false, "NumeroDocumento", "Ya existe otro cliente con ese número de documento.");

            if (string.IsNullOrWhiteSpace(cliente.Nombres))
                return (false, "Nombres", "Los nombres son obligatorios.");

            if (string.IsNullOrWhiteSpace(cliente.Apellidos))
                return (false, "Apellidos", "Los apellidos son obligatorios.");

            var clienteDb = await _repository.ObtenerPorIdAsync(cliente.IdCliente);
            if (clienteDb == null)
                return (false, "", "Cliente no encontrado.");

            clienteDb.TipoDocumento = cliente.TipoDocumento;
            clienteDb.NumeroDocumento = docLimpio;
            clienteDb.Nombres = cliente.Nombres.Trim();
            clienteDb.Apellidos = cliente.Apellidos.Trim();
            clienteDb.Telefono = cliente.Telefono?.Trim();
            clienteDb.Correo = cliente.Correo?.Trim();
            clienteDb.Direccion = cliente.Direccion?.Trim();
            clienteDb.Estado = cliente.Estado;

            await _repository.ActualizarAsync(clienteDb);
            return (true, null, null);
        }

        public async Task<(bool Exito, string Mensaje, string Tipo)> EliminarAsync(int id)
        {
            var cliente = await _repository.ObtenerPorIdAsync(id);
            if (cliente == null)
                return (false, "Cliente no encontrado.", "danger");

            if (await _repository.TienePedidosAsync(id))
                return (false, "No se puede eliminar el cliente porque tiene pedidos registrados. Puedes desactivarlo desde Editar.", "warning");

            await _repository.EliminarAsync(cliente);
            return (true, "Cliente eliminado correctamente.", "success");
        }
    }
}