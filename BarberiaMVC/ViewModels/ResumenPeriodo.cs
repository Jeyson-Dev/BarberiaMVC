namespace BarberiaMVC.ViewModels
{
    public class ResumenPeriodo
    {
        public DateTime Inicio { get; set; }
        public DateTime Fin { get; set; }
        public decimal Ingresos { get; set; }
        public decimal Gastos { get; set; }

        // SE CALCULA SOLA CADA VEZ QUE SE LEE, POR ESO NO TIENE SET
        public decimal Ganancia => Ingresos - Gastos;
    }
}
