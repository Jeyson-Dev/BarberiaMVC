using BarberiaMVC.Models;
using BarberiaMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace BarberiaMVC.Controllers
{
    public class ProductoController : Controller
    {
        private readonly ProductoService _productoService;

        public ProductoController(ProductoService productoService)
        {
            _productoService = productoService;
        }

        public async Task<IActionResult> Index()
        {
            var productos = await _productoService.ListarProductos();
            return View(productos);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Producto producto)
        {
            if (!ModelState.IsValid)
                return View(producto);

            await _productoService.AgregarProducto(producto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Editar(int id)
        {
            var producto = await _productoService.ObtenerProductoId(id);
            if (producto == null)
                return NotFound();

            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Producto producto)
        {
            if (!ModelState.IsValid)
                return View(producto);

            var editado = await _productoService.ActualizarProducto(producto);
            if (!editado)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _productoService.EliminarProducto(id);
            if (!eliminado)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }
    }
}
