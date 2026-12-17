using BarberiaMVC.Models;

namespace BarberiaMVC.ViewModels
{
    public class DetalleCuentaViewModel
    {
        public Cuenta Cuenta { get; set; } = new Cuenta();
        public List<Servicio> Servicios { get; set; } = new List<Servicio>();
        public List<Producto> Productos { get; set; } = new List<Producto>();
        public List<Producto> OtrosProductos { get; set; } = new List<Producto>();
    }
}
