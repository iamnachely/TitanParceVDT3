using Common.Data.Entities;
using Dapper;
using Dapper;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlClient;
using TITan.Helpers;
using TITan.Models;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;




namespace TITan.Controllers
{
    public class CircuitoController : Controller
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
        private readonly IRepository<Moneda> _monedaRepository;
        private readonly MapaWebController _mapaWebController;
        private readonly IConfiguration _config;
        private readonly string _cs;
        private readonly IRepository<Tipo_Servicio> _tipoRepo;
        private readonly IRepository<Idioma> _idiomaRepo;
        private readonly IRepository<Proveedor> _provRepo;
        private readonly IRepository<Campanya> _campRepo;
        private readonly IDbConnection _db;


        public CircuitoController(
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
            IConfiguration configuration,
            MapaWebController mapaWebController,
                        IConfiguration config,
            IRepository<Tipo_Servicio> tipoRepo,
            IRepository<Idioma> idiomaRepo,
            IRepository<Proveedor> provRepo,
            IRepository<Campanya> campRepo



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
            _mapaWebController = mapaWebController;
            _monedaRepository = monedaRepository;

            _config = configuration;
            _cs = config.GetConnectionString("DefaultConnection");
            _db = new SqlConnection(_cs);
            _tipoRepo = tipoRepo;
            _idiomaRepo = idiomaRepo;
            _provRepo = provRepo;
 
            _campRepo = campRepo;
        }










        // LISTA INDEX (3 columnas: id, idiomas, opciones)
        public async Task<IActionResult> Index()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            // Versión compatible con SQL Server < 2017 (sin STRING_AGG)
            const string sql = @"
SELECT
    c.id AS Id,
    STUFF((
        SELECT ', ' + c2.id_idioma
        FROM [ParceVDT].[dbo].[circuito] c2
        WHERE c2.id = c.id
          AND c2.id IS NOT NULL AND LTRIM(RTRIM(c2.id)) <> ''
        ORDER BY c2.id_idioma
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Idiomas
FROM [ParceVDT].[dbo].[circuito] c
WHERE c.id IS NOT NULL AND LTRIM(RTRIM(c.id)) <> ''
GROUP BY c.id
ORDER BY c.id;";

            var filas = await connection.QueryAsync<CircuitoIndexRow>(sql);
            var modelo = filas?.Where(f => !string.IsNullOrWhiteSpace(f.Id)).ToList()
                         ?? new List<CircuitoIndexRow>();

            return View(modelo);
        }














        /* ──────────────── GET: Create ──────────────────────────────── */
        public async Task<IActionResult> CreateCircuito()
        {
            var vm = new CreateCircuitoViewModel
            {
                Tipos_Servicios = (await _tipoRepo.GetAllAsync())
                    .Select(t => new SelectListItem(t.Id_Tipo_Servicio, t.Id_Tipo_Servicio)),
                Idiomas = (await _idiomaRepo.GetAllAsync())
                    .Select(i => new SelectListItem(i.Nombre, i.Id_Idioma)),
                Proveedores = (await _provRepo.GetAllAsync())
                    .Select(p => new SelectListItem(p.Nombre, p.Id_Proveedor)),
                Monedas = (await _monedaRepository.GetAllAsync())
                    .Select(d => new SelectListItem(d.Nombre, d.Id_Moneda)),
                CampanyasSelect = (await _campRepo.GetAllAsync())
                    .Select(c => new SelectListItem(c.Nombre, c.Id_Campanya.ToString())),
                Usuario = User.Identity?.Name ?? "SYSTEM"
            };

            return View("CreateCircuito", vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCircuito(CreateCircuitoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Tipos_Servicios = (await _tipoRepo.GetAllAsync())
                    .Select(t => new SelectListItem(t.Id_Tipo_Servicio, t.Id_Tipo_Servicio));
                model.Idiomas = (await _idiomaRepo.GetAllAsync())
                    .Select(i => new SelectListItem(i.Nombre, i.Id_Idioma));
                model.Proveedores = (await _provRepo.GetAllAsync())
                    .Select(p => new SelectListItem(p.Nombre, p.Id_Proveedor));
                model.Monedas = (await _monedaRepository.GetAllAsync())
                    .Select(d => new SelectListItem(d.Nombre, d.Id_Moneda));
                model.CampanyasSelect = (await _campRepo.GetAllAsync())
                    .Select(c => new SelectListItem(c.Nombre, c.Id_Campanya.ToString()));
                return View("CreateCircuito", model);
            }


            if (model.Id_Servicio == null)
            {
                model.Id_Servicio = await _db.ExecuteScalarAsync<int>(
                    "SELECT ISNULL(MAX(id_servicio),0) + 1 FROM servicio");
            }

            const string sql = @"
INSERT INTO servicio
(id_servicio,id_tipo_servicio,id_idioma,id_moneda,id_campanya,id_proveedor,apertura,
 usuario,precio_base,descuento,precio_mas_menos,ajuste,nota,noches,codigo,baja,nombre,activo,precio)
VALUES (@Id_Servicio,@Id_Tipo_Servicio,@Id_Idioma,@Id_Moneda,@IdCampañaPrincipal,@Id_Proveedor,@Apertura,
 @Usuario,@Precio_Base,@Descuento,@Precio_Mas_Menos,@Ajuste,@Nota,@Noches,@Codigo,@Baja,@Nombre,@Activo,@Precio);";

            var param = new
            {
                model.Id_Servicio,
                model.Id_Tipo_Servicio,
                model.Id_Idioma,
                model.Id_Moneda,
                IdCampañaPrincipal = model.Campañas.First().Id_Campanya,
                model.Id_Proveedor,
                model.Apertura,
                model.Usuario,
                model.Precio_Base,
                model.Descuento,
                model.Precio_Mas_Menos,
                model.Ajuste,
                model.Nota,
                model.Noches,
                model.Codigo,
                model.Baja,
                model.Nombre,
                model.Activo,
                model.Precio
            };

            await _db.ExecuteAsync(sql, param);

            TempData["Success"] = $"✅ Servicio {model.Id_Servicio} creado satisfactoriamente.";
            return RedirectToAction(nameof(CreateCircuito));
        }























        /* --------------- GET CreateCircuito --------------- */
        //[HttpGet]
        //public async Task<IActionResult> CreateCircuito()
        //{
        //    var vm = new CargaViewModel
        //    {
        //        Fecha_Baja = new DateTime(2060, 12, 12),
        //        Campañas = new List<Campañas>(),
        //        Hoteles = new List<Hotel> { new Hotel() } // Asegúrate de que esto esté
        //    };

        //    var monedas = await _monedaRepository.GetAllAsync() ?? new List<Moneda>();
        //    var campanyas = await _campanyaRepository.GetAllAsync() ?? new List<Campanya>();
        //    var proveedores = await _proveedorRepository.GetAllAsync() ?? new List<Proveedor>();

        //    ViewBag.Monedas = new SelectList(monedas, "id_moneda", "nombre");
        //    ViewBag.Campanyas = new SelectList(campanyas, "id_campanya", "nombre");
        //    ViewBag.Proveedores = new SelectList(proveedores, "id_proveedor", "nombre");

        //    return View(vm);
        //}






        //[HttpPost]
        //public async Task<IActionResult> CreateCircuito(CargaViewModel model)
        //{
        //    if (string.IsNullOrWhiteSpace(model.Id_Idioma) ||
        //        string.IsNullOrWhiteSpace(model.Divisa) ||
        //        string.IsNullOrWhiteSpace(model.Id_Proveedor))
        //    {
        //        TempData["Error"] = "❌ Completa los campos obligatorios.";
        //        return RedirectToAction(nameof(CreateCircuito));
        //    }

        //    try
        //    {
        //        short campanya = 0;
        //        if (model.Campañas?.Count > 0 &&
        //            short.TryParse(model.Campañas[0].Id_Campanya, out short c))
        //        {
        //            campanya = c;
        //        }

        //        int id_servicio = await _servicioHelpers.CrearServicioAsync(new ServicioViewModel
        //        {
        //            Id_Tipo_Servicio = "CIRCUITO",
        //            Id_Idioma = model.Id_Idioma,
        //            Id_Moneda = model.Divisa,
        //            Id_Campanya = campanya,
        //            Id_Proveedor = model.Id_Proveedor,
        //            Apertura = DateTime.Now,
        //            Usuario = User.Identity?.Name ?? "Sistema",
        //            Precio_Base = model.precioBase ?? 0,
        //            Descuento = model.Descuento ?? 0,
        //            Nota = model.ofertaEspecial ?? "",
        //            Activo = true,
        //            Noches = model.Hoteles?.FirstOrDefault()?.Noches ?? 0,
        //            Precio_Mas_Menos = model.PrecioMasOMenos ?? 0,
        //            Codigo = model.CodigoServicio,
        //            Nombre = model.ofertaEspecial ?? "",
        //            Baja = model.Fecha_Baja ?? new DateTime(2060, 12, 12)
        //        });

        //        TempData["Exito"] = $"✅ Circuito {id_servicio} guardado correctamente.";
        //        return RedirectToAction(nameof(CreateCircuito));
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Error"] = $"❌ Error al guardar el circuito: {ex.Message}";
        //        return RedirectToAction(nameof(CreateCircuito));
        //    }
        //}












        //[HttpPost]
        //public async Task<IActionResult> CreateMultiple(IFormCollection form, IFormFile ArchivoImagen)
        //{
        //    var idProveedor = form["Id_Proveedor"].ToString();
        //    var noches = short.Parse(form["Noches"]);
        //    var nombreImagen = form["NombreImagen"].ToString().Trim();

        //    if (string.IsNullOrEmpty(idProveedor) || noches <= 0)
        //    {
        //        TempData["Error"] = "Proveedor y noches son obligatorios.";
        //        return RedirectToAction("Index");
        //    }

        //    if (!string.IsNullOrEmpty(nombreImagen) && ArchivoImagen != null && ArchivoImagen.Length > 0)
        //    {
        //        var rutaDestino = @"C:\inetpub\wwwroot\photosVacacional\imagenes\circuitos";
        //        var rutaFinal = Path.Combine(rutaDestino, nombreImagen);

        //        using var stream = new FileStream(rutaFinal, FileMode.Create);
        //        await ArchivoImagen.CopyToAsync(stream);
        //    }

        //    var idiomas = new[] { "ES", "EX", "FR", "US", "IT", "PT", "RO" };
        //    var registros = new List<dynamic>();

        //    foreach (var lang in idiomas)
        //    {
        //        registros.Add(new
        //        {
        //            Id_Idioma = lang,
        //            Id_Proveedor = idProveedor,
        //            Noches = noches,
        //            Caratula = string.IsNullOrEmpty(nombreImagen) ? null : nombreImagen,
        //            Nombre_Circuito = form[$"Idiomas[{lang}].Nombre_Circuito"],
        //            Itinerario = form[$"Idiomas[{lang}].Itinerario"]
        //        });
        //    }

        //    var sql = @"
        //INSERT INTO circuito (nombre_circuito, id_idioma, id_proveedor, noches, caratula, itinerario)
        //VALUES (@Nombre_Circuito, @Id_Idioma, @Id_Proveedor, @Noches, @Caratula, @Itinerario)";

        //    await using SqlConnection connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        //    foreach (var item in registros)
        //    {
        //        await connection.ExecuteAsync(sql, (object)item);

        //    }

        //    TempData["Success"] = "Circuitos guardados correctamente.";
        //    return RedirectToAction("Index");
        //}


        [HttpGet]
        public async Task<IActionResult> GetProveedores()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var proveedores = await connection.QueryAsync("SELECT id_proveedor, nombre FROM proveedor WHERE id_tipo_proveedor = 'TOUR OPERADOR'");
            return Json(proveedores);
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var idiomas = await connection.QueryAsync("SELECT id_idioma, nombre FROM idioma WHERE activo = 1");
            var proveedores = await connection.QueryAsync("SELECT id_proveedor, nombre FROM proveedor WHERE id_tipo_proveedor = 'TOUR OPERADOR'");

            var model = new CircuitoViewModel
            {
                Idiomas = new SelectList(idiomas, "id_idioma", "nombre"),
                Proveedores = new SelectList(proveedores, "id_proveedor", "nombre")
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CircuitoViewModel model, IFormFile ArchivoImagen)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.Nombre_Circuito) || string.IsNullOrWhiteSpace(model.Id_Idioma))
                {
                    TempData["Error"] = "El nombre y el idioma son obligatorios.";
                    return RedirectToAction("Index");
                }

                if (ArchivoImagen != null && ArchivoImagen.Length > 0)
                {
                    var nombreArchivo = Path.GetFileName(ArchivoImagen.FileName);
                    var ruta = Path.Combine(@"C:\Users\nrodriguez\Desktop\Circuitos", nombreArchivo);
                    using var stream = new FileStream(ruta, FileMode.Create);
                    await ArchivoImagen.CopyToAsync(stream);
                    model.Caratula = nombreArchivo;
                }

                var sql = @"
            INSERT INTO circuito (nombre_circuito, id_idioma, id_proveedor, noches, caratula, itinerario)
            VALUES (@Nombre_Circuito, @Id_Idioma, @Id_Proveedor, @Noches, @Caratula, @Itinerario)";

                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await connection.ExecuteAsync(sql, new
                {
                    Nombre_Circuito = string.IsNullOrWhiteSpace(model.Nombre_Circuito) ? null : model.Nombre_Circuito,
                    Id_Idioma = model.Id_Idioma,
                    Id_Proveedor = string.IsNullOrWhiteSpace(model.Id_Proveedor) ? null : model.Id_Proveedor,
                    Noches = model.Noches ?? null,
                    Caratula = string.IsNullOrWhiteSpace(model.Caratula) ? null : model.Caratula,
                    Itinerario = string.IsNullOrWhiteSpace(model.Itinerario) ? null : model.Itinerario
                });

                TempData["Success"] = "Circuito guardado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al guardar: " + ex.Message;
            }

            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> GetCircuitos()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var sql = "SELECT nombre_circuito, id_idioma FROM circuito";
            var data = await connection.QueryAsync(sql);
            return Json(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetPaisesES()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var sql = "SELECT id_pais, nombre FROM pais WHERE id_idioma = 'ES'";
            var data = await connection.QueryAsync(sql);
            return Json(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetDestinosES()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var sql = "SELECT id_destino, informacion FROM destino WHERE id_idioma = 'ES'";
            var data = await connection.QueryAsync(sql);
            return Json(data);
        }


        [HttpPost]
        public async Task<IActionResult> CreateMultiple(IFormCollection form)
        {
            try
            {
                var nombreCircuito = form["Nombre_Circuito"].ToString().Trim();
                var idIdioma = form["Id_Idioma"].ToString().Trim();
                var idPais = form["Id_Pais"].ToString().Trim();
                var destinosSeleccionados = form["Id_Destinos[]"].ToArray();

                if (string.IsNullOrWhiteSpace(nombreCircuito) || string.IsNullOrWhiteSpace(idIdioma) || string.IsNullOrWhiteSpace(idPais) || destinosSeleccionados.Length == 0)
                {
                    TempData["Error"] = "❌ Todos los campos son obligatorios y debes seleccionar al menos un destino.";
                    return RedirectToAction("Index", "Circuito");
                }

                var sqlExiste = @"
            SELECT COUNT(*) FROM circuito_destino 
            WHERE nombre_circuito = @Nombre_Circuito 
              AND id_destino = @Id_Destino 
              AND id_idioma = @Id_Idioma 
              AND id_pais = @Id_Pais";

                var sqlInsert = @"
            INSERT INTO circuito_destino (nombre_circuito, id_destino, id_idioma, id_pais)
            VALUES (@Nombre_Circuito, @Id_Destino, @Id_Idioma, @Id_Pais)";

                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                int insertados = 0;
                int duplicados = 0;
                int fallidos = 0;

                foreach (var idDestino in destinosSeleccionados)
                {
                    var destino = idDestino.Trim();

                    try
                    {
                        // Verifica si ya existe en la tabla circuito_destino
                        var existeRelacion = await connection.ExecuteScalarAsync<int>(sqlExiste, new
                        {
                            Nombre_Circuito = nombreCircuito,
                            Id_Destino = destino,
                            Id_Idioma = idIdioma,
                            Id_Pais = idPais
                        });

                        if (existeRelacion == 0)
                        {
                            await connection.ExecuteAsync(sqlInsert, new
                            {
                                Nombre_Circuito = nombreCircuito,
                                Id_Destino = destino,
                                Id_Idioma = idIdioma,
                                Id_Pais = idPais
                            });

                            insertados++;
                        }
                        else
                        {
                            duplicados++;
                        }
                    }
                    catch
                    {
                        // Si falla por FK o cualquier otra causa, lo ignoramos
                        fallidos++;
                        continue;
                    }
                }

                TempData["Success"] = $@"
✅✅ Se insertaron {insertados} destino(s) correctamente.
🚫🚫 {duplicados} ya existían y fueron ignorados.
❌❌ {fallidos} no se pudieron insertar por error de clave u otra razón.";


            }
            catch (Exception ex)
            {
                TempData["Error"] = $"❌ Error inesperado al guardar: <br><code>{ex.Message}</code>";
            }

            return RedirectToAction("Index", "Circuito");
        }







        [HttpGet]
        public async Task<IActionResult> Delete(string nombre, string id_idioma)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var query = "DELETE FROM circuito WHERE nombre_circuito = @Nombre AND id_idioma = @Idioma";

            var affectedRows = await connection.ExecuteAsync(query, new { Nombre = nombre, Idioma = id_idioma });

            if (affectedRows > 0)
                TempData["Success"] = "✅ Circuito eliminado correctamente.";
            else
                TempData["Error"] = "❌ No se pudo eliminar el circuito.";

            return RedirectToAction("Index");
        }



        [HttpGet]
        public async Task<IActionResult> DeleteDestino(string nombre, string id_idioma)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var query = "DELETE FROM circuito_destino WHERE nombre_circuito = @Nombre AND id_idioma = @Idioma";

            var affectedRows = await connection.ExecuteAsync(query, new { Nombre = nombre, Idioma = id_idioma });

            TempData["Success"] = affectedRows > 0
                ? "✅ Circuito destino eliminado correctamente."
                : "❌ No se pudo eliminar el circuito destino.";

            return RedirectToAction("Index");
        }





        [HttpPost]
        public async Task<IActionResult> ActualizarCircuito(string nombre_circuito, string id_idioma, int id_proveedor, int noches, string caratula, string itinerario)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var query = @"
        UPDATE circuito 
        SET id_proveedor = @id_proveedor, 
            noches = @noches, 
            caratula = @caratula, 
            itinerario = @itinerario
        WHERE nombre_circuito = @nombre_circuito AND id_idioma = @id_idioma";

            var result = await connection.ExecuteAsync(query, new
            {
                nombre_circuito,
                id_idioma,
                id_proveedor,
                noches,
                caratula,
                itinerario
            });

            TempData["Success"] = result > 0
                ? "✅ Circuito actualizado correctamente."
                : "❌ No se pudo actualizar el circuito.";

            return RedirectToAction("Index");
        }














        [HttpPost]
        public async Task<IActionResult> ActualizarCircuitoDestino(string nombre_circuito, string id_idioma, string id_destino, string id_pais)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var query = @"
        UPDATE circuito_destino
        SET id_destino = @id_destino,
            id_pais = @id_pais
        WHERE nombre_circuito = @nombre_circuito AND id_idioma = @id_idioma";

            var affected = await connection.ExecuteAsync(query, new
            {
                nombre_circuito,
                id_idioma,
                id_destino,
                id_pais
            });

            TempData["Success"] = affected > 0
                ? "✅ Circuito destino actualizado correctamente."
                : "❌ No se pudo actualizar el destino.";

            return RedirectToAction("Index");
        }








        [HttpGet]
        public async Task<IActionResult> GenerarId()
        {
            var nuevoId = await _db.ExecuteScalarAsync<int>("SELECT ISNULL(MAX(id_servicio), 0) + 1 FROM servicio");
            return Json(nuevoId);
        }




















        [HttpGet]
        public IActionResult CrearCircuito()
        {
            return View();
        }



        //[HttpGet]
        //public async Task<IActionResult> CrearCircuito()
        //{
        //    using var connection = new SqlConnection(_connectionString);

        //    var circuitos = await connection.QueryAsync<string>(@"
        //SELECT DISTINCT nombre_circuito 
        //FROM ViajeVDT.dbo.circuito 
        //ORDER BY nombre_circuito");

        //    ViewBag.NombreCircuitos = new SelectList(circuitos);

        //    var idiomas = await _idiomaRepository.GetAllAsync();
        //    var tipos_servicios = await _tipo_servicioRepository.GetAllAsync();
        //    var proveedores = await _proveedorRepository.GetAllAsync();
        //    var estaciones = await _estacionRepository.GetAllAsync();
        //    var alojamientos = await _alojamientoRepository.GetAllAsync();
        //    var regimen = await _regimenRepository.GetAllAsync();
        //    var destinos = await _destinoRepository.BuscarAsync("id_idioma ='ES'");
        //    var campanyas = await _campanyaRepository.GetAllAsync();

        //    // Filtros
        //    var estacionesAero = estaciones.Where(e => e.Id_Tipo_Estacion == "AEROPUERTO").ToList();
        //    var proveedoresAero = proveedores.Where(p => p.Id_Tipo_Proveedor == "AEROLINEA").ToList();
        //    var alojamientosFiltrados = alojamientos.Where(a => a.Id_Idioma == "ES").ToList();
        //    var regimenFiltrados = regimen.Where(r => r.Id_Idioma == "ES").ToList();
        //    var origenesFiltrados = destinos.GroupBy(d => d.Id_Destino).Select(g => g.First()).ToList();
        //    var aeropuertosFiltrados = estacionesAero.GroupBy(e => e.Id_Estacion).Select(g => g.First()).ToList();
        //    var aerolineasFiltradas = proveedoresAero.GroupBy(p => p.Id_Proveedor).Select(g => g.First()).ToList();

        //    var viewModel = new Circuito2ViewModel
        //    {
        //        Idiomas = new SelectList(idiomas, "Id_Idioma", "Nombre", "ES"),
        //        Tipos_Servicios = new SelectList(tipos_servicios, "Id_Tipo_Servicio", "Id_Tipo_Servicio"),
        //        Proveedores = new SelectList(proveedores, "Id_Proveedor", "Nombre"),
        //        Alojamientos = new SelectList(alojamientosFiltrados, "Id_Alojamiento", "Nombre"),
        //        Regimenes = new SelectList(regimenFiltrados, "Id_Regimen", "Descripcion"),
        //        Origenes = new SelectList(origenesFiltrados, "Id_Destino", "Id_Destino"),
        //        CampanyasList = new SelectList(campanyas, "Id_Campanya", "Nombre"),
        //        Estaciones = new SelectList(aeropuertosFiltrados, "Id_Estacion", "Nombre"),
        //        Aerolineas = new SelectList(aerolineasFiltradas, "Id_Proveedor", "Nombre")
        //    };

        //    return View(viewModel);
        //}







        //public async Task<IActionResult> CrearCircuito([FromBody] CargaViewModel model)
        //{
        //    //Circuito 
        //    using var connection = new SqlConnection(_connectionString);

        //    var circuitos = await connection.QueryAsync<string>(@"
        //SELECT DISTINCT nombre_circuito 
        //FROM ViajeVDT.dbo.circuito 
        //ORDER BY nombre_circuito");

        //    ViewBag.NombreCircuitos = new SelectList(circuitos);

        //    var idiomas = await _idiomaRepository.GetAllAsync();
        //    var tipos_servicios = await _tipo_servicioRepository.GetAllAsync();
        //    var proveedores = await _proveedorRepository.GetAllAsync();

        //    var Estaciones = await _estacionRepository.GetAllAsync();
        //    var EstacionesAero = Estaciones.Where(a => a.Id_Tipo_Estacion == "AEROPUERTO").ToList();
        //    var proveedoresAero = proveedores.Where(a => a.Id_Tipo_Proveedor == "AEROLINEA").ToList();
        //    // Filtrar alojamientos por idioma "ES"
        //    var alojamientos = await _alojamientoRepository.GetAllAsync();
        //    var alojamientosFiltrados = alojamientos.Where(a => a.Id_Idioma == "ES").ToList();

        //    // Filtrar régimen por idioma "ES"
        //    var regimen = await _regimenRepository.GetAllAsync();
        //    var regimenFiltrados = regimen.Where(r => r.Id_Idioma == "ES").ToList();

        //    // Filtrar destinos por idioma "ES"
        //    var destinos = await _destinoRepository.BuscarAsync("id_idioma ='ES'");
        //    //var destinosFiltrados = destinos.Where(d => d.Id_Idioma == "ES").ToList();

        //    // Filtrar campañas por idioma "ES"
        //    var campanyas = await _campanyaRepository.GetAllAsync();
        //    //var campanyasFiltradas = campanyas.Where(c => c.Id_Idioma == "ES").ToList();

        //    // Obtener solo un destino por grupo (manteniendo el filtro de idioma "ES")
        //    var origenesFiltrados = destinos
        //        .GroupBy(d => d.Id_Destino)
        //        .Select(g => g.First())
        //        .ToList();

        //    // Obtener solo un destino por grupo (manteniendo el filtro de idioma "ES")
        //    var AeropuertosFiltrados = EstacionesAero
        //        .GroupBy(d => d.Id_Estacion)
        //        .Select(g => g.First())
        //        .ToList();

        //    var AerolineasFiltrados = proveedoresAero
        //        .GroupBy(d => d.Id_Proveedor)
        //        .Select(g => g.First())
        //        .ToList();

        //    var viewModel = new Circuito2ViewModel
        //    {
        //        Idiomas = new SelectList(idiomas, "Id_Idioma", "Nombre", "ES"),
        //        Tipos_Servicios = new SelectList(tipos_servicios, "Id_Tipo_Servicio", "Id_Tipo_Servicio"),
        //        Proveedores = new SelectList(proveedores, "Id_Proveedor", "Nombre"),
        //        Alojamientos = new SelectList(alojamientosFiltrados, "Id_Alojamiento", "Nombre"),
        //        Regimenes = new SelectList(regimenFiltrados, "Id_Regimen", "Descripcion"),
        //        Origenes = new SelectList(origenesFiltrados, "Id_Destino", "Id_Destino"),
        //        CampanyasList = new SelectList(campanyas, "Id_Campanya", "Nombre"),
        //        Estaciones = new SelectList(AeropuertosFiltrados, "Id_Estacion", "Nombre"),
        //        Aerolineas = new SelectList(AerolineasFiltrados, "Id_Proveedor", "Nombre")
        //    };
        //    return View(viewModel);

        //}









        class Program
        {
            static async Task Main()
            {
                using var client = new HttpClient();

                var url = "https://libretranslate.de/translate";

                var data = new
                {
                    q = "Hola mundo",
                    source = "es",
                    target = "en",
                    format = "text"
                };

                var json = JsonSerializer.Serialize(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);
                var result = await response.Content.ReadAsStringAsync();

                Console.WriteLine("Resultado: " + result);
            }
        }












        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMasivo(CircuitoMasivoViewModel model)
        {
            foreach (var kv in model.Idiomas)
            {
                var idioma = kv.Key;
                var data = kv.Value;

                // ❗️ Verifica que el nombre esté lleno (si está vacío, no lo guardamos)
                if (string.IsNullOrWhiteSpace(data?.Nombre_Circuito))
                    continue;

                var param = new
                {
                    Id_Idioma = idioma,
                    model.Id_Proveedor,
                    model.Noches,
                    model.Caratula,
                    data.Nombre_Circuito,
                    data.Itinerario
                };

                string sql = @"
INSERT INTO circuito (id_idioma, id_proveedor, noches, caratula, nombre_circuito, itinerario)
VALUES (@Id_Idioma, @Id_Proveedor, @Noches, @Caratula, @Nombre_Circuito, @Itinerario);";

                await _db.ExecuteAsync(sql, param);
            }

            TempData["Success"] = "✅ Circuito creado exitosamente.";
            return RedirectToAction("Index");
        }











        public class CircuitoMasivoViewModel
        {
            public int Id_Proveedor { get; set; }
            public int Noches { get; set; }
            public string Caratula { get; set; }
            public IFormFile ArchivoImagen { get; set; }

            public Dictionary<string, CircuitoIdiomaViewModel> Idiomas { get; set; } = new();
        }

        public class CircuitoIdiomaViewModel
        {
            public string Id_Idioma { get; set; }
            public string Nombre_Circuito { get; set; }
            public string Itinerario { get; set; }
        }





        //public class Circuito2MasivoViewModel
        //{
        //    public int Id_Proveedor { get; set; }
        //    public int Noches { get; set; }
        //    public string Caratula { get; set; }
        //    public IFormFile ArchivoImagen { get; set; }

        //    public string Id_Pais { get; set; } // Agregado
        //    public List<string> Id_Destinos { get; set; } = new(); // Agregado

        //    public Dictionary<string, CircuitoIdiomaViewModel> Idiomas { get; set; } = new();
        //}











        [HttpPost]
        public async Task<IActionResult> CreateMultiple2(IFormCollection form)
        {
            try
            {
                var nombresCircuito = form["CircuitosSeleccionados[]"].ToArray();
                var idPais = form["PaisSeleccionadoMasivo"].ToString().Trim();
                var destinosSeleccionados = form["DestinosSeleccionadosMasivo[]"].ToArray();

                if (nombresCircuito.Length == 0 || string.IsNullOrWhiteSpace(idPais) || destinosSeleccionados.Length == 0)
                {
                    TempData["Error"] = "❌ Todos los campos son obligatorios y debes seleccionar al menos un nombre de circuito y uno o más destinos.";
                    return RedirectToAction("Index", "Circuito");
                }

                var sqlExiste = @"
            SELECT COUNT(*) FROM circuito_destino 
            WHERE nombre_circuito = @Nombre_Circuito 
              AND id_destino = @Id_Destino 
              AND id_idioma = @Id_Idioma 
              AND id_pais = @Id_Pais";

                var sqlInsert = @"
            INSERT INTO circuito_destino (nombre_circuito, id_destino, id_idioma, id_pais)
            VALUES (@Nombre_Circuito, @Id_Destino, @Id_Idioma, @Id_Pais)";

                var sqlGetIdioma = @"
            SELECT TOP 1 id_idioma 
            FROM circuito
            WHERE nombre_circuito = @Nombre_Circuito";

                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                int insertados = 0, duplicados = 0, fallidos = 0;

                foreach (var nombreCircuito in nombresCircuito)
                {
                    var idIdioma = await connection.ExecuteScalarAsync<string>(sqlGetIdioma, new { Nombre_Circuito = nombreCircuito.Trim() });

                    if (string.IsNullOrWhiteSpace(idIdioma))
                    {
                        fallidos += destinosSeleccionados.Length;
                        continue; // salta este circuito si no se encontró su idioma
                    }

                    foreach (var idDestino in destinosSeleccionados)
                    {
                        try
                        {
                            var existeRelacion = await connection.ExecuteScalarAsync<int>(sqlExiste, new
                            {
                                Nombre_Circuito = nombreCircuito.Trim(),
                                Id_Destino = idDestino.Trim(),
                                Id_Idioma = idIdioma,
                                Id_Pais = idPais
                            });

                            if (existeRelacion == 0)
                            {
                                await connection.ExecuteAsync(sqlInsert, new
                                {
                                    Nombre_Circuito = nombreCircuito.Trim(),
                                    Id_Destino = idDestino.Trim(),
                                    Id_Idioma = idIdioma,
                                    Id_Pais = idPais
                                });

                                insertados++;
                            }
                            else
                            {
                                duplicados++;
                            }
                        }
                        catch
                        {
                            fallidos++;
                        }
                    }
                }

                TempData["Success"] = $@"
✅ Se insertaron {insertados} destino(s) correctamente.<br>
🚫 {duplicados} ya existían y fueron ignorados.<br>
❌ {fallidos} fallaron por error de clave u otra razón.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"❌ Error inesperado: <br><code>{ex.Message}</code>";
            }

            return RedirectToAction("Index", "Circuito");
        }












        public class Circuito2MasivoViewModel
        {
            public string Id_Proveedor { get; set; }
            public int Noches { get; set; }
            public string Caratula { get; set; }
            public IFormFile ArchivoImagen { get; set; }

            public string Id_Pais { get; set; } // Agregado
            public List<string> Id_Destinos { get; set; } = new(); // Agregado

            public Dictionary<string, CircuitoIdiomaViewModel> Idiomas { get; set; } = new();

            // 🆕 Nuevo campo para usar como ID masivo opcional
            public string? Id { get; set; }
        }

































        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMasivoAvanzado(Circuito2MasivoViewModel model)
        {
            string idMasivo = string.IsNullOrWhiteSpace(model.Id) ? Guid.NewGuid().ToString() : model.Id.Trim();

            var circuitosInsertados = new List<string>();
            int insertados = 0, duplicados = 0, fallidos = 0;

            string Trunc(string? v, int max) => string.IsNullOrWhiteSpace(v) ? null : (v.Length > max ? v.Substring(0, max) : v);

            const string sqlInsertCircuito = @"
IF NOT EXISTS (
    SELECT 1
    FROM dbo.circuito WITH (UPDLOCK, HOLDLOCK)
    WHERE nombre_circuito = @Nombre_Circuito AND id_idioma = @Id_Idioma
)
BEGIN
    INSERT INTO dbo.circuito (id, id_idioma, id_proveedor, noches, caratula, nombre_circuito, itinerario)
    VALUES (@Id, @Id_Idioma, @Id_Proveedor, @Noches, @Caratula, @Nombre_Circuito, @Itinerario);
    SELECT 1;
END
ELSE
BEGIN
    SELECT 0;
END";

            const string sqlInsertDestino = @"
IF NOT EXISTS (
    SELECT 1
    FROM dbo.circuito_destino WITH (UPDLOCK, HOLDLOCK)
    WHERE nombre_circuito = @Nombre_Circuito
      AND id_destino     = @Id_Destino
      AND id_idioma      = @Id_Idioma
      AND id_pais        = @Id_Pais
)
BEGIN
    INSERT INTO dbo.circuito_destino (id, nombre_circuito, id_destino, id_idioma, id_pais)
    VALUES (@Id, @Nombre_Circuito, @Id_Destino, @Id_Idioma, @Id_Pais);
    SELECT 1;
END
ELSE
BEGIN
    SELECT 0;
END";

            try
            {
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await conn.OpenAsync();

                // ✅ Proveedor como STRING (respeta ceros a la izquierda y alfanuméricos)
                var idProv = (model.Id_Proveedor ?? "").Trim();
                if (string.IsNullOrEmpty(idProv))
                {
                    TempData["Error"] = "Debes seleccionar un proveedor válido.";
                    return RedirectToAction("Index");
                }

                // Validaciones previas
                var proveedorExiste = await conn.ExecuteScalarAsync<int>(
                    "SELECT COUNT(1) FROM dbo.proveedor WHERE id_proveedor = @Id",
                    new { Id = idProv });
                if (proveedorExiste == 0)
                {
                    TempData["Error"] = $"❌ El proveedor '{idProv}' no existe en dbo.proveedor.";
                    return RedirectToAction("Index");
                }

                if (!string.IsNullOrWhiteSpace(model.Id_Pais))
                {
                    var paisExiste = await conn.ExecuteScalarAsync<int>(
                        "SELECT COUNT(1) FROM dbo.pais WHERE id_pais = @Id_Pais",
                        new { model.Id_Pais });
                    if (paisExiste == 0)
                    {
                        TempData["Error"] = $"❌ El país '{model.Id_Pais}' no existe en dbo.pais.";
                        return RedirectToAction("Index");
                    }
                }

                if (model.Id_Destinos?.Any() == true)
                {
                    var noExisten = new List<string>();
                    foreach (var d in model.Id_Destinos)
                    {
                        var existe = await conn.ExecuteScalarAsync<int>(
                            "SELECT COUNT(1) FROM dbo.destino WHERE id_destino = @Id",
                            new { Id = d });
                        if (existe == 0) noExisten.Add(d);
                    }
                    if (noExisten.Count > 0)
                    {
                        TempData["Error"] = $"❌ Los siguientes destinos no existen: {string.Join(", ", noExisten)}.";
                        return RedirectToAction("Index");
                    }
                }

                using var tran = conn.BeginTransaction(IsolationLevel.ReadCommitted);

                // PASO 1: CIRCUITOS
                foreach (var kv in model.Idiomas)
                {
                    var idioma = (kv.Key ?? "").Trim(); // "ES", "FR", etc.
                    var data = kv.Value;
                    if (string.IsNullOrWhiteSpace(data?.Nombre_Circuito)) continue;

                    var nombreCircuito = Trunc(data.Nombre_Circuito.Trim(), 200);
                    var caratula = Trunc(model.Caratula, 255);
                    var itinerario = Trunc(data.Itinerario, 4000);

                    var param = new
                    {
                        Id = idMasivo,
                        Id_Idioma = idioma,
                        Id_Proveedor = idProv,                   // 👈 string
                        Noches = model.Noches,
                        Caratula = (object?)caratula ?? DBNull.Value,
                        Nombre_Circuito = nombreCircuito,
                        Itinerario = (object?)itinerario ?? DBNull.Value
                    };

                    var inserted = await conn.ExecuteScalarAsync<int>(sqlInsertCircuito, param, tran);
                    if (inserted == 1) insertados++; else duplicados++;

                    if (!circuitosInsertados.Contains(nombreCircuito, StringComparer.OrdinalIgnoreCase))
                        circuitosInsertados.Add(nombreCircuito);
                }

                // PASO 2: DESTINOS (opcional)
                int insDestinos = 0, dupDestinos = 0, failDestinos = 0;

                if (!string.IsNullOrWhiteSpace(model.Id_Pais) && model.Id_Destinos?.Any() == true)
                {
                    foreach (var nombreCircuito in circuitosInsertados)
                    {
                        foreach (var kv in model.Idiomas)
                        {
                            var idioma = (kv.Key ?? "").Trim();

                            foreach (var idDestino in model.Id_Destinos)
                            {
                                try
                                {
                                    var inserted = await conn.ExecuteScalarAsync<int>(sqlInsertDestino, new
                                    {
                                        Id = idMasivo,
                                        Nombre_Circuito = nombreCircuito,
                                        Id_Destino = idDestino,
                                        Id_Idioma = idioma,
                                        Id_Pais = model.Id_Pais
                                    }, tran);

                                    if (inserted == 1) insDestinos++; else dupDestinos++;
                                }
                                catch
                                {
                                    failDestinos++;
                                }
                            }
                        }
                    }
                }

                tran.Commit();

                if (!string.IsNullOrWhiteSpace(model.Id_Pais) && model.Id_Destinos?.Any() == true)
                {
                    TempData["Success"] =
                        $"✅ Circuitos nuevos: {insertados}. Duplicados: {duplicados}. " +
                        $"Destinos insertados: {insDestinos}. Duplicados: {dupDestinos}. Fallidos: {failDestinos}.";
                }
                else
                {
                    TempData["Success"] = $"✅ Circuitos nuevos: {insertados}. Duplicados: {duplicados}.";
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                TempData["Error"] = $"❌ FK 547: Conflicto de clave foránea. {ex.Message}";
                return RedirectToAction("Index");
            }
            catch (SqlException ex)
            {
                TempData["Error"] =
                    $"❌ SQL Error {ex.Number} (State {ex.State}) en {ex.Procedure ?? "(sin procedimiento)"} línea {ex.LineNumber}. " +
                    $"Mensaje: {ex.Message}";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"❌ Error: {ex.Message}";
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
        }
















        // DETALLES POR ID (para modal con tabs por idioma)
        [HttpGet]
        public async Task<IActionResult> DetallesPorId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("id requerido");

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            const string sql = @"
SELECT 
    c.id                                   AS Id,
    c.id_idioma                             AS Id_Idioma,
    c.nombre_circuito                       AS Nombre_Circuito,
    CAST(c.id_proveedor AS varchar(50))     AS Id_Proveedor,
    c.noches                                AS Noches,              -- ✅ corregido
    c.caratula                              AS Caratula,
    c.itinerario                            AS Itinerario,

    -- Destinos por idioma
    STUFF((
        SELECT ', ' + CAST(cd2.id_destino AS varchar(50))
        FROM [ParceVDT].[dbo].[circuito_destino] cd2
        WHERE cd2.id = c.id
          AND cd2.id_idioma = c.id_idioma
          AND cd2.nombre_circuito = c.nombre_circuito
        ORDER BY cd2.id_destino
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Destinos,

    -- Países por idioma
    STUFF((
        SELECT ', ' + CAST(cd3.id_pais AS varchar(50))
        FROM [ParceVDT].[dbo].[circuito_destino] cd3
        WHERE cd3.id = c.id
          AND cd3.id_idioma = c.id_idioma
          AND cd3.nombre_circuito = c.nombre_circuito
        ORDER BY cd3.id_pais
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Paises

FROM [ParceVDT].[dbo].[circuito] c
WHERE c.id = @id
ORDER BY c.id_idioma;";

            var filas = await connection.QueryAsync<CircuitoDetalleRow>(sql, new { id });
            return Json(filas);
        }












        // OPCIONAL: eliminar en grupo por id (si lo usas desde el botón Eliminar)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarPorId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("id requerido");

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            using var tx = connection.BeginTransaction();

            try
            {
                // Borra primero detalle dependiente
                await connection.ExecuteAsync(
                    "DELETE FROM [ParceVDT].[dbo].[circuito_destino] WHERE id = @id;",
                    new { id }, tx);

                // Luego la cabecera por idioma
                await connection.ExecuteAsync(
                    "DELETE FROM [ParceVDT].[dbo].[circuito] WHERE id = @id;",
                    new { id }, tx);

                tx.Commit();
                return Ok();
            }
            catch
            {
                tx.Rollback();
                return StatusCode(500, "Error eliminando el circuito.");
            }
        }





        // GET: /Circuito/DescargarPdf?id=XX&idioma=ES
        // GET: /Circuito/DescargarPdf?id=XX&idioma=ES
        [HttpGet]
        public async Task<IActionResult> DescargarPdf(string id, string idioma)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(idioma))
                return BadRequest("Parámetros requeridos: id, idioma");

            try
            {
                using var cn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                const string sql = @"
SELECT 
    c.id                                   AS Id,
    c.id_idioma                             AS Id_Idioma,
    c.nombre_circuito                       AS Nombre_Circuito,
    CAST(c.id_proveedor AS varchar(50))     AS Id_Proveedor,
    c.noches                                AS Noches,
    c.caratula                              AS Caratula,
    c.itinerario                            AS Itinerario,
    STUFF((
        SELECT ', ' + CAST(cd2.id_destino AS varchar(50))
        FROM [ParceVDT].[dbo].[circuito_destino] cd2
        WHERE cd2.id = c.id
          AND cd2.id_idioma = c.id_idioma
          AND cd2.nombre_circuito = c.nombre_circuito
        ORDER BY cd2.id_destino
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Destinos,
    STUFF((
        SELECT ', ' + CAST(cd3.id_pais AS varchar(50))
        FROM [ParceVDT].[dbo].[circuito_destino] cd3
        WHERE cd3.id = c.id
          AND cd3.id_idioma = c.id_idioma
          AND cd3.nombre_circuito = c.nombre_circuito
        ORDER BY cd3.id_pais
        FOR XML PATH(''), TYPE
    ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Paises
FROM [ParceVDT].[dbo].[circuito] c
WHERE c.id = @id AND c.id_idioma = @idioma;";

                var row = await cn.QueryFirstOrDefaultAsync<dynamic>(sql, new { id, idioma });
                if (row == null)
                    return NotFound($"No hay datos para id='{id}' e idioma='{idioma}'");

                string Nombre = row.Nombre_Circuito ?? "";
                string Idioma = row.Id_Idioma ?? "";
                string Proveedor = row.Id_Proveedor ?? "";
                string Noches = (row.Noches ?? "").ToString();
                string Caratula = row.Caratula ?? "";
                string Destinos = row.Destinos ?? "";
                string Paises = row.Paises ?? "";
                string Itin = row.Itinerario ?? "";

                // Normaliza CR/LF para evitar problemas de glifos
                string ItinNorm = (Itin ?? string.Empty).Replace("\r\n", "\n").Replace("\r", "\n");

                var bytes = QuestPDF.Fluent.Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(QuestPDF.Helpers.PageSizes.A4);
                        page.Margin(28);

                        // Estilo base (sin FontFamilyFallback en versiones antiguas)
                        page.DefaultTextStyle(x => x
                            .FontSize(11)
                            .FontFamily("Segoe UI")); // opcional: o quítalo

                        page.Header().Column(col =>
                        {
                            col.Item().Text($"Circuito: {Nombre}").Bold().FontSize(18);
                            col.Item().Text($"Idioma: {Idioma}    ·    ID: {id}");
                        });

                        page.Content().Column(col =>
                        {
                            col.Spacing(8);

                            col.Item().BorderBottom(1).BorderColor(QuestPDF.Helpers.Colors.Grey.Lighten2)
                                .PaddingBottom(4)
                                .Text("Resumen").Bold();

                            col.Item().Text(txt =>
                            {
                                txt.Span("Proveedor: ").SemiBold(); txt.Span(Proveedor); txt.Line("");
                                txt.Span("Noches: ").SemiBold(); txt.Span(Noches); txt.Line("");
                                txt.Span("Carátula: ").SemiBold(); txt.Span(string.IsNullOrWhiteSpace(Caratula) ? "—" : Caratula);
                            });

                            col.Item().BorderBottom(1).BorderColor(QuestPDF.Helpers.Colors.Grey.Lighten2)
                                .PaddingBottom(4).PaddingTop(6)
                                .Text("Ubicación (Tabla 2)").Bold();

                            col.Item().Text(txt =>
                            {
                                txt.Span("Destinos: ").SemiBold(); txt.Span(string.IsNullOrWhiteSpace(Destinos) ? "—" : Destinos); txt.Line("");
                                txt.Span("Países: ").SemiBold(); txt.Span(string.IsNullOrWhiteSpace(Paises) ? "—" : Paises);
                            });

                            col.Item().BorderBottom(1).BorderColor(QuestPDF.Helpers.Colors.Grey.Lighten2)
                                .PaddingBottom(4).PaddingTop(6)
                                .Text("Itinerario").Bold();

                            // Pinta línea por línea (así no insertamos '\n' como glifo) y aplica estilo dentro
                            col.Item().Text(t =>
                            {
                                foreach (var line in ItinNorm.Split('\n'))
                                    t.Line(line).FontSize(10); // aplica el tamaño aquí
                            });
                        });

                        page.Footer().AlignRight()
                            .Text($"Generado: {System.DateTime.Now:dd/MM/yyyy HH:mm}");
                    });
                }).GeneratePdf();

                var fileName = $"Circuito_{Nombre}_{Idioma}.pdf".Replace(' ', '_');
                return File(bytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error generando PDF: " + ex.Message);
            }
        }










    }

}
