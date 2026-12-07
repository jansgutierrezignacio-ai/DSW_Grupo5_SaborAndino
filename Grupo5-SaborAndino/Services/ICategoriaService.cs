using Grupo5_SaborAndino.Models;

namespace Grupo5_SaborAndino.Services
{
    public interface ICategoriaService
    {
        Task<List<Categorium>> ListarAsync();
        Task<Categorium?> ObtenerPorIdAsync(int id);
        Task<(bool Exito, string? Error)> CrearAsync(Categorium categoria);
        Task<(bool Exito, string? Error)> ActualizarAsync(Categorium categoria);
        Task<(bool Exito, string Mensaje, string Tipo)> EliminarAsync(int id);
    }
}