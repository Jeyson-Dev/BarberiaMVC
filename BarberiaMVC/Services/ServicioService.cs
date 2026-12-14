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

        public async Task<bool> ActualizarServicio(Servicio servicio)
        {
            var servicioExistente = await _context.Servicios.FindAsync(servicio.Id);
            if (servicioExistente is null)
                return false;

            _context.Entry(servicioExistente).CurrentValues.SetValues(servicio);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> EliminarServicio(int id)
        {
            var servicio = await _context.Servicios.FindAsync(id);
            if (servicio is null)
                return false;

            _context.Servicios.Remove(servicio);
            await _context.SaveChangesAsync();
            return true;
        }

        // SI NO HAY SERVICIOS DEVUELVE UNA LISTA VACIA: ESO NO ES UN ERROR, LA VISTA DECIDE QUE MOSTRAR
        public async Task<List<Servicio>> ListarServicios()
        {
            return await _context.Servicios.ToListAsync();
        }

        // EL ? INDICA QUE PUEDE DEVOLVER NULL SI EL SERVICIO NO EXISTE. EL CONTROLLER DEBE REVISARLO
        public async Task<Servicio?> ObtenerServicioId(int id)
        {
            return await _context.Servicios.FindAsync(id);
        }
    }
}
