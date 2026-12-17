using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System.Windows.Forms;

namespace BarberiaMVC.Escritorio
{
    // LA VENTANA DE WINDOWS. POR DENTRO TIENE UN NAVEGADOR (WEBVIEW2) QUE MUESTRA LAS VISTAS DE SIEMPRE
    public class VentanaApp : Form
    {
        public const string Titulo = "Mi barbería";

        private readonly WebView2 _navegador = new() { Dock = DockStyle.Fill };
        private readonly string _direccion;
        private readonly string _carpeta;
        private CoreWebView2DownloadOperation? _descarga;

        public VentanaApp(string direccion, string carpeta)
        {
            _direccion = direccion;
            _carpeta = carpeta;

            Text = Titulo;
            Icon = System.Drawing.Icon.ExtractAssociatedIcon(Environment.ProcessPath!);
            MinimumSize = new System.Drawing.Size(900, 600);
            WindowState = FormWindowState.Maximized;
            Controls.Add(_navegador);
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            try
            {
                // EL IDIOMA HACE QUE LAS FECHAS Y "Elegir archivo" SALGAN EN ESPAÑOL
                var opciones = new CoreWebView2EnvironmentOptions { Language = "es-DO" };
                var entorno = await CoreWebView2Environment.CreateAsync(null, _carpeta, opciones);
                await _navegador.EnsureCoreWebView2Async(entorno);

                // SE QUITA LO QUE ES DE NAVEGADOR Y PODRIA CONFUNDIR
                var ajustes = _navegador.CoreWebView2.Settings;
                ajustes.AreDefaultContextMenusEnabled = false;
                ajustes.AreDevToolsEnabled = false;
                ajustes.IsStatusBarEnabled = false;

                _navegador.CoreWebView2.DownloadStarting += AlDescargar;
                _navegador.CoreWebView2.Navigate(_direccion);
            }
            catch (WebView2RuntimeNotFoundException)
            {
                Mensajes.Error("A esta computadora le falta un componente de Windows: «WebView2 Runtime» de Microsoft.\n\nInstálalo y vuelve a abrir la app.");
                Close();
            }
            catch (Exception error)
            {
                Mensajes.Error($"No se pudo abrir la ventana. Cierra la app y ábrela otra vez.\n\n{error.Message}");
                Close();
            }
        }

        // LA UNICA DESCARGA DE LA APP ES LA COPIA DE SEGURIDAD. SE PREGUNTA DONDE GUARDARLA
        private void AlDescargar(object? origen, CoreWebView2DownloadStartingEventArgs e)
        {
            e.Handled = true; // NO MUESTRA LA VENTANITA DE DESCARGAS DEL NAVEGADOR
            var espera = e.GetDeferral();

            // BeginInvoke ESPERA A QUE TERMINE ESTE EVENTO: WEBVIEW2 NO PERMITE ABRIR VENTANAS DENTRO DE EL
            BeginInvoke(() =>
            {
                using (espera)
                using (var ventana = new SaveFileDialog
                {
                    Title = "¿Dónde guardo la copia?",
                    FileName = Path.GetFileName(e.ResultFilePath),
                    Filter = "Copia de Mi barbería|*.zip",
                    InitialDirectory = BuscarUsb() ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
                })
                {
                    if (ventana.ShowDialog(this) != DialogResult.OK)
                    {
                        e.Cancel = true;
                        return;
                    }

                    var destino = ventana.FileName;
                    e.ResultFilePath = destino;

                    _descarga = e.DownloadOperation;
                    _descarga.StateChanged += (_, _) => BeginInvoke(() => AvisarResultado(destino));
                }
            });
        }

        private void AvisarResultado(string destino)
        {
            if (_descarga?.State == CoreWebView2DownloadState.Completed)
                Mensajes.Aviso($"¡Listo! La copia se guardó en:\n\n{destino}");
            else if (_descarga?.State == CoreWebView2DownloadState.Interrupted)
                Mensajes.Error("No se pudo guardar la copia. Revisa que la memoria USB esté bien puesta y tenga espacio.");
        }

        private static string? BuscarUsb() =>
            DriveInfo.GetDrives().FirstOrDefault(d => d.DriveType == DriveType.Removable && d.IsReady)?.Name;
    }
}
