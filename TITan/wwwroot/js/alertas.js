function visualizarDatos() {
    const rows = document.querySelectorAll("#priceTable tbody tr");
    if (rows.length === 0) {
        Swal.fire("⚠️ Sin datos", "Agrega al menos una fila para visualizar.", "warning");
        return;
    }

    const tipoServicio = document.getElementById("Id_Tipo_Servicio")?.value || "";

    // Segmentos
    const seg1 = parseInt(document.getElementById("Segmneto1").value) || 0;
    const seg2 = parseInt(document.getElementById("Segmneto2").value) || 0;

    let contenido = `<table class='table table-bordered text-start'>
                        <thead>
                            <tr>
                                <th>a Segmento 1</th>
                                <th>b Segmento 1</th>
                                <th>c Segmento 2</th>
                                <th>d Segmento 2</th>
                            </tr>
                        </thead>
                        <tbody>`;

    rows.forEach((row, index) => {
        const inputs = row.querySelectorAll("input");
        const fechaDesdeStr = inputs[0].value;

        if (!fechaDesdeStr) return;

        let noches = 0;

        if (tipoServicio === "Oferta" || tipoServicio === "Combinado") {
            const noches1 = parseInt(document.getElementById(`Noches_hotelForm-0`)?.value) || 0;
            const noches2 = parseInt(document.getElementById(`Noches_hotelForm-1`)?.value) || 0;
            const noches3 = parseInt(document.getElementById(`Noches_hotelForm-2`)?.value) || 0;
            const noches4 = parseInt(document.getElementById(`Noches_hotelForm-3`)?.value) || 0;
            noches = noches1 + noches2 + noches3 + noches4;
        } else if (tipoServicio === "Circuito") {
            const noches3 = parseInt(document.getElementById(`nochesCombinados`)?.value) || 0;
            noches = noches3;
        }

        let fechaA = new Date(fechaDesdeStr);
        let fechaB = sumarDias(fechaA, seg1);
        let fechaC = sumarDias(fechaB, noches);
        let fechaD = sumarDias(fechaC, seg2);

        contenido += `<tr>
                        <td>${formatearFecha(fechaA)}</td>
                        <td>${formatearFecha(fechaB)}</td>
                        <td>${formatearFecha(fechaC)}</td>
                        <td>${formatearFecha(fechaD)}</td>
                      </tr>`;
    });

    contenido += `</tbody></table>`;

    Swal.fire({
        title: '📅 Fechas calculadas',
        html: contenido,
        confirmButtonText: 'Listo',
        width: '60%',
    });
}

function sumarDias(fecha, dias) {
    const nueva = new Date(fecha);
    nueva.setDate(nueva.getDate() + dias);
    return nueva;
}

function formatearFecha(fecha) {
    return fecha.toISOString().split('T')[0]; // yyyy-mm-dd
}


//Alerta si noches es mayor a 7

// 🔁 Esta función se puede llamar desde cualquier parte
// Función para mostrar la alerta si se pasan las 7 noches
function validarNochesCombinadas() {
    let total = 0;
    const inputs = document.querySelectorAll("input.nochesInput");

    inputs.forEach(input => {
        const val = parseInt(input.value) || 0;
        total += val;
    });

    if (total > 7) {
        Swal.fire({
            icon: 'info',
            title: '🛏️ Noches combinadas excedidas',
            html: `Has seleccionado <b>${total}</b> noches.<br><br>
                   <small>📌 En combinados, el rango normal de noches es <b>7 a 9</b>.</small>`,
            confirmButtonText: 'Entendido',
            width: '40%'
        });
    }
}


function mostrarAlerta(noches) {
    Swal.fire({
        icon: 'info',
        title: '🛏️ Noches combinadas excedidas',
        html: `Has seleccionado <b>${noches}</b> noches.<br><br>
               <small>📌 En combinados, el rango normal de noches es <b>7 a 9</b>.</small>`,
        confirmButtonText: 'Entendido',
        width: '40%',
    });
}

// Escuchar cambios en cualquier input (por si se generan dinámicamente)
document.addEventListener("input", function (e) {
    if (e.target && e.target.matches("input.nochesInput")) {
        validarNochesCombinadas();
    }
});


//Tom select de alojamiento 1
