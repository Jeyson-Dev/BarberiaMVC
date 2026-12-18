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

            // LOS ELEGIDOS VAN EN LA PANTALLA PRINCIPAL, HASTA EL MAXIMO. TODOS LOS DEMAS VAN EN EL CATALOGO DE MAS PRODUCTOS
            var principales = productos.Where(p => p.EnPantallaPrincipal).Take(ProductoService.MaximoEnPantalla).ToList();
            var masProductos = ProductoService.AgruparPorCategoria(productos.Except(principales));

            // CREAMOS EL VIEWMODEL PARA PASARSELO COMO MODEL A LA VISTA
            var viewModel = new ResumenVentasViewModel
            {
                Ventas = ventas,
                TotalVentas = totalVentas,
                CantidadServicios = cantidadServicios,
                Servicios = servicios,
                Productos = principales,
                MasProductos = masProductos
            };

            return View(viewModel);
        }

        // REGISTRA LOS SERVICIOS CON EL ID QUE SE LE PASE
        // EL DECIMAL ES NULO YA QUE AL DARLE AL BOTON PASA COMO NULU Y EN EL SERVICIO SE IGUALA AL MONTO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarServicio(int servicioId, decimal? montoCobrado)
        {
            // NUEVO: SI EL MONTO NO SE PUDO LEER LLEGA COMO NULL, Y SIN ESTO SE COBRARIA EL PRECIO NORMAL POR ERROR
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "No se anotó la venta. Escribe el precio solo con números.";
                return RedirectToAction("Index");
            }

            var venta = await _venta.RegistrarVentaServicio(servicioId, montoCobrado);
            if (venta is null)
            {
                TempData["Error"] = "No se anotó la venta. Inténtalo otra vez. El precio puede ser hasta 99999.";
                return RedirectToAction("Index");
            }

            TempData["Exito"] = $"¡Listo! Anotado: {venta.Nombre}, {venta.MontoCobrado.EnPesos()}";
            return RedirectToAction("Index");
        }

        // REGISTRA LOS PRODUCTOS CON EL ID QUE SE LE PASE
        // EL DECIMAL ES NULO YA QUE AL DARLE AL BOTON PASA COMO NULU Y EN EL PRODUCTO SE IGUALA AL MONTO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarProducto(int productoId, decimal? montoCobrado)
        {
            // NUEVO: SI EL MONTO NO SE PUDO LEER LLEGA COMO NULL, Y SIN ESTO SE COBRARIA EL PRECIO NORMAL POR ERROR
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "No se anotó la venta. Escribe el precio solo con números.";
                return RedirectToAction("Index");
            }

            var venta = await _venta.RegistrarVentaProducto(productoId, montoCobrado);
            if (venta is null)
            {
                TempData["Error"] = "No se anotó la venta. Inténtalo otra vez. El precio puede ser hasta 99999.";
                return RedirectToAction("Index");
            }

            TempData["Exito"] = $"¡Listo! Anotado: {venta.Nombre}, {venta.MontoCobrado.EnPesos()}";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int ventaId)
        {
            var ventaRegistrada = await _venta.EliminarVenta(ventaId);

            if (!ventaRegistrada)
            {
                TempData["Error"] = "Esa venta ya se había quitado.";
                return RedirectToAction("Index");
            }

            TempData["Exito"] = "Listo, se quitó la venta";
            return RedirectToAction("Index");
        }
    }
}
