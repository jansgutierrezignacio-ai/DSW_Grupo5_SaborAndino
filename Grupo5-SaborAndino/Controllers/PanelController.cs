using Grupo5_SaborAndino.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Grupo5_SaborAndino.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class PanelController : Controller
    {
        private readonly IPanelService _service;
        public PanelController(IPanelService service) => _service = service;

        public async Task<IActionResult> Index() =>
            View(await _service.ObtenerResumenAsync());
    }
}