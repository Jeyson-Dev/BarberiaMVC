using BarberiaMVC.Models;

namespace BarberiaMVC.ViewModels
{
    public class ResumenVentasViewModel
    {
        public decimal TotalVentas { get; set; }
        public int CantidadServicios { get; set; }
        public List<Venta> Ventas { get; set; } = new List<Venta>();
        public List<Servicio> Servicios { get; set; } = new List<Servicio>();
        public List<Producto> Productos { get; set; } = new List<Producto>();
        // NUEVO: LOS PRODUCTOS QUE NO CABEN EN LA PANTALLA, YA AGRUPADOS POR CATEGORIA
        public List<CategoriaProductos> MasProductos { get; set; } = new List<CategoriaProductos>();
    }
}
