using Microsoft.Win32;
using System.Security.Cryptography;
using System.Text;

namespace BarberiaMVC.Escritorio
{
    // CADA LAPTOP TIENE UN CODIGO PROPIO. EL VENDEDOR LO FIRMA CON SU LLAVE SECRETA (VER GeneradorClaves)
    // Y LA APP SOLO PUEDE COMPROBAR LA FIRMA: AQUI ESTA LA LLAVE PUBLICA, QUE NO SIRVE PARA HACER CLAVES.
    // LA CLAVE SE PIDE UNA VEZ Y SE GUARDA EN LA CARPETA DE DATOS. SI EL .exe SE COPIA A OTRA LAPTOP,
    // ALLI EL CODIGO ES OTRO Y LA CLAVE NO SIRVE
    public class Activacion
    {
        private const string LlavePublica = "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEmPPzKuuSEnBOD41egeIOsFCOFJL7O0ceoHxvGDKj2ooKbUYfwSuBRrHlDcEVAVGPvbjJpH91YqrQhD9DeRHzfQ==";

        private readonly string _archivo;

        public string Codigo { get; }
        public bool Activa { get; private set; }

        public Activacion(CarpetaDatos carpeta)
        {
            _archivo = Path.Combine(carpeta.Raiz, "activacion.txt");
            Codigo = CodigoDeEstaLaptop();

#if DEBUG
            Activa = true; // AL PROGRAMAR NO SE PIDE. EL .exe PUBLICADO (Release) SIEMPRE LA PIDE
#else
            Activa = File.Exists(_archivo) && EsValida(File.ReadAllText(_archivo));
#endif
        }

        public bool Activar(string? clave)
        {
            clave = Limpiar(clave);
            if (!EsValida(clave))
                return false;

            File.WriteAllText(_archivo, clave);
            Activa = true;
            return true;
        }

        private bool EsValida(string clave)
        {
            try
            {
                var firma = Convert.FromBase64String(ABase64(Limpiar(clave)));
                using var llave = ECDsa.Create();
                llave.ImportSubjectPublicKeyInfo(Convert.FromBase64String(LlavePublica), out _);
                var mensaje = Encoding.UTF8.GetBytes("MiBarberia:" + Codigo.Replace("-", ""));
                return llave.VerifyData(mensaje, firma, HashAlgorithmName.SHA256);
            }
            catch (FormatException)
            {
                return false; // LO QUE ESCRIBIERON NI SIQUIERA TIENE FORMA DE CLAVE
            }
        }

        // WINDOWS LE PONE A CADA INSTALACION UN NUMERO UNICO (MachineGuid). SE RESUME EN 10 LETRAS Y NUMEROS
        // FACILES DE LEER: SIN 0/O NI 1/I, PARA QUE NO SE CONFUNDAN AL DICTARLO
        private static string CodigoDeEstaLaptop()
        {
            using var raiz = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
            using var cripto = raiz.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography");
            var guid = cripto?.GetValue("MachineGuid") as string
                ?? throw new InvalidOperationException("No se pudo leer el número de esta computadora.");

            const string letras = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var resumen = SHA256.HashData(Encoding.UTF8.GetBytes("MiBarberia:" + guid.ToLowerInvariant()));
            var codigo = new string(resumen.Take(10).Select(b => letras[b % letras.Length]).ToArray());
            return codigo[..5] + "-" + codigo[5..];
        }

        // AL PEGAR DESDE WHATSAPP A VECES SE CUELAN ESPACIOS O SALTOS DE LINEA
        private static string Limpiar(string? clave) =>
            new string((clave ?? "").Where(c => !char.IsWhiteSpace(c)).ToArray());

        // LA CLAVE USA - Y _ EN VEZ DE + Y / PARA QUE WHATSAPP NO LA CORTE COMO SI FUERA UN ENLACE
        private static string ABase64(string clave)
        {
            var texto = clave.Replace('-', '+').Replace('_', '/');
            return texto.PadRight(texto.Length + (4 - texto.Length % 4) % 4, '=');
        }
    }
}
