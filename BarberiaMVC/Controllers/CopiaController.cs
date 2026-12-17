using BarberiaMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace BarberiaMVC.Controllers
{
    public class CopiaController : Controller
    {
        private readonly CopiaService _copiaService;

        public CopiaController(CopiaService copiaService)
        {
            _copiaService = copiaService;
        }

        // ES GET PORQUE NO CAMBIA NADA, SOLO DESCARGA
        public async Task<IActionResult> Descargar()
        {
            var copia = await _copiaService.CrearCopia();
            return File(copia, "application/zip", $"Copia Mi barberia {DateTime.Today:yyyy-MM-dd}.zip");
        }
    }
}
