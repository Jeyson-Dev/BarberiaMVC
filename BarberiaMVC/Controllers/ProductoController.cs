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
    }
}
