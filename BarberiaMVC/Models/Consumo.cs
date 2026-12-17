using System.ComponentModel.DataAnnotations;

namespace BarberiaMVC.Models
{
    // UNA COSA ANOTADA EN UNA CUENTA. TRES CERVEZAS SON TRES CONSUMOS, CADA UNO CON SU HORA
    public class Consumo
    {
        public int Id { get; set; }

        // A QUE CUENTA PERTENECE. POR EL NOMBRE, ENTITY FRAMEWORK SABE QUE ES LA LLAVE FORANEA
        public int CuentaId { get; set; }

        // SE COPIAN DEL PRODUCTO: SI MAÑANA CAMBIA EL PRECIO, ESTA CUENTA NO CAMBIA
        [MaxLength(250)]
        public string Nombre { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
        public bool EsServicio { get; set; }
    }
}
