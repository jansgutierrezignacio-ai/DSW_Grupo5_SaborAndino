using Microsoft.AspNetCore.Mvc;

namespace Grupo5_SaborAndino.Controllers
{
    public class NosotrosController : Controller
    {
        [HttpGet]
        public IActionResult SobreNosotros()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Ubicacion()
        {
            return View();
        }
    }
}
