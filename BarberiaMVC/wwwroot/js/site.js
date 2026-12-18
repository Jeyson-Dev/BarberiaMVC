// UN DOBLE CLIC TARDA HASTA MEDIO SEGUNDO, Y LA PAGINA RECARGA ANTES: EL SEGUNDO CLIC CAIA EN LA PAGINA NUEVA
// Y COBRABA OTRA VEZ. POR ESO SE IGNORAN LOS CLICS JUSTO DESPUES DE ABRIRSE UNA PAGINA O UNA VENTANITA.
// performance.now() SON LOS MILISEGUNDOS DESDE QUE SE PIDIO ESTA PAGINA
const ESPERA = 600;
let abierta = 0;

document.addEventListener('show.bs.modal', () => { abierta = performance.now(); });

document.addEventListener('click', (evento) => {
    if (performance.now() - abierta >= ESPERA) return;
    evento.preventDefault();
    evento.stopPropagation();
}, true);

// pendiente ES EL FORMULARIO QUE ESPERA RESPUESTA. confirmado ES EL QUE YA DIJO QUE SI
let pendiente = null;
let confirmado = null;

document.getElementById('aceptarConfirmar').addEventListener('click', () => {
    confirmado = pendiente;
    confirmado.requestSubmit();
});

// NUEVO: EVITA QUE UN DOBLE CLIC ENVIE EL MISMO FORMULARIO DOS VECES (DOS VENTAS EN VEZ DE UNA)
document.addEventListener('submit', (evento) => {
    // YA SE CANCELO PORQUE HABIA ERRORES EN LOS CAMPOS
    if (evento.defaultPrevented) return;

    const formulario = evento.target;

    // SI EL FORMULARIO PIDE CONFIRMAR, SE DETIENE Y SE ABRE LA VENTANA CON LA PREGUNTA
    if (formulario.dataset.confirmar && formulario !== confirmado) {
        evento.preventDefault();
        pendiente = formulario;
        document.getElementById('preguntaConfirmar').textContent = formulario.dataset.confirmar;
        const aceptar = document.getElementById('aceptarConfirmar');
        aceptar.textContent = formulario.dataset.aceptar;
        // ROJO PARA QUITAR. SI EL FORMULARIO TRAE OTRO COLOR (data-color), SE USA ESE
        aceptar.className = `btn btn-lg py-3 ${formulario.dataset.color ?? 'btn-quitar'}`;
        bootstrap.Modal.getOrCreateInstance('#ventanaConfirmar').show();
        return;
    }

    if (formulario.dataset.enviado) {
        evento.preventDefault();
        return;
    }

    formulario.dataset.enviado = 'si';
    sessionStorage.setItem('posicion', JSON.stringify({ pantalla: document.title, y: scrollY }));
});

// AL VOLVER CON EL BOTON ATRAS, LOS FORMULARIOS SE PUEDEN USAR OTRA VEZ
window.addEventListener('pageshow', () => {
    confirmado = null;
    document.querySelectorAll('form[data-enviado]').forEach((f) => delete f.dataset.enviado);
});

// DESPUES DE ANOTAR ALGO SE VUELVE A LA MISMA ALTURA, PARA NO TENER QUE BAJAR OTRA VEZ.
// SI HUBO UN ERROR SE QUEDA ARRIBA, QUE ES DONDE SALE EL MENSAJE
const posicion = JSON.parse(sessionStorage.getItem('posicion'));
sessionStorage.removeItem('posicion');

if (posicion?.pantalla === document.title && !document.querySelector('.alert-danger')) {
    scrollTo({ top: posicion.y, behavior: 'instant' });
}

// BOTON DEL OJO: TAPA LOS MONTOS Y LO RECUERDA AUNQUE SE CIERRE LA APP
const botonOjo = document.getElementById('ocultarMontos');
const pagina = document.documentElement;

const actualizarOjo = () => {
    const ocultos = pagina.classList.contains('montos-ocultos');
    document.getElementById('textoOjo').textContent = ocultos ? 'Mostrar dinero' : 'Ocultar dinero';
};

botonOjo.addEventListener('click', () => {
    const ocultos = pagina.classList.toggle('montos-ocultos');
    localStorage.setItem('ocultarMontos', ocultos ? 'si' : 'no');
    actualizarOjo();
});

actualizarOjo();

// NUEVO: "MAS PRODUCTOS" MUESTRA PRIMERO LAS CATEGORIAS. AL TOCAR UNA SE VEN SOLO SUS PRODUCTOS.
// data-ver-categoria DICE QUE PASO MOSTRAR: EL NUMERO DE LA CATEGORIA, O "categorias" PARA VOLVER
const mostrarPaso = (ventana, paso) => {
    ventana.querySelectorAll('.catalogo-paso').forEach((p) => { p.hidden = p.dataset.paso !== paso; });
    ventana.querySelector('.modal-body').scrollTop = 0;
};

document.addEventListener('click', (evento) => {
    const boton = evento.target.closest('[data-ver-categoria]');
    if (!boton) return;

    mostrarPaso(boton.closest('.modal'), boton.dataset.verCategoria);
    // LOS PRODUCTOS APARECEN DONDE ESTABA LA CATEGORIA: EL SEGUNDO CLIC DE UN DOBLE CLIC NO DEBE VENDER UNO
    abierta = performance.now();
});

// CADA VEZ QUE SE ABRE LA VENTANITA EMPIEZA EN LAS CATEGORIAS (SI SOLO HAY UNA, YA ESTA ABIERTA)
document.getElementById('ventanaProductos')?.addEventListener('show.bs.modal', (evento) => {
    const ventana = evento.target;
    if (ventana.querySelectorAll('[data-paso="categorias"] [data-ver-categoria]').length > 1) {
        mostrarPaso(ventana, 'categorias');
    }
});
