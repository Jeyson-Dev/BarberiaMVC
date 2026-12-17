using BarberiaMVC.Data;
using BarberiaMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberiaMVC.Services
{
    public class VentaService
    {
        private readonly BarberiaContext _context;

        public VentaService(BarberiaContext context)
        {
            _context = context;
        }

        // DEVUELVE LA VENTA ANOTADA, O NULL SI NO SE PUDO
        public async Task<Venta?> RegistrarVentaServicio(int servicioId, decimal? montoCobrado)
        {
            // NO SE PERMITE COBRAR UN MONTO NEGATIVO. EL 0 SI, POR SI SE REGALA
            // NUEVO: TAMPOCO MAS DE 99999 NI CON DECIMALES. % 1 ES LO QUE SOBRA DESPUES DEL PUNTO
            // SE USA > 0 Y NO != 0 PORQUE CON NULL (PRECIO NORMAL) != DA TRUE Y RECHAZARIA LA VENTA
            if (montoCobrado < 0 || montoCobrado > 99999 || montoCobrado % 1 > 0)
                return null;

            var servicioExistente = await _context.Servicios.FindAsync(servicioId);
            if (servicioExistente is null)
                return null;

            // ??= SIGNIFICA: SI ES NULL, USA ESTE VALOR. ASI SE COBRA EL PRECIO NORMAL
            montoCobrado ??= servicioExistente.Monto;

            // COMO SI EXISTE, CREAMOS LA NUEVA VENTA
            var nuevaVenta = new Venta
            {
                Nombre = servicioExistente.Nombre,
                Fecha = DateTime.Now,
                MontoOriginal = servicioExistente.Monto,
                MontoCobrado = montoCobrado.Value,
                EsServicio = true
            };

            _context.Ventas.Add(nuevaVenta);
            await _context.SaveChangesAsync();

            return nuevaVenta;
        }

        // DEVUELVE LA VENTA ANOTADA, O NULL SI NO SE PUDO
        public async Task<Venta?> RegistrarVentaProducto(int productoId, decimal? montoCobrado)
        {
            // NO SE PERMITE COBRAR UN MONTO NEGATIVO. EL 0 SI, POR SI SE REGALA
            // NUEVO: TAMPOCO MAS DE 99999 NI CON DECIMALES. % 1 ES LO QUE SOBRA DESPUES DEL PUNTO
            // SE USA > 0 Y NO != 0 PORQUE CON NULL (PRECIO NORMAL) != DA TRUE Y RECHAZARIA LA VENTA
            if (montoCobrado < 0 || montoCobrado > 99999 || montoCobrado % 1 > 0)
                return null;

            var productoExistente = await _context.Productos.FindAsync(productoId);
            if (productoExistente is null)
                return null;

            // ??= SIGNIFICA: SI ES NULL, USA ESTE VALOR. ASI SE COBRA EL PRECIO NORMAL
            montoCobrado ??= productoExistente.Monto;

            // COMO SI EXISTE, CREAMOS LA NUEVA VENTA
            var nuevaVenta = new Venta
            {   
                Nombre = productoExistente.Nombre,
                Fecha = DateTime.Now,
                MontoOriginal = productoExistente.Monto,
                MontoCobrado = montoCobrado.Value,
                EsServicio = false
            };

            _context.Ventas.Add(nuevaVenta);
            await _context.SaveChangesAsync();

            return nuevaVenta;
        }

        public async Task<List<Venta>> ListarVentasHoy()
        {
            var fechaInicio = DateTime.Today;
            var fechaFin = DateTime.Today.AddDays(1);

            return await _context.Ventas
                .Where(v => v.Fecha >= fechaInicio && v.Fecha < fechaFin)
                .OrderByDescending(v => v.Fecha) // NUEVO: LA VENTA MAS RECIENTE SALE ARRIBA
                .ToListAsync();
        }

        public async Task<decimal> ObtenerTotalVentasHoy()
        {
            var fechaInicio = DateTime.Today;
            var fechaFin = DateTime.Today.AddDays(1);
            return await _context.Ventas
                .Where(v => v.Fecha >= fechaInicio && v.Fecha < fechaFin)
                .SumAsync(v => v.MontoCobrado);
        }

        public async Task<bool> EliminarVenta(int ventaId)
        {
            var venta = await _context.Ventas.FindAsync(ventaId);
            if (venta is null)
                return false;

            _context.Ventas.Remove(venta);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
