namespace BarberiaMVC.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string? Imagen { get; set; }
        public string? Descripcion { get; set; }
        public decimal Monto { get; set; }
    }
}
