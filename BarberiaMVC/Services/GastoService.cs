using BarberiaMVC.Data;
using BarberiaMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberiaMVC.Services
{
    public class GastoService
    {
        private readonly BarberiaContext _context;

        public GastoService(BarberiaContext context)
        {
            _context = context;
        }

        public async Task AgregarGasto(Gasto gasto)
        {
            _context.Gastos.Add(gasto);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> EliminarGasto(int id)
        {
            var gasto = await _context.Gastos.FindAsync(id);
            if (gasto is null)
                return false;

            _context.Gastos.Remove(gasto);
            await _context.SaveChangesAsync();
            return true;
        }

        // TRAE TODOS LOS GASTOS. SI NO HAY NINGUNO DEVUELVE UNA LISTA VACIA
        public async Task<List<Gasto>> ListarGastosMes()
        {
            var hoy = DateTime.Today;
            var fechaInicio = new DateTime(hoy.Year, hoy.Month, 1);
            var fechaFin = fechaInicio.AddMonths(1);

            return await _context.Gastos
                .Where(g => g.Fecha >= fechaInicio && g.Fecha < fechaFin)
                .OrderByDescending(g => g.Fecha)
                .ToListAsync();
        }

        // CALCULA EL TOTAL DE GASTOS DEL MES
        public async Task<decimal> CalcularTotalGastosMes()
        {
            var hoy = DateTime.Today;
            var fechaInicio = new DateTime(hoy.Year, hoy.Month, 1);
            var fechaFin = fechaInicio.AddMonths(1);

            return await _context.Gastos
                .Where(g => g.Fecha >= fechaInicio && g.Fecha < fechaFin)
                .SumAsync(g => g.Monto);
        }

    }
}
