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
    }
}
