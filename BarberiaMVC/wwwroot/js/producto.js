// MUESTRA LA FOTO ELEGIDA ANTES DE GUARDAR Y RECHAZA LAS QUE PESAN DEMASIADO.
// EL SERVIDOR TAMBIEN LO REVISA, PERO ASI NO SE ESPERA A QUE SUBA UN ARCHIVO QUE NO VA A SERVIR
const campoFoto = document.getElementById('foto');
const errorFoto = document.getElementById('errorFoto');

campoFoto.addEventListener('change', () => {
    errorFoto.textContent = '';
    const archivo = campoFoto.files[0];
    if (!archivo) return;

    if (archivo.size > 5 * 1024 * 1024) {
        errorFoto.textContent = 'La foto no puede pesar más de 5 MB';
        campoFoto.value = '';
        return;
    }

    const imagen = document.createElement('img');
    imagen.id = 'vistaPrevia';
    imagen.className = 'foto foto-grande mb-3';
    imagen.alt = 'Foto elegida';
    imagen.src = URL.createObjectURL(archivo);
    document.getElementById('vistaPrevia').replaceWith(imagen);
});
