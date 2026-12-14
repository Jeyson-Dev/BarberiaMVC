namespace BarberiaMVC.Models
{
    public class Catalogo
    {
        public ICollection<Servicio> Servicios { get; set; }
        public ICollection<Producto> Productos { get; set; }
    }
}
