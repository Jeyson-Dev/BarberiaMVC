using BarberiaMVC.Models;
using BarberiaMVC.Services;
using BarberiaMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BarberiaMVC.Controllers
{
    public class VentaController : Controller
    {
        private readonly VentaService _venta;
        private readonly ServicioService _servicio;
        private readonly ProductoService _producto;

        public VentaController(VentaService ventaService, ServicioService servicioService, ProductoService productoService)
        {
            _venta = ventaService;
            _servicio = servicioService;
            _producto = productoService;
        }

        public async Task<IActionResult> Index()
        {
            // ELEMENTOS QUE NESECITA EL INDEX
            var ventas = await _venta.ListarVentasHoy();
            var totalVentas = await _venta.ObtenerTotalVentasHoy();
            var cantidadServicios = ventas.Count(v => v.EsServicio);
            var servicios = await _servicio.ListarServicios();
            var productos = await _producto.ListarProductos();

            // CREAMOS EL VIEWMODEL PARA PASARSELO COMO MODEL A LA VISTA
            var viewModel = new ResumenVentasViewModel
            {
                Ventas = ventas,
                TotalVentas = totalVentas,
                CantidadServicios = cantidadServicios,
                Servicios = servicios,
                Productos = productos
            };

            return View(viewModel);
        }
    }
}
