using BarberiaMVC.Models;
using BarberiaMVC.Services;
using BarberiaMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BarberiaMVC.Controllers
{
    public class CuentaController : Controller
    {
        private readonly CuentaService _cuenta;
        private readonly ServicioService _servicio;
        private readonly ProductoService _producto;

        public CuentaController(CuentaService cuentaService, ServicioService servicioService, ProductoService productoService)
        {
            _cuenta = cuentaService;
            _servicio = servicioService;
            _producto = productoService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _cuenta.ListarAbiertas());
        }

        public async Task<IActionResult> Detalle(int id)
        {
            var cuenta = await _cuenta.ObtenerAbierta(id);
            if (cuenta is null)
                return CuentaNoDisponible();

            // MISMA REGLA QUE EN VENDER: LOS ELEGIDOS A LA VISTA Y LOS DEMAS EN "MAS PRODUCTOS"
            var productos = await _producto.ListarProductos();
            var principales = productos.Where(p => p.EnPantallaPrincipal).Take(ProductoService.MaximoEnPantalla).ToList();

            return View(new DetalleCuentaViewModel
            {
                Cuenta = cuenta,
                Servicios = await _servicio.ListarServicios(),
                Productos = principales,
                MasProductos = ProductoService.AgruparPorCategoria(productos.Except(principales))
            });
        }

        // Bind DEJA PASAR SOLO EL NOMBRE: LAS FECHAS LAS PONE EL SERVICIO, NUNCA EL FORMULARIO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Abrir([Bind(nameof(Cuenta.Cliente))] Cuenta cuenta)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Distinct();
                TempData["Error"] = "No se abrió la cuenta. " + string.Join(". ", errores);
                return RedirectToAction(nameof(Index));
            }

            // CON DOS CUENTAS DEL MISMO CLIENTE, LO QUE DEBE QUEDARIA REPARTIDO. SE LLEVA A LA QUE YA TIENE
            var existente = await _cuenta.BuscarAbierta(cuenta.Cliente);
            if (existente is not null)
            {
                TempData["Error"] = $"{existente.Cliente} ya tenía esta cuenta abierta. Si es otra persona, ábrela con otro nombre, como «{existente.Cliente} 2».";
                return RedirectToAction(nameof(Detalle), new { id = existente.Id });
            }

            var id = await _cuenta.AbrirCuenta(cuenta.Cliente);
            TempData["Exito"] = "¡Listo! Cuenta abierta";
            return RedirectToAction(nameof(Detalle), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AnotarServicio(int id, int servicioId)
        {
            return MostrarAnotado(id, await _cuenta.AnotarServicio(id, servicioId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AnotarProducto(int id, int productoId)
        {
            return MostrarAnotado(id, await _cuenta.AnotarProducto(id, productoId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Quitar(int id, int consumoId)
        {
            if (await _cuenta.QuitarConsumo(id, consumoId))
                TempData["Exito"] = "Listo, se quitó de la cuenta";
            else
                TempData["Error"] = "Eso ya se había quitado.";

            return RedirectToAction(nameof(Detalle), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Borrar(int id)
        {
            if (!await _cuenta.BorrarVacia(id))
            {
                TempData["Error"] = "No se borró. Solo se puede borrar una cuenta que no tenga nada anotado.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Exito"] = "Listo, se borró la cuenta vacía";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cobrar(int id)
        {
            var cuenta = await _cuenta.Cobrar(id);
            if (cuenta is null)
                return CuentaNoDisponible();

            TempData["Exito"] = $"¡Listo! {cuenta.Cliente} pagó {cuenta.Total.EnPesos()}";
            return RedirectToAction(nameof(Index));
        }

        private IActionResult MostrarAnotado(int id, Consumo? consumo)
        {
            if (consumo is null)
                TempData["Error"] = "No se anotó. Inténtalo otra vez.";
            else
                TempData["Exito"] = $"¡Listo! Anotado: {consumo.Nombre}, {consumo.Monto.EnPesos()}";

            return RedirectToAction(nameof(Detalle), new { id });
        }

        private IActionResult CuentaNoDisponible()
        {
            TempData["Error"] = "Esa cuenta ya no está abierta.";
            return RedirectToAction(nameof(Index));
        }
    }
}
