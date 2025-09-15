using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.SqlClient;
using Dapper;
using TITan.Models;
using X.PagedList.Extensions;
using X.PagedList;

namespace TITan.Controllers
{
    [Authorize]
    public class Servicio_NotaController : Controller
    {
        private readonly string _connectionString;

        public Servicio_NotaController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        [HttpGet]
        public IActionResult Index(int? page)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var notas = connection.Query<Servicio_NotaViewModel>("SELECT * FROM servicio_nota").ToList();
                int pageNumber = page ?? 1;
                int pageSize = 10;
                var pagedList = notas.ToPagedList(pageNumber, pageSize);
                return View(pagedList);
            }
        }
        [HttpGet]
        public IActionResult Create()
        {
            var model = new Servicio_NotaViewModel
            {
                Servicios = new SelectList(GetServicios(), "Id_Servicio", "Id_Servicio") // Lista de servicios
            };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Servicio_NotaViewModel model)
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
                            return View(model);
                        }
                        var parameters = new DynamicParameters();
                        parameters.Add("@numero", model.Id_Servicio);
                        parameters.Add("@nota1", model.Nota1);
                        parameters.Add("@nota2", model.Nota2);
                        connection.Execute("dbo.spInsertaServicioNota", parameters, commandType: CommandType.StoredProcedure);
                        return RedirectToAction("Index");
                    }
                    catch (SqlException ex)
                    {
                        string errorMessage = $"Error al insertar la nota del servicio: {ex.Message}";
                        ModelState.AddModelError("", errorMessage);
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", $"Ocurrió un error inesperado al intentar crear la nota del servicio: {ex.Message}");
                    }
                }
            }
            model.Servicios = new SelectList(GetServicios(), "Id_Servicio", "Id_Servicio");
            return View(model);
        }
        private IEnumerable<dynamic> GetServicios()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query("SELECT Id_Servicio FROM Servicio");
            }
        }
    }
}
