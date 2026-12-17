namespace BarberiaMVC.Escritorio
{
    // DICE DONDE SE GUARDA TODO LO DEL BARBERO: C:\Users\(usuario)\AppData\Local\MiBarberia
    // ESTA FUERA DEL .exe A PROPOSITO: AL CAMBIAR EL .exe POR UNA VERSION NUEVA, LOS DATOS NO SE TOCAN
    public class CarpetaDatos
    {
        public string Raiz { get; }
        public string BaseDatos => Path.Combine(Raiz, "barberia.db");
        public string Fotos => Path.Combine(Raiz, "fotos");
        public string Ventana => Path.Combine(Raiz, "ventana"); // LO QUE GUARDA WEBVIEW2
        public string Conexion => $"Data Source={BaseDatos}";

        public CarpetaDatos(string raiz)
        {
            Raiz = raiz;
            Directory.CreateDirectory(Fotos); // CREA TAMBIEN LA CARPETA DE ARRIBA. SI YA EXISTE, NO HACE NADA
        }

        // AL PROGRAMAR SE USA OTRA CARPETA, PARA QUE LAS PRUEBAS NO SE MEZCLEN CON LOS DATOS REALES
        public static CarpetaDatos Crear(IConfiguration configuracion, bool programando)
        {
            var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var nombre = programando ? "MiBarberiaPruebas" : "MiBarberia";

            return new CarpetaDatos(configuracion["CarpetaDatos"] ?? Path.Combine(local, nombre));
        }
    }
}
