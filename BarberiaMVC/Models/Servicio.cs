using System.ComponentModel.DataAnnotations;

namespace BarberiaMVC.Models
{
    public class Servicio
    {
        
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [MaxLength(250, ErrorMessage = "El nombre no puede exceder los 250 caracteres")]
        public string Nombre { get; set; }
        public decimal Monto { get; set; }
        public string? Descripcion { get; set; }
    }
}
