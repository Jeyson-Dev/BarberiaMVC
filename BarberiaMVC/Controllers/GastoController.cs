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
            if(!ModelState.IsValid)
            {
                TempData["Error"] = "Por favor, corrija los errores en el formulario.";
                return RedirectToAction("Index");
            }

            // EL Id LO PONE LA BASE DE DATOS. SI LLEGA UNO EN EL FORMULARIO, SE IGNORA
            gasto.Id = 0;

            await _gastoService.AgregarGasto(gasto);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var gastoEliminado = await _gastoService.EliminarGasto(id);
            if(!gastoEliminado)
            {
                TempData["Error"] = "No se pudo eliminar el gasto.";
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
        }
    }
}
