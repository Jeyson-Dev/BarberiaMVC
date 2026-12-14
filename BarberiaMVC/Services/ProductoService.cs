using BarberiaMVC.Data;
using BarberiaMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberiaMVC.Services
{
    public class ProductoService
    {
        private readonly BarberiaContext _context;

        public ProductoService(BarberiaContext context)
        {
            _context = context;
        }

        public async Task AgregarProducto(Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
        }
    }
}
