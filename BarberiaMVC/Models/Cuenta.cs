using System.ComponentModel.DataAnnotations;

namespace BarberiaMVC.Models
{
    // LO QUE UN CLIENTE VA CONSUMIENDO Y PAGA AL FINAL
    public class Cuenta
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Escribe el nombre del cliente")]
        [MaxLength(100, ErrorMessage = "El nombre es muy largo. Escribe uno más corto")]
        public string Cliente { get; set; } = string.Empty;
        public DateTime FechaApertura { get; set; }

        // NULL SIGNIFICA QUE SIGUE ABIERTA.
        // ConcurrencyCheck HACE QUE, SI DOS PESTAÑAS LA COBRAN A LA VEZ, SOLO LA PRIMERA PUEDA GUARDAR
        [ConcurrencyCheck]
        public DateTime? FechaCierre { get; set; }

        // UNA CUENTA TIENE MUCHOS CONSUMOS
        public List<Consumo> Consumos { get; set; } = new List<Consumo>();

        // SE CALCULA SOLO CADA VEZ QUE SE LEE. NECESITA QUE LOS CONSUMOS SE HAYAN TRAIDO CON Include
        public decimal Total => Consumos.Sum(c => c.Monto);
    }
}
