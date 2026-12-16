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

// LA LAPTOP PUEDE QUEDARSE ABIERTA TODA LA NOCHE. AL CAMBIAR EL DIA, LA PANTALLA SE ACTUALIZA SOLA
const diaPantalla = document.getElementById('pantallaVender').dataset.dia;

setInterval(() => {
    const hoy = new Date();
    const dia = [hoy.getFullYear(), hoy.getMonth() + 1, hoy.getDate()].map((n) => String(n).padStart(2, '0')).join('-');

    // SI HAY UNA VENTANITA ABIERTA SE ESPERA, PARA NO BORRAR LO QUE SE ESTA ESCRIBIENDO
    if (dia !== diaPantalla && !document.querySelector('.modal.show')) location.reload();
}, 60000);
