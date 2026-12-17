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
});

// AL VOLVER CON EL BOTON ATRAS, LOS FORMULARIOS SE PUEDEN USAR OTRA VEZ
window.addEventListener('pageshow', () => {
    confirmado = null;
    document.querySelectorAll('form[data-enviado]').forEach((f) => delete f.dataset.enviado);
});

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
