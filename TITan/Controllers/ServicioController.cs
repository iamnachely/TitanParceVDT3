using Common.Data.Entities;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.SqlClient;
using TITan.Helpers;
using TITan.Models;
using X.PagedList.Extensions;

namespace TITan.Controllers
{
    [Authorize]
    public class ServicioController : Controller
    {
        private readonly string _connectionString;
        private readonly IRepository<Servicio> _servicioRepository;
        private readonly IRepository<Tipo_Servicio> _tipo_servicioRepository;
        private readonly IRepository<Idioma> _idiomaRepository;
        private readonly IRepository<Moneda> _monedaRepository;
        private readonly IRepository<Campanya> _campanyaRepository;
        private readonly IRepository<Proveedor> _proveedorRepository;
        public ServicioController(
            IRepository<Servicio> servicioRepository,
            IRepository<Tipo_Servicio> tipo_servicioRepository,
            IRepository<Idioma> idiomaRepository,
            IRepository<Moneda> monedaRepository,
            IRepository<Campanya> campanyaRepository,
            IRepository<Proveedor> proveedorRepository,
            IConfiguration configuration
        )
        {
            _servicioRepository = servicioRepository;
            _tipo_servicioRepository = tipo_servicioRepository;
            _idiomaRepository = idiomaRepository;
            _monedaRepository = monedaRepository;
            _campanyaRepository = campanyaRepository;
            _proveedorRepository = proveedorRepository;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        [HttpGet]
        public async Task<IActionResult> Index(int? page, string? search)
        {
            try
            {
                var servicios = await _servicioRepository.GetAllAsync();
                var servicioViewModelList = servicios.Select(s => new ServicioViewModel
                {
                    Id_Servicio = s.Id_Servicio,
                    Id_Tipo_Servicio = s.Id_Tipo_Servicio,
                    Id_Idioma = s.Id_Idioma,
                    Id_Moneda = s.Id_Moneda,
                    Id_Campanya = s.Id_Campanya,
                    Id_Proveedor = s.Id_Proveedor,
                    Apertura = s.Apertura,
                    Usuario = s.Usuario,
                    Precio_Base = s.Precio_Base,
                    Descuento = s.Descuento,
                    Precio_Mas_Menos = s.Precio_Mas_Menos,
                    Nota = s.Nota,
                    Noches = s.Noches,
                    Codigo = s.Codigo,
                    Baja = s.Baja,
                    Nombre = s.Nombre,
                    Activo = s.Activo,
                    Precio = s.Precio
                }).ToList();
                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();
                    servicioViewModelList = servicioViewModelList
                        .Where(s => s.Nombre.ToLower().Contains(search) ||
                                    s.Id_Idioma.ToLower().Contains(search) ||
                                    s.Id_Tipo_Servicio.ToLower().Contains(search))
                        .ToList();
                    ViewBag.search = search;
                }
                int pageNumber = page ?? 1;
                int pageSize = 5;
                var pagedList = servicioViewModelList.ToPagedList(pageNumber, pageSize);
                return View(pagedList);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al cargar los servicios: {ex.Message}");
                return View(new List<ServicioViewModel>().ToPagedList(1, 5));
            }
        }
        [HttpGet]
        public IActionResult Create()
        {
            var model = new ServicioViewModel
            {
                Tipos_Servicio = new SelectList(GetTiposServicio(), "Id_Tipo_Servicio", "Descripcion"),
                Idiomas = new SelectList(GetIdiomas(), "Id_Idioma", "Nombre"),
                Monedas = new SelectList(GetMonedas(), "Id_Moneda", "Nombre"),
                Campanyas = new SelectList(GetCampanyas("OFERTA"), "Id_Campanya", "Nombre"),
                Proveedores = new SelectList(GetProveedores(), "Id_Proveedor", "Nombre"),
                Apertura = DateTime.Now,
                Usuario = User.Identity?.Name
            };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ServicioViewModel model)
        {
            if (ModelState.IsValid)
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    try
                    {
                        var parameters = new DynamicParameters();
                        parameters.Add("@tipoServicio", model.Id_Tipo_Servicio);
                        parameters.Add("@idioma", model.Id_Idioma);
                        parameters.Add("@moneda", model.Id_Moneda);
                        parameters.Add("@campanya", model.Id_Campanya);
                        parameters.Add("@proveedor", model.Id_Proveedor);
                        parameters.Add("@apertura", model.Apertura);
                        parameters.Add("@usuario", model.Usuario);
                        parameters.Add("@precioBase", model.Precio_Base);
                        parameters.Add("@descuento", model.Descuento);
                        parameters.Add("@nota", model.Nota);
                        parameters.Add("@activo", model.Activo ? 1 : 0);
                        parameters.Add("@noches", model.Noches);
                        parameters.Add("@precioMasMenos", model.Precio_Mas_Menos);
                        parameters.Add("@codigoServicio", model.Codigo);
                        parameters.Add("@nombre", model.Nombre);
                        parameters.Add("@baja", model.Baja);
                        connection.Execute("dbo.spInsertaServicio", parameters, commandType: CommandType.StoredProcedure);
                        return RedirectToAction("Index");
                    }
                    catch (SqlException ex)
                    {
                        ModelState.AddModelError("", $"Error al insertar el servicio: {ex.Message}");
                    }
                }
            }
            model.Tipos_Servicio = new SelectList(GetTiposServicio(), "Id_Tipo_Servicio", "Descripcion");
            model.Idiomas = new SelectList(GetIdiomas(), "Id_Idioma", "Nombre");
            model.Monedas = new SelectList(GetMonedas(), "Id_Moneda", "Nombre");
            model.Campanyas = new SelectList(GetCampanyas(model.Id_Tipo_Servicio), "Id_Campanya", "Nombre");
            model.Proveedores = new SelectList(GetProveedores(), "Id_Proveedor", "Nombre");
            return View(model);
        }
        private IEnumerable<dynamic> GetTiposServicio()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query("SELECT Id_Tipo_Servicio, Descripcion FROM tipo_servicio");
            }
        }
        private IEnumerable<dynamic> GetIdiomas()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query("SELECT Id_Idioma, Nombre FROM Idioma");
            }
        }
        private IEnumerable<dynamic> GetMonedas()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query("SELECT Id_Moneda, Nombre FROM moneda");
            }
        }
        private IEnumerable<dynamic> GetCampanyas(string tipoServicioId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id_Campanya, Nombre FROM campanya WHERE Id_Tipo_Servicio = @TipoServicioId";
                return connection.Query(query, new { TipoServicioId = tipoServicioId });
            }
        }
        private IEnumerable<dynamic> GetProveedores()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query("SELECT Id_Proveedor, Nombre FROM proveedor");
            }
        }
        [HttpGet]
        public JsonResult GetCampanyasByTipoServicio(string idTipoServicio)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = @"
            SELECT DISTINCT Id_Campanya, Nombre 
            FROM campanya 
            WHERE Id_Tipo_Servicio = @IdTipoServicio";
                var campanyas = connection.Query(query, new { IdTipoServicio = idTipoServicio });
                var uniqueCampanyas = campanyas.GroupBy(c => c.Id_Campanya).Select(g => g.First()).ToList();
                return Json(uniqueCampanyas);
            }
        }
    }
}
