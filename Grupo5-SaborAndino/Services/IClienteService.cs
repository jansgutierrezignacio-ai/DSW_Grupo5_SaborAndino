using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Services
{
    public interface IClienteService
    {
        Task<List<Cliente>> ListarAsync();
        Task<Cliente?> ObtenerPorIdAsync(int id);
        Task<(bool Exito, string? Campo, string? Error)> CrearAsync(Cliente cliente);
        Task<(bool Exito, string? Campo, string? Error)> ActualizarAsync(Cliente cliente);
        Task<(bool Exito, string Mensaje, string Tipo)> EliminarAsync(int id);
    }
}
