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

        public async Task<bool> ActualizarProducto(int id, Producto producto)
        {
            var productoExistente = await _context.Productos.FindAsync(id);
            if (productoExistente is null)
                return false;

            producto.Id = id;

            // SI NO LLEGO UNA IMAGEN NUEVA CONSERVAMOS LA ANTERIOR, PORQUE SETVALUES TAMBIEN COPIA LOS NULL
            producto.Imagen ??= productoExistente.Imagen;

            _context.Entry(productoExistente).CurrentValues.SetValues(producto);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> EliminarProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto is null)
                return false;

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            return true;
        }

        // TRAE TODOS LOS PRODUCTOS. SI NO HAY NINGUNO DEVUELVE UNA LISTA VACIA
        public async Task<List<Producto>> ListarProductos()
        {
            return await _context.Productos.ToListAsync();
        }

        // TRAE UN SOLO PRODUCTO, O NULL SI NO EXISTE. SIRVE PARA LLENAR EL FORMULARIO DE EDITAR
        public async Task<Producto?> ObtenerProductoId(int id)
        {
            return await _context.Productos.FindAsync(id);
        }
    }
}
