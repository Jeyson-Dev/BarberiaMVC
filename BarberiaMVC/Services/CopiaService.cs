using BarberiaMVC.Data;
using BarberiaMVC.Escritorio;
using Microsoft.EntityFrameworkCore;
using System.IO.Compression;

namespace BarberiaMVC.Services
{
    // HACE LA COPIA DE SEGURIDAD: UN .zip CON LA BASE DE DATOS Y LAS FOTOS
    public class CopiaService
    {
        private readonly BarberiaContext _context;
        private readonly CarpetaDatos _carpeta;

        public CopiaService(BarberiaContext context, CarpetaDatos carpeta)
        {
            _context = context;
            _carpeta = carpeta;
        }

        // DEVUELVE EL ARCHIVO ABIERTO. DeleteOnClose LO BORRA SOLO CUANDO SE TERMINA DE ENVIAR
        public async Task<Stream> CrearCopia()
        {
            var temporal = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            var baseTemporal = temporal + ".db";
            var zipTemporal = temporal + ".zip";

            try
            {
                await CopiarBaseDatos(baseTemporal);

                using var zip = ZipFile.Open(zipTemporal, ZipArchiveMode.Create);
                zip.CreateEntryFromFile(baseTemporal, "barberia.db");

                foreach (var foto in Directory.GetFiles(_carpeta.Fotos))
                    zip.CreateEntryFromFile(foto, "fotos/" + Path.GetFileName(foto));
            }
            finally
            {
                File.Delete(baseTemporal);
            }

            return new FileStream(zipTemporal, FileMode.Open, FileAccess.Read, FileShare.None, 81920,
                FileOptions.DeleteOnClose | FileOptions.Asynchronous);
        }

        // CREA LAS TABLAS LA PRIMERA VEZ Y LAS ACTUALIZA SI LA VERSION NUEVA TRAE CAMBIOS.
        // ANTES DE CAMBIAR UNA BASE QUE YA TIENE DATOS, GUARDA UNA COPIA AL LADO
        public async Task PrepararBaseDatos()
        {
            var aplicadas = await _context.Database.GetAppliedMigrationsAsync();
            var pendientes = await _context.Database.GetPendingMigrationsAsync();

            if (aplicadas.Any() && pendientes.Any())
                await CopiarBaseDatos(Path.Combine(_carpeta.Raiz, $"antes-de-actualizar-{DateTime.Now:yyyy-MM-dd-HHmmss}.db"));

            await _context.Database.MigrateAsync();
        }

        // VACUUM INTO ES LA FORMA SEGURA DE COPIAR EN SQLITE. COPIAR EL ARCHIVO CON LA APP ABIERTA
        // PUEDE PERDER LAS ULTIMAS VENTAS, PORQUE SQLITE LAS GUARDA UN RATO EN OTRO ARCHIVO (-wal)
        private Task CopiarBaseDatos(string destino) =>
            _context.Database.ExecuteSqlAsync($"VACUUM INTO {destino}");
    }
}
