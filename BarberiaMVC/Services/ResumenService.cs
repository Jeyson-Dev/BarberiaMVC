using BarberiaMVC.Data;
using BarberiaMVC.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BarberiaMVC.Services
{
    public class ResumenService
    {
        private readonly BarberiaContext _context;
        public ResumenService(BarberiaContext context)
        {
            _context = context;
        }

        // SUMA LAS VENTAS Y LOS GASTOS ENTRE DOS FECHAS. INCLUYE EL INICIO PERO NO EL FIN
        public async Task<ResumenPeriodo> ObtenerResumen(DateTime inicio, DateTime fin)
        {
            var ingresos = await _context.Ventas
                .Where(v => v.Fecha >= inicio && v.Fecha < fin)
                .SumAsync(v => v.MontoCobrado);

            var gastos = await _context.Gastos
                .Where(g => g.Fecha >= inicio && g.Fecha < fin)
                .SumAsync(g => g.Monto);

            return new ResumenPeriodo
            {
                Ingresos = ingresos,
                Gastos = gastos
            };
        }
    }
}
