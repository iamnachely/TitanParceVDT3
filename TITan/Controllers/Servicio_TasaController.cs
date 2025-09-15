using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.SqlClient;
using Dapper;
using TITan.Models;
using X.PagedList.Extensions;

namespace TITan.Controllers
{
    [Authorize]
    public class Servicio_TasaController : Controller
    {
        private readonly string _connectionString;
        
        public Servicio_TasaController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        
        [HttpGet]
        public IActionResult Index(int? page)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var tasas = connection.Query<Servicio_TasaViewModel>("SELECT * FROM servicio_tasa").ToList();
                int pageSize = 5; 
                int pageNumber = page ?? 1;
                var pagedList = tasas.ToPagedList(pageNumber, pageSize);
                return View(pagedList);
            }
        }
        [HttpGet]
        public IActionResult Create()
        {
            var model = new Servicio_TasaViewModel
            {
                Servicios = new SelectList(GetServicios(), "Id_Servicio", "Id_Servicio"),
                Tasas = new SelectList(GetTasas(), "Id_Tasa", "Id_Tasa"),
                Idiomas = new SelectList(GetIdiomas(), "Id_Idioma", "Nombre")
            };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Servicio_TasaViewModel model)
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
                            model.Servicios = new SelectList(GetServicios(), "Id_Servicio", "Id_Servicio");
                            model.Tasas = new SelectList(GetTasas(), "Id_Tasa", "Id_Tasa");
                            model.Idiomas = new SelectList(GetIdiomas(), "Id_Idioma", "Nombre");
                            return View(model);
                        }
                        var parameters = new DynamicParameters();
                        parameters.Add("@numeroServicio", model.Id_Servicio);
                        parameters.Add("@nombreSuplemento", model.Id_Tasa);
                        parameters.Add("@codigoIdioma", model.Id_Idioma);
                        parameters.Add("@valor", model.Valor);
                        connection.Execute("dbo.spInsertaServicioSuplemento", parameters, commandType: CommandType.StoredProcedure);
                        return RedirectToAction("Index");
                    }
                    catch (SqlException ex)
                    {
                        ModelState.AddModelError("", $"Error al insertar la tasa del servicio: {ex.Message}");
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", $"Ocurrió un error inesperado al intentar crear la tasa del servicio: {ex.Message}");
                    }
                }
            }
            model.Servicios = new SelectList(GetServicios(), "Id_Servicio", "Id_Servicio");
            model.Tasas = new SelectList(GetTasas(), "Id_Tasa", "Id_Tasa");
            model.Idiomas = new SelectList(GetIdiomas(), "Id_Idioma", "Nombre");
            return View(model);
        }
        private IEnumerable<dynamic> GetServicios()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query("SELECT Id_Servicio FROM Servicio");
            }
        }
        private IEnumerable<dynamic> GetTasas()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query("SELECT Id_Tasa FROM Tasa WHERE Id_Idioma = 'ES'");
            }
        }
        private IEnumerable<dynamic> GetIdiomas()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query("SELECT Id_Idioma, Nombre FROM Idioma WHERE Id_Idioma = 'ES'");
            }
        }
    }
}
