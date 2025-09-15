using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

public class ActualizarDatosController : Controller
{
    private readonly string _connectionString;

    public ActualizarDatosController(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    public async Task<IActionResult> Index()
    {
        using var connection = new SqlConnection(_connectionString);

        ViewBag.TiposServicio = await connection.QueryAsync("SELECT id_tipo_servicio FROM tipo_servicio");
        ViewBag.Campanyas = await connection.QueryAsync("SELECT id_campanya, nombre FROM campanya");
        ViewBag.Idiomas = await connection.QueryAsync("SELECT id_idioma, nombre FROM idioma");
        ViewBag.Monedas = await connection.QueryAsync("SELECT id_moneda FROM moneda");
        ViewBag.PaisesOrigen = await connection.QueryAsync("SELECT id_pais, nombre FROM pais WHERE id_idioma = 'ES'");
        ViewBag.PaisesDestino = ViewBag.PaisesOrigen;
        ViewBag.Origenes = await connection.QueryAsync("SELECT id_destino FROM destino WHERE id_idioma = 'ES'");
        ViewBag.Destinos = ViewBag.Origenes;

        ViewBag.ShowForm = "";
        return View();
    }


    [HttpPost]
    public async Task<IActionResult> EjecutarInicio(ActualizarInicioViewModel model)
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);

            var parameters = new DynamicParameters();
            parameters.Add("@tipoServicio", model.TipoServicio);
            parameters.Add("@idCampanya", model.IdCampanya);
            parameters.Add("@destino", model.Destino);
            parameters.Add("@idIdioma", model.IdIdioma);
            parameters.Add("@idMoneda", model.IdMoneda);
            parameters.Add("@idPaisOrigen", model.IdPaisOrigen);
            parameters.Add("@origen", model.Origen);

            await connection.ExecuteAsync("spActualizaInicio", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 300);

            TempData["AlertaMensaje"] = "✅ Inicio actualizado correctamente.";
        }
        catch (Exception ex)
        {
            TempData["AlertaMensaje"] = $"❌ Error al actualizar inicio: {ex.Message}";
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> EjecutarAlojamientoDestino(ActualizarAlojamientoDestinoViewModel model)
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);

            var parameters = new DynamicParameters();
            parameters.Add("@idIdioma", model.idIdioma);
            parameters.Add("@idTipoServicio", model.idTipoServicio);
            parameters.Add("@idCampanya", model.idCampanya);
            parameters.Add("@idMoneda", model.idMoneda);
            parameters.Add("@idPaisOrigen", model.idPaisOrigen);
            parameters.Add("@idOrigen", model.idOrigen);
            parameters.Add("@idPaisDestino", model.idPaisDestino);
            parameters.Add("@idDestino", model.idDestino);

            await connection.ExecuteAsync("spActualizaAlojamientoDestino", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 300);

            TempData["AlertaMensaje"] = "✅ Alojamiento destino actualizado.";
        }
        catch (Exception ex)
        {
            TempData["AlertaMensaje"] = $"❌ Error al actualizar alojamiento destino: {ex.Message}";
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> EjecutarAlojamientoCombinado(ActualizarAlojamientoCombinadoViewModel model)
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);

            var parameters = new DynamicParameters();
            parameters.Add("@idIdioma", model.IdIdioma);
            parameters.Add("@idTipoServicio", model.IdTipoServicio);
            parameters.Add("@idCampanya", model.IdCampanya);
            parameters.Add("@idMoneda", model.IdMoneda);
            parameters.Add("@idPaisOrigen", model.IdPaisOrigen);
            parameters.Add("@idOrigen", model.IdOrigen);
            parameters.Add("@idPaisDestino", model.IdPaisDestino);
            parameters.Add("@idDestino", model.IdDestino);

            await connection.ExecuteAsync("spActualizaAlojamientoCombinado", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 300);

            TempData["AlertaMensaje"] = "✅ Alojamiento combinado actualizado.";
        }
        catch (Exception ex)
        {
            TempData["AlertaMensaje"] = $"❌ Error al actualizar alojamiento combinado: {ex.Message}";
        }

        return RedirectToAction("Index");
    }

}
