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

            // EL Id LO PONE LA BASE DE DATOS. SI LLEGA UNO EN EL FORMULARIO, SE IGNORA
            servicio.Id = 0;

            await _servicioService.AgregarServicio(servicio);
            TempData["Exito"] = "¡Listo! Servicio agregado";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Editar(int id)
        {
            var servicio = await _servicioService.ObtenerServicioId(id);
            if (servicio == null)
                return NotFound();

            return View(servicio);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Servicio servicio)
        {
            if (!ModelState.IsValid)
                return View(servicio);

            var editado = await _servicioService.ActualizarServicio(servicio);
            if(!editado)
                return NotFound();

            TempData["Exito"] = "¡Listo! Cambios guardados";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _servicioService.EliminarServicio(id);
            if (!eliminado)
                return NotFound();

            TempData["Exito"] = "Listo, se eliminó el servicio";
            return RedirectToAction(nameof(Index));
        }
    }
}
