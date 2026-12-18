using BarberiaMVC.Data;
using BarberiaMVC.Models;
using BarberiaMVC.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BarberiaMVC.Services
{
    public class ProductoService
    {
        // CUANTOS PRODUCTOS CABEN EN LA PANTALLA VENDER. PARA CAMBIARLO, SOLO SE TOCA ESTE NUMERO
        public const int MaximoEnPantalla = 6;

        // NUEVO: DONDE VAN LOS PRODUCTOS QUE NO TIENEN CATEGORIA
        public const string SinCategoria = "Otros";

        private readonly BarberiaContext _context;

        public ProductoService(BarberiaContext context)
        {
            _context = context;
        }

        public async Task AgregarProducto(Producto producto)
        {
            producto.Categoria = await LimpiarCategoria(producto.Categoria);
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
            producto.Categoria = await LimpiarCategoria(producto.Categoria);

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

        // NUEVO: LAS CATEGORIAS QUE YA EXISTEN, PARA SUGERIRLAS AL ESCRIBIR EN EL FORMULARIO
        public async Task<List<string>> ListarCategorias()
        {
            return await _context.Productos
                .Where(p => p.Categoria != null)
                .Select(p => p.Categoria!)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        // NUEVO: JUNTA LOS PRODUCTOS POR CATEGORIA, EN ORDEN ALFABETICO Y CON "OTROS" AL FINAL
        public static List<CategoriaProductos> AgruparPorCategoria(IEnumerable<Producto> productos)
        {
            return productos
                .GroupBy(p => p.Categoria ?? SinCategoria)
                .OrderBy(g => g.Key == SinCategoria)
                .ThenBy(g => g.Key)
                .Select(g => new CategoriaProductos
                {
                    Nombre = g.Key,
                    Productos = g.OrderBy(p => p.Nombre).ToList()
                })
                .ToList();
        }

        // NUEVO: "  bebidas " Y "Bebidas" DEBEN SER LA MISMA CATEGORIA, SI NO SALDRIAN DOS VECES.
        // QUITA LOS ESPACIOS DE SOBRA, PONE LA PRIMERA LETRA EN MAYUSCULA Y, SI YA EXISTE UNA
        // ESCRITA IGUAL (SIN IMPORTAR MAYUSCULAS), USA ESA
        private async Task<string?> LimpiarCategoria(string? categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria))
                return null;

            var limpia = string.Join(' ', categoria.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            limpia = char.ToUpper(limpia[0]) + limpia[1..];

            var existentes = await ListarCategorias();
            return existentes.FirstOrDefault(c => string.Equals(c, limpia, StringComparison.OrdinalIgnoreCase)) ?? limpia;
        }

        // TRAE UN SOLO PRODUCTO, O NULL SI NO EXISTE. SIRVE PARA LLENAR EL FORMULARIO DE EDITAR
        public async Task<Producto?> ObtenerProductoId(int id)
        {
            return await _context.Productos.FindAsync(id);
        }
    }
}
