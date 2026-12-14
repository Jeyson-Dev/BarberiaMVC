using System.ComponentModel.DataAnnotations;

namespace BarberiaMVC.Models
{
    public class Producto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [MaxLength(250, ErrorMessage = "El nombre no puede exceder los 250 caracteres")]
        public string Nombre { get; set; }
        public string? Imagen { get; set; }
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El monto es requerido")]
        [Range(1, 99999, ErrorMessage = "El monto debe ser un valor positivo")]
        public decimal Monto { get; set; }
    }
}
