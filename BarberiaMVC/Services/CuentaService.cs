using BarberiaMVC.Data;
using BarberiaMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberiaMVC.Services
{
    public class CuentaService
    {
        private readonly BarberiaContext _context;

        public CuentaService(BarberiaContext context)
        {
            _context = context;
        }

        // BUSCA UNA CUENTA ABIERTA CON ESE NOMBRE, SIN IMPORTAR MAYUSCULAS. SIRVE PARA NO ABRIR DOS AL MISMO CLIENTE
        public async Task<Cuenta?> BuscarAbierta(string cliente)
        {
            var abiertas = await ListarAbiertas();
            return abiertas.FirstOrDefault(c => c.Cliente.Equals(cliente.Trim(), StringComparison.CurrentCultureIgnoreCase));
        }

        // DEVUELVE EL Id DE LA CUENTA NUEVA, PARA PODER ABRIR SU PANTALLA
        public async Task<int> AbrirCuenta(string cliente)
        {
            var cuenta = new Cuenta
            {
                Cliente = cliente.Trim(),
                FechaApertura = DateTime.Now
            };

            _context.Cuentas.Add(cuenta);
            await _context.SaveChangesAsync();

            return cuenta.Id;
        }

        // Include TRAE TAMBIEN LOS CONSUMOS. SIN EL, LA LISTA LLEGARIA VACIA Y EL TOTAL SERIA 0
        public async Task<List<Cuenta>> ListarAbiertas()
        {
            return await _context.Cuentas
                .Include(c => c.Consumos)
                .Where(c => c.FechaCierre == null)
                .OrderByDescending(c => c.FechaApertura)
                .ToListAsync();
        }

        // PARA EL NUMERO DEL MENU
        public async Task<int> ContarAbiertas()
        {
            return await _context.Cuentas.CountAsync(c => c.FechaCierre == null);
        }

        // DEVUELVE NULL SI LA CUENTA NO EXISTE O SI YA SE COBRO
        public async Task<Cuenta?> ObtenerAbierta(int cuentaId)
        {
            return await _context.Cuentas
                .Include(c => c.Consumos)
                .FirstOrDefaultAsync(c => c.Id == cuentaId && c.FechaCierre == null);
        }

        // DEVUELVE LO ANOTADO, O NULL SI NO SE PUDO
        public async Task<Consumo?> AnotarServicio(int cuentaId, int servicioId)
        {
            var servicio = await _context.Servicios.FindAsync(servicioId);
            if (servicio is null)
                return null;

            return await Anotar(cuentaId, servicio.Nombre, servicio.Monto, esServicio: true);
        }

        // DEVUELVE LO ANOTADO, O NULL SI NO SE PUDO
        public async Task<Consumo?> AnotarProducto(int cuentaId, int productoId)
        {
            var producto = await _context.Productos.FindAsync(productoId);
            if (producto is null)
                return null;

            return await Anotar(cuentaId, producto.Nombre, producto.Monto, esServicio: false);
        }

        // LO QUE TIENEN EN COMUN ANOTAR UN SERVICIO Y UN PRODUCTO
        private async Task<Consumo?> Anotar(int cuentaId, string nombre, decimal monto, bool esServicio)
        {
            var cuenta = await ObtenerAbierta(cuentaId);
            if (cuenta is null)
                return null;

            var consumo = new Consumo
            {
                Nombre = nombre,
                Monto = monto,
                Fecha = DateTime.Now,
                EsServicio = esServicio
            };

            cuenta.Consumos.Add(consumo);
            await _context.SaveChangesAsync();

            return consumo;
        }

        public async Task<bool> QuitarConsumo(int cuentaId, int consumoId)
        {
            // SE BUSCA DENTRO DE LA CUENTA ABIERTA: ASI NO SE PUEDE QUITAR NADA DE UNA YA COBRADA
            var cuenta = await ObtenerAbierta(cuentaId);
            var consumo = cuenta?.Consumos.FirstOrDefault(c => c.Id == consumoId);
            if (consumo is null)
                return false;

            _context.Consumos.Remove(consumo);
            await _context.SaveChangesAsync();

            return true;
        }

        // SOLO SE BORRA UNA CUENTA VACIA, PARA NO PERDER LO QUE ALGUIEN DEBE
        public async Task<bool> BorrarVacia(int cuentaId)
        {
            var cuenta = await ObtenerAbierta(cuentaId);
            if (cuenta is null || cuenta.Consumos.Count > 0)
                return false;

            _context.Cuentas.Remove(cuenta);
            await _context.SaveChangesAsync();

            return true;
        }

        // CONVIERTE LOS CONSUMOS EN VENTAS Y CIERRA LA CUENTA.
        // DEVUELVE LA CUENTA COBRADA, O NULL SI NO SE PUDO
        public async Task<Cuenta?> Cobrar(int cuentaId)
        {
            var cuenta = await ObtenerAbierta(cuentaId);
            if (cuenta is null || cuenta.Consumos.Count == 0)
                return null;

            // LA FECHA DE LA VENTA ES LA DEL PAGO: EL DINERO CUENTA EL DIA QUE ENTRA
            var ahora = DateTime.Now;

            _context.Ventas.AddRange(cuenta.Consumos.Select(c => new Venta
            {
                Nombre = c.Nombre,
                Fecha = ahora,
                MontoOriginal = c.Monto,
                MontoCobrado = c.Monto,
                EsServicio = c.EsServicio
            }));
            cuenta.FechaCierre = ahora;

            try
            {
                // UN SOLO SaveChanges: O SE GUARDA TODO (VENTAS Y CIERRE) O NO SE GUARDA NADA
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // OTRA PESTAÑA LA COBRO UN INSTANTE ANTES
                return null;
            }

            return cuenta;
        }
    }
}
