using System.ComponentModel.DataAnnotations;

namespace BarberiaMVC.Models
{
    public class Gasto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Escribe en qué gastaste")]
        [MaxLength(250, ErrorMessage = "El nombre es muy largo. Escribe uno más corto")]
        public string Nombre { get; set; }
        public DateTime Fecha { get; set; }

        [MaxLength(1000, ErrorMessage = "La descripción es muy larga. Escribe una más corta")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "Escribe cuánto gastaste")]
        [Range(1, 99999, ErrorMessage = "El monto debe ser entre 1 y 99999")]
        // NUEVO: SOLO NUMEROS ENTEROS, PORQUE EN LA BARBERIA NO SE USAN DECIMALES
        [RegularExpression(@"^\d+$", ErrorMessage = "Escribe solo números, sin puntos ni comas")]
        public decimal Monto { get; set; }
    }
}
