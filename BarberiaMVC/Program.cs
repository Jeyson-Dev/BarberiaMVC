using BarberiaMVC.Data;
using BarberiaMVC.Escritorio;
using BarberiaMVC.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using System.Globalization;
using System.Net;
using System.Net.NetworkInformation;

namespace BarberiaMVC
{
    public class Program
    {
        // SIEMPRE EL MISMO PUERTO: EL BOTON "OCULTAR DINERO" SE RECUERDA POR DIRECCION
        private const int Puerto = 5377;

        // STAThread LO EXIGE WINDOWS PARA PODER ABRIR VENTANAS
        [STAThread]
        public static void Main(string[] args)
        {
            // FECHAS Y NUMEROS SIEMPRE COMO EN REPUBLICA DOMINICANA, AUNQUE WINDOWS ESTE EN OTRO IDIOMA
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("es-DO");

            ApplicationConfiguration.Initialize();

            // EL MUTEX ES COMO UN LETRERO DE "OCUPADO": SOLO UNA APP PUEDE TENERLO A LA VEZ
            using var ocupado = new Mutex(true, "MiBarberia", out var soyLaPrimera);
            if (!soyLaPrimera)
            {
                UnaSolaVez.MostrarLaAbierta();
                return;
            }

            try
            {
                Abrir(args);
            }
            // HostAbortedException NO ES UN ERROR: LA USA "dotnet ef" AL CREAR MIGRACIONES
            catch (Exception error) when (error is not HostAbortedException)
            {
                Mensajes.Error($"No se pudo abrir la app. Llama a quien te la instaló y léele esto:\n\n{error.Message}");
            }
        }

        private static void Abrir(string[] args)
        {
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                Args = args,
                ContentRootPath = AppContext.BaseDirectory
            });

            // 127.0.0.1 ES ESTA MISMA COMPUTADORA: NADIE MAS EN LA RED PUEDE ENTRAR. EL 0 PIDE CUALQUIER PUERTO LIBRE
            var puerto = PuertoLibre(Puerto) ? Puerto : 0;
            builder.WebHost.ConfigureKestrel(opciones => opciones.Listen(IPAddress.Loopback, puerto));

            var carpeta = CarpetaDatos.Crear(builder.Configuration, builder.Environment.IsDevelopment());
            builder.Services.AddSingleton(carpeta);
            builder.Services.AddSingleton<Activacion>(); // SE REVISA UNA SOLA VEZ, AL ABRIR

            // SQLITE GUARDA TODO EN UN SOLO ARCHIVO. NO HAY QUE INSTALAR SQL SERVER
            builder.Services.AddDbContext<BarberiaContext>(options =>
                options.UseSqlite(carpeta.Conexion));

            // REGISTRO DE LOS SERVICIOS: ASI LOS CONTROLLERS PUEDEN RECIBIRLOS EN SU CONSTRUCTOR
            // ADDSCOPED CREA UNO NUEVO POR CADA PETICION, IGUAL QUE EL CONTEXTO
            builder.Services.AddScoped<ProductoService>();
            builder.Services.AddScoped<ServicioService>();
            builder.Services.AddScoped<VentaService>();
            builder.Services.AddScoped<GastoService>();
            builder.Services.AddScoped<ResumenService>();
            builder.Services.AddScoped<FotoService>();
            builder.Services.AddScoped<CopiaService>();
            builder.Services.AddScoped<CuentaService>();

            // NUEVO: PONE EN ESPAÑOL LOS MENSAJES QUE ASP.NET CREA SOLO, COMO "The value '' is invalid"
            builder.Services.AddControllersWithViews(opciones =>
            {
                var mensajes = opciones.ModelBindingMessageProvider;
                mensajes.SetValueMustNotBeNullAccessor(_ => "No dejes este espacio vacío");
                mensajes.SetAttemptedValueIsInvalidAccessor((_, _) => "Lo que escribiste no es válido. Revísalo");
                mensajes.SetValueMustBeANumberAccessor(_ => "Escribe solo números, sin puntos ni comas");
            });

            using var app = builder.Build();

            using (var alcance = app.Services.CreateScope())
                alcance.ServiceProvider.GetRequiredService<CopiaService>().PrepararBaseDatos().GetAwaiter().GetResult();

            if (!app.Environment.IsDevelopment())
                app.UseExceptionHandler("/Home/Error");

            // SI UNA PAGINA NO EXISTE O UN FORMULARIO YA VENCIO, MUESTRA LA PAGINA DE ERROR Y NO UNA EN BLANCO
            app.UseStatusCodePagesWithReExecute("/Home/Error");

            // EL CSS, EL JAVASCRIPT Y BOOTSTRAP VAN DENTRO DEL .exe (VER EmbeddedResource EN EL .csproj)
            app.Environment.WebRootFileProvider = new ManifestEmbeddedFileProvider(typeof(Program).Assembly, "wwwroot");
            app.UseStaticFiles();

            // LAS FOTOS ESTAN EN LA CARPETA DE DATOS, PERO SE PIDEN EN LA MISMA DIRECCION DE SIEMPRE
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(carpeta.Fotos),
                RequestPath = "/img/productos"
            });

            // MIENTRAS NO ESTE ACTIVADA, CUALQUIER PANTALLA LLEVA A "ACTIVAR". VA DESPUES DE LOS ARCHIVOS
            // (CSS, LOGO) PARA QUE ESA PANTALLA SE VEA BIEN
            var activacion = app.Services.GetRequiredService<Activacion>();
            app.Use(async (contexto, siguiente) =>
            {
                var ruta = contexto.Request.Path;
                if (activacion.Activa || ruta.StartsWithSegments("/Activacion") || ruta.StartsWithSegments("/Home/Error"))
                {
                    await siguiente();
                    return;
                }

                contexto.Response.Redirect("/Activacion");
            });

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                // NUEVO: LA APP ABRE EN VENDER EN VEZ DE EN HOME
                pattern: "{controller=Venta}/{action=Index}/{id?}");

            // Start ENCIENDE EL SERVIDOR Y SIGUE. Run DE LA VENTANA ESPERA HASTA QUE LA CIERREN, Y AHI SE APAGA TODO
            app.Start();
            System.Windows.Forms.Application.Run(new VentanaApp(app.Urls.First(), carpeta.Ventana));
            app.StopAsync().GetAwaiter().GetResult();
        }

        private static bool PuertoLibre(int puerto) =>
            IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().All(p => p.Port != puerto);
    }
}
