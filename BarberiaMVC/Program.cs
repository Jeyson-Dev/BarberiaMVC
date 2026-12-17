using BarberiaMVC.Data;
using BarberiaMVC.Services;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace BarberiaMVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // FECHAS Y NUMEROS SIEMPRE COMO EN REPUBLICA DOMINICANA, AUNQUE WINDOWS ESTE EN OTRO IDIOMA
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("es-DO");

            var builder = WebApplication.CreateBuilder(args);

            // CONFIGURACION DE LA CADENA DE CONEXION
            builder.Services.AddDbContext<BarberiaContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // REGISTRO DE LOS SERVICIOS: ASI LOS CONTROLLERS PUEDEN RECIBIRLOS EN SU CONSTRUCTOR
            // ADDSCOPED CREA UNO NUEVO POR CADA PETICION, IGUAL QUE EL CONTEXTO
            builder.Services.AddScoped<ProductoService>();
            builder.Services.AddScoped<ServicioService>();
            builder.Services.AddScoped<VentaService>();
            builder.Services.AddScoped<GastoService>();
            builder.Services.AddScoped<ResumenService>();
            builder.Services.AddScoped<FotoService>();
            builder.Services.AddScoped<CuentaService>();

            // Add services to the container.
            // NUEVO: PONE EN ESPAÑOL LOS MENSAJES QUE ASP.NET CREA SOLO, COMO "The value '' is invalid"
            builder.Services.AddControllersWithViews(opciones =>
            {
                var mensajes = opciones.ModelBindingMessageProvider;
                mensajes.SetValueMustNotBeNullAccessor(_ => "No dejes este espacio vacío");
                mensajes.SetAttemptedValueIsInvalidAccessor((_, _) => "Lo que escribiste no es válido. Revísalo");
                mensajes.SetValueMustBeANumberAccessor(_ => "Escribe solo números, sin puntos ni comas");
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            // SI UNA PAGINA NO EXISTE O UN FORMULARIO YA VENCIO, MUESTRA LA PAGINA DE ERROR Y NO UNA EN BLANCO
            app.UseStatusCodePagesWithReExecute("/Home/Error");

            app.UseHttpsRedirection();

            // NUEVO: MapStaticAssets SOLO CONOCE LOS ARCHIVOS QUE EXISTIAN AL COMPILAR.
            // ESTO PERMITE VER TAMBIEN LAS FOTOS QUE SE SUBEN CON LA APP ABIERTA
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                // NUEVO: LA APP ABRE EN VENDER EN VEZ DE EN HOME
                pattern: "{controller=Venta}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
