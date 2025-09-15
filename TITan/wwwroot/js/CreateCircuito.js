// wwwroot/js/CreateCircuito.js

// ───────── Funciones públicas (se llaman desde onclick) ─────────
async function generarId() {
    try {
        const id = await fetch('/Circuito/GenerarId').then(r => r.json());
        document.getElementById('idOferta').value = id;
    } catch (err) {
        alert("Error al generar el ID");
    }
}

function addRow() {
    const tbody = document.getElementById('campTable');
    const n = tbody.rows.length;
    const row = tbody.rows[0].cloneNode(true);

    row.querySelectorAll('select, input').forEach(el => {
        const base = el.name.split('[')[0];
        if (el.tagName === 'SELECT') {
            el.name = `${base}[${n}].Id_Campanya`;
            el.selectedIndex = 0;
        } else {
            el.name = `${base}[${n}].Porcentaje`;
            el.value = '';
        }
    });
    tbody.appendChild(row);
}

function removeRow(btn) {
    const tbody = document.getElementById('campTable');
    if (tbody.rows.length > 1) btn.closest('tr').remove();
}

// ───────── Eventos que requieren que el DOM ya exista ─────────
document.addEventListener('DOMContentLoaded', () => {
    const tipoSelect = document.getElementById('Id_Tipo_Servicio');
    if (tipoSelect) {
        tipoSelect.addEventListener('change', e => {
            const show = e.target.value?.toUpperCase() === 'COMBINADO';
            document.getElementById('Noches-input').style.display = show ? '' : 'none';
        });
    }
});




async function cargarCircuitos(filtro = '') {
    const url = `/TuControlador/ObtenerCircuitos${filtro ? `?filtro=${encodeURIComponent(filtro)}` : ''}`;
    const res = await fetch(url);
    const data = await res.json(); // [{ NombreCircuito: "Circuito a Cuba" }, ...]

    const dl = document.getElementById('nombre_circuito');
    dl.innerHTML = '';

    data.forEach(c => {
        const opt = document.createElement('option');
        opt.value = c.NombreCircuito;
        dl.appendChild(opt);
    });
}