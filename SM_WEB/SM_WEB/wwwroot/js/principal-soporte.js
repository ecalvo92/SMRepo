document.querySelectorAll('.btn-atender').forEach(btn => {

    btn.addEventListener('click', function () {

        var id = btn.dataset.id;
        var titulo = btn.dataset.titulo;

        Swal.fire({
            title: "Resolver Solicitud",
            html: `<p class="text-muted small mb-2">${titulo}</p>`,
            input: "textarea",
            inputLabel: "Ingrese la solución",
            inputPlaceholder: "Escriba la solución aquí...",
            inputAttributes: { maxlength: "4000", rows: 6 },
            didOpen: () => Swal.getInput().style.height = 'auto',
            showCancelButton: true,
            confirmButtonText: "Guardar",
            cancelButtonText: "Cancelar",

            preConfirm: (solucion) => {

                if (!solucion.trim())
                    Swal.showValidationMessage("La solución no puede estar vacía");
                return solucion;

            }
        }).then(result => {

            if (!result.isConfirmed)
                return;

            $.post('/Solicitud/AtenderSolicitud',
                { id: id, solucion: result.value },
                () => {

                    Swal.fire({
                        title: "Solicitud atendida",
                        icon: 'success',
                        timer: 3000,
                        showConfirmButton: false

                    }).then(() => {

                        location.reload();

                    });

                }
            );
        });
    });
});