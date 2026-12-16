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

    }
}
