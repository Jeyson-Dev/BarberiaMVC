using BarberiaMVC.Data;
using BarberiaMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberiaMVC.Services
{
    public class ServicioService
    {
        private readonly BarberiaContext _context;

        public ServicioService(BarberiaContext context)
        {
            _context = context;
        }

        public async Task AgregarServicio(Servicio servicio)
        {
            _context.Servicios.Add(servicio);
            await _context.SaveChangesAsync();
        }
    }
}
