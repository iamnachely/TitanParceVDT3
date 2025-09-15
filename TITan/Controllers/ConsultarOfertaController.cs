
using Common.Data.Entities;
using Dapper;
using Dapper;
using DocumentFormat.OpenXml.ExtendedProperties;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using TITan.Helpers;
using TITan.Models;

namespace TITan.Controllers
{

    public class ConsultarOfertaController : Controller
    {

        //private readonly string _connectionString = "Server=93.93.117.29;Database=ParceVDT;User Id=sa;Password=Fran1969;";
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
        private readonly IRepository<Moneda> _monedaRepository;
        private readonly IRepository<Usuario> _userRepository;
        private readonly IConfiguration _config;


        public ConsultarOfertaController(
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
            IRepository<Moneda> monedaRepository,
            IRepository<Usuario> userRepository,
             IConfiguration config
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
            _monedaRepository = monedaRepository;
            _userRepository = userRepository;
            _config = config;
        }





        public async Task<IActionResult> Index(int page = 1)
        {
            // Cargar solo los datos necesarios para la página actual
            var usuarios = await _userRepository.BuscarAsync("activo = 1");

            // Paginar los usuarios
            var usuariosPaginados = usuarios.Skip((page - 1) * 50).Take(50).ToList();

            // Cargar los datos solo cuando el usuario los necesite
            var idiomas = await _idiomaRepository.GetAllAsync();
            var tipos_servicios = await _tipo_servicioRepository.GetAllAsync();
            //  var proveedores = await _proveedorRepository.GetAllAsync();
            var monedas = await _monedaRepository.GetAllAsync();
            // var alojamientos = await _alojamientoRepository.BuscarAsync("id_idioma ='ES'");
            // var destinos = await _destinoRepository.BuscarAsync("id_idioma = 'ES' and id_destino IN ('Punta Cana', 'Madrid')");

            // var campanyas = await _campanyaRepository.GetAllAsync();
            // var servicios = await _servicioRespository.GetAllAsync();

            // Filtrar y agrupar los destinos
            //var destinoFiltrados = destinos
            //    .GroupBy(d => d.Id_Destino)
            //    .Select(g => g.First())
            //    .ToList();

            // Crear el modelo para la vista
            var model = new ConsultarOfertaViewModel
            {
                //Servicios = servicios.Any() ? new SelectList(servicios, "Id_Servicio", "Id_Servicio") : new SelectList(new List<SelectListItem>()),
                Idiomas = new SelectList(idiomas, "Id_Idioma", "Nombre"),
                Tipos_Servicios = new SelectList(tipos_servicios, "Id_Tipo_Servicio", "Id_Tipo_Servicio"),
                Monedas = new SelectList(monedas, "Id_Moneda", "Nombre"),
                // Proveedores = new SelectList(proveedores, "Id_Proveedor", "Nombre"),
                //Alojamientos = new SelectList(alojamientos, "Id_Alojamiento", "Nombre"),
                // Destinos = new SelectList(destinoFiltrados, "Id_Destino", "Id_Destino"),
                // Campanyas = new SelectList(campanyas, "Id_Campanya", "Nombre"),
                Usuarios = new SelectList(usuariosPaginados, "UserName", "UserName") // Paginados
            };

            return View(model);
        }











        public IActionResult DuplicarOferta()
        {
            return PartialView("DuplicarOferta");
        }

        public IActionResult ModificarOferta()
        {
            return PartialView("ModificarOferta");
        }

        public IActionResult Eliminar()
        {
            return PartialView("Eliminar");
        }

        [HttpPost]
        public async Task<IActionResult> BuscarOfertas([FromBody] ConsultarOfertaViewModel model, int page = 1, int pageSize = 100)
        {
            try
            {
                // 🔍 Mostrar datos recibidos
                Console.WriteLine("📥 Datos recibidos:");
                Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(model));

                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                // 📅 Ajustar fechas si solo se recibe una
                var fechaInicio = model.Inicio_Desde;
                var fechaFin = model.Salida_Desde;
                if (fechaInicio.HasValue && !fechaFin.HasValue) fechaFin = fechaInicio;
                if (fechaFin.HasValue && !fechaInicio.HasValue) fechaInicio = fechaFin;

                // 📦 Parámetros SQL seguros
                var parametros = new
                {
                    inicioDesde = fechaInicio ?? (object)DBNull.Value,
                    salidaDesde = fechaFin ?? (object)DBNull.Value,
                    idServicio = model.Id_Servicio ?? (object)DBNull.Value,
                    idIdioma = model.Id_Idioma ?? (object)DBNull.Value,
                    idTipoServicio = model.Id_Tipo_Servicio ?? (object)DBNull.Value,
                    idMoneda = model.Id_Moneda ?? (object)DBNull.Value,
                    idCampanya = (object)(model.Id_Campanyas != null && model.Id_Campanyas.Count == 1
                        ? model.Id_Campanyas.First()
                        : DBNull.Value),
                    idProveedor = model.Id_Proveedor ?? (object)DBNull.Value,
                    idPaisOrigen = model.Id_PaisOrigen ?? (object)DBNull.Value,
                    nombreOrigen = model.Nombre_Origen ?? (object)DBNull.Value,
                    idPaisDestino = model.Id_PaisDestino ?? (object)DBNull.Value,
                    idDestino = model.Id_Destino ?? (object)DBNull.Value,
                    aperturaDesde = model.Apertura_Desde ?? (object)DBNull.Value,
                    aperturaHasta = model.Apertura_Hasta ?? (object)DBNull.Value,
                    usuario = model.Usuario ?? (object)DBNull.Value,
                    precio_baseDesde = model.Precio_BaseDesde ?? (object)DBNull.Value,
                    precio_baseHasta = model.Precio_BaseHasta ?? (object)DBNull.Value,
                    descuentoDesde = model.DescuentoDesde ?? (object)DBNull.Value,
                    descuentoHasta = model.DescuentoHasta ?? (object)DBNull.Value,
                    idAlojamiento = model.Id_Alojamiento ?? (object)DBNull.Value,
                    noches = model.Noches ?? (object)DBNull.Value,
                    activo = model.Activo ?? (object)DBNull.Value,
                    codigo = model.Codigo ?? (object)DBNull.Value,
                    // Reemplazamos el DBNull.Value por una lista vacía si no hay días seleccionados.
                    // Convertir DayOfWeek a int
                    diasSeleccionados = model.DiasSeleccionados != null && model.DiasSeleccionados.Any()
    ? model.DiasSeleccionados.Select(d => (int)d).ToList() // Convierte DayOfWeek a int
    : new List<int>(), // Lista vacía de tipo int

                    mesInicio = model.MesInicio ?? (object)DBNull.Value
                };

                Console.WriteLine("📤 Parámetros enviados a SQL:");
                Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(parametros));

                // 🧠 Consulta base
                var baseQuery = @"SELECT * FROM dbo.fnFiltro(
            @idServicio, @idIdioma, @idTipoServicio, @idMoneda, @idCampanya,
            @idProveedor, @idPaisOrigen, @nombreOrigen, @idPaisDestino,
            @idDestino, @inicioDesde, @salidaDesde, @aperturaDesde,
            @aperturaHasta, @usuario, @precio_baseDesde, @precio_baseHasta,
            @descuentoDesde, @descuentoHasta, @idAlojamiento, @noches, @activo, @codigo)";

                // 📃 Consulta paginada
                var pagedQuery = $@"
            SELECT *
            FROM (
                SELECT 
                    ROW_NUMBER() OVER (ORDER BY id_servicio) AS RowNum,
                    *, COUNT(*) OVER() AS totalRegistros
                FROM ({baseQuery}) AS BaseData
            ) AS PagedData
            WHERE RowNum BETWEEN {(page - 1) * pageSize + 1} AND {page * pageSize}";

                // 🚀 Ejecutar consulta con timeout ampliado
                var resultados = await connection.QueryAsync<OfertaResultadoViewModel>(
                    pagedQuery,
                    parametros,
                    commandTimeout: 900
                );

                // 🧹 Filtro adicional por campañas si se seleccionaron
                if (model.Id_Campanyas != null && model.Id_Campanyas.Any())
                {
                    resultados = resultados.Where(r => model.Id_Campanyas.Contains((short)r.id_campanya)).ToList();
                }

                // 🧹 Filtro por fechas (Inicio y Salida)
                if (model.Inicio_Desde.HasValue)
                {
                    resultados = resultados.Where(r => r.inicio.HasValue && r.inicio.Value.Date >= model.Inicio_Desde.Value.Date).ToList();
                }

                if (model.Salida_Desde.HasValue)
                {
                    resultados = resultados.Where(r => r.regreso.HasValue && r.regreso.Value.Date <= model.Salida_Desde.Value.Date).ToList();
                }

                // 🗓️ Filtro adicional por días de la semana
                if (model.DiasSeleccionados != null && model.DiasSeleccionados.Any())
                {
                    resultados = resultados.Where(r => r.fecha_salida.HasValue && model.DiasSeleccionados.Contains(r.fecha_salida.Value.DayOfWeek)).ToList();
                }

                // 🧹 Filtro por mes de inicio
                if (model.MesInicio.HasValue)
                {
                    resultados = resultados.Where(r => r.inicio.HasValue && r.inicio.Value.Month == model.MesInicio.Value).ToList();
                }

                // 🧹 Filtrado de datos adicionales como Inicio/Fin si fuera necesario
                // Implementa filtros adicionales si es necesario, como rango de fechas específicas

                return Json(resultados);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ ERROR DETALLADO: " + ex.ToString());
                return BadRequest(new
                {
                    success = false,
                    message = "Error en la consulta",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }



        public class OfertaResultadoViewModel
        {
            public int totalRegistros { get; set; }


            public int id_servicio { get; set; }
            public int id_proveedor { get; set; }
            public string id_tipo_servicio { get; set; }
            public string id_idioma { get; set; }
            public string id_moneda { get; set; }
            public int id_campanya { get; set; }
            public string codigo { get; set; }
            public string nombreCampanya { get; set; }
            public string origen { get; set; }
            public string nombre_origen { get; set; }
            public string id_paisDestino { get; set; }
            public string destino { get; set; }
            public DateTime? inicio { get; set; }
            public DateTime? regreso { get; set; }         // NUEVO
            public DateTime? salida { get; set; }
            public DateTime? apertura { get; set; }
            // public DateTime? apertura_hasta { get; set; }
            public DateTime? Apertura_Desde { get; set; }
            public DateTime? Apertura_Hasta { get; set; }
            public string? Usuario { get; set; }
            public SelectList Usuarios { get; set; }
            //public string usuario { get; set; }
            public decimal? precio_base { get; set; }
            public decimal? precio_base_hasta { get; set; }
            public decimal? precio_mas_menos { get; set; } // NUEVO
            public decimal? totalTasa { get; set; }        // NUEVO
            public decimal? precioWeb { get; set; }        // NUEVO
            public decimal? descuento { get; set; }

            public int id_alojamiento { get; set; }
            public int noches { get; set; }
            public bool activo { get; set; }
            public string codigoOperador { get; set; }
            public string nombreProveedor { get; set; }
            public string nota { get; set; }
            public string nombreAlojamiento { get; set; }
            public string descripcionAlojamiento { get; set; }
            public string regimen { get; set; }
            public string segmento { get; set; }
            public string codigoAerolinea { get; set; }
            public string nombreAerolinea { get; set; }
            public int? MesInicio { get; set; } // Ej: 7 para julio



            public string origenVuelo { get; set; }
            public string id_estacion_origen { get; set; }
            public string id_estacion_destino { get; set; }
            public bool conexion { get; set; }



            public DateTime? fecha_regreso { get; set; }
            public DateTime? fecha_salida { get; set; }

            public string habitacion { get; set; }

        }

        //public object Get_config()
        //{
        //    return _config;
        //}

        [HttpGet]
        public async Task<IActionResult> GetHabitaciones(int id)
        {
            Console.WriteLine($"GetHabitaciones llamado con ID de servicio: {id}");

            var query = @"
        SELECT 
            ah.id_habitacion,
            sh.id_idioma,
            ah.id_tipo_habitacion,
            ah.codigo,
            ah.nombre,
            ah.grupo,
            ah.nota,
            sh.precio,
            ah.codigo_newblue,
            ah.nombre_newblue
        FROM servicio_habitacion sh
        INNER JOIN alojamiento_habitacion ah ON sh.id_habitacion = ah.id_habitacion
        WHERE sh.id_servicio = @id
    "; /*Esto trae todas las habitaciones en todos los idiomas  solo debe de tarer las habitaciones en el 
        * idioma que esten los resultados de la consulta */

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                var habitaciones = await connection.QueryAsync(query, new { id });
                return Json(habitaciones);
            }
        }


        [HttpPost]
        public async Task<IActionResult> GuardarCambiosHabitacion([FromBody] JsonElement data)
        {
            try
            {
                // 
                int idHabitacion = int.Parse(data.GetProperty("id_habitacion").ToString());
                string idIdioma = data.GetProperty("id_idioma").GetString();
                string tipo = data.GetProperty("id_tipo_habitacion").GetString();
                string codigo = data.GetProperty("codigo").GetString();
                string nombre = data.GetProperty("nombre").GetString();
                string grupo = data.GetProperty("grupo").GetString();
                decimal precio = decimal.Parse(data.GetProperty("precio").ToString(), CultureInfo.InvariantCulture);
                string codigoNB = data.GetProperty("codigo_newblue").GetString();
                string nombreNB = data.GetProperty("nombre_newblue").GetString();


                // Luego sigue con tu lógica SQL
                using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
                {
                    await connection.OpenAsync();

                    var query1 = @"UPDATE alojamiento_habitacion 
                           SET id_tipo_habitacion = @tipo, codigo = @codigo, nombre = @nombre, grupo = @grupo,
                               codigo_newblue = @codigoNB, nombre_newblue = @nombreNB
                           WHERE id_habitacion = @idHabitacion AND id_idioma = @idIdioma";

                    var query2 = @"UPDATE servicio_habitacion 
                           SET precio = @precio 
                           WHERE id_habitacion = @idHabitacion AND id_idioma = @idIdioma";

                    await connection.ExecuteAsync(query1, new { tipo, codigo, nombre, grupo, codigoNB, nombreNB, idHabitacion, idIdioma });
                    await connection.ExecuteAsync(query2, new { precio, idHabitacion, idIdioma });

                    return Json(new { success = true });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ ERROR: " + ex.Message);
                return Json(new { success = false, message = ex.Message });
            }
        }



        public class HabitacionEditViewModel
        {
            public int id_habitacion { get; set; }
            public string id_idioma { get; set; }
            public string id_tipo_habitacion { get; set; }
            public string codigo { get; set; }
            public string nombre { get; set; }
            public string grupo { get; set; }
            public decimal precio { get; set; }
            public string codigo_newblue { get; set; }
            public string nombre_newblue { get; set; }
        }


        [HttpGet]
        public async Task<IActionResult> GetTasas(int id)
        {
            var query = @"SELECT id_tasa, valor
                  FROM servicio_tasa
                  WHERE id_servicio = @id";

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                var tasas = await connection.QueryAsync(query, new { id });
                return Json(tasas);
            }
        }



        //Editar servicio
        [HttpPost]
        public async Task<IActionResult> EditarServicio([FromBody] JsonElement data)
        {
            try
            {
                Console.WriteLine("RECIBIDO:");
                Console.WriteLine(data.ToString());

                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                var parameters = new
                {

                    numeroServicio = data.GetProperty("numeroServicio").GetInt32(),
                    idMoneda = data.GetProperty("idMoneda").ValueKind == JsonValueKind.Null
                        ? null
                        : data.GetProperty("idMoneda").GetString(),

                    idCampanya = data.GetProperty("idCampanya").ValueKind == JsonValueKind.Null
                        ? (short?)null
                        : (short?)data.GetProperty("idCampanya").GetInt32(),

                    idProveedor = data.GetProperty("idProveedor").ValueKind == JsonValueKind.Null
                        ? null
                        : data.GetProperty("idProveedor").GetString(),

                    precioBase = data.GetProperty("precioBase").ValueKind == JsonValueKind.Null
                        ? (decimal?)null
                        : data.GetProperty("precioBase").GetDecimal(),

                    descuento = data.GetProperty("descuento").ValueKind == JsonValueKind.Null
                        ? (decimal?)null
                        : data.GetProperty("descuento").GetDecimal(),

                    precioMasMenos = data.GetProperty("precioMasMenos").ValueKind == JsonValueKind.Null
                        ? (decimal?)null
                        : data.GetProperty("precioMasMenos").GetDecimal(),

                    baja = data.GetProperty("baja").GetBoolean() ? 1 : 0,

                    idAerolinea = data.GetProperty("idAerolinea").ValueKind == JsonValueKind.Null
                        ? null
                        : data.GetProperty("idAerolinea").GetString()
                };

                await connection.ExecuteAsync("spEditaServicio", parameters, commandType: CommandType.StoredProcedure);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }










        //[HttpPost]
        //public async Task<IActionResult> EditarServicioMasivo([FromBody] JsonElement data)
        //{
        //    try
        //    {
        //        var ids = JsonSerializer.Deserialize<List<int>>(data.GetProperty("ids").ToString());
        //        var cambios = data.GetProperty("cambios");

        //        using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        //        await connection.OpenAsync();

        //        int editados = 0, noEditados = 0;

        //        foreach (var id in ids)
        //        {
        //            try
        //            {
        //                var parameters = new
        //                {
        //                    numeroServicio = id,
        //                    idMoneda = cambios.GetProperty("idMoneda").ValueKind == JsonValueKind.Null ? null : cambios.GetProperty("idMoneda").GetString(),
        //                    idCampanya = cambios.GetProperty("idCampanya").ValueKind == JsonValueKind.Null ? (short?)null : (short?)cambios.GetProperty("idCampanya").GetInt32(),
        //                    idProveedor = cambios.GetProperty("idProveedor").ValueKind == JsonValueKind.Null ? null : cambios.GetProperty("idProveedor").GetString(),
        //                    precioBase = cambios.GetProperty("precioBase").ValueKind == JsonValueKind.Null ? (decimal?)null : cambios.GetProperty("precioBase").GetDecimal(),
        //                    descuento = cambios.GetProperty("descuento").ValueKind == JsonValueKind.Null ? (decimal?)null : cambios.GetProperty("descuento").GetDecimal(),
        //                    precioMasMenos = cambios.GetProperty("precioMasMenos").ValueKind == JsonValueKind.Null ? (decimal?)null : cambios.GetProperty("precioMasMenos").GetDecimal(),
        //                    baja = cambios.GetProperty("baja").GetBoolean() ? 1 : 0,
        //                    idAerolinea = cambios.GetProperty("idAerolinea").ValueKind == JsonValueKind.Null ? null : cambios.GetProperty("idAerolinea").GetString()
        //                };

        //                await connection.ExecuteAsync("spEditaServicio", parameters, commandType: CommandType.StoredProcedure);
        //                editados++;
        //            }
        //            catch
        //            {
        //                noEditados++;
        //            }
        //        }

        //        return Json(new { success = true, editados, noEditados });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = ex.Message });
        //    }
        //}













        [HttpGet]
        public async Task<IActionResult> GetAerolineas()
        {
            var query = @"
        SELECT id_proveedor, nombre 
        FROM proveedor 
        WHERE id_tipo_proveedor = 'AEROLINEA'
    ";

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var aerolineas = await connection.QueryAsync<AerolineaDTO>(query);
            return Json(aerolineas);
        }

        public class AerolineaDTO
        {
            public string id_proveedor { get; set; }
            public string nombre { get; set; }
        }



        [HttpGet]
        public async Task<IActionResult> GetMonedas()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var result = await connection.QueryAsync("SELECT id_moneda, nombre FROM moneda");
            return Json(result);
        }

        //[HttpGet]
        //public async Task<IActionResult> GetCampanyas()
        //{
        //    using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        //    var result = await connection.QueryAsync("SELECT id_campanya, id_idioma, nombre FROM campanya");

        //    var response = result.Select(item => new
        //    {
        //        value = item.id_campanya + "-" + item.id_idioma, // Para identificar única combinación
        //        text = $"{item.nombre} ({item.id_idioma})"
        //    });

        //    return Json(response);
        //}


        [HttpGet]
        public async Task<IActionResult> GetCampanyas()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var result = await connection.QueryAsync("SELECT id_campanya, nombre FROM campanya WHERE id_idioma = 'US'");

            return Json(result); // [{ id_campanya, nombre }]
        }




        [HttpGet]
        public async Task<IActionResult> GetProveedores()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var result = await connection.QueryAsync("SELECT id_proveedor, nombre FROM proveedor WHERE id_tipo_proveedor = 'TOUR OPERADOR'");

            return Json(result); // [{ id_proveedor, nombre }]
        }




        //[HttpPost]
        //public async Task<IActionResult> DuplicarServicio([FromBody] JsonElement data)
        //{
        //    try
        //    {
        //        var numeroServicio = data.GetProperty("numeroServicio").GetInt32();
        //        var idCampanya = data.TryGetProperty("idCampanya", out var camp) && camp.ValueKind != JsonValueKind.Null ? camp.GetInt32() : (int?)null;
        //        var idIdioma = data.TryGetProperty("idIdioma", out var idioma) && idioma.ValueKind != JsonValueKind.Null ? idioma.GetString() : null;

        //        var moneda = data.TryGetProperty("moneda", out var mon) && mon.ValueKind != JsonValueKind.Null ? mon.GetString()?.ToUpper() : "EUR";
        //        var origenVuelo = data.TryGetProperty("origenVuelo", out var ov) && ov.ValueKind != JsonValueKind.Null ? ov.GetString() : "Madrid";
        //        var idPais = data.TryGetProperty("idPais", out var pais) && pais.ValueKind != JsonValueKind.Null ? pais.GetString()?.ToUpper() : "ES";
        //        var destino = data.TryGetProperty("destino", out var dest) && dest.ValueKind != JsonValueKind.Null ? dest.GetString()?.ToUpper() : null;

        //        var tipoServicio = data.TryGetProperty("tipoServicio", out var ts) && ts.ValueKind != JsonValueKind.Null
        //          ? ts.GetString()?.ToUpper() : "OFERTA";





        //        string idPaisDestino = !string.IsNullOrWhiteSpace(destino) ? ObtenerPaisDestino(destino) : null;


        //        using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        //        // 1. Duplicar Servicio (esto sí se mantiene directo aquí)
        //        var parametrosDuplicar = new DynamicParameters();
        //        parametrosDuplicar.Add("@numeroServicio", numeroServicio);
        //        parametrosDuplicar.Add("@idIdioma", idIdioma);
        //        parametrosDuplicar.Add("@idCampanya", idCampanya);
        //        parametrosDuplicar.Add("@codigoEstacionOrigen", "MAD");
        //        parametrosDuplicar.Add("@origen", origenVuelo);
        //        parametrosDuplicar.Add("@pais", idPais);

        //        await connection.ExecuteAsync("spDuplicaServicio", parametrosDuplicar, commandType: CommandType.StoredProcedure);







        //        // Ejecutar helper: ActualizarInicio (siempre)
        //        //var inicioModel = new InicioViewModel
        //        //{
        //        //    tipoServicio = tipoServicio,
        //        //    idCampanya = idCampanya ?? 0,
        //        //    destino = destino,
        //        //    idIdioma = idIdioma,
        //        //    idMoneda = moneda,
        //        //    origen = origenVuelo,
        //        //    idPaisOrigen = idPais,

        //        //};
        //        //await _servicioHelpers.ActualizarInicio(inicioModel);



        //        // Ejecutar solo uno según tipoServicio
        //        //if (tipoServicio == "OFERTA")
        //        //{
        //        //    var alojamientoModel = new AlojamientoDestinoViewModel
        //        //    {
        //        //        idIdioma = idIdioma,
        //        //        idTipoServicio = tipoServicio,
        //        //        idCampanya = idCampanya ?? 0,
        //        //        idMoneda = moneda,
        //        //        idPaisOrigen = "ES",
        //        //        idOrigen = origenVuelo,
        //        //        idDestino = destino,
        //        //        //   idPaisDestino = idPaisDestino
        //        //    };
        //        //    await _servicioHelpers.ActualizaAlojamientoDestino(alojamientoModel);
        //        //}
        //        //else if (tipoServicio == "COMBINADO")
        //        //{
        //        //    var combinadoModel = new AlojamientoCombinadoViewModel
        //        //    {
        //        //        IdIdioma = idIdioma,
        //        //        IdTipoServicio = tipoServicio,
        //        //        IdCampanya = idCampanya ?? 0,
        //        //        IdMoneda = moneda,
        //        //        IdPaisOrigen = idPais,
        //        //        IdOrigen = origenVuelo,
        //        //        IdDestino = destino,
        //        //        IdPaisDestino = idPaisDestino
        //        //    };
        //        //    await _servicioHelpers.ActualizaAlojamientoCombinado(combinadoModel);

        //        //}


        //        return Json(new { success = true });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = ex.Message });
        //    }
        //}


        //[HttpPost]
        //public async Task<IActionResult> DuplicarServicio([FromBody] JsonElement data)
        //{
        //    try
        //    {
        //        var numeroServicio = data.GetProperty("numeroServicio").GetInt32();
        //        var idCampanya = data.TryGetProperty("idCampanya", out var camp) && camp.ValueKind != JsonValueKind.Null
        //            ? camp.GetInt32()
        //            : (int?)null;

        //        var idIdioma = data.TryGetProperty("idIdioma", out var idioma) &&
        //                       idioma.ValueKind == JsonValueKind.String &&
        //                       !string.IsNullOrWhiteSpace(idioma.GetString())
        //            ? idioma.GetString()
        //            : null;

        //        var codigoEstacionOrigen = data.TryGetProperty("codigoEstacionOrigen", out var est) && est.ValueKind != JsonValueKind.Null
        //            ? est.GetString()
        //            : null;

        //        var origen = data.TryGetProperty("origen", out var ov) && ov.ValueKind != JsonValueKind.Null
        //            ? ov.GetString()
        //            : null;

        //        var pais = data.TryGetProperty("pais", out var p) && p.ValueKind != JsonValueKind.Null
        //            ? p.GetString()
        //            : null;

        //        if (string.IsNullOrWhiteSpace(idIdioma))
        //        {
        //            return Json(new { success = false, message = "El idioma es obligatorio para duplicar correctamente." });
        //        }

        //        using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        //        var conteoAntes = await connection.ExecuteScalarAsync<int>(@"
        //    SELECT COUNT(*) FROM servicio 
        //    WHERE id_tipo_servicio = (SELECT id_tipo_servicio FROM servicio WHERE id_servicio = @numeroServicio)
        //      AND id_idioma = @idIdioma AND id_campanya = @idCampanya
        //", new { numeroServicio, idIdioma, idCampanya });

        //        var parametros = new DynamicParameters();
        //        parametros.Add("@numeroServicio", numeroServicio);
        //        parametros.Add("@idIdioma", idIdioma);
        //        parametros.Add("@idCampanya", idCampanya);
        //        parametros.Add("@codigoEstacionOrigen", codigoEstacionOrigen);
        //        parametros.Add("@origen", origen);
        //        parametros.Add("@pais", pais);

        //        await connection.ExecuteAsync("spDuplicaServicio", parametros, commandType: CommandType.StoredProcedure);

        //        var conteoDespues = await connection.ExecuteScalarAsync<int>(@"
        //    SELECT COUNT(*) FROM servicio 
        //    WHERE id_tipo_servicio = (SELECT id_tipo_servicio FROM servicio WHERE id_servicio = @numeroServicio)
        //      AND id_idioma = @idIdioma AND id_campanya = @idCampanya
        //", new { numeroServicio, idIdioma, idCampanya });

        //        var seDuplico = conteoDespues > conteoAntes;

        //        return Json(new { success = seDuplico });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = ex.Message });
        //    }
        //}










        [HttpGet]
        public async Task<IActionResult> GetUltimoIdServicio()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var id = await connection.ExecuteScalarAsync<int>("SELECT MAX(id_servicio) FROM servicio");
            return Json(new { id_servicio = id });
        }

        [HttpGet]
        public async Task<IActionResult> GetEstaciones()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var estaciones = await connection.QueryAsync("SELECT id_estacion, nombre FROM estacion WHERE id_idioma = 'ES'");
            return Json(estaciones);
        }

        [HttpGet]
        public async Task<IActionResult> GetDestinos()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var result = await connection.QueryAsync("SELECT id_destino FROM destino WHERE id_idioma = 'ES'");

            return Json(result); // [{ id_destino }]
        }



        [HttpGet]
        public async Task<IActionResult> GetPaises()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var paises = await connection.QueryAsync("SELECT id_pais, nombre FROM pais WHERE id_idioma = 'ES'");
            return Json(paises);
        }


        [HttpGet]
        public async Task<IActionResult> GetDatosServicio(int id)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var sql = @"
        SELECT 
            id_estacion_origen AS codigoEstacionOrigen,
            origen,
            id_pais_origen AS pais
        FROM servicio_itinerario
        WHERE id_servicio = @id AND segmento = 1
    ";

            var datos = await connection.QueryFirstOrDefaultAsync(sql, new { id });
            return Json(datos);
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarTasa([FromBody] TasaActualizarModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest("Modelo vacío");

                Console.WriteLine($"Recibido: servicio={model.id_servicio}, tasa={model.id_tasa}, valor={model.valor}");

                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                string query = @"UPDATE servicio_tasa 
                         SET valor = @valor 
                         WHERE id_servicio = @id_servicio AND id_tasa = @id_tasa";

                await connection.ExecuteAsync(query, model);
                return Ok();
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public class TasaActualizarModel
        {
            public int id_servicio { get; set; }
            public string id_tasa { get; set; }
            public decimal valor { get; set; }
        }
        [HttpGet]
        public async Task<IActionResult> GetIdiomas()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var idiomas = await connection.QueryAsync("SELECT id_idioma, nombre FROM idioma ORDER BY nombre");
            return Json(idiomas);
        }




        private string ObtenerPaisDestino(string destino)
        {
            if (string.IsNullOrEmpty(destino))
                return "do"; // Valor seguro por defecto

            destino = destino.ToLower();

            return destino switch
            {
                "punta cana" => "do",
                "riviera maya" => "mx",
                "costa mujeres" => "mx",
                "cancún" => "mx",
                "la romana" => "do",
                "isla de sal" => "cv",
                "trinidad" => "cu",
                "la habana" => "cu",
                "malé" => "mv",
                _ => "do"
            };
        }

        //
        private async Task<string> ObtenerIdDestino(SqlConnection connection, SqlTransaction transaction, string nombreDestino)
        {
            if (string.IsNullOrWhiteSpace(nombreDestino))
                return null;

            const string query = @"SELECT TOP 1 id_destino FROM destino WHERE nombre = @NombreDestino";
            return await connection.QueryFirstOrDefaultAsync<string>(query, new { NombreDestino = nombreDestino }, transaction);
        }


        [HttpPost]
        public async Task<IActionResult> EliminarPais([FromBody] dynamic data)
        {
            try
            {
                string idPais = data.Id_Pais;
                string idIdioma = data.Id_Idioma;

                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                var sql = @"DELETE FROM pais WHERE id_pais = @Id_Pais AND id_idioma = @Id_Idioma";

                var rows = await connection.ExecuteAsync(sql, new { Id_Pais = idPais, Id_Idioma = idIdioma });

                if (rows > 0)
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, message = "No se encontró el país para eliminar." });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar: {ex.Message}");
                return Json(new { success = false, message = "Error técnico: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAlojamientosFiltrados(string busqueda)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                var sql = @"
            SELECT TOP 20 id_alojamiento, nombre
            FROM alojamiento
            WHERE id_idioma = 'ES' AND nombre LIKE @busqueda
            ORDER BY nombre";

                var resultado = await connection.QueryAsync(sql, new { busqueda = $"%{busqueda}%" });

                return Json(resultado);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ ERROR en GetAlojamientosFiltrados: " + ex.ToString());
                return Json(new { success = false, message = ex.Message });
            }
        }





        //Para Duplicar servicios masivos
        //[HttpPost]
        //public async Task<IActionResult> DuplicarServicio([FromBody] JsonElement data)
        //{
        //    try
        //    {
        //        var numeroServicio = data.GetProperty("numeroServicio").GetInt32();
        //        var idCampanya = data.TryGetProperty("idCampanya", out var camp) && camp.ValueKind != JsonValueKind.Null
        //            ? camp.GetInt32()
        //            : (int?)null;

        //        var idIdioma = data.TryGetProperty("idIdioma", out var idioma) &&
        //                       idioma.ValueKind == JsonValueKind.String &&
        //                       !string.IsNullOrWhiteSpace(idioma.GetString())
        //            ? idioma.GetString()
        //            : null;

        //        var codigoEstacionOrigen = data.TryGetProperty("codigoEstacionOrigen", out var est) && est.ValueKind != JsonValueKind.Null
        //            ? est.GetString()
        //            : null;

        //        var origen = data.TryGetProperty("origen", out var ov) && ov.ValueKind != JsonValueKind.Null
        //            ? ov.GetString()
        //            : null;

        //        var pais = data.TryGetProperty("pais", out var p) && p.ValueKind != JsonValueKind.Null
        //            ? p.GetString()
        //            : null;

        //        if (string.IsNullOrWhiteSpace(idIdioma))
        //        {
        //            return Json(new { success = false, message = "El idioma es obligatorio para duplicar correctamente." });
        //        }

        //        using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        //        var parametros = new DynamicParameters();
        //        parametros.Add("@numeroServicio", numeroServicio);
        //        parametros.Add("@idIdioma", idIdioma);
        //        parametros.Add("@idCampanya", idCampanya);
        //        parametros.Add("@codigoEstacionOrigen", codigoEstacionOrigen);
        //        parametros.Add("@origen", origen);
        //        parametros.Add("@pais", pais);

        //        await connection.ExecuteAsync("spDuplicaServicio", parametros, commandType: CommandType.StoredProcedure);

        //        // ✅ Si no lanza excepción, se considera duplicado con éxito
        //        return Json(new { success = true });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = ex.Message });
        //    }
        //}













        //[HttpPost]
        //public async Task<IActionResult> ContarOfertas([FromBody] ConsultarOfertaViewModel model)
        //{
        //    try
        //    {
        //        using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        //        // 📅 Ajustar fechas si solo se recibe una
        //        var fechaInicio = model.Inicio_Desde;
        //        var fechaFin = model.Salida_Desde;
        //        if (fechaInicio.HasValue && !fechaFin.HasValue) fechaFin = fechaInicio;
        //        if (fechaFin.HasValue && !fechaInicio.HasValue) fechaInicio = fechaFin;

        //        var parametros = new
        //        {
        //            inicioDesde = fechaInicio ?? (object)DBNull.Value,
        //            salidaDesde = fechaFin ?? (object)DBNull.Value,
        //            idServicio = model.Id_Servicio ?? (object)DBNull.Value,
        //            idIdioma = model.Id_Idioma ?? (object)DBNull.Value,
        //            idTipoServicio = model.Id_Tipo_Servicio ?? (object)DBNull.Value,
        //            idMoneda = model.Id_Moneda ?? (object)DBNull.Value,
        //            idCampanya = (object)(model.Id_Campanyas != null && model.Id_Campanyas.Count == 1
        //                ? model.Id_Campanyas.First()
        //                : DBNull.Value),
        //            idProveedor = model.Id_Proveedor ?? (object)DBNull.Value,
        //            idPaisOrigen = model.Id_PaisOrigen ?? (object)DBNull.Value,
        //            nombreOrigen = model.Nombre_Origen ?? (object)DBNull.Value,
        //            idPaisDestino = model.Id_PaisDestino ?? (object)DBNull.Value,
        //            idDestino = model.Id_Destino ?? (object)DBNull.Value,
        //            aperturaDesde = model.Apertura_Desde ?? (object)DBNull.Value,
        //            aperturaHasta = model.Apertura_Hasta ?? (object)DBNull.Value,
        //            usuario = model.Usuario ?? (object)DBNull.Value,
        //            precio_baseDesde = model.Precio_BaseDesde ?? (object)DBNull.Value,
        //            precio_baseHasta = model.Precio_BaseHasta ?? (object)DBNull.Value,
        //            descuentoDesde = model.DescuentoDesde ?? (object)DBNull.Value,
        //            descuentoHasta = model.DescuentoHasta ?? (object)DBNull.Value,
        //            idAlojamiento = model.Id_Alojamiento ?? (object)DBNull.Value,
        //            noches = model.Noches ?? (object)DBNull.Value,
        //            activo = model.Activo ?? (object)DBNull.Value,
        //            codigo = model.Codigo ?? (object)DBNull.Value,
        //            diasSeleccionados = model.DiasSeleccionados != null && model.DiasSeleccionados.Any()
        //                ? model.DiasSeleccionados.Select(d => (int)d).ToList()
        //                : new List<int>(),
        //            mesInicio = model.MesInicio ?? (object)DBNull.Value
        //        };

        //        var query = @"SELECT COUNT(*) FROM dbo.fnFiltro(
        //    @idServicio, @idIdioma, @idTipoServicio, @idMoneda, @idCampanya,
        //    @idProveedor, @idPaisOrigen, @nombreOrigen, @idPaisDestino,
        //    @idDestino, @inicioDesde, @salidaDesde, @aperturaDesde,
        //    @aperturaHasta, @usuario, @precio_baseDesde, @precio_baseHasta,
        //    @descuentoDesde, @descuentoHasta, @idAlojamiento, @noches, @activo, @codigo)";

        //        var total = await connection.ExecuteScalarAsync<int>(query, parametros);
        //        return Json(new { total });
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("❌ ERROR en ContarOfertas: " + ex.ToString());
        //        return BadRequest(new { success = false, message = "Error al contar", error = ex.Message });
        //    }
        //}




        //[HttpPost]
        //public async Task<IActionResult> DuplicarServicio([FromBody] JsonElement data)
        //{
        //    try
        //    {
        //        using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        //        var parameters = new DynamicParameters();
        //        parameters.Add("@numeroServicio", data.GetProperty("numeroServicio").GetInt32());
        //        parameters.Add("@idCampanya", data.GetProperty("idCampanya").GetInt32());
        //        parameters.Add("@idIdioma", data.GetProperty("idIdioma").GetString());
        //        parameters.Add("@codigoEstacionOrigen", data.TryGetProperty("codigoEstacionOrigen", out var ceo) ? ceo.GetString() : null);
        //        parameters.Add("@origen", data.TryGetProperty("origen", out var ori) ? ori.GetString() : null);
        //        parameters.Add("@pais", data.TryGetProperty("pais", out var pais) ? pais.GetString() : null);

        //        var nuevoId = await connection.QueryFirstOrDefaultAsync<int>(
        //            "spDuplicaServicio", parameters, commandType: CommandType.StoredProcedure);

        //        return Json(new { success = nuevoId > 0, nuevoId });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = ex.Message });
        //    }
        //}


        [HttpPost]
        public async Task<IActionResult> DuplicarServicio([FromBody] JsonElement data)
        {
            int numero = data.GetProperty("numeroServicio").GetInt32();
            string idioma = data.GetProperty("idIdioma").GetString();

            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                var parameters = new
                {
                    numeroServicio = numero,
                    idCampanya = data.TryGetProperty("idCampanya", out var camp) && camp.ValueKind != JsonValueKind.Null
                        ? (short?)camp.GetInt32()
                        : null,
                    idIdioma = idioma,
                    codigoEstacionOrigen = data.TryGetProperty("codigoEstacionOrigen", out var est) && est.ValueKind != JsonValueKind.Null
                        ? est.GetString()
                        : null,
                    origen = data.TryGetProperty("origen", out var org) && org.ValueKind != JsonValueKind.Null
                        ? org.GetString()
                        : null,
                    pais = data.TryGetProperty("pais", out var pa) && pa.ValueKind != JsonValueKind.Null
                        ? pa.GetString()
                        : null
                };

                Console.WriteLine($"🔁 Ejecutando duplicado: Servicio {numero} | Idioma {idioma}");

                await connection.ExecuteAsync("spDuplicaServicio", parameters, commandType: CommandType.StoredProcedure);

                // ⚠️ No evalúes result (-1), solo errores lanzados
                return Ok(new { mensaje = $"Servicio {numero} duplicado con éxito." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al duplicar servicio {numero}: {ex.Message}");
                return BadRequest(new
                {
                    mensaje = $"Error al duplicar servicio {numero}",
                    detalle = ex.Message
                });
            }
        }



















        [HttpPost]
        public async Task<IActionResult> ContarServicios([FromBody] ConsultarOfertaViewModel model)
        {
            try
            {

                if (model.Activo == null)
                {
                    model.Activo = true; // Si no se especifica, asumimos que queremos ofertas activas
                }
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                var fechaInicio = model.Inicio_Desde;
                var fechaFin = model.Salida_Desde;
                if (fechaInicio.HasValue && !fechaFin.HasValue) fechaFin = fechaInicio;
                if (fechaFin.HasValue && !fechaInicio.HasValue) fechaInicio = fechaFin;

                var parametros = new
                {
                    inicioDesde = fechaInicio ?? (object)DBNull.Value,
                    salidaDesde = fechaFin ?? (object)DBNull.Value,
                    idServicio = model.Id_Servicio ?? (object)DBNull.Value,
                    idIdioma = model.Id_Idioma ?? (object)DBNull.Value,
                    idTipoServicio = model.Id_Tipo_Servicio ?? (object)DBNull.Value,
                    idMoneda = model.Id_Moneda ?? (object)DBNull.Value,
                    idCampanya = (object)(model.Id_Campanyas != null && model.Id_Campanyas.Count == 1
                        ? model.Id_Campanyas.First()
                        : DBNull.Value),
                    idProveedor = model.Id_Proveedor ?? (object)DBNull.Value,
                    idPaisOrigen = model.Id_PaisOrigen ?? (object)DBNull.Value,
                    nombreOrigen = model.Nombre_Origen ?? (object)DBNull.Value,
                    idPaisDestino = model.Id_PaisDestino ?? (object)DBNull.Value,
                    idDestino = model.Id_Destino ?? (object)DBNull.Value,
                    aperturaDesde = model.Apertura_Desde ?? (object)DBNull.Value,
                    aperturaHasta = model.Apertura_Hasta ?? (object)DBNull.Value,
                    usuario = model.Usuario ?? (object)DBNull.Value,
                    precio_baseDesde = model.Precio_BaseDesde ?? (object)DBNull.Value,
                    precio_baseHasta = model.Precio_BaseHasta ?? (object)DBNull.Value,
                    descuentoDesde = model.DescuentoDesde ?? (object)DBNull.Value,
                    descuentoHasta = model.DescuentoHasta ?? (object)DBNull.Value,
                    idAlojamiento = model.Id_Alojamiento ?? (object)DBNull.Value,
                    noches = model.Noches ?? (object)DBNull.Value,
                    activo = model.Activo ?? (object)DBNull.Value,
                    codigo = model.Codigo ?? (object)DBNull.Value,
                    diasSeleccionados = model.DiasSeleccionados?.Select(d => (int)d).ToList() ?? new List<int>(),
                    mesInicio = model.MesInicio ?? (object)DBNull.Value
                };

                var baseQuery = @"SELECT * FROM dbo.fnFiltro(
            @idServicio, @idIdioma, @idTipoServicio, @idMoneda, @idCampanya,
            @idProveedor, @idPaisOrigen, @nombreOrigen, @idPaisDestino,
            @idDestino, @inicioDesde, @salidaDesde, @aperturaDesde,
            @aperturaHasta, @usuario, @precio_baseDesde, @precio_baseHasta,
            @descuentoDesde, @descuentoHasta, @idAlojamiento, @noches,
            @activo, @codigo)";

                // 🔴 SIN FILTROS EN C#
                var resultados = await connection.QueryAsync<OfertaResultadoViewModel>(
                    baseQuery, parametros, commandTimeout: 900);

                var ids = resultados.Select(r => r.id_servicio).ToList(); // NO DISTINCT
                var total = ids.Count;

                return Ok(new
                {
                    total,
                    ids
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Error al contar los servicios",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }






        [HttpGet]
        public async Task<IActionResult> GetDestinosFiltrados(string busqueda)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                var sql = @"
        SELECT TOP 20 id_destino
        FROM destino
        WHERE id_idioma = 'ES' AND (id_destino LIKE @busqueda)
        ORDER BY id_destino";

                var resultado = await connection.QueryAsync(sql, new { busqueda = $"%{busqueda}%" });

                // Asegúrate de que se retorne el objeto con id_destino tanto como 'value' y 'text'
                var response = resultado.Select(item => new
                {
                    value = item.id_destino,  // Se usa id_destino como valor
                    text = item.id_destino    // Se usa id_destino como texto
                });

                return Json(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ ERROR en GetDestinosFiltrados: " + ex.ToString());
                return Json(new { success = false, message = ex.Message });
            }
        }


        //Modal de Editar
        [HttpGet]
        public async Task<IActionResult> GetProveedoresFiltrados2(string busqueda, int page = 1, int pageSize = 20)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                var sql = @"
        SELECT id_proveedor, nombre
        FROM proveedor
        WHERE id_tipo_proveedor = 'TOUR OPERADOR' AND nombre LIKE @busqueda
        ORDER BY nombre
        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";

                var resultado = await connection.QueryAsync(sql, new
                {
                    busqueda = $"%{busqueda}%",
                    offset = (page - 1) * pageSize,
                    pageSize
                });

                var response = resultado.Select(item => new
                {
                    value = item.id_proveedor,
                    text = item.nombre
                });

                return Json(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ ERROR en GetProveedoresFiltrados2: " + ex.ToString());
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCampanyasFiltradas2(string busqueda)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                var sql = @"
            SELECT TOP 20 id_campanya, id_idioma, nombre
            FROM campanya
            WHERE nombre LIKE @busqueda
            ORDER BY nombre";

                var resultado = await connection.QueryAsync(sql, new { busqueda = $"%{busqueda}%" });

                var response = resultado.Select(item => new
                {
                    value = item.id_campanya + "-" + item.id_idioma,
                    text = $"{item.nombre} ({item.id_idioma})"
                });

                return Json(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ ERROR en GetCampanyasFiltradas2: " + ex.ToString());
                return Json(new { success = false, message = ex.Message });
            }
        }



        [HttpGet]
        public async Task<IActionResult> GetAerolineasFiltradas2(string busqueda, int page = 1, int pageSize = 20)
        {
            try
            {
                var query = @"
        SELECT id_proveedor, nombre
        FROM proveedor
        WHERE id_tipo_proveedor = 'AEROLINEA' AND nombre LIKE @busqueda
        ORDER BY nombre
        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";

                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                var aerolineas = await connection.QueryAsync(query, new { busqueda = $"%{busqueda}%", offset = (page - 1) * pageSize, pageSize });

                var response = aerolineas.Select(item => new
                {
                    value = item.id_proveedor,
                    text = item.nombre
                });

                return Json(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ ERROR en GetAerolineasFiltradas2: " + ex.ToString());
                return Json(new { success = false, message = ex.Message });
            }
        }











        //Tasas Masivas de editar
        // ✅ Clase para comparar listas
        public class ListComparer<T> : IEqualityComparer<List<T>>
        {
            public bool Equals(List<T> x, List<T> y) => x.SequenceEqual(y);
            public int GetHashCode(List<T> obj) => string.Join(",", obj).GetHashCode();
        }

        public class ServicioTasa
        {
            public int id_servicio { get; set; }
            public string id_tasa { get; set; }
        }

        public class TasasMasivasViewModel
        {
            public List<int> idsServicio { get; set; }
            public List<TasaValor> tasas { get; set; }
        }

        public class TasaValor
        {
            public string id_tasa { get; set; }
            public decimal valor { get; set; }
        }


        // ✅ Verificar si las tasas son iguales entre todos los servicios
        [HttpPost]
        public async Task<IActionResult> VerificarTasasMasivas([FromBody] List<int> idsServicio)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var query = @"SELECT id_servicio, id_tasa FROM servicio_tasa WHERE id_servicio IN @Ids";

            var tasasPorServicio = await connection.QueryAsync<ServicioTasa>(query, new { Ids = idsServicio });

            var agrupado = tasasPorServicio
                .GroupBy(x => x.id_servicio)
                .ToDictionary(g => g.Key, g => g.Select(x => x.id_tasa).OrderBy(x => x).ToList());

            var tasasUnicas = agrupado.Values.Distinct(new ListComparer<string>()).ToList();

            if (tasasUnicas.Count == 1)
            {
                var detalles = await connection.QueryAsync("SELECT id_tasa, valor FROM servicio_tasa WHERE id_servicio = @id", new { id = agrupado.Keys.First() });
                return Ok(new { success = true, tasas = detalles });
            }

            return Ok(new { success = false, message = "Los servicios tienen tasas distintas." });
        }

        [HttpPost]
        public async Task<IActionResult> GuardarTasasMasivas([FromBody] TasasMasivasViewModel model)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                int lote = 50; // puedes ajustar a 20, 100, etc.

                // Dividir ids en bloques de 50
                var bloques = model.idsServicio
                    .Select((id, index) => new { id, index })
                    .GroupBy(x => x.index / lote)
                    .Select(g => g.Select(x => x.id).ToList())
                    .ToList();

                foreach (var bloque in bloques)
                {
                    var parametros = new List<object>();

                    foreach (var idServicio in bloque)
                    {
                        foreach (var tasa in model.tasas)
                        {
                            parametros.Add(new
                            {
                                idServicio,
                                idTasa = tasa.id_tasa,
                                valor = tasa.valor
                            });
                        }
                    }

                    // Ejecutar todos los updates de este bloque
                    await connection.ExecuteAsync(@"
                UPDATE servicio_tasa
                SET valor = @valor
                WHERE id_servicio = @idServicio AND id_tasa = @idTasa", parametros);
                }

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }










        public class ServicioEditarViewModel
        {
            public int numeroServicio { get; set; }
            public string? idMoneda { get; set; }
            public short? idCampanya { get; set; }
            public string? idProveedor { get; set; }
            public decimal? precioBase { get; set; }
            public decimal? descuento { get; set; }
            public decimal? precioMasMenos { get; set; }
            public bool baja { get; set; }
            public string? idAerolinea { get; set; }
        }



        [HttpPost]
        public async Task<IActionResult> EditarServiciosMasivo([FromBody] List<ServicioEditarViewModel> servicios)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                foreach (var servicio in servicios)
                {
                    var parameters = new
                    {
                        numeroServicio = servicio.numeroServicio,
                        idMoneda = servicio.idMoneda,
                        idCampanya = servicio.idCampanya,
                        idProveedor = servicio.idProveedor,
                        precioBase = servicio.precioBase,
                        descuento = servicio.descuento,
                        precioMasMenos = servicio.precioMasMenos,
                        baja = servicio.baja ? 1 : 0,
                        idAerolinea = servicio.idAerolinea
                    };

                    await connection.ExecuteAsync("spEditaServicio", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 880);
                }

                return Json(new { success = true, editados = servicios.Count });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }





















    }
}
