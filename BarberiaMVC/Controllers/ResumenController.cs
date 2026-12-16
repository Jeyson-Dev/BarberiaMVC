using BarberiaMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace BarberiaMVC.Controllers
{
    public class ResumenController : Controller
    {
        private readonly ResumenService _resumenService;

        public ResumenController(ResumenService resumenService)
        {
            _resumenService = resumenService;
        }

        // LAS FECHAS LLEGAN POR LA URL. SI NO VIENEN, SE MUESTRA EL RESUMEN DE HOY
        public async Task<IActionResult> Index(DateTime? inicio, DateTime? fin)
        {
            inicio ??= DateTime.Today;
            fin ??= DateTime.Today;

            if (inicio > fin)
            {
                TempData["Error"] = "Las fechas están al revés. «Desde» debe ser antes que «Hasta».";
                return RedirectToAction(nameof(Index));
            }

            // DESPUES DEL 31/12/9999 NO EXISTE OTRO DIA QUE SUMAR
            if (fin.Value.Year > 2100)
            {
                TempData["Error"] = "Revisa la fecha de «Hasta».";
                return RedirectToAction(nameof(Index));
            }

            // SE SUMA UN DIA PORQUE EL SERVICIO NO INCLUYE EL FIN, Y EL ULTIMO DIA SI DEBE CONTAR
            var resumen = await _resumenService.ObtenerResumen(inicio.Value, fin.Value.AddDays(1));

            // SE GUARDAN LAS FECHAS ELEGIDAS, SIN EL DIA EXTRA, PARA MOSTRARLAS EN EL FORMULARIO
            resumen.Inicio = inicio.Value;
            resumen.Fin = fin.Value;

            return View(resumen);
        }
    }
}
