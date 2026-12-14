using BarberiaMVC.Models;
using BarberiaMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace BarberiaMVC.Controllers
{
    public class ServicioController : Controller
    {
        private readonly ServicioService _servicioService;

        public ServicioController(ServicioService servicioService)
        {
            _servicioService = servicioService;
        }

        public async Task<IActionResult> Index()
        {
            var servicios = await _servicioService.ListarServicios();
            return View(servicios);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Servicio servicio)
        {
            if (!ModelState.IsValid)
                return View(servicio);

            await _servicioService.AgregarServicio(servicio);
            return RedirectToAction(nameof(Index));
        }
    }
}
