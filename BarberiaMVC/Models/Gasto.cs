using System.ComponentModel.DataAnnotations;

namespace BarberiaMVC.Models
{
    public class Gasto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [MaxLength(250, ErrorMessage = "El nombre no puede exceder los 250 caracteres")]
        public string Nombre { get; set; }
        public DateTime Fecha { get; set; }

        public string? Descripcion { get; set; }

        public decimal Monto { get; set; }
    }
}
