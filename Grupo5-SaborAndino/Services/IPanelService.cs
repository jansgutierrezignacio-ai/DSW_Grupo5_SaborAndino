using Grupo5_SaborAndino.Dtos;

namespace Grupo5_SaborAndino.Services
{
    public interface IPanelService
    {
        Task<PanelResumen> ObtenerResumenAsync();
    }
}