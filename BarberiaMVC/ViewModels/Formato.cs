namespace BarberiaMVC.ViewModels
{
    public static class Formato
    {
        // PESOS DOMINICANOS SIN DECIMALES: RD$1,500. SE USA EN LAS VISTAS COMO venta.MontoCobrado.EnPesos()
        public static string EnPesos(this decimal monto) => monto.ToString("'RD$'#,0");
    }
}
