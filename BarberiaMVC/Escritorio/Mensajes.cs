using System.Windows.Forms;

namespace BarberiaMVC.Escritorio
{
    // MENSAJES DE WINDOWS, PARA CUANDO NO SE PUEDE USAR UNA VISTA
    public static class Mensajes
    {
        public static void Error(string texto) =>
            MessageBox.Show(texto, VentanaApp.Titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static void Aviso(string texto) =>
            MessageBox.Show(texto, VentanaApp.Titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
