using System.ComponentModel.DataAnnotations;

namespace BarberiaMVC.Models
{
    public class Producto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Escribe el nombre")]
        [MaxLength(250, ErrorMessage = "El nombre es muy largo. Escribe uno más corto")]
        public string Nombre { get; set; }
        public string? Imagen { get; set; }

        [MaxLength(1000, ErrorMessage = "La descripción es muy larga. Escribe una más corta")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "Escribe el precio")]
        [Range(1, 99999, ErrorMessage = "El precio debe ser entre 1 y 99999")]
        // NUEVO: SOLO NUMEROS ENTEROS, PORQUE EN LA BARBERIA NO SE USAN DECIMALES
        [RegularExpression(@"^\d+$", ErrorMessage = "Escribe solo números, sin puntos ni comas")]
        public decimal Monto { get; set; }
        public bool EnPantallaPrincipal { get; set; }

        // NUEVO: AGRUPA LOS PRODUCTOS EN "MAS PRODUCTOS" (BEBIDAS, CABELLO...). SIN CATEGORIA SALE EN "OTROS"
        [MaxLength(60, ErrorMessage = "La categoría es muy larga. Escribe una más corta")]
        public string? Categoria { get; set; }
    }
}
