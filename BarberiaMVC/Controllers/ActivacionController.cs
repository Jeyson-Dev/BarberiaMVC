using BarberiaMVC.Escritorio;
using Microsoft.AspNetCore.Mvc;

namespace BarberiaMVC.Controllers
{
    // SOLO SE VE LA PRIMERA VEZ QUE SE ABRE LA APP EN UNA LAPTOP
    public class ActivacionController : Controller
    {
        private readonly Activacion _activacion;

        public ActivacionController(Activacion activacion)
        {
            _activacion = activacion;
        }

        public IActionResult Index()
        {
            if (_activacion.Activa)
                return RedirectToAction("Index", "Venta");

            return View(model: _activacion.Codigo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(string? clave)
        {
            if (_activacion.Activar(clave))
            {
                TempData["Exito"] = "¡Listo! La app quedó activada en esta laptop. No te la volverá a pedir.";
                return RedirectToAction("Index", "Venta");
            }

            ViewData["Error"] = string.IsNullOrWhiteSpace(clave)
                ? "Pega la clave en el cuadro blanco."
                : "Esa clave no sirve para esta laptop. Revisa que la copiaste completa y que es para el código de arriba.";
            ViewData["Clave"] = clave;
            return View(model: _activacion.Codigo);
        }
    }
}
