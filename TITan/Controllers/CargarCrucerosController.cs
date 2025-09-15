using Common.Data.Entities;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.SqlClient;
using TITan.Helpers;
using TITan.Models;


namespace TITan.Controllers
{
    public class CargarCrucerosController : Controller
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

        public CargarCrucerosController(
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
            IConfiguration configuration
            )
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
            _connectionString = configuration.GetConnectionString(" DefaultConnection");
        }
        public async Task<IActionResult> Index()
        {
            var idiomas = await _idiomaRepository.GetAllAsync();
            var tipos_servicios = await _tipo_servicioRepository.GetAllAsync();
            var proveedores = await _proveedorRepository.GetAllAsync();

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
            var campanyasFiltradas = campanyas.Where(c => c.Id_Idioma == "ES").ToList();

            // Obtener solo un destino por grupo (manteniendo el filtro de idioma "ES")
            var origenesFiltrados = destinos
                .GroupBy(d => d.Id_Destino)
                .Select(g => g.First())
                .ToList();

            var model = new CargarCrucerosViewModel
            {
                Idiomas = new SelectList(idiomas, "Id_Idioma", "Nombre"),
                Tipos_Servicios = new SelectList(tipos_servicios, "Id_Tipo_Servicio", "Id_Tipo_Servicio"),
                Proveedores = new SelectList(proveedores, "Id_Proveedor", "Nombre"),
                Alojamientos = new SelectList(alojamientosFiltrados, "Id_Alojamiento", "Nombre"),
                Regimenes = new SelectList(regimenFiltrados, "Id_Regimen", "Descripcion"),
                Origenes = new SelectList(origenesFiltrados, "Id_Destino", "Id_Destino"),
                CampanyasList = new SelectList(campanyasFiltradas, "Id_Campanya", "Nombre")
                //CampanyasList = new SelectList(campanyaslist, "Id_Campanya", "Nombre")

            };
            return View(model);
        }


        public IActionResult FinalizarCarga()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GenerarIdOferta()
        {
            // Generar un número aleatorio de 8 dígitos
            Random random = new Random();
            int nuevoIdOferta = random.Next(10000000, 99999999); // Número entre 10000000 y 99999999

            return Ok(new { idOferta = nuevoIdOferta });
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
            SELECT 
                id_habitacion AS IdHabitacion,  -- Asegurar que la propiedad tiene el mismo nombre en el JSON
                nombre 
            FROM ViajeVDT.dbo.alojamiento_habitacion 
            WHERE id_alojamiento = @idAlojamiento 
            AND id_idioma = 'ES'";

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
                                    FROM ViajeVDT.dbo.campanya 
                                    WHERE id_idioma = 'ES'";

                var campanas = await connection.QueryAsync(query);

                return Json(campanas);
            }
        }


        [HttpGet]
        public async Task<IActionResult> ObtenerAeropuertos()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT DISTINCT id_estacion, nombre
                    FROM ViajeVDT.dbo.estacion
                    WHERE id_tipo_estacion = 'AEROPUERTO'";  // Filtra solo los aeropuertos

                var aeropuertos = await connection.QueryAsync<EstacionViewModel>(query);

                return Json(aeropuertos);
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
        FROM ViajeVDT.dbo.proveedor
        WHERE id_tipo_proveedor = 'AEROLINEA'";  // Filtra solo aerolíneas

                var aerolineas = await connection.QueryAsync(query);

                return Json(aerolineas);
            }
        }




        [HttpGet]
        public async Task<IActionResult> ObtenerAeropuertosDestino()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                                SELECT DISTINCT id_estacion, nombre
                                FROM ViajeVDT.dbo.estacion
                                WHERE id_tipo_estacion = 'AEROPUERTO'";  // Filtra solo aeropuertos

                var aeropuertosDestino = await connection.QueryAsync(query);

                return Json(aeropuertosDestino);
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
                    FROM ViajeVDT.dbo.moneda";  // Filtra todas las monedas disponibles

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
                id_tasa AS IdTasa, -- Usamos un alias uniforme
                id_idioma 
            FROM ViajeVDT.dbo.tasa
            WHERE id_tasa IS NOT NULL AND id_idioma = 'ES'";

                var suplementos2 = await connection.QueryAsync(query);

                Console.WriteLine("Suplementos obtenidos:");
                foreach (var suplemento2 in suplementos2)
                {
                    Console.WriteLine($"IdTasa: {suplemento2.IdTasa}");
                }

                return Json(suplementos2);
            }
        }








        [HttpPost]
        public async Task<IActionResult> CargarServicios([FromBody] ObjectoPrueba model)
        {
            try
            {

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
                return RedirectToAction("Index");

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }






    }
}

