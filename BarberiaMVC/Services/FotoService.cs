namespace BarberiaMVC.Services
{
    // NUEVO: GUARDA Y BORRA LAS FOTOS EN wwwroot/img/productos.
    // EN LA BASE DE DATOS SOLO SE GUARDA EL NOMBRE DEL ARCHIVO
    public class FotoService
    {
        private const long TamanoMaximo = 5 * 1024 * 1024; // 5 MB
        private static readonly string[] _extensionesPermitidas = [".jpg", ".jpeg", ".png", ".webp"];

        private readonly string _carpeta;

        // IWebHostEnvironment SABE EN QUE CARPETA DEL DISCO ESTA wwwroot
        public FotoService(IWebHostEnvironment entorno)
        {
            _carpeta = Path.Combine(entorno.WebRootPath, "img", "productos");
        }

        // DEVUELVE EL MENSAJE DE ERROR, O NULL SI LA FOTO SE PUEDE USAR
        public string? Validar(IFormFile foto)
        {
            if (!_extensionesPermitidas.Contains(ObtenerExtension(foto)))
                return "La foto debe ser JPG, PNG o WEBP";

            if (foto.Length > TamanoMaximo)
                return "La foto no puede pesar más de 5 MB";

            if (!EsImagen(foto))
                return "El archivo está dañado o no es una foto";

            return null;
        }

        // DEVUELVE EL NOMBRE CON EL QUE SE GUARDO
        public async Task<string> Guardar(IFormFile foto)
        {
            Directory.CreateDirectory(_carpeta);

            // SE INVENTA UN NOMBRE UNICO: DOS FOTOS LLAMADAS "cera.jpg" NO SE PISAN,
            // Y NADIE PUEDE ELEGIR DONDE SE GUARDA EL ARCHIVO
            var nombre = Guid.NewGuid() + ObtenerExtension(foto);

            using var archivo = new FileStream(Path.Combine(_carpeta, nombre), FileMode.CreateNew);
            await foto.CopyToAsync(archivo);

            return nombre;
        }

        public void Borrar(string? nombre)
        {
            if (string.IsNullOrEmpty(nombre))
                return;

            // GetFileName QUITA CUALQUIER CARPETA, PARA NO BORRAR NADA FUERA DE LA CARPETA DE FOTOS
            File.Delete(Path.Combine(_carpeta, Path.GetFileName(nombre)));
        }

        // CAMBIARLE EL NOMBRE A UN ARCHIVO NO LO CONVIERTE EN FOTO. LAS FOTOS DE VERDAD EMPIEZAN CON UNOS BYTES FIJOS
        private static bool EsImagen(IFormFile foto)
        {
            var inicio = new byte[12];
            using var lectura = foto.OpenReadStream();
            if (lectura.ReadAtLeast(inicio, inicio.Length, throwOnEndOfStream: false) < inicio.Length)
                return false;

            var esJpg = inicio.AsSpan().StartsWith(new byte[] { 0xFF, 0xD8, 0xFF });
            var esPng = inicio.AsSpan().StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47 });
            var esWebp = inicio.AsSpan().StartsWith("RIFF"u8) && inicio.AsSpan(8).SequenceEqual("WEBP"u8);

            return esJpg || esPng || esWebp;
        }

        private static string ObtenerExtension(IFormFile foto) => Path.GetExtension(foto.FileName).ToLowerInvariant();
    }
}
