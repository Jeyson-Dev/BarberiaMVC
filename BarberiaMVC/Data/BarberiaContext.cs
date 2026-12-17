using BarberiaMVC.Models;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace BarberiaMVC.Data
{
    public class BarberiaContext : DbContext
    {
        public BarberiaContext(DbContextOptions options) : base(options) { }

        public DbSet<Venta> Ventas { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Gasto> Gastos { get; set; }
        public DbSet<Servicio> Servicios { get; set; }
        public DbSet<Cuenta> Cuentas { get; set; }
        public DbSet<Consumo> Consumos { get; set; }

    }
}
