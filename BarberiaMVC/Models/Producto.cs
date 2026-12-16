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

        [MaxLength(1000, ErrorMessage = "La descripción no puede exceder los 1000 caracteres")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El monto es requerido")]
        [Range(1, 99999, ErrorMessage = "El monto debe ser un valor positivo")]
        // NUEVO: SOLO NUMEROS ENTEROS, PORQUE EN LA BARBERIA NO SE USAN DECIMALES
        [RegularExpression(@"^\d+$", ErrorMessage = "El monto no lleva decimales")]
        public decimal Monto { get; set; }
        public bool EnPantallaPrincipal { get; set; }
    }
}
