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
