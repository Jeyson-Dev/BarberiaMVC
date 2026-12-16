// NUEVO: AL TOCAR "LUZ", "AGUA"... SE ESCRIBE ESE NOMBRE Y EL CURSOR PASA AL MONTO
document.querySelectorAll('[data-gasto]').forEach((boton) => {
    boton.addEventListener('click', () => {
        document.getElementById('Nombre').value = boton.dataset.gasto;
        document.getElementById('Monto').focus();
    });
});
