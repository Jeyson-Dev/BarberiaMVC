// NUEVO: EVITA QUE UN DOBLE CLIC ENVIE EL MISMO FORMULARIO DOS VECES (DOS VENTAS EN VEZ DE UNA)
document.addEventListener('submit', (evento) => {
    // YA SE CANCELO: HABIA ERRORES EN LOS CAMPOS O SE RESPONDIO "CANCELAR" EN LA CONFIRMACION
    if (evento.defaultPrevented) return;

    const formulario = evento.target;
    if (formulario.dataset.enviado) {
        evento.preventDefault();
        return;
    }

    formulario.dataset.enviado = 'si';
});

// AL VOLVER CON EL BOTON ATRAS, LOS FORMULARIOS SE PUEDEN USAR OTRA VEZ
window.addEventListener('pageshow', () => {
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
