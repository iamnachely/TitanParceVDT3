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
    public class Servicio_DetalleController : Controller
    {
        private readonly string _connectionString;
        private readonly IRepository<Servicio_Detalle> _servicio_detalleRepository;
        private readonly IRepository<Alojamiento> _alojamientoRepository;
        private readonly IRepository<Idioma> _idiomaRepository;
        private readonly IRepository<Regimen> _regimenRepository;
        public Servicio_DetalleController(
            IRepository<Servicio_Detalle> servicio_detalleRepository,
            IRepository<Alojamiento> alojamientoRepository,
            IRepository<Idioma> idiomaRepository,
            IRepository<Regimen> regimenRepository,
            IConfiguration configuration
        )
        {
            _servicio_detalleRepository = servicio_detalleRepository;
            _alojamientoRepository = alojamientoRepository;
            _idiomaRepository = idiomaRepository;
            _regimenRepository = regimenRepository;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        [HttpGet]
        public async Task<IActionResult> Index(int? page, string? search)
        {
            try
            {
                var detalles = await _servicio_detalleRepository.GetAllAsync();
                var detalleViewModelList = detalles.Select(d => new Servicio_DetalleViewModel
                {
                    Id_Servicio = d.Id_Servicio,
                    Secuencia = d.Secuencia,
                    Id_Alojamiento = d.Id_Alojamiento,
                    Id_Regimen = d.Id_Regimen,
                    Id_Idioma = d.Id_Idioma,
                    Desde = d.Desde,
                    Hora_Desde = d.Hora_Desde,
                    Hasta = d.Hasta,
                    Hora_Hasta = d.Hora_Hasta,
                    Noches = d.Noches,
                }).ToList();
                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();
                    detalleViewModelList = detalleViewModelList
                        .Where(d => d.Id_Idioma.ToLower().Contains(search) ||
                                    d.Id_Regimen.ToLower().Contains(search))
                        .ToList();
                    ViewBag.search = search;
                }
                int pageNumber = page ?? 1;
                int pageSize = 5;
                var pagedList = detalleViewModelList.ToPagedList(pageNumber, pageSize);
                return View(pagedList);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al cargar los detalles de servicio: {ex.Message}");
                return View(new List<Servicio_DetalleViewModel>().ToPagedList(1, 5));
            }
        }
        [HttpGet]
        public IActionResult Create()
        {
            var model = new Servicio_DetalleViewModel
            {
                Servicios = new SelectList(GetServicios(), "Id_Servicio", "Nombre"),
                Alojamientos = new SelectList(GetAlojamientos(), "Id_Alojamiento", "Nombre"),
                Idiomas = new SelectList(GetIdiomas(), "Id_Idioma", "Nombre"),
                Regimenes = new SelectList(GetRegimenes(), "Id_Regimen", "Descripcion"),
                Desde = DateTime.Now,
                Hasta = DateTime.Now.AddDays(1)
            };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Servicio_DetalleViewModel model)
        {
            if (ModelState.IsValid)
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    try
                    {
                        var idServicioExistente = connection.QueryFirstOrDefault<int?>(
                            "SELECT Id_Servicio FROM Servicio WHERE Id_Servicio = @IdServicio",
                            new { IdServicio = model.Id_Servicio });
                        if (idServicioExistente == null)
                        {
                            ModelState.AddModelError("", $"El Id_Servicio '{model.Id_Servicio}' no existe en la tabla Servicio. Por favor, seleccione un Id_Servicio válido.");
                            model.Servicios = new SelectList(GetServicios(), "Id_Servicio", "Nombre");
                            model.Alojamientos = new SelectList(GetAlojamientos(), "Id_Alojamiento", "Nombre");
                            model.Idiomas = new SelectList(GetIdiomas(), "Id_Idioma", "Nombre");
                            model.Regimenes = new SelectList(GetRegimenes(), "Id_Regimen", "Descripcion");
                            return View(model);
                        }
                        var tipoServicio = GetTipoServicio(model.Id_Servicio);
                        switch (tipoServicio)
                        {
                            case "Oferta":
                                model.Secuencia = 1;
                                break;
                            case "Circuito":
                                model.Secuencia = 2;
                                break;
                            case "Combinado":
                                model.Secuencia = 3;
                                break;
                            default:
                                model.Secuencia = 4;
                                break;
                        }
                        var parameters = new DynamicParameters();
                        parameters.Add("@numero", model.Id_Servicio);
                        parameters.Add("@alojamiento", model.Id_Alojamiento);
                        parameters.Add("@idioma", model.Id_Idioma);
                        parameters.Add("@regimen", model.Id_Regimen);
                        parameters.Add("@desde", model.Desde);
                        parameters.Add("@horaDesde", model.Hora_Desde);
                        parameters.Add("@hasta", model.Hasta);
                        parameters.Add("@horaHasta", model.Hora_Hasta);
                        parameters.Add("@noches", model.Noches);
                        connection.Execute("dbo.spInsertaServicioDetalle", parameters, commandType: CommandType.StoredProcedure);
                        return RedirectToAction("Index");
                    }
                    catch (SqlException ex)
                    {
                        string errorMessage = $"Error al insertar el detalle del servicio: {ex.Message}";
                        ModelState.AddModelError("", errorMessage);
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", $"Ocurrió un error inesperado al intentar crear el detalle del servicio: {ex.Message}");
                    }
                }
            }
            model.Servicios = new SelectList(GetServicios(), "Id_Servicio", "Nombre");
            model.Alojamientos = new SelectList(GetAlojamientos(), "Id_Alojamiento", "Nombre");
            model.Idiomas = new SelectList(GetIdiomas(), "Id_Idioma", "Nombre");
            model.Regimenes = new SelectList(GetRegimenes(), "Id_Regimen", "Descripcion");
            return View(model);
        }
        private string GetTipoServicio(int? idServicio)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.QueryFirstOrDefault<string>("SELECT Id_Tipo_Servicio FROM Servicio WHERE Id_Servicio = @Id", new { Id = idServicio });
            }
        }
        private IEnumerable<dynamic> GetServicios()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query("SELECT Id_Servicio, Nombre FROM Servicio");
            }
        }
        private IEnumerable<dynamic> GetAlojamientos()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query("SELECT DISTINCT Id_Alojamiento, Nombre FROM Alojamiento");
            }
        }
        private IEnumerable<dynamic> GetIdiomas()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query("SELECT Id_Idioma, Nombre FROM Idioma");
            }
        }
        private IEnumerable<dynamic> GetRegimenes()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query("SELECT DISTINCT Id_Regimen, Descripcion FROM Regimen");
            }
        }
    }
}
