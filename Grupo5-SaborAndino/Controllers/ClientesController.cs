using Grupo5_SaborAndino.Data;
using Grupo5_SaborAndino.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Grupo5_SaborAndino.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ClientesController : Controller
    {
        private readonly SaborAndinoContext _context;

        public ClientesController(SaborAndinoContext context)
        {
            _context = context;
        }

        // GET: Clientes
        public async Task<IActionResult> Index()
        {
            var lista = await _context.Clientes
                .OrderBy(c => c.IdCliente)
                .ToListAsync();
            return View(lista);
        }

        // GET: Clientes/Crear
        public IActionResult Crear()
        {
            return View(new Cliente
            {
                TipoDocumento = "DNI",
                Estado = true
            });
        }

        // POST: Clientes/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.NumeroDocumento))
            {
                ModelState.AddModelError("NumeroDocumento", "El número de documento es obligatorio.");
            }
            else if (await _context.Clientes.AnyAsync(c => c.NumeroDocumento == cliente.NumeroDocumento.Trim()))
            {
                ModelState.AddModelError("NumeroDocumento", "Ya existe un cliente registrado con ese número de documento.");
            }

            if (string.IsNullOrWhiteSpace(cliente.Nombres))
            {
                ModelState.AddModelError("Nombres", "Los nombres son obligatorios.");
            }

            if (string.IsNullOrWhiteSpace(cliente.Apellidos))
            {
                ModelState.AddModelError("Apellidos", "Los apellidos son obligatorios.");
            }

            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            cliente.NumeroDocumento = cliente.NumeroDocumento.Trim();
            cliente.Nombres = cliente.Nombres.Trim();
            cliente.Apellidos = cliente.Apellidos.Trim();
            cliente.Telefono = cliente.Telefono?.Trim();
            cliente.Correo = cliente.Correo?.Trim();
            cliente.Direccion = cliente.Direccion?.Trim();
            cliente.FechaRegistro = DateTime.Now;

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Cliente registrado correctamente.";
            TempData["TipoMensaje"] = "success";
            return RedirectToAction(nameof(Index));
        }

        // GET: Clientes/Editar/5
        public async Task<IActionResult> Editar(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }
            return View(cliente);
        }

        // POST: Clientes/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Cliente cliente)
        {
            if (id != cliente.IdCliente)
            {
                return BadRequest();
            }

            if (string.IsNullOrWhiteSpace(cliente.NumeroDocumento))
            {
                ModelState.AddModelError("NumeroDocumento", "El número de documento es obligatorio.");
            }
            else if (await _context.Clientes.AnyAsync(c => c.NumeroDocumento == cliente.NumeroDocumento.Trim() && c.IdCliente != id))
            {
                ModelState.AddModelError("NumeroDocumento", "Ya existe otro cliente con ese número de documento.");
            }

            if (string.IsNullOrWhiteSpace(cliente.Nombres))
            {
                ModelState.AddModelError("Nombres", "Los nombres son obligatorios.");
            }

            if (string.IsNullOrWhiteSpace(cliente.Apellidos))
            {
                ModelState.AddModelError("Apellidos", "Los apellidos son obligatorios.");
            }

            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            var clienteDb = await _context.Clientes.FindAsync(id);
            if (clienteDb == null)
            {
                return NotFound();
            }

            clienteDb.TipoDocumento = cliente.TipoDocumento;
            clienteDb.NumeroDocumento = cliente.NumeroDocumento.Trim();
            clienteDb.Nombres = cliente.Nombres.Trim();
            clienteDb.Apellidos = cliente.Apellidos.Trim();
            clienteDb.Telefono = cliente.Telefono?.Trim();
            clienteDb.Correo = cliente.Correo?.Trim();
            clienteDb.Direccion = cliente.Direccion?.Trim();
            clienteDb.Estado = cliente.Estado;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Cliente actualizado correctamente.";
            TempData["TipoMensaje"] = "success";
            return RedirectToAction(nameof(Index));
        }

        // POST: Clientes/Eliminar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }

            bool tienePedidos = await _context.Pedidos.AnyAsync(p => p.IdCliente == id);
            if (tienePedidos)
            {
                TempData["Mensaje"] = "No se puede eliminar el cliente porque tiene pedidos registrados. Puedes desactivarlo desde Editar.";
                TempData["TipoMensaje"] = "warning";
                return RedirectToAction(nameof(Index));
            }

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Cliente eliminado correctamente.";
            TempData["TipoMensaje"] = "success";
            return RedirectToAction(nameof(Index));
        }
    }
}