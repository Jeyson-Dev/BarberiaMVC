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
        public List<Producto> OtrosProductos { get; set; } = new List<Producto>();
    }
}
