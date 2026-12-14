using System.ComponentModel.DataAnnotations;

namespace BarberiaMVC.Models
{
    public class Venta
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public DateTime Fecha { get; set; }
        public decimal MontoOriginal { get; set; }
        public decimal MontoCobrado { get; set; }
        public bool EsServicio { get; set; }
    }
}
