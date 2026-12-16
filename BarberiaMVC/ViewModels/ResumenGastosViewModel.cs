using BarberiaMVC.Models;
using System.Reflection.Metadata.Ecma335;

namespace BarberiaMVC.ViewModels
{
    public class ResumenGastosViewModel
    {
        public decimal TotalGastosMes { get; set; }
        public List<Gasto> ListaGastosMes { get; set; } = new List<Gasto>();
    }
}
