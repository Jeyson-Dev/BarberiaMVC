using BarberiaMVC.Models;

namespace BarberiaMVC.ViewModels
{
    // NUEVO: UNA CATEGORIA DE "MAS PRODUCTOS" CON SUS PRODUCTOS. POR EJEMPLO: Bebidas, [Agua, Refresco]
    public class CategoriaProductos
    {
        public string Nombre { get; set; } = string.Empty;
        public List<Producto> Productos { get; set; } = new List<Producto>();
    }
}
