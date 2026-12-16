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

    }
}
