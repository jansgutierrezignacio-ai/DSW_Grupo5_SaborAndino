using System.Security.Claims;
using System.Text.Json;
using Grupo5_SaborAndino.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Grupo5_SaborAndino.Controllers
{
    public class CarritoController : Controller
    {
        private const string Clave = "carrito";
        private readonly ICarritoService _carrito;
        private readonly IPedidoService _pedidos;
        private readonly IUsuarioService _usuarios;

        public CarritoController(ICarritoService carrito, IPedidoService pedidos, IUsuarioService usuarios)
        {
            _carrito = carrito;
            _pedidos = pedidos;
            _usuarios = usuarios;
        }

        // En la sesión solo se guarda: idPlato -> cantidad
        private Dictionary<int, int> Leer()
        {
            var json = HttpContext.Session.GetString(Clave);
            return json == null ? new() : JsonSerializer.Deserialize<Dictionary<int, int>>(json)!;
        }

        private void Guardar(Dictionary<int, int> carrito) =>
            HttpContext.Session.SetString(Clave, JsonSerializer.Serialize(carrito));

        private int IdUsuarioActual() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public async Task<IActionResult> Index() => View(await _carrito.ObtenerItemsAsync(Leer()));

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Agregar(int idPlato, int cantidad)
        {
            var resultado = await _carrito.AgregarAsync(Leer(), idPlato, cantidad);
            Guardar(resultado.Carrito);
            TempData["Mensaje"] = resultado.Mensaje;
            return RedirectToAction("Index", "Carta");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Actualizar(int idPlato, int cantidad)
        {
            Guardar(await _carrito.ActualizarAsync(Leer(), idPlato, cantidad));
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Quitar(int idPlato)
        {
            Guardar(_carrito.Quitar(Leer(), idPlato));
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Vaciar()
        {
            HttpContext.Session.Remove(Clave);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> Confirmar()
        {
            var items = await _carrito.ObtenerItemsAsync(Leer());
            if (items.Count == 0) return RedirectToAction(nameof(Index));

            var usuario = await _usuarios.ObtenerPorIdAsync(IdUsuarioActual());
            ViewBag.Telefono = usuario?.Telefono;
            return View(items);
        }

        [Authorize(Roles = "Cliente"), HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirmar(string? direccion, string? telefono)
        {
            var items = await _carrito.ObtenerItemsAsync(Leer());
            if (items.Count == 0) return RedirectToAction(nameof(Index));

            // Solo se envían los platos que siguen disponibles, con su cantidad válida
            var carrito = items.ToDictionary(i => i.Plato.IdPlato, i => i.Cantidad);
            var resultado = await _pedidos.CrearPedidoAsync(IdUsuarioActual(), direccion, telefono, carrito);

            if (resultado.IdPedido == null)
            {
                ModelState.AddModelError("", resultado.Error ?? "No se pudo realizar el pedido.");
                ViewBag.Telefono = telefono;
                return View(items);
            }

            HttpContext.Session.Remove(Clave);
            return RedirectToAction(nameof(Realizado), new { id = resultado.IdPedido });
        }

        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> Realizado(int id)
        {
            var pedido = await _pedidos.ObtenerDeUsuarioAsync(id, IdUsuarioActual());
            return pedido == null ? NotFound() : View(pedido);
        }

        // El personal (Restaurante, Repartidor, Administrador) no compra: solo clientes 
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (User.Identity?.IsAuthenticated == true && !User.IsInRole("Cliente"))
                context.Result = RedirectToAction("Index", "Carta");

            base.OnActionExecuting(context);
        }
    }
}