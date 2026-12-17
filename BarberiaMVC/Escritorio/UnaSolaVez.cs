using System.Diagnostics;
using System.Runtime.InteropServices;

namespace BarberiaMVC.Escritorio
{
    // SI LA APP YA ESTA ABIERTA Y LE DAN DOBLE CLIC OTRA VEZ, SE MUESTRA LA QUE YA ESTABA
    public static partial class UnaSolaVez
    {
        private const int Maximizar = 3;

        [LibraryImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static partial bool ShowWindow(IntPtr ventana, int modo);

        [LibraryImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static partial bool SetForegroundWindow(IntPtr ventana);

        public static void MostrarLaAbierta()
        {
            using var yo = Process.GetCurrentProcess();

            foreach (var otra in Process.GetProcessesByName(yo.ProcessName))
            {
                if (otra.Id == yo.Id || otra.MainWindowHandle == IntPtr.Zero)
                    continue;

                ShowWindow(otra.MainWindowHandle, Maximizar);
                SetForegroundWindow(otra.MainWindowHandle);
            }
        }
    }
}
