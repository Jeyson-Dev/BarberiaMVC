using BarberiaMVC.Data;
using BarberiaMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberiaMVC.Services
{
    public class ProductoService
    {
        // CUANTOS PRODUCTOS CABEN EN LA PANTALLA VENDER. PARA CAMBIARLO, SOLO SE TOCA ESTE NUMERO
        public const int MaximoEnPantalla = 6;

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

        public async Task<bool> ActualizarProducto(Producto producto)
        {
            var productoExistente = await _context.Productos.FindAsync(producto.Id);
            if (productoExistente is null)
                return false;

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

        // NUEVO: DICE SI CABE OTRO PRODUCTO EN LA PANTALLA PRINCIPAL. EL MAXIMO ES MaximoEnPantalla.
        // NO SE CUENTA EL PRODUCTO QUE SE ESTA EDITANDO: SI YA ES UNO DE ELLOS, SE PUEDE GUARDAR.
        // AL CREAR, EL Id ES 0 Y NO COINCIDE CON NINGUNO
        public async Task<bool> HayEspacioEnPantallaPrincipal(int productoId)
        {
            var ocupados = await _context.Productos
                .CountAsync(p => p.EnPantallaPrincipal && p.Id != productoId);

            return ocupados < MaximoEnPantalla;
        }

        // TRAE UN SOLO PRODUCTO, O NULL SI NO EXISTE. SIRVE PARA LLENAR EL FORMULARIO DE EDITAR
        public async Task<Producto?> ObtenerProductoId(int id)
        {
            return await _context.Productos.FindAsync(id);
        }
    }
}
