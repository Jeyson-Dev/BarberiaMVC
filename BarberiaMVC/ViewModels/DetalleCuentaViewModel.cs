using BarberiaMVC.Models;

namespace BarberiaMVC.ViewModels
{
    public class DetalleCuentaViewModel
    {
        public Cuenta Cuenta { get; set; } = new Cuenta();
        public List<Servicio> Servicios { get; set; } = new List<Servicio>();
        public List<Producto> Productos { get; set; } = new List<Producto>();
        // NUEVO: LOS PRODUCTOS QUE NO CABEN EN LA PANTALLA, YA AGRUPADOS POR CATEGORIA
        public List<CategoriaProductos> MasProductos { get; set; } = new List<CategoriaProductos>();
    }
}
