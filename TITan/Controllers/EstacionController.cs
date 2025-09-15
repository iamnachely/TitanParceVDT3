using Common.Data.Entities;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Serilog;
using System.Data.SqlClient;
using TITan.Helpers;
using TITan.Models;
using X.PagedList;
using X.PagedList.Extensions;

namespace TITan.Controllers
{
    [Authorize]
    public class EstacionController : Controller
    {
        private readonly IRepository<Estacion> _estacionRepository;
        private readonly IRepository<Destino> _destinoRepository;
        private readonly IRepository<Idioma> _idiomaRepository;
        private readonly IRepository<Pais> _paisRepository;
        private readonly IRepository<Tipo_Estacion> _tipo_estacionRepository;
        private readonly string _connectionString;

        public EstacionController(
            IRepository<Estacion> estacionRepository,
            IRepository<Destino> destinoRepository,
            IRepository<Idioma> idiomaRepository,
            IRepository<Pais> paisRepository,
            IRepository<Tipo_Estacion> tipo_estacionRepository,
            IConfiguration configuration)
        {
            _estacionRepository = estacionRepository;
            _destinoRepository = destinoRepository;
            _idiomaRepository = idiomaRepository;
            _paisRepository = paisRepository;
            _tipo_estacionRepository = tipo_estacionRepository;
            _connectionString = configuration.GetConnectionString("DefaultConnection");

        }





        public async Task<IActionResult> Index(int? page, string? idEstacion, string? idDestino, string? idIdioma, string? idPais, string? idTipoEstacion, string? nombre)
        {
            try
            {
                var estaciones = await _estacionRepository.GetAllAsync();

                // Filtro inicial: si se especifica idioma, filtrar por ese idioma
                var estacionesFiltradas = estaciones
                    .Where(e => string.IsNullOrEmpty(idIdioma) || e.Id_Idioma?.ToLower() == idIdioma.ToLower())
                    .Select(r => new EstacionViewModel
                    {
                        Id_Estacion = r.Id_Estacion,
                        Id_Destino = r.Id_Destino,
                        Id_Idioma = r.Id_Idioma,
                        Id_Pais = r.Id_Pais,
                        Id_Tipo_Estacion = r.Id_Tipo_Estacion,
                        Nombre = r.Nombre,
                    }).ToList();

                // Aplicar filtros dinámicos
                if (!string.IsNullOrWhiteSpace(idEstacion))
                    estacionesFiltradas = estacionesFiltradas
                        .Where(r => r.Id_Estacion?.ToLower().Contains(idEstacion.ToLower()) == true).ToList();

                if (!string.IsNullOrWhiteSpace(idDestino))
                    estacionesFiltradas = estacionesFiltradas
                        .Where(r => r.Id_Destino?.ToLower().Contains(idDestino.ToLower()) == true).ToList();

                if (!string.IsNullOrWhiteSpace(idPais))
                    estacionesFiltradas = estacionesFiltradas
                        .Where(r => r.Id_Pais?.ToLower().Contains(idPais.ToLower()) == true).ToList();

                if (!string.IsNullOrWhiteSpace(idTipoEstacion))
                    estacionesFiltradas = estacionesFiltradas
                        .Where(r => r.Id_Tipo_Estacion?.ToLower().Contains(idTipoEstacion.ToLower()) == true).ToList();

                if (!string.IsNullOrWhiteSpace(nombre))
                    estacionesFiltradas = estacionesFiltradas
                        .Where(r => r.Nombre?.ToLower().Contains(nombre.ToLower()) == true).ToList();

                // Cargar selects para TomSelect
                // TomSelect: llenar selects
                ViewBag.Idiomas = (await _idiomaRepository.GetAllAsync())
                    .Select(i => new SelectListItem { Value = i.Id_Idioma, Text = i.Nombre }).ToList();

                ViewBag.Estaciones = (await _estacionRepository.GetAllAsync())
                    .Where(e => e.Id_Idioma == "ES")
                    .Select(e => new SelectListItem { Value = e.Id_Estacion, Text = e.Id_Estacion }).DistinctBy(x => x.Value).ToList();

                ViewBag.Destinos = (await _destinoRepository.GetAllAsync())
                    .Where(d => d.Id_Idioma == "ES")
                    .Select(d => new SelectListItem { Value = d.Id_Destino, Text = d.Id_Destino }).DistinctBy(x => x.Value).ToList();

                ViewBag.Paises = (await _paisRepository.GetAllAsync())
                    .Where(p => p.Id_Idioma == "ES")
                    .Select(p => new SelectListItem { Value = p.Id_Pais, Text = p.Nombre }).ToList();

                ViewBag.Tipos = (await _tipo_estacionRepository.GetAllAsync())
                    .Select(t => new SelectListItem { Value = t.Id_Tipo_Estacion, Text = t.Id_Tipo_Estacion }).ToList();

                ViewBag.Nombres = (await _estacionRepository.GetAllAsync())
                    .Where(e => e.Id_Idioma == "ES")
                    .Select(e => new SelectListItem { Value = e.Nombre, Text = e.Nombre }).DistinctBy(x => x.Value).ToList();


                // Guardar filtros actuales
                ViewBag.IdEstacion = idEstacion;
                ViewBag.IdDestino = idDestino;
                ViewBag.IdIdioma = idIdioma;
                ViewBag.IdPais = idPais;
                ViewBag.IdTipoEstacion = idTipoEstacion;
                ViewBag.Nombre = nombre;

                // Paginado
                bool hayFiltro = !string.IsNullOrWhiteSpace(idEstacion)
                              || !string.IsNullOrWhiteSpace(idDestino)
                              || !string.IsNullOrWhiteSpace(idIdioma)
                              || !string.IsNullOrWhiteSpace(idPais)
                              || !string.IsNullOrWhiteSpace(idTipoEstacion)
                              || !string.IsNullOrWhiteSpace(nombre);

                var pageNumber = page ?? 1;
                var pagedList = hayFiltro
                    ? new StaticPagedList<EstacionViewModel>(estacionesFiltradas, 1, estacionesFiltradas.Count, estacionesFiltradas.Count)
                    : estacionesFiltradas.ToPagedList(pageNumber, 10);

                return View(pagedList);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error en EstacionController: Index");
                throw;
            }
        }















        // Helper para armar los SelectList (reutilizable en GET y en POST con errores)
        private async Task<EstacionViewModel> BuildCreateViewModelAsync(EstacionViewModel? baseModel = null)
        {
            var destinos = await ObtenerDestinosES();
            var idiomas = await _idiomaRepository.GetAllAsync();
            var paisesES = (await _paisRepository.GetAllAsync()).Where(p => p.Id_Idioma == "ES").ToList();
            var tipos = await _tipo_estacionRepository.GetAllAsync();

            var model = baseModel ?? new EstacionViewModel();
            model.Destinos = new SelectList(destinos, "Id_Destino", "Id_Destino", model.Id_Destino);
            model.Idiomas = new SelectList(idiomas, "Id_Idioma", "Nombre");
            model.Paises = new SelectList(paisesES, "Id_Pais", "Nombre", model.Id_Pais);
            model.Tipos_Estacion = new SelectList(tipos, "Id_Tipo_Estacion", "Id_Tipo_Estacion", model.Id_Tipo_Estacion);

            return model;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = await BuildCreateViewModelAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EstacionViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int creadas = 0;
                    IEnumerable<string> seleccion =
    model.IdiomasSeleccionados?.Where(s => !string.IsNullOrWhiteSpace(s))
    ?? Enumerable.Empty<string>();

                    foreach (var idioma in seleccion)
                    {
                        var existente = await ObtenerPorEstacionYIdiomaAsync(model.Id_Estacion, idioma);
                        if (existente != null)
                        {
                            ModelState.AddModelError(string.Empty, $"❌ Ya existe la estacion '{model.Id_Estacion}' para el idioma '{idioma}'");
                            continue;
                        }

                        var nuevaEstacion = new Estacion
                        {
                            Id_Estacion = model.Id_Estacion,
                            Id_Destino = model.Id_Destino,
                            Id_Idioma = idioma,
                            Id_Pais = model.Id_Pais,
                            Id_Tipo_Estacion = model.Id_Tipo_Estacion,
                            Nombre = model.Nombre
                        };

                        await _estacionRepository.AgregarAsync(nuevaEstacion);
                        creadas++;
                    }

                    if (creadas > 0)
                    {
                        TempData["AlertaTipo"] = "success";
                        TempData["AlertaMensaje"] = $" {creadas} estacion(es) creada(s) correctamente.";
                    }
                    else
                    {
                        TempData["AlertaTipo"] = "error";
                        TempData["AlertaMensaje"] = " No se creo ninguna estacion. Ya existen todas las combinaciones.";
                    }

                    // PRG: evita reenvío y recarga los SelectList desde el GET
                    return RedirectToAction(nameof(Create));
                }
                catch (SqlException ex)
                {
                    if (ex.Message.Contains("FOREIGN KEY constraint"))
                        ModelState.AddModelError(string.Empty, $"❌ Error en la base de datos: {ex.Message}");
                    else
                        ModelState.AddModelError(string.Empty, "❌ Ocurrio un error al crear la Estacion.");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"❌ Error inesperado: {ex.Message}");
                }
            }

            // Si hay errores, reconstruye los SelectList y quédate en la vista
            model = await BuildCreateViewModelAsync(model);
            return View(model);
        }




        private async Task<Estacion> ObtenerPorEstacionYIdiomaAsync(string idEstacion, string idIdioma)
        {
            if (string.IsNullOrWhiteSpace(_connectionString))
                throw new InvalidOperationException("❌ La cadena de conexion está vacía o no configurada.");

            using var connection = new SqlConnection(_connectionString);
            var query = "SELECT * FROM estacion WHERE Id_Estacion = @IdEstacion AND Id_Idioma = @IdIdioma";
            return await connection.QueryFirstOrDefaultAsync<Estacion>(query, new { IdEstacion = idEstacion, IdIdioma = idIdioma });
        }







































        [HttpGet]
        public async Task<IActionResult> EditarEstacion(string id_estacion, string id_idioma)
        {
            try
            {
                if (string.IsNullOrEmpty(id_estacion) || string.IsNullOrEmpty(id_idioma))
                    return NotFound();

                var estacions = await _estacionRepository.GetAllAsync();
                var estacion = estacions.FirstOrDefault(a =>
                    a.Id_Estacion == id_estacion && a.Id_Idioma == id_idioma);

                if (estacion == null)
                    return NotFound();

                var model = new EstacionViewModel
                {
                    Id_Estacion = estacion.Id_Estacion,
                    Id_Destino = estacion.Id_Destino,
                    Id_Idioma = estacion.Id_Idioma,
                    Id_Pais = estacion.Id_Pais,
                    Id_Tipo_Estacion = estacion.Id_Tipo_Estacion,
                    Nombre = estacion.Nombre,
                    Destinos = new SelectList(await ObtenerDestinosES(), "Id_Destino", "Id_Destino"),
                    Idiomas = new SelectList(await _idiomaRepository.GetAllAsync(), "Id_Idioma", "Nombre"),
                    Paises = new SelectList(await _paisRepository.GetAllAsync(), "Id_Pais", "Nombre"),
                    Tipos_Estacion = new SelectList(await _tipo_estacionRepository.GetAllAsync(), "Id_Tipo_Estacion", "Id_Tipo_Estacion")
                };

                return View("Editar", model);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR AL CARGAR EDITAR: {ex.Message}");
                return NotFound();
            }
        }






        private async Task<IEnumerable<Destino>> ObtenerDestinosES()
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT Id_Destino FROM destino WHERE id_idioma = 'ES'";
            return await connection.QueryAsync<Destino>(sql);
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarEstacion(EstacionViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var estacions = await _estacionRepository.GetAllAsync();
                    var estacionToUpdate = estacions.FirstOrDefault(a =>
                        a.Id_Estacion == model.Id_Estacion &&
                        a.Id_Idioma == model.Id_Idioma);

                    if (estacionToUpdate == null)
                    {
                        TempData["Error"] = "No se encontro la estacion para actualizar.";
                        return RedirectToAction(nameof(Index));
                    }

                    // Actualizar campos
                    estacionToUpdate.Id_Destino = model.Id_Destino;
                    estacionToUpdate.Id_Pais = model.Id_Pais;
                    estacionToUpdate.Id_Tipo_Estacion = model.Id_Tipo_Estacion;
                    estacionToUpdate.Nombre = model.Nombre;

                    // Ejecutar update manual
                    await ActualizarEstacionManual(estacionToUpdate);

                    TempData["Success"] = "✅ Estacion actualizada correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"❌ Ocurrio un error al actualizar: {ex.Message}";
                }
            }

            // Recargar selects si hay error
            model.Destinos = new SelectList(await ObtenerDestinosES(), "Id_Destino", "Id_Destino");
            model.Idiomas = new SelectList(await _idiomaRepository.GetAllAsync(), "Id_Idioma", "Nombre");
            model.Paises = new SelectList(await _paisRepository.GetAllAsync(), "Id_Pais", "Nombre");
            model.Tipos_Estacion = new SelectList(await _tipo_estacionRepository.GetAllAsync(), "Id_Tipo_Estacion", "Id_Tipo_Estacion");

            return View("Editar", model);
        }








        private async Task ActualizarEstacionManual(Estacion estacion)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
        UPDATE estacion SET
            Id_Destino = @Id_Destino,
            Id_Pais = @Id_Pais,
            Id_Tipo_Estacion = @Id_Tipo_Estacion,
            Nombre = @Nombre
        WHERE Id_Estacion = @Id_Estacion AND Id_Idioma = @Id_Idioma";

            await connection.ExecuteAsync(sql, estacion);
        }



















        [HttpGet]
        public async Task<IActionResult> EliminarEstacion(string id_estacion, string id_destino, string id_idioma)
        {
            if (string.IsNullOrEmpty(id_estacion) || string.IsNullOrEmpty(id_destino) || string.IsNullOrEmpty(id_idioma))
            {
                TempData["Error"] = "Parámetros inválidos para eliminar la estación.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                using var connection = new SqlConnection(_connectionString);
                string sql = @"DELETE FROM estacion 
                       WHERE id_estacion = @Id_Estacion 
                         AND id_destino = @Id_Destino 
                         AND id_idioma = @Id_Idioma";

                int filas = await connection.ExecuteAsync(sql, new
                {
                    Id_Estacion = id_estacion,
                    Id_Destino = id_destino,
                    Id_Idioma = id_idioma
                });

                if (filas > 0)
                {
                    TempData["Success"] = "Estación eliminada correctamente.";
                }
                else
                {
                    TempData["Error"] = "No se encontró la estación a eliminar.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al eliminar la estación: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }


















        [HttpGet]
        public async Task<IActionResult> BuscarPais(string term)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
        SELECT DISTINCT id_pais AS value, id_pais AS text
        FROM ParceVDT.dbo.estacion
        WHERE id_pais IS NOT NULL AND id_pais LIKE @Term";

            var resultados = await connection.QueryAsync(sql, new { Term = $"%{term}%" });
            return Json(resultados);
        }

        [HttpGet]
        public async Task<IActionResult> BuscarIdioma(string term)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
        SELECT DISTINCT id_idioma AS value, id_idioma AS text
        FROM ParceVDT.dbo.estacion
        WHERE id_idioma IS NOT NULL AND id_idioma LIKE @Term";

            var resultados = await connection.QueryAsync(sql, new { Term = $"%{term}%" });
            return Json(resultados);
        }

        [HttpGet]
        public async Task<IActionResult> BuscarTipoEstacion(string term)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
        SELECT DISTINCT id_tipo_estacion AS value, id_tipo_estacion AS text
        FROM ParceVDT.dbo.estacion
        WHERE id_tipo_estacion IS NOT NULL AND id_tipo_estacion LIKE @Term";

            var resultados = await connection.QueryAsync(sql, new { Term = $"%{term}%" });
            return Json(resultados);
        }



        [HttpGet]
        public async Task<IActionResult> BuscarNombre(string term)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
        SELECT DISTINCT nombre AS value, nombre AS text
        FROM ParceVDT.dbo.estacion
        WHERE nombre IS NOT NULL AND nombre LIKE @Term";

            var resultados = await connection.QueryAsync(sql, new { Term = $"%{term}%" });
            return Json(resultados);
        }


        [HttpGet]
        public async Task<IActionResult> BuscarIdEstacion(string term)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
        SELECT DISTINCT id_estacion AS value, id_estacion AS text
        FROM ParceVDT.dbo.estacion
        WHERE id_estacion IS NOT NULL AND id_estacion LIKE @Term";

            var resultados = await connection.QueryAsync(sql, new { Term = $"%{term}%" });
            return Json(resultados);
        }


        [HttpGet]
        public async Task<IActionResult> BuscarDestino(string term)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
        SELECT DISTINCT id_destino AS value, id_destino AS text
        FROM ParceVDT.dbo.estacion
        WHERE id_destino IS NOT NULL AND id_destino LIKE @Term";

            var resultados = await connection.QueryAsync(sql, new { Term = $"%{term}%" });
            return Json(resultados);
        }











    }
}

