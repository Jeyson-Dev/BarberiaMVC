// NUEVO: LLENA LA VENTANITA DE "OTRO MONTO" CON LOS data-... DEL BOTON QUE SE TOCO.
// BOOTSTRAP LA ABRE Y LA CIERRA. relatedTarget ES EL BOTON QUE LA ABRIO
const ventana = document.getElementById('ventanaMonto');
const campoId = document.getElementById('ventanaId');
const campoMonto = document.getElementById('montoCobrado');

ventana.addEventListener('show.bs.modal', (evento) => {
    const { url, campo, id, nombre, precio } = evento.relatedTarget.dataset;

    ventana.querySelector('form').action = url; // RegistrarServicio O RegistrarProducto
    campoId.name = campo; // servicioId O productoId, COMO LO ESPERA EL CONTROLLER
    campoId.value = id;
    document.getElementById('ventanaNombre').textContent = nombre;
    document.getElementById('ventanaPrecio').textContent = precio;
    campoMonto.value = '';
});

// CUANDO TERMINA DE ABRIRSE, EL CURSOR YA ESTA EN EL MONTO
ventana.addEventListener('shown.bs.modal', () => campoMonto.focus());
