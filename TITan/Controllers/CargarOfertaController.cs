using Common.Data.Entities;
using Dapper;
using DocumentFormat.OpenXml.Presentation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.SqlClient;
using TITan.Helpers;
using TITan.Models;
using TITan.Repositories;


namespace TITan.Controllers
{
    public class CargarOfertaController : Controller
    {
        private readonly string _connectionString;
        private readonly IRepository<Idioma> _idiomaRepository;
        private readonly IRepository<Tipo_Servicio> _tipo_servicioRepository;
        private readonly IRepository<Proveedor> _proveedorRepository;
        private readonly IRepository<Alojamiento> _alojamientoRepository;
        private readonly IRepository<Alojamiento_Habitacion> _alojamiento_habitacionRepository;
        private readonly IRepository<Regimen> _regimenRepository;
        private readonly IRepository<Estacion> _estacionRepository;
        private readonly IRepository<Tasa> _tasaRepository;
        private readonly IUtilsHelpers _utilsHelpers;
        private readonly IRepository<Destino> _destinoRepository;
        private readonly IServicioHelpers _servicioHelpers;
        private readonly IRepository<Campanya> _campanyaRepository;
        private readonly IRepository<Servicio> _servicioRespository;
        private readonly IJolideyApiRepository _jolideyApiRepository;
        private readonly IRepository<Alojamiento_Integracion3> _alojamientoIntegracionRepository;
        private readonly IRepository<Alojamiento_Habitacion> _alojamientoHabitacionRepository;
        private readonly IRepository<Servicio_Habitacion> _servicioHabitacionRepository;
        private readonly IRepository<Pais> _paisRepository;
        private readonly MapaWebController _mapaWebController;
        private readonly IConfiguration _configuration;
        //private readonly TraceRepositorie _traceRepositorie;

        public CargarOfertaController(
            IRepository<Idioma> idiomaRepository,
            IRepository<Tipo_Servicio> tipo_servicioRepository,
            IRepository<Proveedor> proveedorRepository,
            IRepository<Alojamiento> alojamientoRepository,
            IRepository<Alojamiento_Habitacion> alojamiento_habitacionRepository,
            IRepository<Regimen> regimenRepository,
            IRepository<Estacion> estacionRepository,
            IRepository<Tasa> tasaRepository,
            IUtilsHelpers utilsHelpers,
            IRepository<Destino> destinoRepository,
            IServicioHelpers servicioHelpers,
            IRepository<Campanya> campanyaRepository,
            IRepository<Servicio> servicioRespository,
            IJolideyApiRepository jolideyApiRepository,
            IRepository<Alojamiento_Integracion3> alojamientoIntegracionRepository,
            IRepository<Alojamiento_Habitacion> alojamientoHabitacionRepository,
            IRepository<Servicio_Habitacion> servicioHabitacionRepository,
            IRepository<Pais> paisRepository,
            IConfiguration configuration,
            MapaWebController mapaWebController,
            IConfiguration configuratio)
           // TraceRepositorie traceRepositorie)
        {
            _idiomaRepository = idiomaRepository;
            _tipo_servicioRepository = tipo_servicioRepository;
            _proveedorRepository = proveedorRepository;
            _alojamientoRepository = alojamientoRepository;
            _alojamiento_habitacionRepository = alojamiento_habitacionRepository;
            _regimenRepository = regimenRepository;
            _estacionRepository = estacionRepository;
            _tasaRepository = tasaRepository;
            _utilsHelpers = utilsHelpers;
            _destinoRepository = destinoRepository;
            _servicioHelpers = servicioHelpers;
            _campanyaRepository = campanyaRepository;
            _servicioRespository = servicioRespository;
            _jolideyApiRepository = jolideyApiRepository;
            _alojamientoIntegracionRepository = alojamientoIntegracionRepository;
            _alojamientoHabitacionRepository = alojamientoHabitacionRepository;
            _servicioHabitacionRepository = servicioHabitacionRepository;
            _paisRepository = paisRepository;
            _mapaWebController = mapaWebController;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _configuration = configuration;
          //  _traceRepositorie = traceRepositorie;
        }
        public async Task<IActionResult> Index()
        {
            //Circuito 
            using var connection = new SqlConnection(_connectionString);

            var circuitos = await connection.QueryAsync<string>(@"
        SELECT DISTINCT nombre_circuito 
        FROM ParceVDT.dbo.circuito 
        ORDER BY nombre_circuito");

            ViewBag.NombreCircuitos = new SelectList(circuitos);
            var excluirIds = new List<int> { 339, 590, 401, 591 };
            var idiomas = await _idiomaRepository.GetAllAsync();
            var tipos_servicios = await _tipo_servicioRepository.GetAllAsync();
            //var proveedores = await _proveedorRepository.GetAllAsync();

            var proveedores = (await _proveedorRepository.GetAllAsync())
                .Where(p => p.Id_Proveedor != "339" && p.Id_Proveedor != "590" && p.Id_Proveedor != "401" && p.Id_Proveedor != "591")
                .ToList();










            var Estaciones = await _estacionRepository.GetAllAsync();
            var EstacionesAero = Estaciones.Where(a => a.Id_Tipo_Estacion == "AEROPUERTO").ToList();
            var proveedoresAero = proveedores.Where(a => a.Id_Tipo_Proveedor == "AEROLINEA").ToList();
            // Filtrar alojamientos por idioma "ES"
            var alojamientos = await _alojamientoRepository.GetAllAsync();
            var alojamientosFiltrados = alojamientos.Where(a => a.Id_Idioma == "ES").ToList();

            // Filtrar régimen por idioma "ES"
            var regimen = await _regimenRepository.GetAllAsync();
            var regimenFiltrados = regimen.Where(r => r.Id_Idioma == "ES").ToList();

            // Filtrar destinos por idioma "ES"
            var destinos = await _destinoRepository.BuscarAsync("id_idioma ='ES'");
            //var destinosFiltrados = destinos.Where(d => d.Id_Idioma == "ES").ToList();

            // Filtrar campañas por idioma "ES"
            var campanyas = await _campanyaRepository.GetAllAsync();
            //var campanyasFiltradas = campanyas.Where(c => c.Id_Idioma == "ES").ToList();

            // Obtener solo un destino por grupo (manteniendo el filtro de idioma "ES")
            var origenesFiltrados = destinos
                .GroupBy(d => d.Id_Destino)
                .Select(g => g.First())
                .ToList();

            // Obtener solo un destino por grupo (manteniendo el filtro de idioma "ES")
            var AeropuertosFiltrados = EstacionesAero
                .GroupBy(d => d.Id_Estacion)
                .Select(g => g.First())
                .ToList();

            var AerolineasFiltrados = proveedoresAero
                .GroupBy(d => d.Id_Proveedor)
                .Select(g => g.First())
                .ToList();

            var tipoServicioSeleccionado = tipos_servicios.FirstOrDefault(t => t.Id_Tipo_Servicio == "Circuito")?.Id_Tipo_Servicio;

            var model = new CargarOfertaViewModel
            {
                Idiomas = new SelectList(idiomas, "Id_Idioma", "Nombre", "ES"),
                Tipos_Servicios = new SelectList(tipos_servicios, "Id_Tipo_Servicio", "Id_Tipo_Servicio", tipoServicioSeleccionado),
                Proveedores = new SelectList(proveedores, "Id_Proveedor", "Nombre"),
                Alojamientos = new SelectList(alojamientosFiltrados, "Id_Alojamiento", "Nombre"),
                Regimenes = new SelectList(regimenFiltrados, "Id_Regimen", "Descripcion"),
                Origenes = new SelectList(origenesFiltrados, "Id_Destino", "Id_Destino"),
                CampanyasList = new SelectList(campanyas, "Id_Campanya", "Nombre"),
                Estaciones = new SelectList(AeropuertosFiltrados, "Id_Estacion", "Nombre"),
                Aerolineas = new SelectList(AerolineasFiltrados, "Id_Proveedor", "Nombre")
            };

            return View(model);
        }


        public IActionResult FinalizarCarga()
        {
            return View();
        }

        //[HttpGet]
        //public IActionResult GenerarIdOferta()
        //{
        //    // Generar un número aleatorio de 8 dígitos
        //    Random random = new Random();
        //    int nuevoIdOferta = random.Next(10000000, 99999999); // Número entre 10000000 y 99999999

        //    return Ok(new { idOferta = nuevoIdOferta });
        //}

        [HttpGet]
        public async Task<IActionResult> GenerarIdOferta()
        {
            try
            {


                using (var dbConnection = new SqlConnection(_connectionString))
                {
                    await dbConnection.OpenAsync();
                    var query = "SELECT MAX(id_servicio) FROM [ParceVDT].[dbo].[servicio]";
                    var ultimoId = await dbConnection.QuerySingleOrDefaultAsync<int?>(query);
                    int nuevoId = (ultimoId ?? 0) + 1;

                    return Ok(new { idOferta = nuevoId });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }





        // Función para obtener Destinos y Categoria por el Alojamiento. 
        [HttpGet]
        public async Task<IActionResult> ObtenerDetallesPorAlojamiento(int idAlojamiento)
        {
            Console.WriteLine($"📌 Solicitud recibida con idAlojamiento: {idAlojamiento}");

            var alojamiento = await _alojamientoRepository.ObtenerPorIdAsync(idAlojamiento, "Id_Alojamiento");

            if (alojamiento == null)
            {
                Console.WriteLine("⚠️ Alojamiento no encontrado.");
                return NotFound(new { mensaje = "Alojamiento no encontrado." });
            }

            Console.WriteLine($"✅ Datos obtenidos - id_destino: {alojamiento.Id_Destino}, categoría: {alojamiento.Categoria}");

            return Ok(new
            {
                id_destino = string.IsNullOrWhiteSpace(alojamiento.Id_Destino) ? "Sin destino" : alojamiento.Id_Destino,
                categoria = string.IsNullOrWhiteSpace(alojamiento.Categoria) ? "Sin categoría" : alojamiento.Categoria
            });
        }


        [HttpGet]
        public async Task<IActionResult> ObtenerHabitacionesPorAlojamiento(int idAlojamiento)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                                    SELECT MIN(id_habitacion) AS IdHabitacion, nombre
                                    FROM ParceVDT.dbo.alojamiento_habitacion
                                    WHERE id_alojamiento = @idAlojamiento 
                                    AND id_idioma = 'ES'
                                    GROUP BY nombre;";

                var habitaciones = await connection.QueryAsync(query, new { idAlojamiento });

                // 📌 Verificar datos en consola del servidor
                Console.WriteLine($"🔍 Total habitaciones obtenidas: {habitaciones.Count()}");
                foreach (var h in habitaciones)
                {
                    Console.WriteLine($"🛏️ ID: {h.IdHabitacion}, Nombre: {h.nombre}");
                }

                return Json(habitaciones);
            }
        }


        public async Task<IActionResult> ObtenerCampanas()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                                    SELECT 
                                        id_campanya AS IdCampanya, 
                                        nombre 
                                    FROM ParceVDT.dbo.campanya";

                var campanas = await connection.QueryAsync(query);

                return Json(campanas);
            }
        }


        [HttpGet]
        public async Task<IActionResult> ObtenerAerolineas()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                                SELECT DISTINCT 
                                    id_proveedor AS IdProveedor, 
                                    nombre 
                                    FROM ParceVDT.dbo.proveedor
                                    WHERE id_tipo_proveedor = 'AEROLINEA'";  // Filtra solo aerolíneas

                var aerolineas = await connection.QueryAsync(query);

                return Json(aerolineas);
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerAeropuertos(string pais)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @$"
                      SELECT DISTINCT id_estacion, nombre
                                FROM ParceVDT.dbo.estacion
                                WHERE id_tipo_estacion = 'AEROPUERTO' AND id_pais = @pais";

                var aeropuertos = await connection.QueryAsync<EstacionViewModel>(query, new { pais });

                return Json(aeropuertos);
            }
        }


        [HttpGet]
        public async Task<IActionResult> ObtenerAeropuertosDestino(string pais)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @$"
                      SELECT DISTINCT id_estacion, nombre
                                FROM ParceVDT.dbo.estacion
                                WHERE id_tipo_estacion = 'AEROPUERTO' AND id_pais = @pais";

                var aeropuertosDestino = await connection.QueryAsync<EstacionViewModel>(query, new { pais });

                return Json(aeropuertosDestino);
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerPaisByDestino(string destino)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @$"
                      SELECT ID_PAIS 
                      FROM destino 
                      WHERE id_idioma = 'ES' AND id_destino = @destino";

                var pais = await connection.QueryFirstOrDefaultAsync<string>(query, new { destino });

                return Content(pais);
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerMonedas()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT DISTINCT id_moneda, nombre
                    FROM ParceVDT.dbo.moneda";  // Filtra todas las monedas disponibles

                var monedas = await connection.QueryAsync(query);

                return Json(monedas);
            }
        }



        [HttpGet]
        public async Task<IActionResult> ObtenerSuplementos()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"
            SELECT DISTINCT 
                id_tasa AS IdTasa 
            FROM ParceVDT.dbo.tasa
            WHERE id_tasa IS NOT NULL 
              AND id_idioma = 'ES';";

                var suplementos2 = await connection.QueryAsync(query);

                Console.WriteLine("Suplementos obtenidos:");
                foreach (var suplemento2 in suplementos2)
                {
                    Console.WriteLine($"IdTasa: {suplemento2.IdTasa}");
                }

                return Json(suplementos2);
            }
        }







        [HttpGet]
        public async Task<IActionResult> ObtenerCircuitosUnicos()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"
            SELECT DISTINCT id
            FROM ParceVDT.dbo.circuito
            WHERE id IS NOT NULL AND id <> ''
            ORDER BY id;";

                var circuitos = await connection.QueryAsync<string>(query);

                return Json(circuitos); // Devuelve lista como: [ "ARodriguez-05-09-2025", "OtroID", ... ]
            }
        }













        public async Task<IActionResult> CargarServices([FromBody] CargaViewModel model)
        {
            int count = 0;

            //COPIA:    //Inicio
            if (model.Id_Tipo_Servicio == "Oferta")
            {
                // ⬇️ DATOS PARA EL HISTORIA DE CARGA
                // ⬇️ DATOS PARA EL HISTORIAL DE CARGA
                //        using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                //        {
                //            string query = @"
                //INSERT INTO log_carga_newblue (
                //    origen, destino, campayas, regimenes, descuento_agencia, 
                //    descuento_travelplan, noches, fecha_inicio, fecha_fin, 
                //    dias_habiles, usuario, codigo_oferta, mantenimiento
                //)
                //VALUES (
                //    @origen, @destino, @campanyas, @regimenes, @descAgencia, 
                //    @descTravel, @noches, @inicio, @fin, @dias, @usuario, @codigo, @mantenimiento
                //);";

                //            await connection.ExecuteAsync(query, new
                //            {
                //                origen = model.Id_Origen,
                //                destino = model.Id_Destino,
                //                campanyas = string.Join(",", model.Campañas?.Select(c => c.Id_Campanya) ?? new List<string>()),
                //                regimenes = string.Join(",", model.Hoteles?
                //                                            .Where(h => !string.IsNullOrEmpty(h.Id_Regimen))
                //                                            .Select(h => h.Id_Regimen)
                //                                            .Distinct() ?? new List<string>()),
                //                descAgencia = model.Descuento ?? 0, // descuento_agencia = Descuento
                //                descTravel = 0, // No está en el model, se puede dejar fijo en 0 o agregar propiedad si aplica
                //                noches = model.Hoteles?.FirstOrDefault()?.Noches ?? 0, // Primera cantidad de noches disponible
                //                inicio = model.Desde,
                //                fin = model.Hasta,
                //                dias = (model.Hasta - model.Desde)?.Days ?? 0, // Diferencia de días entre Desde y Hasta
                //                usuario = User.Identity?.Name ?? "SIN USUARIO",
                //                codigo = model.CodigoServicio, // puede ser null
                //                mantenimiento = "Carga Manual - " + (model.Id_Proveedor ?? "SIN PROVEEDOR")

                //            });
                //        }

                foreach (var campanya in model.Campañas)
                {
                    // Declarar primero
                    string idiomaCampanya;

                    int codigoCampanya = int.Parse(campanya.Id_Campanya);

                    using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                    {
                        idiomaCampanya = await connection.QueryFirstOrDefaultAsync<string>(
                            "SELECT id_idioma FROM campanya WHERE id_campanya = @IdCampanya",
                            new { IdCampanya = codigoCampanya }
                        ) ?? "ES";
                    }



                    int id_servicio = 0;
                    foreach (var precio in model.Precios)
                    {
                        //Crear el servicio 
                        id_servicio = await _servicioHelpers.CrearServicioAsync(new ServicioViewModel
                        {
                            Id_Tipo_Servicio = model.Id_Tipo_Servicio.ToUpper(),
                            Id_Idioma = idiomaCampanya,

                            Id_Moneda = model.Divisa.ToString(),
                            Id_Campanya = (short)int.Parse(campanya.Id_Campanya),
                            Id_Proveedor = model.Id_Proveedor,
                            Apertura = DateTime.Now,
                            Usuario = User.Identity.Name,
                            Precio_Base = Convert.ToDecimal(precio.PrecioBase),
                            Descuento = Convert.ToDecimal(model.Descuento),
                            Nota = "",
                            Activo = true,
                            Noches = (short)(model.Hoteles.Sum(h => h.Noches) ?? 0),
                            Precio_Mas_Menos = 0,
                            Codigo = model.CodigoServicio ?? "",
                            Nombre = model.ofertaEspecial ?? "",
                            Baja = new DateTime(2060, 12, 12)
                        });





                        //var codigoGenerado = model.CodigoServicio ?? "";


                        // ⬇️ ACTUALIZAR el código de oferta en el último log insertado
                        //                using (var connection2 = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                        //                {
                        //                    string updateQuery = @"
                        //UPDATE log_carga_newblue
                        //SET codigo_oferta = @codigo
                        //WHERE id_log = (
                        //    SELECT TOP 1 id_log
                        //    FROM log_carga_newblue
                        //    WHERE usuario = @usuario
                        //      AND mantenimiento = @mantenimiento
                        //    ORDER BY fecha_carga DESC
                        //);";

                        //                    await connection2.ExecuteAsync(updateQuery, new
                        //                    {
                        //                        codigo = codigoGenerado,
                        //                        usuario = User.Identity?.Name ?? "SIN USUARIO",
                        //                        mantenimiento = "Carga Manual - " + (model.Id_Proveedor ?? "SIN PROVEEDOR")
                        //                    });
                        //                }
                        foreach (var hotel in model.Hoteles)
                        {





                            try
                            {
                                await _servicioHelpers.CrearServicioHotelAsync(new Servicio_DetalleViewModel
                                {
                                    Id_Servicio = id_servicio,
                                    Id_Alojamiento = (int)hotel.Id_Alojamiento,
                                    Id_Idioma = idiomaCampanya,

                                    Desde = precio.FechaDesde,
                                    Hasta = precio.FechaHasta,
                                    Noches = hotel.Noches ?? 0,
                                    Id_Regimen = hotel.Id_Regimen,
                                    Hora_Desde = "",
                                    Hora_Hasta = "",
                                });
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("❌ Error al crear el servicio de hotel:");
                                Console.WriteLine(ex.Message);

                                // Opcional: registrar detalles más completos si estás usando un logger
                                // _logger.LogError(ex, "Error al crear el servicio de hotel con ID: {Id_Servicio}", id_servicio);
                            }











                            if (hotel.Habitaciones != null)
                            {
                                foreach (var alojamiento in hotel.Habitaciones)
                                {
                                    var habitacionDb = await _alojamientoHabitacionRepository
                                        .BuscarAsync($"id_alojamiento={hotel.Id_Alojamiento}"); //ERROR AQUI: 

                                    if (!habitacionDb.Any()) //Error
                                    {
                                        var habitacionExist =
                                            await _alojamientoHabitacionRepository.BuscarAsync(
                                                $"id_alojamiento={hotel.Id_Alojamiento}");
                                        if (habitacionExist.Any())
                                        {
                                            await _alojamientoHabitacionRepository.AgregarAsync(new Alojamiento_Habitacion
                                            {
                                                Id_Alojamiento = (int)hotel.Id_Alojamiento,
                                                Id_Habitacion =
                                                    await _alojamientoHabitacionRepository
                                                        .ObtenerUltimoIdAsync("id_habitacion"),
                                                Id_Idioma = idiomaCampanya,

                                                Codigo = habitacionExist.First().Codigo,
                                                Nombre = habitacionExist.First().Nombre,
                                                Grupo = habitacionExist.First().Grupo,
                                                Precio = (double)alojamiento.Id_PrecioHabitacion,

                                            });

                                        }


                                    }

                                    await _servicioHabitacionRepository.AgregarAsync(new Servicio_Habitacion
                                    {
                                        Id_Servicio = id_servicio,
                                        Id_Alojamiento = (int)hotel.Id_Alojamiento,
                                        Id_Idioma = idiomaCampanya,
                                        Id_Habitacion = Convert.ToInt32(alojamiento.Id_Habitacion ?? 0),
                                        Precio = Convert.ToDecimal(alojamiento.Id_PrecioHabitacion),
                                        Secuencia = 1
                                    });


                                }
                            }


                        }

                        short i = 1;
                        var origenV =
                            await _estacionRepository.ObtenerPorIdAsync(model.Segmentos[0].AeropuertoOrigen, "id_estacion");
                        var destinoV =
                            await _estacionRepository.ObtenerPorIdAsync(model.Segmentos[0].AeropuertoDestino, "id_estacion");
                        int Segmneto1 = model.Segmneto1 ?? 0;
                        // var regreso = precio.FechaDesde.AddDays(Segmneto1).ToString("yyyy-MM-dd");
                        try
                        {
                            if (string.IsNullOrEmpty(destinoV?.Id_Pais))
                            {
                                TempData["Error"] = "⚠️ Destino no se tomó bien. El país de destino está vacío o no se reconoció.";
                                return RedirectToAction("Index");
                            }

                            await _servicioHelpers.CrearSerivioItinerarioAsync(new Servicio_ItinerarioViewModel
                            {
                                Id_Proveedor = model.Id_Proveedor,
                                Id_Estacion_Origen = origenV.Id_Estacion,
                                Origen = origenV.Id_Destino,
                                Id_Pais_Origen = origenV.Id_Pais,
                                Id_Pais_Destino = destinoV.Id_Pais,
                                Id_Destino = destinoV.Id_Destino,
                                Id_Estacion_Destino = destinoV.Id_Estacion,
                                Id_Idioma = "ES",

                                Clase = model.Segmentos[0].Clase,
                                Conexion = (model.Segmentos[0].Conexion ?? 0) == 1,
                                Id_Servicio = id_servicio,
                                Fecha_Salida = precio.FechaDesde.ToString("yyyy-MM-dd"),
                                Fecha_Regreso = precio.FechaDesde.AddDays(Segmneto1).ToString("yyyy-MM-dd"),
                                Hora_Salida = model.Segmentos[0].HoraSalida.Replace(":", ""),
                                Hora_Regreso = model.Segmentos[0].HoraLlegada.Replace(":", "")
                            });
                        }
                        catch (Exception ex)
                        {
                            TempData["Error"] = $"❌ Error al crear el itinerario: {ex.Message}";
                            return RedirectToAction("Index");
                        }

                        int totalNoches = model.Hoteles.Sum(h => h.Noches ?? 0);
                        int Segmneto2 = model.Segmneto2 ?? 0;

                        await _servicioHelpers.CrearSerivioItinerarioAsync(new Servicio_ItinerarioViewModel
                        {
                            Id_Proveedor = model.Id_Proveedor,
                            Id_Estacion_Origen = destinoV.Id_Estacion,
                            Origen = destinoV.Id_Destino,
                            Id_Pais_Origen = destinoV.Id_Pais,
                            Id_Pais_Destino = origenV.Id_Pais,
                            Id_Destino = origenV.Id_Destino,
                            Id_Estacion_Destino = origenV.Id_Estacion,
                            Id_Idioma = "ES",

                            Clase = model.Segmentos[1].Clase,
                            Conexion = (model.Segmentos[1].Conexion ?? 0) == 1,
                            Id_Servicio = id_servicio,
                            Fecha_Salida = precio.FechaDesde.AddDays(totalNoches + Segmneto1).ToString("yyyy-MM-dd"),
                            Fecha_Regreso = precio.FechaDesde.AddDays(totalNoches + Segmneto1 + Segmneto2).ToString("yyyy-MM-dd"),
                            Hora_Salida = model.Segmentos[1].HoraSalida.Replace(":", ""), //
                            Hora_Regreso = model.Segmentos[1].HoraLlegada.Replace(":", "") // Se agrego las Horas de regreso
                        });


                        foreach (var suplemento in model.Suplementos)
                        {
                            await _servicioHelpers.CrearServicioSuplementoAsync(new Servicio_TasaViewModel
                            {
                                Id_Idioma = idiomaCampanya,

                                Id_Servicio = id_servicio,
                                Id_Tasa = suplemento.Id_Tasa,
                                Valor = (decimal)suplemento.Id_TasaPorcentajes,
                            });

                        }

                        await _servicioHelpers.InsertarNotas(model.Notas, id_servicio);

                        //Guardar trace de seguridad
                        //await _traceRepositorie.CreateTraceAsync(new TraceDeal()
                        //{
                        //    fk_servicio = id_servicio,
                        //    type = "Oferta",
                        //    username = User.Identity.Name ?? "No identificado",
                        //    idioma = idiomaCampanya,
                        //    precio = precio.PrecioBase,
                        //    fecha_ida = precio.FechaDesde,
                        //    fecha_vuelta = precio.FechaHasta,
                        //    segmento_ida = Segmneto1,
                        //    segmento_vuelta = Segmneto2,
                        //    total_noches = totalNoches,
                        //    Hoteles = model.Hoteles.Select(h => new HotelTrace
                        //    {
                        //        hotel = h.Id_Alojamiento.ToString(),
                        //        regimen = h.Id_Regimen,
                        //        noches = h.Noches ?? 0,
                        //        habitacion = h.Habitaciones?.FirstOrDefault()?.Id_Habitacion ?? 0,
                        //        precio = h.Habitaciones?.FirstOrDefault()?.Id_PrecioHabitacion
                        //    })

                        //});
                        id_servicio++;

                    }

                    string id_Alojamiento1 = await _servicioHelpers.ObtenerDestinoByHotelId((int)model.Hoteles[0].Id_Alojamiento);

                    var origenV1 = await _estacionRepository.ObtenerPorIdAsync(model.Segmentos[0].AeropuertoOrigen, "id_estacion");
                    var destinoV1 = await _estacionRepository.ObtenerPorIdAsync(model.Segmentos[0].AeropuertoDestino, "id_estacion");

                    //await _servicioHelpers.ActualizarInicio(new InicioViewModel
                    //{
                    //    idCampanya = int.Parse(campanya.Id_Campanya),
                    //    idIdioma = idiomaCampanya,
                    //    idMoneda = model.Divisa,
                    //    origen = model.Id_Origen,
                    //    tipoServicio = model.Id_Tipo_Servicio,
                    //    destino = model.Id_Destino,
                    //    idPaisOrigen = origenV1.Id_Pais,
                    //});

                    await _servicioHelpers.ActualizaAlojamientoDestino(new AlojamientoDestinoViewModel
                    {
                        idIdioma = idiomaCampanya,
                        idTipoServicio = model.Id_Tipo_Servicio,
                        idCampanya = int.Parse(campanya.Id_Campanya),
                        idMoneda = model.Divisa,
                        idPaisOrigen = origenV1.Id_Pais,
                        idOrigen = model.Id_Origen,
                        idPaisDestino = destinoV1.Id_Pais,
                        idDestino = model.Id_Destino,
                    });

                    // Usar el mapeo para obtener el nombre del contenedor según el destino
                    string nombreContenedor = DestinosMapaWeb.ObtenerContenedor(model.Id_Destino);

                    if (!string.IsNullOrWhiteSpace(nombreContenedor))
                    {
                        // Obtener el ID del contenedor usando el nombre obtenido del mapeo
                        // Si el mapeo devuelve vacío, se pasa una cadena vacía a ObtenerIdContenedor
                        var idContenedor = await _mapaWebController.ObtenerIdContenedor(nombreContenedor);

                        // Obtener siguiente posición de home contenido
                        var resultadoPosicion = await _mapaWebController.GetSiguientePosicionHome(
                            idContenedor: idContenedor,
                            idIdioma: idiomaCampanya
                        );

                        // Extraer la posición del resultado JSON
                        int nuevaPosicion = 1;
                        if (resultadoPosicion is JsonResult jsonResultPosicion)
                        {
                            var valorJson = jsonResultPosicion.Value as dynamic;
                            if (valorJson?.success == true)
                            {
                                nuevaPosicion = valorJson.posicion;
                            }
                        }

                        // Insertar en home_contenido
                        await _mapaWebController.InsertarHomeContenido(new HomeContenidoViewModel
                        {
                            IdIdioma = idiomaCampanya,
                            IdContenedor = idContenedor,
                            IdCampanya = int.Parse(campanya.Id_Campanya),
                            IdMoneda = model.Divisa,
                            IdPaisOrigen = origenV1.Id_Pais,
                            Origen = model.Id_Origen,
                            IdDestino = model.Id_Destino,
                            Posicion = nuevaPosicion,
                            OfertaEspecial = false
                        });

                    }


                }
                return Ok("Exitoso");
            }
            //Fin OFERTA





            //Inicio Combinados
            else if (model.Id_Tipo_Servicio == "Combinado")
            {
                var idiomas = new List<string> { "ES", "FR", "IT", "PT", "US", "RO" };

                foreach (var idioma in idiomas)
                {
                    model.Id_Idioma = idioma;

                    int id_servicio = 0;

                    List<string> destinos = new List<string>();
                    List<string> paises = new List<string>();

                    var origenV1 = await _estacionRepository.ObtenerPorIdAsync(model.Segmentos[0].AeropuertoOrigen, "id_estacion");
                    var destinoV1 = await _estacionRepository.ObtenerPorIdAsync(model.Segmentos[0].AeropuertoDestino, "id_estacion");

                    foreach (var hotel in model.Hoteles)
                    {
                        destinos.Add(hotel.Id_Destino);

                    }


                    try//***********************REVISAR
                    {
                        foreach (var hotel in model.Hoteles)
                        {
                            // ⚠️ Verificamos si destinoV1 o su Id_Pais es null
                            if (destinoV1 == null || string.IsNullOrEmpty(destinoV1.Id_Pais))
                            {
                                throw new Exception("El destino no tiene un país válido.");
                            }

                            paises.Add(destinoV1.Id_Pais);
                        }
                    }
                    catch (Exception ex)
                    {
                        TempData["Error"] = "❌ No se pudo obtener el país del destino. Verifique si el destino está bien cargado.";
                        return RedirectToAction("Index"); // Esto interrumpe antes del return Ok()
                    }


                    string paisesTemplate = string.Join(" / ", paises);


                    foreach (var precio in model.Precios)
                    {
                        //Crear el servicio 
                        id_servicio = await _servicioHelpers.CrearServicioAsync(new ServicioViewModel
                        {
                            Id_Tipo_Servicio = model.Id_Tipo_Servicio.ToUpper(),
                            Id_Idioma = model.Id_Idioma,
                            Id_Moneda = model.Divisa.ToString(),
                            Id_Campanya = 16,
                            Id_Proveedor = model.Id_Proveedor,
                            Apertura = DateTime.Now,
                            Usuario = User.Identity.Name,
                            Precio_Base = Convert.ToDecimal(precio.PrecioBase),
                            Descuento = Convert.ToDecimal(model.Descuento),
                            Nota = "",
                            Activo = true,
                            Noches = (short)(model.Hoteles.Sum(h => h.Noches) ?? 0),
                            Precio_Mas_Menos = 0,
                            Codigo = model.CodigoServicio ?? "",
                            Nombre = model.ofertaEspecial ?? "",
                            Baja = new DateTime(2060, 12, 12)
                        });

                        foreach (var hotel in model.Hoteles)
                        {
                            await _servicioHelpers.CrearServicioHotelAsync(new Servicio_DetalleViewModel
                            {
                                Id_Servicio = id_servicio,
                                Id_Alojamiento = (int)hotel.Id_Alojamiento,
                                Id_Idioma = model.Id_Idioma,
                                Desde = precio.FechaDesde,
                                Hasta = precio.FechaHasta,
                                Noches = hotel.Noches ?? 0,
                                Id_Regimen = hotel.Id_Regimen,
                                Hora_Desde = "",
                                Hora_Hasta = "",
                            });

                            if (hotel.Habitaciones != null)
                            {
                                foreach (var alojamiento in hotel.Habitaciones)
                                {
                                    var habitacionDb = await _alojamientoHabitacionRepository
                                        .BuscarAsync($"id_alojamiento={hotel.Id_Alojamiento}"); //ERROR AQUI: 

                                    if (!habitacionDb.Any()) //Error
                                    {
                                        var habitacionExist =
                                            await _alojamientoHabitacionRepository.BuscarAsync(
                                                $"id_alojamiento={hotel.Id_Alojamiento}");
                                        if (habitacionExist.Any())
                                        {
                                            await _alojamientoHabitacionRepository.AgregarAsync(new Alojamiento_Habitacion
                                            {
                                                Id_Alojamiento = (int)hotel.Id_Alojamiento,
                                                Id_Habitacion =
                                                    await _alojamientoHabitacionRepository.ObtenerUltimoIdAsync("id_habitacion"),
                                                Id_Idioma = model.Id_Idioma,
                                                Codigo = habitacionExist.First().Codigo,
                                                Nombre = habitacionExist.First().Nombre,
                                                Grupo = habitacionExist.First().Grupo,
                                                Precio = (double)alojamiento.Id_PrecioHabitacion,

                                            });

                                        }


                                    }

                                    await _servicioHabitacionRepository.AgregarAsync(new Servicio_Habitacion
                                    {
                                        Id_Servicio = id_servicio,
                                        Id_Alojamiento = (int)hotel.Id_Alojamiento,
                                        Id_Idioma = model.Id_Idioma,
                                        Id_Habitacion = Convert.ToInt32(alojamiento.Id_Habitacion ?? 0),
                                        Precio = Convert.ToDecimal(alojamiento.Id_PrecioHabitacion),
                                        Secuencia = 1
                                    });


                                }
                            }

                        }
                        short i = 1;
                        var origenV = await _estacionRepository.ObtenerPorIdAsync(model.Segmentos[0].AeropuertoOrigen, "id_estacion");
                        var destinoV = await _estacionRepository.ObtenerPorIdAsync(model.Segmentos[0].AeropuertoDestino, "id_estacion");
                        int Segmneto1 = model.Segmneto1 ?? 0;
                        await _servicioHelpers.CrearSerivioItinerarioAsync(new Servicio_ItinerarioViewModel
                        {
                            Id_Proveedor = model.Id_Proveedor,
                            Id_Estacion_Origen = origenV.Id_Estacion,
                            Origen = origenV.Id_Destino,
                            Id_Pais_Origen = origenV.Id_Pais,
                            Id_Pais_Destino = destinoV.Id_Pais,
                            Id_Destino = destinoV.Id_Destino,
                            Id_Estacion_Destino = destinoV.Id_Estacion,
                            Id_Idioma = "ES",
                            Clase = model.Segmentos[0].Clase,
                            Conexion = (model.Segmentos[0].Conexion ?? 0) == 1,
                            Id_Servicio = id_servicio,
                            Fecha_Salida = precio.FechaDesde.ToString("yyyy-MM-dd"),
                            Fecha_Regreso = precio.FechaDesde.AddDays(Segmneto1).ToString("yyyy-MM-dd"),

                            Hora_Salida = model.Segmentos[0].HoraSalida.Replace(":", ""),
                            Hora_Regreso = model.Segmentos[0].HoraLlegada.Replace(":", "")
                        });
                        int totalNoches = model.Hoteles.Sum(h => h.Noches ?? 0);
                        int Segmneto2 = model.Segmneto2 ?? 0;

                        await _servicioHelpers.CrearSerivioItinerarioAsync(new Servicio_ItinerarioViewModel
                        {
                            Id_Proveedor = model.Id_Proveedor,
                            Id_Estacion_Origen = destinoV.Id_Estacion,
                            Origen = destinoV.Id_Destino,
                            Id_Pais_Origen = destinoV.Id_Pais,
                            Id_Pais_Destino = origenV.Id_Pais,
                            Id_Destino = origenV.Id_Destino,
                            Id_Estacion_Destino = origenV.Id_Estacion,
                            Id_Idioma = "ES",
                            Clase = model.Segmentos[1].Clase,
                            Conexion = (model.Segmentos[1].Conexion ?? 0) == 1,
                            Id_Servicio = id_servicio,
                            Fecha_Salida = precio.FechaDesde.AddDays(totalNoches + Segmneto1).ToString("yyyy-MM-dd"),
                            Fecha_Regreso = precio.FechaDesde.AddDays(totalNoches + Segmneto1 + Segmneto2).ToString("yyyy-MM-dd"),
                            Hora_Salida = model.Segmentos[1].HoraSalida.Replace(":", ""),
                            Hora_Regreso = model.Segmentos[1].HoraLlegada.Replace(":", "")
                        });

                        //decimal valorTasa = decimal.Parse(model.Tasas);

                        foreach (var suplemento in model.Suplementos)
                        {
                            await _servicioHelpers.CrearServicioSuplementoAsync(new Servicio_TasaViewModel
                            {
                                Id_Idioma = model.Id_Idioma,
                                Id_Servicio = id_servicio,
                                Id_Tasa = suplemento.Id_Tasa,
                                Valor = (decimal)suplemento.Id_TasaPorcentajes,
                            });

                        }

                        await _servicioHelpers.InsertarNotas(model.Notas, id_servicio);

                        //Guardar trace de seguridad
                        //await _traceRepositorie.CreateTraceAsync(new TraceDeal()
                        //{
                        //    fk_servicio = id_servicio,
                        //    type = "Combinado",
                        //    username = User.Identity.Name ?? "No identificado",
                        //    idioma = idioma,
                        //    precio = precio.PrecioBase,
                        //    fecha_ida = precio.FechaDesde,
                        //    fecha_vuelta = precio.FechaHasta,
                        //    segmento_ida = Segmneto1,
                        //    segmento_vuelta = Segmneto2,
                        //    total_noches = totalNoches,
                        //    Hoteles = model.Hoteles.Select(h => new HotelTrace
                        //    {
                        //        hotel = h.Id_Alojamiento.ToString(),
                        //        regimen = h.Id_Regimen,
                        //        noches = h.Noches ?? 0,
                        //        habitacion = h.Habitaciones?.FirstOrDefault()?.Id_Habitacion ?? 0,
                        //        precio = h.Habitaciones?.FirstOrDefault()?.Id_PrecioHabitacion
                        //    })

                        //});

                        id_servicio++;

                    }

                    string destinosTemplate = await _servicioHelpers.ObtenerDestinosUnidos(id_servicio - 1, 16);

                    //await _servicioHelpers.ActualizarInicio(new InicioViewModel
                    //{
                    //    idCampanya = 16,
                    //    idIdioma = model.Id_Idioma,
                    //    idMoneda = model.Divisa,
                    //    origen = model.Id_Origen,
                    //    tipoServicio = model.Id_Tipo_Servicio,
                    //    destino = $"{destinosTemplate}",
                    //    idPaisOrigen = origenV1.Id_Pais,
                    //});

                    await _servicioHelpers.ActualizaAlojamientoCombinado(new AlojamientoCombinadoViewModel()
                    {
                        IdIdioma = model.Id_Idioma,
                        IdTipoServicio = model.Id_Tipo_Servicio,
                        IdCampanya = 16,
                        IdMoneda = model.Divisa,
                        IdPaisOrigen = origenV1.Id_Pais,
                        IdOrigen = model.Id_Origen,
                        IdPaisDestino = $"{paisesTemplate}",
                        IdDestino = $"{destinosTemplate}"
                    });

                    // Obtener el ID del contenedor de Combinado
                    var idContenedor = await _mapaWebController.ObtenerIdContenedor("Combinado");

                    // Obtener siguiente posición de home contenido
                    var resultadoPosicion = await _mapaWebController.GetSiguientePosicionHome(
                        idContenedor: idContenedor,
                        idIdioma: model.Id_Idioma
                    );

                    // Extraer la posición del resultado JSON
                    int nuevaPosicion = 1;
                    if (resultadoPosicion is JsonResult jsonResultPosicion)
                    {
                        var valorJson = jsonResultPosicion.Value as dynamic;
                        if (valorJson?.success == true)
                        {
                            nuevaPosicion = valorJson.posicion;
                        }
                    }

                    // Insertar en home_contenido
                    await _mapaWebController.InsertarHomeContenido(new HomeContenidoViewModel
                    {
                        IdIdioma = model.Id_Idioma,
                        IdContenedor = idContenedor,
                        IdCampanya = 16,
                        IdMoneda = model.Divisa,
                        IdPaisOrigen = origenV1.Id_Pais,
                        Origen = model.Id_Origen,
                        IdDestino = destinosTemplate,
                        Posicion = nuevaPosicion,
                        OfertaEspecial = false
                    });
                }
                return Ok("Exitoso");


            } //Fin combinados 








            //else if (model.Id_Tipo_Servicio == "Circuito")
            //{
            //    int id_servicio = 1;
            //    var origenV1 = await _estacionRepository.ObtenerPorIdAsync(model.Segmentos[0].AeropuertoOrigen, "id_estacion");
            //    var destinoV1 = await _estacionRepository.ObtenerPorIdAsync(model.Segmentos[0].AeropuertoDestino, "id_estacion");
            //    foreach (var precio in model.Precios)
            //    {
            //        var destinosList = model.Id_Destino.Split('/').ToList();
            //        //Crear el servicio 
            //        id_servicio = await _servicioHelpers.CrearServicioAsync(new ServicioViewModel
            //        {
            //            Id_Tipo_Servicio = model.Id_Tipo_Servicio.ToUpper(),
            //            Id_Idioma = model.Id_Idioma,
            //            Id_Moneda = model.Divisa.ToString(),
            //            Id_Campanya = 1,
            //            Id_Proveedor = model.Id_Proveedor,
            //            Apertura = DateTime.Now,
            //            Usuario = User.Identity.Name,
            //            Precio_Base = Convert.ToDecimal(precio.PrecioBase),
            //            Descuento = Convert.ToDecimal(model.Descuento),
            //            Nota = "",
            //            Activo = true,
            //            Noches = model.Hoteles[0].Noches ?? 0,
            //            Precio_Mas_Menos = 0,
            //            Codigo = model.CodigoServicio ?? "",
            //            Nombre = model.ofertaEspecial ?? "",
            //            Baja = new DateTime(2060, 12, 12)
            //        });

            //        foreach (var destino in destinosList)
            //        {
            //            var hoteles = await _servicioHelpers.ObtenerListHotelsByDestinoCircuito(destino.Trim(), model.Id_Idioma);

            //            var tareas = hoteles.Select(hotel => _servicioHelpers.CrearServicioHotelAsync(new Servicio_DetalleViewModel
            //            {
            //                Id_Servicio = id_servicio,
            //                Id_Alojamiento = (int)hotel.Id_Alojamiento,
            //                Id_Idioma = model.Id_Idioma,
            //                Desde = precio.FechaDesde,
            //                Hasta = precio.FechaHasta,
            //                Noches = hotel.Noches ?? 7,
            //                Id_Regimen = "SP",
            //                Hora_Desde = "",
            //                Hora_Hasta = "",
            //            })).ToList();

            //            await Task.WhenAll(tareas);  // Ejecutar todas las tareas en paralelo
            //        }

            //        short noches = model.Hoteles[0].Noches ?? 0;

            //        foreach (var destino in destinosList)
            //        {
            //            var tareas = new List<Task>();

            //            tareas.Add(_servicioHelpers.CrearServicioCircuitoAsync(new Servicio_CircuitoViewModel
            //            {
            //                Id_Servicio = id_servicio,
            //              //  Nombre_Circuito = model.nombre_circuito.Trim(),
            //                Id_Idioma = model.Id_Idioma,
            //                Desde = precio.FechaDesde,
            //                Hasta = precio.FechaDesde.AddDays(noches)
            //            }));

            //            await Task.WhenAll(tareas); // Ejecutar todas las inserciones en paralelo
            //        }










            //        short i = 1;
            //        var origenV = await _estacionRepository.ObtenerPorIdAsync(model.Segmentos[0].AeropuertoOrigen, "id_estacion");
            //        var destinoV = await _estacionRepository.ObtenerPorIdAsync(model.Segmentos[0].AeropuertoDestino, "id_estacion");
            //        int Segmneto1 = model.Segmneto1 ?? 0;
            //        await _servicioHelpers.CrearSerivioItinerarioAsync(new Servicio_ItinerarioViewModel
            //        {
            //            Id_Proveedor = model.Id_Proveedor,
            //            Id_Estacion_Origen = origenV.Id_Estacion,
            //            Origen = origenV.Id_Destino,
            //            Id_Pais_Origen = "CO",
            //            Id_Pais_Destino = "CO",
            //            Id_Destino = destinoV.Id_Destino,
            //            Id_Estacion_Destino = destinoV.Id_Estacion,
            //            Id_Idioma = model.Id_Idioma,
            //            Clase = model.Segmentos[0].Clase,
            //            Conexion = (model.Segmentos[0].Conexion ?? 0) == 1,
            //            Id_Servicio = id_servicio,
            //            Fecha_Salida = precio.FechaDesde.ToString("yyyy-MM-dd"),
            //            Fecha_Regreso = precio.FechaDesde.AddDays(Segmneto1).ToString("yyyy-MM-dd"),
            //            Hora_Salida = model.Segmentos[0].HoraSalida.Replace(":", ""),
            //            Hora_Regreso = model.Segmentos[0].HoraLlegada.Replace(":", "")
            //        });
            //        int totalNoches = model.Hoteles.Sum(h => h.Noches ?? 0);
            //        int Segmneto2 = model.Segmneto2 ?? 0;

            //        await _servicioHelpers.CrearSerivioItinerarioAsync(new Servicio_ItinerarioViewModel
            //        {
            //            Id_Proveedor = model.Id_Proveedor,
            //            Id_Estacion_Origen = destinoV.Id_Estacion,
            //            Origen = destinoV.Id_Destino,
            //            Id_Pais_Origen = "CO",
            //            Id_Pais_Destino = "CO",
            //            Id_Destino = origenV.Id_Destino,
            //            Id_Estacion_Destino = origenV.Id_Estacion,
            //            Id_Idioma = model.Id_Idioma,
            //            Clase = model.Segmentos[1].Clase,
            //            Conexion = (model.Segmentos[1].Conexion ?? 0) == 1,
            //            Id_Servicio = id_servicio,
            //            Fecha_Salida = precio.FechaDesde.AddDays(totalNoches + Segmneto1).ToString("yyyy-MM-dd"),
            //            Fecha_Regreso = precio.FechaDesde.AddDays(totalNoches + Segmneto1 + Segmneto2).ToString("yyyy-MM-dd"),
            //            Hora_Salida = model.Segmentos[1].HoraSalida.Replace(":", ""),
            //            Hora_Regreso = model.Segmentos[1].HoraLlegada.Replace(":", "")
            //        });

            //        foreach (var suplemento in model.Suplementos)
            //        {
            //            await _servicioHelpers.CrearServicioSuplementoAsync(new Servicio_TasaViewModel
            //            {
            //                Id_Idioma = model.Id_Idioma,
            //                Id_Servicio = id_servicio,
            //                Id_Tasa = suplemento.Id_Tasa,
            //                Valor = (decimal)suplemento.Id_TasaPorcentajes,
            //            });

            //        }


            //        await _servicioHelpers.InsertarNotas(model.Notas, id_servicio);
            //        id_servicio++;
            //    }



            //    string destinosUnidos = await _servicioHelpers.ObtenerDestinosUnidos(id_servicio - 1, 17);

            //    await _servicioHelpers.ActualizarInicio(destinoV1.Id_Destino);


            //    await _servicioHelpers.ActualizaAlojamientoCircuito(new AlojamientoCircuitoViewModel()
            //    {
            //        IdIdioma = model.Id_Idioma,
            //        IdTipoServicio = model.Id_Tipo_Servicio,
            //        IdCampanya = 1,
            //        IdMoneda = model.Divisa,
            //        IdPaisOrigen = origenV1.Id_Pais,
            //        IdOrigen = origenV1.Id_Destino,
            //        IdPaisDestino = destinoV1.Id_Pais,
            //        IdDestino = destinoV1.Id_Pais,
            //    });

            //    // Obtener el ID del contenedor de Circuito
            //    //var idContenedor = await _mapaWebController.ObtenerIdContenedor("Circuito");

            //    // Obtener siguiente posición de home contenido
            //    //var resultadoPosicion = await _mapaWebController.GetSiguientePosicionHome(
            //    //    idContenedor: idContenedor,
            //    //    idIdioma: model.Id_Idioma
            //    //);

            //    // Extraer la posición del resultado JSON
            //    //int nuevaPosicion = 1;
            //    //if (resultadoPosicion is JsonResult jsonResultPosicion)
            //    //{
            //    //    var valorJson = jsonResultPosicion.Value as dynamic;
            //    //    if (valorJson?.success == true)
            //    //    {
            //    //        nuevaPosicion = valorJson.posicion;
            //    //    }
            //    //}

            //    //// Insertar en home_contenido
            //    //await _mapaWebController.InsertarHomeContenido(new HomeContenidoViewModel
            //    //{
            //    //    IdIdioma = model.Id_Idioma,
            //    //    IdContenedor = idContenedor,
            //    //    IdCampanya = 1,
            //    //    IdMoneda = model.Divisa,
            //    //    IdPaisOrigen = origenV1.Id_Pais,
            //    //    Origen = model.Id_Origen,
            //    //    IdDestino = destinosUnidos,
            //    //    Posicion = nuevaPosicion,
            //    //    OfertaEspecial = false
            //    //});
            //    return Ok("Correcto");
            //}









































            else if (model.Id_Tipo_Servicio == "Circuito")
            {

                // var idiomas = new List<string> { "ES", "FR", "IT", "PT", "US", "RO" };





                // El valor que llega en model.nombre_circuito es en realidad el ID
                // Asumimos que model.nombre_circuito es string (el ID enviado)
                string id = model.nombre_circuito.FirstOrDefault()?.Trim();

                if (!string.IsNullOrEmpty(id))
                {
                    using (var connection = new SqlConnection(_connectionString))
                    {
                        string sql = @"
            SELECT nombre_circuito 
            FROM [ParceVDT].[dbo].[circuito]
            WHERE id = @Id";

                        var nombres = await connection.QueryAsync<string>(sql, new { Id = id });

                        // Elimina nombres duplicados
                        model.nombre_circuito = nombres
                            .Distinct(StringComparer.OrdinalIgnoreCase)
                            .ToList();
                    }
                }














                foreach (var nombreCircuito in model.nombre_circuito)
                {




                    List<string> idiomas;

                    using (var connection = new SqlConnection(_connectionString))
                    {
                        string sqlGetIdioma = @"
        SELECT id_idioma
        FROM [ParceVDT].[dbo].[circuito]
        WHERE nombre_circuito = @Nombre_Circuito";

                        var resultado = await connection.QueryAsync<string>(sqlGetIdioma, new
                        {
                            Nombre_Circuito = nombreCircuito.Trim()
                        });

                        idiomas = resultado.ToList();
                    }














                    foreach (var idioma in idiomas)
                    {
                        model.Id_Idioma = idioma;

                        int id_servicio = 1;
                        var origenV1 = await _estacionRepository.ObtenerPorIdAsync(model.Segmentos[0].AeropuertoOrigen, "id_estacion");
                        var destinoV1 = await _estacionRepository.ObtenerPorIdAsync(model.Segmentos[0].AeropuertoDestino, "id_estacion");
                        foreach (var precio in model.Precios)
                        {
                            var destinosList = model.Id_Destino.Split('/').ToList();
                            //Crear el servicio 
                            id_servicio = await _servicioHelpers.CrearServicioAsync(new ServicioViewModel
                            {
                                Id_Tipo_Servicio = model.Id_Tipo_Servicio.ToUpper(),
                                Id_Idioma = model.Id_Idioma,
                                Id_Moneda = model.Divisa.ToString(),
                                Id_Campanya = 1,
                                Id_Proveedor = model.Id_Proveedor,
                                Apertura = DateTime.Now,
                                Usuario = User.Identity.Name,
                                Precio_Base = Convert.ToDecimal(precio.PrecioBase),
                                Descuento = Convert.ToDecimal(model.Descuento),
                                Nota = "",
                                Activo = true,
                                Noches = model.Hoteles[0].Noches ?? 0,
                                Precio_Mas_Menos = 0,
                                Codigo = model.CodigoServicio ?? "",
                                Nombre = nombreCircuito.Trim(),
                                Baja = new DateTime(2060, 12, 12),
                                Destacado = model.Destacado ?? "0",
                            });

                            //foreach (var destino in destinosList)
                            //{
                            //    var hoteles = await _servicioHelpers.ObtenerListHotelsByDestinoCircuito(destino.Trim(), model.Id_Idioma);

                            //    var tareas = hoteles.Select(hotel => _servicioHelpers.CrearServicioHotelAsync(new Servicio_DetalleViewModel
                            //    {
                            //        Id_Servicio = id_servicio,
                            //        Id_Alojamiento = (int)hotel.Id_Alojamiento,
                            //        Id_Idioma = model.Id_Idioma,
                            //        Desde = precio.FechaDesde,
                            //        Hasta = precio.FechaHasta,
                            //        Noches = hotel.Noches ?? 7,
                            //        Id_Regimen = "SP",
                            //        Hora_Desde = "",
                            //        Hora_Hasta = "",
                            //    })).ToList();

                            //    await Task.WhenAll(tareas);  // Ejecutar todas las tareas en paralelo
                            //}

                            short noches = model.Hoteles[0].Noches ?? 0;

                            foreach (var destino in destinosList)
                            {
                                var tareas = new List<Task>();

                                tareas.Add(_servicioHelpers.CrearServicioCircuitoAsync(new Servicio_CircuitoViewModel
                                {
                                    Id_Servicio = id_servicio,
                                    Nombre_Circuito = nombreCircuito.Trim(),
                                    Id_Idioma = model.Id_Idioma,
                                    Desde = precio.FechaDesde,
                                    Hasta = precio.FechaDesde.AddDays(noches)
                                }));

                                await Task.WhenAll(tareas); // Ejecutar todas las inserciones en paralelo
                            }










                            short i = 1;
                            var origenV = await _estacionRepository.ObtenerPorIdAsync(model.Segmentos[0].AeropuertoOrigen, "id_estacion");
                            var destinoV = await _estacionRepository.ObtenerPorIdAsync(model.Segmentos[0].AeropuertoDestino, "id_estacion");
                            int Segmneto1 = model.Segmneto1 ?? 0;
                            await _servicioHelpers.CrearSerivioItinerarioAsync(new Servicio_ItinerarioViewModel
                            {
                                Id_Proveedor = model.Id_Proveedor,
                                Id_Estacion_Origen = origenV.Id_Estacion,
                                Origen = origenV.Id_Destino,
                                Id_Pais_Origen = origenV.Id_Pais,
                                Id_Pais_Destino = destinoV.Id_Pais,
                                Id_Destino = destinoV.Id_Destino,
                                Id_Estacion_Destino = destinoV.Id_Estacion,
                                Id_Idioma = "ES",
                                Clase = model.Segmentos[0].Clase,
                                Conexion = (model.Segmentos[0].Conexion ?? 0) == 1,
                                Id_Servicio = id_servicio,
                                Fecha_Salida = precio.FechaDesde.ToString("yyyy-MM-dd"),
                                Fecha_Regreso = precio.FechaDesde.AddDays(Segmneto1).ToString("yyyy-MM-dd"),
                                Hora_Salida = model.Segmentos[0].HoraSalida.Replace(":", ""),
                                Hora_Regreso = model.Segmentos[0].HoraLlegada.Replace(":", "")
                            });
                            int totalNoches = model.Hoteles.Sum(h => h.Noches ?? 0);
                            int Segmneto2 = model.Segmneto2 ?? 0;

                            await _servicioHelpers.CrearSerivioItinerarioAsync(new Servicio_ItinerarioViewModel
                            {
                                Id_Proveedor = model.Id_Proveedor,
                                Id_Estacion_Origen = destinoV.Id_Estacion,
                                Origen = destinoV.Id_Destino,
                                Id_Pais_Origen = destinoV.Id_Pais,
                                Id_Pais_Destino = origenV.Id_Pais,
                                Id_Destino = origenV.Id_Destino,
                                Id_Estacion_Destino = origenV.Id_Estacion,
                                Id_Idioma = "ES",
                                Clase = model.Segmentos[1].Clase,
                                Conexion = (model.Segmentos[1].Conexion ?? 0) == 1,
                                Id_Servicio = id_servicio,
                                Fecha_Salida = precio.FechaDesde.AddDays(totalNoches + Segmneto1).ToString("yyyy-MM-dd"),
                                Fecha_Regreso = precio.FechaDesde.AddDays(totalNoches + Segmneto1 + Segmneto2).ToString("yyyy-MM-dd"),
                                Hora_Salida = model.Segmentos[1].HoraSalida.Replace(":", ""),
                                Hora_Regreso = model.Segmentos[1].HoraLlegada.Replace(":", "")
                            });

                            foreach (var suplemento in model.Suplementos)
                            {
                                await _servicioHelpers.CrearServicioSuplementoAsync(new Servicio_TasaViewModel
                                {
                                    Id_Idioma = model.Id_Idioma,
                                    Id_Servicio = id_servicio,
                                    Id_Tasa = suplemento.Id_Tasa,
                                    Valor = (decimal)suplemento.Id_TasaPorcentajes,
                                });

                            }


                           // await _servicioHelpers.InsertarNotas(model.Notas, id_servicio);


                            // Antes de finalizar el loop (o después de crear el servicio por idioma):
                            await InsertarServicioDescripcionAsync(_connectionString,
                                model.ServicioDescripciones ?? new List<ServicioDescripcionVM>(),
                                model.CodigoServicio ?? "");


                            id_servicio++;
                        }

















                        //Guardar Habitaciones / Alojamientos.
                        // === Guardar hoteles del circuito (1 sola vez por IDIOMA) ===
                        // === Guardar hoteles del circuito (1 sola vez por IDIOMA) ===
                        if (model.Hoteles != null && model.Hoteles.Count > 0)
                        {
                            var hotelesUnicos = model.Hoteles
                                .Where(h => h != null && h.Id_Alojamiento.HasValue)
                                .GroupBy(h => h.Id_Alojamiento!.Value)
                                .Select(g => g.First())
                                .ToList();

                            if (hotelesUnicos.Count > 0)
                            {
                                var nombreCircuitoTrunc = (nombreCircuito ?? string.Empty).Trim();
                                if (nombreCircuitoTrunc.Length > 50)
                                    nombreCircuitoTrunc = nombreCircuitoTrunc.Substring(0, 50);

                                using (var connection = new SqlConnection(_connectionString))
                                {
                                    await connection.OpenAsync();

                                    // 1) VALIDAR existencia del alojamiento por IDIOMA (evita FK)
                                    var ids = hotelesUnicos.Select(h => h.Id_Alojamiento!.Value).ToArray();
                                    var existentes = (await connection.QueryAsync<int>(
                                        @"SELECT id_alojamiento 
                  FROM alojamiento 
                  WHERE id_alojamiento IN @Ids AND id_idioma = @Idioma",
                                        new { Ids = ids, Idioma = model.Id_Idioma }
                                    )).ToHashSet();

                                    // 2) EVITAR DUPLICADOS en destino (nombre_circuito + idioma + id_alojamiento)
                                    var yaInsertados = (await connection.QueryAsync<int>(
                                        @"SELECT sca.id_alojamiento
                  FROM servicio_circuito_alojamiento sca
                  WHERE sca.nombre_circuito = @Nombre AND sca.id_idioma = @Idioma AND sca.id_alojamiento IN @Ids",
                                        new { Nombre = nombreCircuitoTrunc, Idioma = model.Id_Idioma, Ids = ids }
                                    )).ToHashSet();

                                    foreach (var hotel in hotelesUnicos)
                                    {
                                        var idAloj = hotel.Id_Alojamiento!.Value;

                                        // Saltar si no existe para este idioma o ya se insertó
                                        if (!existentes.Contains(idAloj) || yaInsertados.Contains(idAloj))
                                            continue;

                                        var categoria = string.IsNullOrWhiteSpace(hotel.Categoria) ? "SP" : hotel.Categoria!.Trim();
                                        if (categoria.Length > 15) categoria = categoria.Substring(0, 15);

                                        var p = new DynamicParameters();
                                        p.Add("@nombre_circuito", nombreCircuitoTrunc, DbType.String, size: 50);
                                        p.Add("@id_idioma", model.Id_Idioma, DbType.AnsiStringFixedLength, size: 2);
                                        p.Add("@id_alojamiento", idAloj, DbType.Int32);
                                        p.Add("@categoria", categoria, DbType.String, size: 15);
                                        p.Add("@caratula", null, DbType.String, size: 200);

                                        try
                                        {
                                            await connection.ExecuteAsync(
                                                "dbo.spInsertarServicioCircuitoAlojamiento",
                                                p,
                                                commandType: CommandType.StoredProcedure
                                            );
                                        }
                                        catch (SqlException ex)
                                        {
                                            // Log detallado para depurar rápido cuál hotel/idioma falla
                                            // (puedes cambiar por tu logger)
                                            var msg = $"SP fallo: circuito='{nombreCircuitoTrunc}', idioma='{model.Id_Idioma}', id_aloj={idAloj}. SQL: {ex.Message}";
                                            // Ejemplo: _logger.LogError(msg);
                                            // Si quieres, coloca en TempData para ver en UI:
                                            TempData["Error"] = msg;
                                            throw; // re-lanzamos para mantener el flujo de error actual
                                        }
                                    }
                                }
                            }
                        }
                        // === FIN Guardar hoteles ===

                        // === FIN Guardar hoteles ===























                        string destinosUnidos = await _servicioHelpers.ObtenerDestinosUnidos(id_servicio - 1, 17);

                        await _servicioHelpers.ActualizarInicio(destinoV1.Id_Destino);

                        await _servicioHelpers.ActualizaAlojamientoCircuito(new AlojamientoCircuitoViewModel()
                        {
                            IdIdioma = model.Id_Idioma,
                            IdTipoServicio = model.Id_Tipo_Servicio,
                            IdCampanya = 17,
                            IdMoneda = model.Divisa,
                            IdPaisOrigen = origenV1.Id_Pais,
                            IdOrigen = origenV1.Id_Destino,
                            IdPaisDestino = destinoV1.Id_Pais,
                            IdDestino = destinoV1.Id_Pais,
                        });

                        //// Obtener el ID del contenedor de Circuito
                        //var idContenedor = await _mapaWebController.ObtenerIdContenedor("Circuito");

                        //// Obtener siguiente posición de home contenido
                        //var resultadoPosicion = await _mapaWebController.GetSiguientePosicionHome(
                        //    idContenedor: idContenedor,
                        //    idIdioma: model.Id_Idioma
                        //);

                        //// Extraer la posición del resultado JSON
                        //int nuevaPosicion = 1;
                        //if (resultadoPosicion is JsonResult jsonResultPosicion)
                        //{
                        //    var valorJson = jsonResultPosicion.Value as dynamic;
                        //    if (valorJson?.success == true)
                        //    {
                        //        nuevaPosicion = valorJson.posicion;
                        //    }
                        //}

                        //// Insertar en home_contenido
                        //await _mapaWebController.InsertarHomeContenido(new HomeContenidoViewModel
                        //{
                        //    IdIdioma = model.Id_Idioma,
                        //    IdContenedor = idContenedor,
                        //    IdCampanya = 17,
                        //    IdMoneda = model.Divisa,
                        //    IdPaisOrigen = origenV1.Id_Pais,
                        //    Origen = model.Id_Origen,
                        //    IdDestino = destinosUnidos,
                        //    Posicion = nuevaPosicion,
                        //    OfertaEspecial = false
                        //});
                    }
                }
            }

            return Ok("Correcto");






















        }


        [HttpPost]
        public async Task<IActionResult> CargarServicios([FromBody] ObjectoPrueba model)
        {
            try
            {
                //OFERTA---------------------------------------------------------------------------------------------------------------------------
                if (model.Id_Tipo_Servicio == "Oferta")
                {
                    foreach (var campanya in model.CampanyasList)
                    {
                        await _servicioHelpers.CrearServicioAsync(new ServicioViewModel
                        {
                            Id_Tipo_Servicio = model.Id_Tipo_Servicio,
                            Id_Idioma = model.Id_Idioma,
                            Id_Moneda = model.Divisa.ToString(),
                            Id_Campanya = campanya.Id_Campanya,
                            Id_Proveedor = model.Id_Proveedor,
                            Apertura = DateTime.Now,
                            Usuario = User.Identity.Name,
                            Precio_Base = Convert.ToDecimal(model.PrecioOriginal),
                            Descuento = Convert.ToDecimal(model.Descuento),
                            Nota = "",
                            Activo = true,
                            Noches = model.Noches ?? 0,
                            Precio_Mas_Menos = 0,
                            Codigo = model.CodigoServicio,
                            Nombre = model.ofertaEspecial,
                            Baja = new DateTime(2060, 12, 12),
                        });

                        var hotelDb = await _alojamientoRepository.ObtenerPorIdAsync(model.Id_Alojamiento, "id_alojamiento");
                        if (hotelDb == null)
                        {
                            // Handle the case when hotelDb is null
                            return NotFound("Hotel not found");
                        }
                        var regimen = await _regimenRepository.ObtenerPorIdAsync(model.Id_Regimen, "id_regimen");

                        await _servicioHelpers.CrearServicioHotelAsync(new Servicio_DetalleViewModel
                        {
                            Id_Servicio = model.idOferta ?? 0,
                            Id_Alojamiento = (int)hotelDb.Id_Alojamiento,
                            Id_Idioma = model.Id_Idioma,
                            Desde = model.Desde ?? DateTime.Now,
                            Hasta = (model.Hasta ?? DateTime.Now).AddDays(7),
                            Noches = model.Noches ?? 0,
                            Id_Regimen = model.Id_Regimen,
                            Hora_Desde = model.HoraDesde,
                            Hora_Hasta = model.HoraHasta,
                        });

                        var habitacionDb = await _alojamientoHabitacionRepository.BuscarAsync($"id_alojamiento={hotelDb.Id_Alojamiento}");//ERROR AQUI: 

                        if (!habitacionDb.Any()) //Error
                        {
                            var habitacionExist = await _alojamientoHabitacionRepository.BuscarAsync($"id_alojamiento={hotelDb.Id_Alojamiento}");
                            if (habitacionExist.Any())
                            {
                                await _alojamientoHabitacionRepository.AgregarAsync(new Alojamiento_Habitacion
                                {
                                    Id_Alojamiento = (int)hotelDb.Id_Alojamiento,
                                    Id_Habitacion = await _alojamientoHabitacionRepository.ObtenerUltimoIdAsync("id_habitacion"),
                                    Id_Idioma = model.Id_Idioma,
                                    Codigo = habitacionExist.First().Codigo,
                                    Nombre = habitacionExist.First().Nombre,
                                    Grupo = habitacionExist.First().Grupo,
                                    Precio = 0.00,

                                });
                            }
                        }

                        await _servicioHabitacionRepository.AgregarAsync(new Servicio_Habitacion
                        {
                            Id_Servicio = model.idOferta ?? 0,
                            Id_Alojamiento = (int)hotelDb.Id_Alojamiento,
                            Id_Idioma = model.Id_Idioma,
                            Id_Habitacion = Convert.ToInt32(habitacionDb.FirstOrDefault()?.Id_Habitacion ?? 0),
                            Precio = Convert.ToDecimal(model.Id_PrecioHabitacion),
                            Secuencia = 1
                        });

                        // Itinerario
                        short i = 1;

                        var origenV = await _estacionRepository.ObtenerPorIdAsync(model.AeropuertoOrigen, "id_estacion");
                        var destinoV = await _estacionRepository.ObtenerPorIdAsync(model.AeropuertoDestino, "id_estacion");

                        await _servicioHelpers.CrearSerivioItinerarioAsync(new Servicio_ItinerarioViewModel
                        {
                            Segmento = i,
                            Id_Proveedor = model.Id_Proveedor,
                            Id_Estacion_Origen = origenV.Id_Estacion,
                            Origen = origenV.Id_Destino,
                            Id_Pais_Origen = origenV.Id_Pais,
                            Id_Pais_Destino = destinoV.Id_Pais,
                            Id_Destino = destinoV.Id_Destino,
                            Id_Estacion_Destino = destinoV.Id_Estacion,
                            Id_Idioma = model.Id_Idioma,
                            Clase = model.Clase,
                            Conexion = (model.Conexion ?? 0) == 1,
                            Id_Servicio = model.idOferta ?? 0,
                            Fecha_Salida = (model.FechaSalida ?? DateTime.Now).ToString("yyyy-MM-dd"),
                            Fecha_Regreso = (model.FechaSalida ?? DateTime.Now).ToString("yyyy-MM-dd"),
                            Hora_Salida = model.HoraSalida,
                            Hora_Regreso = model.HoraLlegada
                        });

                        var pais = await _estacionRepository.ObtenerPorIdAsync(model.Id_Destino, "id_destino");
                        decimal valorTasa = decimal.Parse(model.Tasas);
                        await _servicioHelpers.CrearServicioSuplementoAsync(new Servicio_TasaViewModel
                        {
                            Id_Idioma = model.Id_Idioma,
                            Id_Servicio = model.idOferta ?? 0,
                            Id_Tasa = model.Id_Tasa,
                            Valor = Convert.ToDecimal(valorTasa),
                        });
                        //await _servicioHelpers.ActualizarInicio(new InicioViewModel
                        //{
                        //    idCampanya = model.Id_Campanya ?? 0,
                        //    idIdioma = model.Id_Idioma,
                        //    idMoneda = model.Divisa,
                        //    origen = model.Id_Origen,
                        //    tipoServicio = model.Id_Tipo_Servicio,
                        //    destino = model.Id_Destino,
                        //    idPaisOrigen = origenV.Id_Pais
                        //});
                        await _servicioHelpers.ActualizaAlojamientoDestino(new AlojamientoDestinoViewModel
                        {
                            idIdioma = model.Id_Idioma,
                            idTipoServicio = model.Id_Tipo_Servicio,
                            idCampanya = model.Id_Campanya ?? 0,
                            idMoneda = model.Divisa,
                            idPaisOrigen = origenV.Id_Pais,
                            idOrigen = model.Id_Origen,
                            idPaisDestino = destinoV.Id_Destino,
                            idDestino = model.Id_Destino,
                        });
                    }
                }

                //COMBINADOS------------------------------------------------------------------------------------------------------------
                else if (model.Id_Tipo_Servicio == "Combinado")
                {
                    foreach (var campanya in model.CampanyasList)
                    {
                        //var repeticiones = new List<int> { 1, 2 };
                        // foreach (var _ in repeticiones)
                        // {
                        await _servicioHelpers.CrearServicioAsync(new ServicioViewModel
                        {
                            Id_Tipo_Servicio = model.Id_Tipo_Servicio,
                            Id_Idioma = model.Id_Idioma,
                            Id_Moneda = model.Divisa.ToString(),
                            Id_Campanya = 16,
                            Id_Proveedor = "339",
                            Apertura = DateTime.Now,
                            Usuario = User.Identity.Name,
                            Precio_Base = Convert.ToDecimal(model.PrecioOriginal),
                            Descuento = Convert.ToDecimal(model.Descuento),
                            Nota = "",
                            Activo = true,
                            Noches = model.Noches ?? 0,
                            Precio_Mas_Menos = 0,
                            Codigo = model.CodigoServicio,
                            Nombre = model.ofertaEspecial,
                            Baja = new DateTime(2060, 12, 12)
                        });
                        //}

                        var hotelDb = await _alojamientoRepository.ObtenerPorIdAsync(model.Id_Alojamiento, "id_alojamiento");
                        if (hotelDb == null)
                        {
                            // Handle the case when hotelDb is null
                            return NotFound("Hotel not found");
                        }
                        var regimen = await _regimenRepository.ObtenerPorIdAsync(model.Id_Regimen, "id_regimen");

                        //await _servicioHelpers.CrearServicioHotelAsync(new Servicio_DetalleViewModel
                        //{
                        //    Id_Servicio = model.idOferta ?? 0,
                        //    Id_Alojamiento = hotelDb.Id_Alojamiento,
                        //    Id_Idioma = model.Id_Idioma,
                        //    Desde = model.Desde ?? DateTime.Now,
                        //    Hasta = (model.Hasta ?? DateTime.Now).AddDays(7),
                        //    Noches = model.Noches ?? 0,
                        //    Id_Regimen = model.Id_Regimen,
                        //    Hora_Desde = model.HoraDesde,
                        //    Hora_Hasta = model.HoraHasta,
                        //});

                        //-------------------------------------------------------------------------------------------------------
                        //Crear Servicio INICIO
                        // Lista de iteraciones: 1ra vuelta (carga normal), 2da vuelta (carga HotelesCombinados)
                        var repeticiones = new List<int> { 1, 2 };

                        foreach (var iteracion in repeticiones)
                        {
                            if (iteracion == 1) // Primera vuelta: Cargar todo normalmente
                            {
                                await _servicioHelpers.CrearServicioHotelAsync(new Servicio_DetalleViewModel
                                {
                                    Id_Servicio = model.idOferta ?? 0,
                                    Id_Alojamiento = (int)hotelDb.Id_Alojamiento,
                                    Id_Idioma = model.Id_Idioma,
                                    Desde = model.Desde ?? DateTime.Now,
                                    Hasta = (model.Hasta ?? DateTime.Now).AddDays(7),
                                    Noches = model.Noches ?? 0,
                                    Id_Regimen = model.Id_Regimen,
                                    Hora_Desde = model.HoraDesde,
                                    Hora_Hasta = model.HoraHasta,
                                });
                            }
                            else if (iteracion == 2 && model.HotelesCombinados != null && model.HotelesCombinados.Any())
                            {
                                Console.WriteLine($"🔍Total de HotelesCombinados: {model.HotelesCombinados.Count}");

                                foreach (var hotel in model.HotelesCombinados)
                                {
                                    Console.WriteLine($"🏨 Guardando hotel combinado: Id_Alojamiento={hotel.Id_Alojamiento}");

                                    await _servicioHelpers.CrearServicioHotelAsync(new Servicio_DetalleViewModel
                                    {
                                        Id_Servicio = model.idOferta ?? 0,
                                        Id_Alojamiento = hotel.Id_Alojamiento ?? 0,
                                        Id_Idioma = model.Id_Idioma,
                                        Desde = hotel.Desde ?? DateTime.Now,
                                        Hasta = (hotel.Hasta ?? DateTime.Now).AddDays(7),
                                        Noches = hotel.Noches ?? 0,
                                        Id_Regimen = hotel.Id_Regimen,
                                        Hora_Desde = hotel.HoraDesde,
                                        Hora_Hasta = hotel.HoraHasta,
                                    });
                                }
                            }

                        }

                        //Crear Servicio FIN
                        // -------------------------------------------------------------------------------------------------------

                        var habitacionDb = await _alojamientoHabitacionRepository.BuscarAsync($"id_alojamiento={hotelDb.Id_Alojamiento}");//ERROR AQUI: 
                        short i = 1;
                        foreach (var vuelo in model.Aerolinea)
                        {
                            var habitacionExist = await _alojamientoHabitacionRepository.BuscarAsync($"id_alojamiento={hotelDb.Id_Alojamiento}");
                            if (habitacionExist.Any())
                            {
                                await _alojamientoHabitacionRepository.AgregarAsync(new Alojamiento_Habitacion
                                {
                                    Id_Alojamiento = (int)hotelDb.Id_Alojamiento,
                                    Id_Habitacion = await _alojamientoHabitacionRepository.ObtenerUltimoIdAsync("id_habitacion"),
                                    Id_Idioma = model.Id_Idioma,
                                    Codigo = habitacionExist.First().Codigo,
                                    Nombre = habitacionExist.First().Nombre,
                                    Grupo = habitacionExist.First().Grupo,
                                    Precio = 0.00,

                                });
                            }
                        }

                        await _servicioHabitacionRepository.AgregarAsync(new Servicio_Habitacion
                        {
                            Id_Servicio = model.idOferta ?? 0,
                            Id_Alojamiento = (int)hotelDb.Id_Alojamiento,
                            Id_Idioma = model.Id_Idioma,
                            Id_Habitacion = Convert.ToInt32(habitacionDb.FirstOrDefault()?.Id_Habitacion ?? 0),
                            Precio = Convert.ToDecimal(model.Id_PrecioHabitacion),
                            Secuencia = 1
                        });

                        var origenV = await _estacionRepository.ObtenerPorIdAsync(model.AeropuertoOrigen, "id_estacion");
                        var destinoV = await _estacionRepository.ObtenerPorIdAsync(model.AeropuertoDestino, "id_estacion");

                        await _servicioHelpers.CrearSerivioItinerarioAsync(new Servicio_ItinerarioViewModel
                        {
                            Id_Proveedor = "EV",
                            Id_Estacion_Origen = model.AeropuertoOrigen,
                            Origen = origenV.Id_Destino,
                            Id_Pais_Origen = origenV.Id_Pais,
                            Id_Pais_Destino = destinoV.Id_Pais,
                            Id_Destino = destinoV.Id_Destino,
                            Id_Estacion_Destino = model.AeropuertoDestino,
                            Id_Idioma = model.Id_Idioma,
                            Clase = model.Clase,
                            Conexion = (model.Conexion ?? 0) == 1,
                            Id_Servicio = model.idOferta ?? 0,
                            Fecha_Salida = (model.FechaSalida ?? DateTime.Now).ToString("yyyy-MM-dd"),
                            Fecha_Regreso = (model.FechaSalida ?? DateTime.Now).ToString("yyyy-MM-dd"),
                            Hora_Salida = model.HoraSalida,
                            Hora_Regreso = model.HoraLlegada
                        });

                        var pais = await _estacionRepository.ObtenerPorIdAsync(model.Id_Destino, "id_destino");
                        decimal valorTasa = decimal.Parse(model.Tasas);


                        await _servicioHelpers.CrearServicioSuplementoAsync(new Servicio_TasaViewModel
                        {
                            Id_Idioma = model.Id_Idioma,
                            Id_Servicio = model.idOferta ?? 0,
                            Id_Tasa = model.Id_Tasa,
                            Valor = Convert.ToDecimal(valorTasa),
                        });

                        string id_Alojamiento1 = await _servicioHelpers.ObtenerDestinoByHotelId((int)model.Id_Alojamiento);
                        string id_Alojamiento2 = await _servicioHelpers.ObtenerDestinoByHotelId((int)model.HotelesCombinados[0].Id_Alojamiento);

                        //await _servicioHelpers.ActualizarInicio(new InicioViewModel
                        //{
                        //    idCampanya = 16,
                        //    idIdioma = model.Id_Idioma,
                        //    idMoneda = model.Divisa,
                        //    origen = model.Id_Origen,
                        //    tipoServicio = model.Id_Tipo_Servicio,
                        //    destino = $"{id_Alojamiento1} / {id_Alojamiento2}",
                        //    idPaisOrigen = origenV.Id_Pais,
                        //});


                        await _servicioHelpers.ActualizaAlojamientoCombinado(new AlojamientoCombinadoViewModel()
                        {
                            IdIdioma = model.Id_Idioma,
                            IdTipoServicio = model.Id_Tipo_Servicio,
                            IdCampanya = 16,
                            IdMoneda = model.Divisa,
                            IdPaisOrigen = origenV.Id_Pais,
                            IdOrigen = model.Id_Origen,
                            IdPaisDestino = destinoV.Id_Pais,
                            IdDestino = model.Id_Destino,
                        });
                    }
                }
                //CIRCUITOS-------------------------------------------------------------------------------------------------------------------------
                else if (model.Id_Tipo_Servicio == "Circuito")
                {
                    var destinosList = model.Id_Destino.Split('/').ToList();
                    foreach (var campanya in model.CampanyasList)
                    {
                        await _servicioHelpers.CrearServicioAsync(new ServicioViewModel
                        {
                            Id_Tipo_Servicio = model.Id_Tipo_Servicio,
                            Id_Idioma = model.Id_Idioma,
                            Id_Moneda = model.Divisa.ToString(),
                            Id_Campanya = campanya.Id_Campanya,
                            Id_Proveedor = "339",
                            Apertura = DateTime.Now,
                            Usuario = User.Identity.Name,
                            Precio_Base = Convert.ToDecimal(model.PrecioOriginal),
                            Descuento = Convert.ToDecimal(model.Descuento),
                            Nota = "",
                            Activo = true,
                            Noches = model.Noches ?? 0,
                            Precio_Mas_Menos = 0,
                            Codigo = model.CodigoServicio,
                            Nombre = model.ofertaEspecial,
                            Baja = new DateTime(2060, 12, 12),
                        });

                        var hotelDb = await _alojamientoRepository.ObtenerPorIdAsync(model.Id_Alojamiento, "id_alojamiento");
                        if (hotelDb == null)
                        {
                            // Handle the case when hotelDb is null
                            return NotFound("Hotel not found");
                        }
                        var regimen = await _regimenRepository.ObtenerPorIdAsync(model.Id_Regimen, "id_regimen");

                        await _servicioHelpers.CrearServicioHotelAsync(new Servicio_DetalleViewModel
                        {
                            Id_Servicio = model.idOferta ?? 0,
                            Id_Alojamiento = (int)hotelDb.Id_Alojamiento,
                            Id_Idioma = model.Id_Idioma,
                            Desde = model.Desde ?? DateTime.Now,
                            Hasta = (model.Hasta ?? DateTime.Now).AddDays(7),
                            Noches = model.Noches ?? 0,
                            Id_Regimen = model.Id_Regimen,
                            Hora_Desde = model.HoraDesde,
                            Hora_Hasta = model.HoraHasta,
                        });

                        var habitacionDb = await _alojamientoHabitacionRepository.BuscarAsync($"id_alojamiento={hotelDb.Id_Alojamiento}");//ERROR AQUI: 

                        if (!habitacionDb.Any()) //Error
                        {
                            var habitacionExist = await _alojamientoHabitacionRepository.BuscarAsync($"id_alojamiento={hotelDb.Id_Alojamiento}");
                            if (habitacionExist.Any())
                            {
                                await _alojamientoHabitacionRepository.AgregarAsync(new Alojamiento_Habitacion
                                {
                                    Id_Alojamiento = (int)hotelDb.Id_Alojamiento,
                                    Id_Habitacion = await _alojamientoHabitacionRepository.ObtenerUltimoIdAsync("id_habitacion"),
                                    Id_Idioma = model.Id_Idioma,
                                    Codigo = habitacionExist.First().Codigo,
                                    Nombre = habitacionExist.First().Nombre,
                                    Grupo = habitacionExist.First().Grupo,
                                    Precio = 0.00,

                                });
                            }
                        }

                        await _servicioHabitacionRepository.AgregarAsync(new Servicio_Habitacion
                        {
                            Id_Servicio = model.idOferta ?? 0,
                            Id_Alojamiento = (int)hotelDb.Id_Alojamiento,
                            Id_Idioma = model.Id_Idioma,
                            Id_Habitacion = Convert.ToInt32(habitacionDb.FirstOrDefault()?.Id_Habitacion ?? 0),
                            Precio = Convert.ToDecimal(model.Id_PrecioHabitacion),
                            Secuencia = 1
                        });



                        // Itinerario
                        short i = 1;
                        foreach (var vuelo in model.Aerolinea)
                        {
                            var origenV = await _estacionRepository.ObtenerPorIdAsync(model.AeropuertoOrigen, "id_estacion");
                            var destinoV = await _estacionRepository.ObtenerPorIdAsync(model.AeropuertoDestino, "id_estacion");

                            await _servicioHelpers.CrearSerivioItinerarioAsync(new Servicio_ItinerarioViewModel
                            {
                                Segmento = i,
                                Id_Proveedor = "339",
                                Id_Estacion_Origen = origenV.Id_Estacion,
                                Origen = origenV.Id_Destino,
                                Id_Pais_Origen = origenV.Id_Pais,
                                Id_Pais_Destino = destinoV.Id_Estacion,
                                Id_Destino = destinoV.Id_Destino,
                                Id_Estacion_Destino = destinoV.Id_Estacion,
                                Id_Idioma = model.Id_Idioma,
                                Clase = model.Clase,
                                Conexion = (model.Conexion ?? 0) == 1,
                                Id_Servicio = model.idOferta ?? 0,
                                Fecha_Salida = (model.FechaSalida ?? DateTime.Now).ToString("yyyy-MM-dd"),
                                Fecha_Regreso = (model.FechaSalida ?? DateTime.Now).ToString("yyyy-MM-dd"),
                                Hora_Salida = model.HoraSalida,
                                Hora_Regreso = model.HoraLlegada
                            });
                        }

                        var pais = await _estacionRepository.ObtenerPorIdAsync(model.Id_Destino, "id_destino");
                        decimal valorTasa = decimal.Parse(model.Tasas);


                        await _servicioHelpers.CrearServicioSuplementoAsync(new Servicio_TasaViewModel
                        {
                            Id_Idioma = model.Id_Idioma,
                            Id_Servicio = model.idOferta ?? 0,
                            Id_Tasa = model.Tasas,
                            Valor = Convert.ToDecimal(valorTasa),
                        });

                        //await _servicioHelpers.ActualizarInicio(new InicioViewModel
                        //{
                        //    idCampanya = model.Id_Campanya ?? 0,
                        //    idIdioma = "ES",
                        //    idMoneda = model.Divisa,
                        //    origen = model.Id_Origen,
                        //    tipoServicio = model.Id_Tipo_Servicio,
                        //    destino = model.Id_Destino,
                        //    idPaisOrigen = ""
                        //});


                        await _servicioHelpers.ActualizaAlojamientoDestino(new AlojamientoDestinoViewModel
                        {

                            idIdioma = model.Id_Idioma,
                            idTipoServicio = model.Id_Tipo_Servicio,
                            idCampanya = model.Id_Campanya ?? 0,
                            idMoneda = model.Divisa,
                            idPaisOrigen = " ",
                            idOrigen = model.Id_Origen,
                            idPaisDestino = " ",
                            idDestino = model.Id_Destino,
                        });


                    }

                }

                //foreach (var campanya in model.CampanyasList)
                //{
                //    await _servicioHelpers.CrearServicioAsync(new ServicioViewModel
                //    {
                //        Id_Tipo_Servicio = model.Id_Tipo_Servicio,
                //        Id_Idioma = model.Id_Idioma,
                //        Id_Moneda = model.Divisa.ToString(),
                //        Id_Campanya = campanya.Id_Campanya,
                //        Id_Proveedor = "339",
                //        Apertura = DateTime.Now,
                //        Usuario = User.Identity.Name,
                //        Precio_Base = Convert.ToDecimal(model.PrecioOriginal),
                //        Descuento = Convert.ToDecimal(model.Descuento),
                //        Nota = "",
                //        Activo = true,
                //        Noches = model.Noches ?? 0,
                //        Precio_Mas_Menos = 0,
                //        Codigo = model.CodigoServicio,
                //        Nombre = model.ofertaEspecial,
                //        Baja = new DateTime(2060, 12, 12),
                //    });

                //    var hotelDb = await _alojamientoRepository.ObtenerPorIdAsync(model.Id_Alojamiento, "id_alojamiento");
                //    if (hotelDb == null)
                //    {
                //        // Handle the case when hotelDb is null
                //        return NotFound("Hotel not found");
                //    }
                //    var regimen = await _regimenRepository.ObtenerPorIdAsync(model.Id_Regimen, "id_regimen");

                //    await _servicioHelpers.CrearServicioHotelAsync(new Servicio_DetalleViewModel
                //    {
                //        Id_Servicio = model.idOferta ?? 0,
                //        Id_Alojamiento = hotelDb.Id_Alojamiento,
                //        Id_Idioma = model.Id_Idioma,
                //        Desde = model.Desde ?? DateTime.Now,
                //        Hasta = (model.Hasta ?? DateTime.Now).AddDays(7),
                //        Noches = model.Noches ?? 0,
                //        Id_Regimen = model.Id_Regimen,
                //        Hora_Desde = model.HoraDesde,
                //        Hora_Hasta = model.HoraHasta,
                //    });



                //    var habitacionDb = await _alojamientoHabitacionRepository.BuscarAsync($"id_alojamiento={hotelDb.Id_Alojamiento}");//ERROR AQUI: 

                //    if (!habitacionDb.Any()) //Error
                //    {
                //        var habitacionExist = await _alojamientoHabitacionRepository.BuscarAsync($"id_alojamiento={hotelDb.Id_Alojamiento}");
                //        if (habitacionExist.Any())
                //        {
                //            await _alojamientoHabitacionRepository.AgregarAsync(new Alojamiento_Habitacion
                //            {
                //                Id_Alojamiento = hotelDb.Id_Alojamiento,
                //                Id_Habitacion = await _alojamientoHabitacionRepository.ObtenerUltimoIdAsync("id_habitacion"),
                //                Id_Idioma = model.Id_Idioma,
                //                Codigo = habitacionExist.First().Codigo,
                //                Nombre = habitacionExist.First().Nombre,
                //                Grupo = habitacionExist.First().Grupo,
                //                Precio = 0.00,

                //            });
                //        }
                //    }

                //    await _servicioHabitacionRepository.AgregarAsync(new Servicio_Habitacion
                //    {
                //        Id_Servicio = model.idOferta ?? 0,
                //        Id_Alojamiento = hotelDb.Id_Alojamiento,
                //        Id_Idioma = model.Id_Idioma,
                //        Id_Habitacion = Convert.ToInt32(habitacionDb.FirstOrDefault()?.Id_Habitacion ?? 0),
                //        Precio = Convert.ToDecimal(model.Id_PrecioHabitacion),
                //        Secuencia = 1
                //    });



                //    // Itinerario
                //    short i = 1;
                //    foreach (var vuelo in model.Aerolinea)
                //    {
                //        var origenV = await _estacionRepository.ObtenerPorIdAsync(model.AeropuertoOrigen, "id_estacion");
                //        var destinoV = await _estacionRepository.ObtenerPorIdAsync(model.AeropuertoDestino, "id_estacion");

                //        await _servicioHelpers.CrearSerivioItinerarioAsync(new Servicio_ItinerarioViewModel
                //        {
                //            Segmento = i,
                //            Id_Proveedor = "339",
                //            Id_Estacion_Origen = origenV.Id_Estacion,
                //            Origen = origenV.Id_Destino,
                //            Id_Pais_Origen = origenV.Id_Pais,
                //            Id_Pais_Destino = destinoV.Id_Estacion,
                //            Id_Destino = destinoV.Id_Destino,
                //            Id_Estacion_Destino = destinoV.Id_Estacion,
                //            Id_Idioma = model.Id_Idioma,
                //            Clase = model.Clase,
                //            Conexion = (model.Conexion ?? 0) == 1,
                //            Id_Servicio = model.idOferta ?? 0,
                //            Fecha_Salida = (model.FechaSalida ?? DateTime.Now).ToString("yyyy-MM-dd"),
                //            Fecha_Regreso = (model.FechaSalida ?? DateTime.Now).ToString("yyyy-MM-dd"),
                //            Hora_Salida = model.HoraSalida,
                //            Hora_Regreso = model.HoraLlegada
                //        });
                //    }

                //    var pais = await _estacionRepository.ObtenerPorIdAsync(model.Id_Destino, "id_destino");
                //    decimal valorTasa = decimal.Parse(model.Tasas);


                //    await _servicioHelpers.CrearServicioSuplementoAsync(new Servicio_TasaViewModel
                //    {
                //        Id_Idioma = model.Id_Idioma,
                //        Id_Servicio = model.idOferta ?? 0,
                //        Id_Tasa = model.Tasas,
                //        Valor = Convert.ToDecimal(valorTasa),
                //    });

                //    await _servicioHelpers.ActualizarInicio(new InicioViewModel
                //    {
                //        idCampanya = model.Id_Campanya ?? 0,
                //        idIdioma = "ES",
                //        idMoneda = model.Divisa,
                //        origen = model.Id_Origen,
                //        tipoServicio = model.Id_Tipo_Servicio,
                //        destino = model.Id_Destino,
                //        idPaisOrigen = ""
                //    });


                //    await _servicioHelpers.ActualizaAlojamientoDestino(new AlojamientoDestinoViewModel
                //    {
                //      idIdioma = model.Id_Idioma,
                //        idTipoServicio = model.Id_Tipo_Servicio,
                //        idCampanya = model.Id_Campanya ?? 0,
                //        idMoneda = model.Divisa,
                //        idPaisOrigen = " ",
                //        idOrigen = model.Id_Origen,
                //        idPaisDestino = " "A,
                //        idDestino = model.Id_Destino,

                return RedirectToAction("Index");

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<IActionResult> GenServiceCode()
        {
            string user = User.Identity.Name;
            var code = _servicioHelpers.GenerarCodigoServicio(user);
            return Ok(new { code = code });
        }


        private async Task InsertarServicioDescripcionAsync(string connectionString, List<ServicioDescripcionVM> descripciones, string codigoServicio)
        {
            if (descripciones == null || descripciones.Count == 0) return;

            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            foreach (var d in descripciones)
            {
                // Asegurar el código
                var codigo = string.IsNullOrWhiteSpace(d.Codigo) ? codigoServicio : d.Codigo;

                // 1) Saltar si ya existe (codigo + id_idioma)
                var existe = await connection.ExecuteScalarAsync<int>(
                    @"SELECT COUNT(1)
              FROM servicio_descripcion
              WHERE codigo = @codigo AND id_idioma = @id_idioma",
                    new { codigo, id_idioma = d.Id_Idioma });

                if (existe > 0) continue;

                var p = new DynamicParameters();
                p.Add("@codigo", codigo);
                p.Add("@id_idioma", d.Id_Idioma);
                p.Add("@nota", d.Nota ?? "");
                p.Add("@incluye", d.Incluye ?? "");
                p.Add("@no_incluye", d.No_Incluye ?? "");
                p.Add("@itinerario", d.Itinerario ?? "");
                p.Add("@imagen", d.Imagen ?? "");
                p.Add("@oferta_especial", d.Oferta_Especial ?? "");
                p.Add("@documentacion", d.Documentacion ?? "");

                try
                {
                    await connection.ExecuteAsync(
                        "dbo.spInsertaServicioDescripcion",
                        p,
                        commandType: CommandType.StoredProcedure
                    );
                }
                // 2) Blindaje por condición de carrera: si otro hilo insertó, ignorar y continuar
                catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
                {
                    continue;
                }
            }
        }



    }
}

