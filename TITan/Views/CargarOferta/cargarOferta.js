document.addEventListener("DOMContentLoaded", function () {
  //  <script>


            //Función para añadir habitaciones.
        // Función para las Habitaciones.
        // Función que se ejecuta al cambiar el alojamiento
        function obtenerHabitaciones() {
            var idAlojamiento = document.getElementById("id_alojamiento").value;
        var habitacionSelect = document.getElementById("habitacionSelect");

        // Limpiar el select antes de agregar nuevos valores
        habitacionSelect.innerHTML = '<option value="">Seleccione una Habitación</option>';

        if (idAlojamiento) {
            fetch(`/CargarOferta/ObtenerHabitacionesPorAlojamiento?idAlojamiento=` + idAlojamiento)
                .then(response => response.json())
                .then(data => {
                    data.forEach(habitacion => {
                        var option = document.createElement("option");
                        option.value = habitacion.idHabitacion;
                        option.textContent = habitacion.nombre;
                        habitacionSelect.appendChild(option);
                    });
                })
                .catch(error => console.error("Error al obtener habitaciones:", error));
            }
        }

        // Función que se ejecuta al cambiar el alojamiento
        function obtenerDestino() {
            var idAlojamiento = $('#id_alojamiento').val();

        if (idAlojamiento) {
            // Obtener detalles del alojamiento (destino y categoría)
            $.ajax({
                url: '@Url.Action("ObtenerDetallesPorAlojamiento", "CargarOferta")',
                data: { idAlojamiento: idAlojamiento },
                success: function (data) {
                    $('#Id_Destino').val(data.destino);
                    $('#Categoria').val(data.categoria);
                }
            });

        // -------- CÓDIGO ACTUALIZADO AQUÍ --------- //
        // Obtener habitaciones del alojamiento
        $.ajax({
            url: '@Url.Action("ObtenerHabitacionesPorAlojamiento", "CargarOferta")',
        data: {idAlojamiento: idAlojamiento },
        success: function (habitaciones) {
                        var select = $('#habitacionSelect');
        select.empty();
        select.append('<option value="">Seleccione una Habitación</option>');

        // Llenar el select con las habitaciones
        $.each(habitaciones, function (index, item) {
            select.append($('<option>', {
                value: item.idHabitacion, // camelCase
                text: item.nombre
            }));
                        });
                    }
                });
                // ------------------------------------------ //
            } else {
            $('#habitacionSelect').empty().append('<option value="">Seleccione una Habitación</option>');
            }
        }



        // FIN...

        function mostrarFormulario(formulario) {
            document.getElementById('crearMoneda').style.display = (formulario === 'crearMoneda') ? 'block' : 'none';
        document.getElementById('subirCsv').style.display = (formulario === 'subirCsv') ? 'block' : 'none';
        document.getElementById('crearMult').style.display = (formulario === 'crearMult') ? 'block' : 'none';
        document.getElementById('tituloFormulario').style.display = (formulario === 'crearMoneda') ? 'block' : 'none';
        document.getElementById('tituloSubirCsv').style.display = (formulario === 'subirCsv') ? 'block' : 'none';
        document.getElementById('tituloMult').style.display = (formulario === 'crearMult') ? 'block' : 'none';


        // Cambiar estilo de los botones para resaltar el formulario activo
        document.getElementById('btnFormulario').classList.toggle('active', formulario === 'crearMoneda');
        document.getElementById('btnCsv').classList.toggle('active', formulario === 'subirCsv');
        document.getElementById('btnMult').classList.toggle('active', formulario === 'crearMult');

    }

        // Mostrar el formulario de Crear Moneda por defecto
        document.addEventListener('DOMContentLoaded', function () {
            mostrarFormulario('crearMoneda');
    });

    // Script para añadir nuevas filas y eliminar
    // <script>
    // document.getElementById("addRow").addEventListener("click", function () {
                //     var tableBody = document.getElementById("monedaTableBody");
                //     var rowCount = tableBody.getElementsByTagName("tr").length;
                //     var newRow = document.createElement("tr");

                //     newRow.innerHTML = `
                //                     <td>
                //         <select name="Monedas[${rowCount}].Proveedor" class="form-control">
                //             <option value="">Seleccione una habitación</option>

                //             <!-- Puedes agregar más opciones aquí -->
                //         </select>
                //     </td>
                //             <td><input name="Monedas[${rowCount}].Nombre" class="form-control" /></td>
                //         `;
                //     tableBody.appendChild(newRow);
                // });

                // document.getElementById("removeRow").addEventListener("click", function () {
                //     var tableBody = document.getElementById("monedaTableBody");
                //     var rowCount = tableBody.getElementsByTagName("tr").length;

                //     if (rowCount > 0) {
                //         tableBody.deleteRow(rowCount - 1);
                //     }
                // });

                // Mostrar el formulario de Crear Moneda por defecto
                document.addEventListener('DOMContentLoaded', function () {
                    mostrarFormulario('crearMoneda');
                });

            //INICIO...................................................................................................................
            // Script para añadir nuevas filas y eliminar
            document.getElementById("addRow").addEventListener("click", function () {
        var tableBody = document.getElementById("monedaTableBody");
            var rowCount = tableBody.getElementsByTagName("tr").length;
            var newRow = document.createElement("tr");

            newRow.innerHTML = `
            <td>
                <select class="form-control habitacionSelect" name="Monedas[${rowCount}].Habitacion">
                    <option value="">Seleccione una Habitación</option>
                </select>
            </td>
            <td>
                <input name="Monedas[${rowCount}].Nombre" class="form-control" />
            </td>
            `;

            tableBody.appendChild(newRow);

            // Obtener el id del alojamiento seleccionado
            var alojamientoId = document.getElementById("id_alojamiento").value;

            // Llamar a la función para cargar las habitaciones
            if (alojamientoId) {
                cargarHabitaciones(alojamientoId, newRow.querySelector(".habitacionSelect"));
        }
    });

            // Función para cargar habitaciones por alojamiento seleccionado
            function cargarHabitaciones(idAlojamiento, selectElement) {
                fetch(`/CargarOferta/ObtenerHabitacionesPorAlojamiento?idAlojamiento=${idAlojamiento}`)
                    .then(response => response.json())
                    .then(data => {
                        selectElement.innerHTML = '<option value="">Seleccione una Habitación</option>';
                        data.forEach(habitacion => {
                            let option = document.createElement("option");
                            option.value = habitacion.id_habitacion;
                            option.textContent = habitacion.nombre;
                            selectElement.appendChild(option);
                        });
                    })
                    .catch(error => console.error("Error al cargar habitaciones:", error));
    }

            // Modificar la función obtenerHabitaciones() para actualizar todas las filas
            function obtenerHabitaciones() {
        var alojamientoId = document.getElementById("id_alojamiento").value;
            var selects = document.querySelectorAll(".habitacionSelect");

        selects.forEach(select => {
                cargarHabitaciones(alojamientoId, select);
        });
    }

    //FIN........................................................................................................................

    // // Function to load habitaciones based on selected Alojamiento
    // function loadHabitaciones() {
                //     var alojamientoId = document.getElementById("alojamientoSelect").value;

                //     if (alojamientoId) {
                //         fetch(`/CargarOferta/ObtenerHabitacionesPorAlojamiento?idAlojamiento=${alojamientoId}`)
                //             .then(response => response.json())
                //             .then(habitaciones => {
                //                 var selects = document.querySelectorAll('[id^="habitacionesSelect_"]');
                //                 selects.forEach(select => {
                //                     select.innerHTML = '<option value="">Seleccione una habitación</option>';
                //                     habitaciones.forEach(habitacion => {
                //                         var option = document.createElement('option');
                //                         option.value = habitacion.Id_Habitacion;
                //                         option.textContent = habitacion.Nombre;
                //                         select.appendChild(option);
                //                     });
                //                 });
                //             })
                //             .catch(error => console.error('Error fetching habitaciones:', error));
                //     }
                // }

                document.getElementById("removeRow").addEventListener("click", function () {
                    var tableBody = document.getElementById("monedaTableBody");
                    var rowCount = tableBody.getElementsByTagName("tr").length;

                    if (rowCount > 0) {
                        tableBody.deleteRow(rowCount - 1);
                    }
                });

    // Script para añadir nuevas filas y eliminar
    // <script>
    //INICIO.......................................................................................................................


    document.addEventListener("DOMContentLoaded", function () {
        cargarCampanasInicial(); // Cargar campañas solo para el primer select

        let rowCounter = 1; // Contador para las filas dinámicas

        // Función que solo carga campañas en el primer select al inicio
        function cargarCampanasInicial() {
            let primerSelect = document.querySelector("select[name^='Suplementos']");
            if (primerSelect) {
                fetch("/CargarOferta/ObtenerCampanas")
                    .then(response => response.json())
                    .then(data => {
                        data.forEach(campana => {
                            let option = document.createElement("option");
                            option.value = campana.id_campanya;
                            option.textContent = campana.nombre;
                            primerSelect.appendChild(option);
                        });
                    })
                    .catch(error => console.error("Error al cargar campañas:", error));
            }
        }

        // Evento para agregar UNA SOLA FILA A LA VEZ
        document.getElementById("addSupplementRow").addEventListener("click", function (event) {
            event.preventDefault(); // Evita acciones dobles
            let tableBody = document.getElementById("supplementTableBody");

            // Si ya hay una fila pendiente, evita duplicaciones
            if (tableBody.lastElementChild && tableBody.lastElementChild.getAttribute("data-new") === "true") {
                console.warn("Ya hay una fila pendiente. No se agregará otra hasta que se elimine.");
                return;
            }

            let newRow = document.createElement("tr");
            newRow.setAttribute("data-new", "true"); // Marca la fila como nueva

            newRow.innerHTML = `
                <td>
                    <select name="Suplementos[${rowCounter}].Nombre" class="form-control suplementoSelect">
                        <option value="">Seleccione una campaña</option>
                    </select>
                </td>
                <td>
                    <input name="Suplementos[${rowCounter}].Porcentaje" class="form-control" />
                </td>
            `;

            tableBody.appendChild(newRow);
            cargarCampanasParaNuevo(newRow.querySelector(".suplementoSelect"));

            rowCounter++; // Incrementar el contador solo si se añade una fila
        });

        // Función para cargar campañas en un solo select
        function cargarCampanasParaNuevo(selectElement) {
            fetch("/CargarOferta/ObtenerCampanas")
                .then(response => response.json())
                .then(data => {
                    data.forEach(campana => {
                        let option = document.createElement("option");
                        option.value = campana.id_campanya;
                        option.textContent = campana.nombre;
                        selectElement.appendChild(option);
                    });
                })
                .catch(error => console.error("Error al cargar campañas:", error));
        }

        // Evento para eliminar solo UNA FILA A LA VEZ
        document.getElementById("removeSupplementRow").addEventListener("click", function (event) {
            event.preventDefault(); // Evita acciones dobles
            let tableBody = document.getElementById("supplementTableBody");
            let rows = tableBody.getElementsByTagName("tr");

            if (rows.length > 1) { // Evita eliminar la última fila
                tableBody.removeChild(rows[rows.length - 1]);
                rowCounter--; // Decrementar el contador solo si se elimina una fila
            }
        });
    });






    //FIN...........................................................................................................................
    // Script para añadir nuevas filas y eliminar
    // <script>
    // document.getElementById("addSupplementRow").addEventListener("click", function () {
                        //     var tableBody = document.getElementById("supplementTableBody");
                        //     var rowCount = tableBody.getElementsByTagName("tr").length;
                        //     var newRow = document.createElement("tr");

                        //     newRow.innerHTML = `
                        //         <td>
                        //             <select name="Suplementos[${rowCount}].Nombre" class="form-control">
                        //                 <option value="">Seleccione una habitación</option>
                        //                 <option value="ApartamentoPT">Apartamento -- PT</option>
                        //                 <!-- Puedes agregar más opciones aquí -->
                        //             </select>
                        //         </td>
                        //         <td><input name="Suplementos[${rowCount}].Porcentaje" class="form-control" /></td>
                        //     `;
                        //     tableBody.appendChild(newRow);
                        // });

                        // document.getElementById("removeSupplementRow").addEventListener("click", function () {
                        //     var tableBody = document.getElementById("supplementTableBody");
                        //     var rowCount = tableBody.getElementsByTagName("tr").length;

                        //     if (rowCount > 0) {
                        //         tableBody.deleteRow(rowCount - 1);
                        //     }
                        // });


                        //Generar Id
                        document.getElementById("btnGenerar").addEventListener("click", function () {
                            fetch('/CargarOferta/GenerarIdOferta')
                                .then(response => response.json())
                                .then(data => {
                                    // Mostrar el ID generado en el campo de texto
                                    document.getElementById("idOferta").value = data.idOferta;
                                })
                                .catch(error => console.error("Error al generar el ID:", error));
                        });

                    // destino -- hotel -- categoria

                    document.getElementById('id_alojamiento').addEventListener('change', function () {
            const idAlojamiento = this.value;

                    if (idAlojamiento) {
                        fetch(`/CargarOferta/ObtenerDetallesPorAlojamiento?idAlojamiento=${idAlojamiento}`)
                            .then(response => {
                                if (!response.ok) {
                                    throw new Error('Error al obtener los detalles del alojamiento');
                                }
                                return response.json();
                            })
                            .then(data => {
                                // Rellenar los campos destino y categoría
                                document.getElementById('destino').value = data.destino || 'No disponible';
                                document.getElementById('categoria').value = data.categoria || 'No disponible';
                            })
                            .catch(error => {
                                console.error(error);
                                document.getElementById('destino').value = 'Error al cargar';
                                document.getElementById('categoria').value = 'Error al cargar';
                            });
            } else {
                        // Si no hay un hotel seleccionado, limpia los campos
                        document.getElementById('destino').value = '';
                    document.getElementById('categoria').value = '';
            }
        });

                //1


                //2


// </script>
});