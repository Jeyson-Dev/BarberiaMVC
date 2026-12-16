namespace BarberiaMVC.ViewModels
{
    public class ResumenPeriodo
    {
        public DateTime Inicio { get; set; }
        public DateTime Fin { get; set; }
        public decimal Ingresos { get; set; }
        public decimal Gastos { get; set; }

        // NUEVO: LO QUE PAGARON POR ENCIMA DEL PRECIO, Y CUANTO SE VENDIO DE CADA COSA
        public decimal Propinas { get; set; }
        public List<CantidadVendida> Vendidos { get; set; } = new List<CantidadVendida>();

        // SE CALCULA SOLA CADA VEZ QUE SE LEE, POR ESO NO TIENE SET
        public decimal Ganancia => Ingresos - Gastos;
    }
}
