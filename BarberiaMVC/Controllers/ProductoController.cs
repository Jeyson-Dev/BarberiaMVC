using BarberiaMVC.Models;
using BarberiaMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace BarberiaMVC.Controllers
{
    public class ProductoController : Controller
    {
        private readonly ProductoService _productoService;
        private readonly FotoService _fotoService;

        public ProductoController(ProductoService productoService, FotoService fotoService)
        {
            _productoService = productoService;
            _fotoService = fotoService;
        }

        public async Task<IActionResult> Index()
        {
            var productos = await _productoService.ListarProductos();
            return View(productos);
        }

        public async Task<IActionResult> Crear()
        {
            await CargarCategorias();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Producto producto, IFormFile? foto)
        {
            // EL Id LO PONE LA BASE DE DATOS. SI LLEGA UNO EN EL FORMULARIO, SE IGNORA
            producto.Id = 0;

            // NUEVO: EL NOMBRE DE LA IMAGEN LO PONE EL SERVIDOR, NUNCA EL FORMULARIO
            producto.Imagen = null;

            await ValidarReglas(producto, foto);
            if (!ModelState.IsValid)
            {
                await CargarCategorias();
                return View(producto);
            }

            if (foto != null)
                producto.Imagen = await _fotoService.Guardar(foto);

            await _productoService.AgregarProducto(producto);
            TempData["Exito"] = "¡Listo! Producto agregado";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Editar(int id)
        {
            var producto = await _productoService.ObtenerProductoId(id);
            if (producto == null)
                return NotFound();

            await CargarCategorias();
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Producto producto, IFormFile? foto)
        {
            var productoActual = await _productoService.ObtenerProductoId(producto.Id);
            if (productoActual == null)
                return NotFound();

            // NUEVO: SE CONSERVA LA FOTO QUE YA TENIA. SOLO CAMBIA SI SE SUBE OTRA
            var fotoAnterior = productoActual.Imagen;
            producto.Imagen = fotoAnterior;

            await ValidarReglas(producto, foto);
            if (!ModelState.IsValid)
            {
                await CargarCategorias();
                return View(producto);
            }

            if (foto != null)
                producto.Imagen = await _fotoService.Guardar(foto);

            var editado = await _productoService.ActualizarProducto(producto);
            if (!editado)
                return NotFound();

            // LA FOTO VIEJA SE BORRA AL FINAL, CUANDO EL CAMBIO YA SE GUARDO
            if (foto != null)
                _fotoService.Borrar(fotoAnterior);

            TempData["Exito"] = "¡Listo! Cambios guardados";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var producto = await _productoService.ObtenerProductoId(id);
            var eliminado = await _productoService.EliminarProducto(id);
            if (!eliminado)
                return NotFound();

            // NUEVO: SIN EL PRODUCTO, SU FOTO YA NO SIRVE
            _fotoService.Borrar(producto?.Imagen);

            TempData["Exito"] = "Listo, se eliminó el producto";
            return RedirectToAction(nameof(Index));
        }

        // NUEVO: LAS CATEGORIAS QUE YA EXISTEN, PARA QUE EL FORMULARIO LAS SUGIERA AL ESCRIBIR
        private async Task CargarCategorias()
        {
            ViewData["Categorias"] = await _productoService.ListarCategorias();
        }

        // NUEVO: REGLAS QUE NO SE PUEDEN ESCRIBIR COMO [Required] EN EL MODELO.
        // AddModelError HACE QUE ModelState DEJE DE SER VALIDO Y QUE EL MENSAJE SALGA EN LA VISTA
        private async Task ValidarReglas(Producto producto, IFormFile? foto)
        {
            if (producto.EnPantallaPrincipal && !await _productoService.HayEspacioEnPantallaPrincipal(producto.Id))
                ModelState.AddModelError(nameof(Producto.EnPantallaPrincipal), $"Ya hay {ProductoService.MaximoEnPantalla} productos en la pantalla Vender. Para poner este, primero apaga este botón en uno de los otros");

            if (foto != null && _fotoService.Validar(foto) is string errorFoto)
                ModelState.AddModelError("foto", errorFoto);
        }
    }
}
