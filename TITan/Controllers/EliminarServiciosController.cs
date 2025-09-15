using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using Dapper;
using System.Threading.Tasks;
using TITan.Models;

namespace TITan.Controllers
{
    public class EliminarServiciosController : Controller
    {
        private readonly IConfiguration _config;

        public EliminarServiciosController(IConfiguration config)
        {
            _config = config;
        }

        public IActionResult Index()
        {
            return View(new EjecutarEliminacionViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Ejecutar()
        {
            var model = new EjecutarEliminacionViewModel();
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            try
            {
                await connection.ExecuteAsync("spEliminaServiciosInactivos", commandType: System.Data.CommandType.StoredProcedure);
                model.MensajeResultado = "✅ Procedimiento ejecutado correctamente. Todos los servicios inactivos han sido eliminados.";
            }
            catch
            {
                model.MensajeResultado = "❌ Error al ejecutar el procedimiento. Verifica la base de datos o los permisos.";
            }

            return View("Index", model);
        }
    }
}
