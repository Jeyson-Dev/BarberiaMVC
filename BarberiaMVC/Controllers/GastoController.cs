using BarberiaMVC.Models;
using BarberiaMVC.Services;
using BarberiaMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BarberiaMVC.Controllers
{
    public class GastoController : Controller
    {
        private readonly GastoService _gastoService;

        public GastoController(GastoService gastoService)
        {
            _gastoService = gastoService;
        }

        public async Task<IActionResult> Index()
        {
            var listaGastoMes = await _gastoService.ListarGastosMes();
            var totalMes = await _gastoService.CalcularTotalGastosMes();

            var viewModel = new ResumenGastosViewModel
            {
                ListaGastosMes = listaGastoMes,
                TotalGastosMes = totalMes
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Gasto gasto)
        {
            // UN GASTO FUTURO O DEL AÑO 0001 SIEMPRE ES UN ERROR AL ESCRIBIR LA FECHA
            if (gasto.Fecha.Date > DateTime.Today || gasto.Fecha.Year < 2000)
                ModelState.AddModelError(nameof(Gasto.Fecha), "Revisa la fecha: no puede ser después de hoy");

            if(!ModelState.IsValid)
            {
                // JUNTA LOS MENSAJES DE TODOS LOS CAMPOS PARA DECIR QUE FALTO
                var errores = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Distinct();
                TempData["Error"] = "No se guardó el gasto. " + string.Join(". ", errores);
                return RedirectToAction("Index");
            }

            // EL Id LO PONE LA BASE DE DATOS. SI LLEGA UNO EN EL FORMULARIO, SE IGNORA
            gasto.Id = 0;

            await _gastoService.AgregarGasto(gasto);

            // LA LISTA SOLO TIENE ESTE MES: SI ES DE OTRO, SE AVISA PARA QUE NO PAREZCA QUE SE PERDIO
            var esDeEsteMes = gasto.Fecha.Year == DateTime.Today.Year && gasto.Fecha.Month == DateTime.Today.Month;
            TempData["Exito"] = esDeEsteMes ? "¡Listo! Gasto guardado" : $"¡Listo! Gasto guardado en {gasto.Fecha:MMMM yyyy}";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var gastoEliminado = await _gastoService.EliminarGasto(id);
            if(!gastoEliminado)
            {
                TempData["Error"] = "Ese gasto ya se había quitado.";
                return RedirectToAction("Index");
            }

            TempData["Exito"] = "Listo, se quitó el gasto";
            return RedirectToAction("Index");
        }
    }
}
