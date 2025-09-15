function confirmarEliminarIdioma(idIdioma) {
    Swal.fire({
        title: `¿Eliminar idioma "${idIdioma}"?`,
        text: "¡Esta acción no se puede deshacer!",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#3b82f6',
        cancelButtonColor: '#d33',
        confirmButtonText: 'Sí, eliminar',
        cancelButtonText: 'Cancelar'
    }).then((result) => {
        if (result.isConfirmed) {
            fetch('/Idioma/EliminarIdioma', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify({ Id_Idioma: idIdioma })
            })
                .then(response => response.json())
                .then(data => {
                    if (data.success) {
                        Swal.fire({
                            icon: 'success',
                            title: 'Eliminado',
                            text: 'El idioma ha sido eliminado correctamente.',
                            confirmButtonColor: '#3b82f6'
                        }).then(() => {
                            location.reload();
                        });
                    } else {
                        Swal.fire({
                            icon: 'error',
                            title: 'Error',
                            text: data.message || 'No se pudo eliminar el idioma.',
                            confirmButtonColor: '#3b82f6'
                        });
                    }
                })
                .catch(error => {
                    console.error('Error:', error);
                    Swal.fire({
                        icon: 'error',
                        title: 'Error',
                        text: 'Ocurrió un error al eliminar el idioma.',
                        confirmButtonColor: '#3b82f6'
                    });
                });
        }
    });
}




document.addEventListener("DOMContentLoaded", function () {
    // Crear idioma
    const formCrear = document.getElementById("formCrearIdioma");
    if (formCrear) {
        formCrear.addEventListener("submit", async function (e) {
            e.preventDefault();

            const id_idioma = formCrear.querySelector("#id_idioma").value.trim();
            const nombre = formCrear.querySelector("#nombre").value.trim();

            if (!id_idioma || !nombre) {
                return Swal.fire({
                    icon: 'warning',
                    title: 'Campos requeridos',
                    text: 'Por favor completa todos los campos.',
                    confirmButtonColor: '#3b82f6'
                });
            }

            try {
                const response = await fetch('/Idioma/CrearDesdeModal', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ Id_Idioma: id_idioma, Nombre: nombre })
                });

                if (response.ok) {
                    Swal.fire({
                        icon: 'success',
                        title: 'Idioma creado correctamente',
                        confirmButtonColor: '#3b82f6'
                    }).then(() => {
                        formCrear.reset();
                        bootstrap.Modal.getInstance(document.getElementById('modalCrearIdioma')).hide();
                        location.reload();
                    });
                } else {
                    const msg = await response.text();
                    throw new Error(msg);
                }
            } catch (error) {
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: error.message || 'Hubo un problema al guardar el idioma.',
                    confirmButtonColor: '#3b82f6'
                });
            }
        });
    }

    // Abrir modal con datos para editar idioma
    document.querySelectorAll(".btn-editar-idioma").forEach(btn => {
        btn.addEventListener("click", () => {
            const id = btn.dataset.id;
            const nombre = btn.dataset.nombre;

            document.getElementById("edit_id_idioma").value = id;
            document.getElementById("edit_nombre").value = nombre;

            const modal = new bootstrap.Modal(document.getElementById("modalEditarIdioma"));
            modal.show();
        });
    });

    // Guardar edición
    const formEditar = document.getElementById("formEditarIdioma");
    if (formEditar) {
        formEditar.addEventListener("submit", async function (e) {
            e.preventDefault();

            const id_idioma = formEditar.querySelector("#edit_id_idioma").value.trim();
            const nombre = formEditar.querySelector("#edit_nombre").value.trim();

            if (!nombre) {
                return Swal.fire({
                    icon: 'warning',
                    title: 'Campos requeridos',
                    text: 'El nombre no puede estar vacío.',
                    confirmButtonColor: '#3b82f6'
                });
            }

            try {
                const response = await fetch('/Idioma/EditarIdioma2', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ Id_Idioma: id_idioma, Nombre: nombre })
                });

                if (response.ok) {
                    Swal.fire({
                        icon: 'success',
                        title: 'Idioma actualizado correctamente',
                        confirmButtonColor: '#3b82f6'
                    }).then(() => {
                        bootstrap.Modal.getInstance(document.getElementById("modalEditarIdioma")).hide();
                        location.reload();
                    });
                } else {
                    const msg = await response.text();
                    throw new Error(msg);
                }
            } catch (error) {
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: error.message || 'Hubo un problema al actualizar el idioma.',
                    confirmButtonColor: '#3b82f6'
                });
            }
        });
    }
});
