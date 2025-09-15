using System.Data.SqlClient;
using Common.Data.Entities;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TITan.Helpers;
using TITan.Models;
using X.PagedList.Extensions;

namespace TITan.Controllers
{
    [Authorize]
    public class ContinenteController : Controller
    {
        private readonly IRepository<Continente> _repository;
        private readonly string _connectionString;
        private readonly IRepository<Idioma> _idiomaRepository;
        private readonly IConfiguration _configuration;

        public ContinenteController(IRepository<Continente> repository, IConfiguration config, IRepository<Idioma> idiomaRepository, IConfiguration configuration)
        {
            _repository = repository;
            _connectionString = config.GetConnectionString("DefaultConnection");
            _idiomaRepository = idiomaRepository;
            _configuration = configuration;
        }
        public async Task<IActionResult> Index(int? page, string? search)
        {
            try
            {
                var continentes = await _repository.GetAllAsync();
                var continentesViewModel = continentes.Select(c => new ContinenteViewModel
                {
                    Id_Idioma = c.Id_Idioma,
                    Nombre_Continente = c.Nombre_Continente
                }).ToList();
                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();
                    continentesViewModel = continentesViewModel
                        .Where(c => c.Nombre_Continente.ToLower().Contains(search)
                                 || c.Id_Idioma.ToLower().Contains(search))
                        .ToList();
                    ViewBag.search = search;
                }
                var pageNumber = page ?? 1;
                var pagedList = continentesViewModel.ToPagedList(pageNumber, 10);
                return View(pagedList);
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var idiomas = await _idiomaRepository.GetAllAsync();

            var model = new ContinenteViewModel
            {
                Idiomas = new SelectList(idiomas, "Id_Idioma", "Nombre")
            };

            return View(model);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContinenteViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var nuevoContinente = new Continente
                    {
                        Id_Idioma = model.Id_Idioma,
                        Nombre_Continente = model.Nombre_Continente
                    };
                    await _repository.AgregarAsync(nuevoContinente);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    ModelState.AddModelError(string.Empty, "Parámetros incorrectos, por favor intente de nuevo.");
                }
            }

            // Si hay errores, recargar idiomas
            var idiomas = await _idiomaRepository.GetAllAsync();
            model.Idiomas = new SelectList(idiomas, "Id_Idioma", "Nombre");

            return View(model);
        }







        [HttpGet]
        public async Task<IActionResult> EditarContinente(string id_idioma, string nombre_continente)
        {
            if (string.IsNullOrEmpty(id_idioma) || string.IsNullOrEmpty(nombre_continente))
                return NotFound();

            var continentes = await _repository.GetAllAsync();
            var continente = continentes.FirstOrDefault(c => c.Id_Idioma == id_idioma && c.Nombre_Continente == nombre_continente);

            if (continente == null)
                return NotFound();

            var idiomas = await _idiomaRepository.GetAllAsync();

            var model = new ContinenteViewModel
            {
                Id_Idioma = continente.Id_Idioma,
                Nombre_Continente = continente.Nombre_Continente,
                Nombre_Continente_Original = continente.Nombre_Continente,
                Idiomas = new SelectList(idiomas, "Id_Idioma", "Nombre", continente.Id_Idioma),
                SoloLecturaIdioma = true // <== marcar como solo lectura
            };


            return View("Edictar", model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(ContinenteViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    using var connection = new SqlConnection(_connectionString);
                    var sql = @"UPDATE continente 
                        SET nombre_continente = @NuevoNombre
                        WHERE id_idioma = @Id_Idioma AND nombre_continente = @Nombre_Original";

                    var rows = await connection.ExecuteAsync(sql, new
                    {
                        Id_Idioma = model.Id_Idioma,
                        Nombre_Original = model.Nombre_Continente_Original,
                        NuevoNombre = model.Nombre_Continente
                    });

                    TempData["AlertaTipo"] = rows > 0 ? "success" : "error";
                    TempData["AlertaMensaje"] = rows > 0 ? "Continente actualizado correctamente." : "No se encontró el continente para actualizar.";

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["AlertaTipo"] = "error";
                    TempData["AlertaMensaje"] = "Error al actualizar el continente: " + ex.Message;
                    return RedirectToAction(nameof(Index));
                }
            }

            var idiomas = await _idiomaRepository.GetAllAsync();
            model.Idiomas = new SelectList(idiomas, "Id_Idioma", "Nombre", model.Id_Idioma);

            TempData["AlertaTipo"] = "error";
            TempData["AlertaMensaje"] = "Por favor, completa correctamente todos los campos.";
            return View("Edictar", model);
        }



        [HttpPost]
        public async Task<IActionResult> Eliminar([FromBody] ContinenteDeleteRequest request)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                string sql = @"DELETE FROM continente WHERE id_idioma = @Id_Idioma AND nombre_continente = @Nombre_Continente";

                var rows = await connection.ExecuteAsync(sql, new
                {
                    Id_Idioma = request.Id_Idioma,
                    Nombre_Continente = request.Nombre_Continente
                });

                if (rows > 0)
                {
                    return Json(new { success = true, message = "Continente eliminado correctamente." });
                }
                else
                {
                    return Json(new { success = false, message = "No se encontró el continente para eliminar." });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar continente: {ex.Message}");
                return Json(new { success = false, message = "Error técnico al eliminar el continente." });
            }
        }


        public class ContinenteDeleteRequest
        {
            public string Id_Idioma { get; set; }
            public string Nombre_Continente { get; set; }
        }




        [HttpGet]
        public async Task<IActionResult> CreateManual()
        {
            var model = new ContinenteViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateManual(ContinenteViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var idiomas = new[] { "ES", "EX", "PT", "FR", "IT", "RO", "US" };

                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();

                var sql = @"
            INSERT INTO continente (id_idioma, nombre_continente)
            VALUES (@Id_Idioma, @Nombre_Continente)";

                foreach (var idioma in idiomas)
                {
                    // Validación para no duplicar
                    var existe = await connection.ExecuteScalarAsync<int>(
                        "SELECT COUNT(*) FROM continente WHERE id_idioma = @id AND nombre_continente = @nombre",
                        new { id = idioma, nombre = model.Nombre_Continente }
                    );

                    if (existe == 0)
                    {
                        await connection.ExecuteAsync(sql, new
                        {
                            Id_Idioma = idioma,
                            Nombre_Continente = model.Nombre_Continente
                        });
                    }
                }

                TempData["AlertaTipo"] = "success";
                TempData["AlertaMensaje"] = "🌍 Continente creado correctamente en los 7 idiomas.";
                return RedirectToAction(nameof(CreateManual));
            }
            catch (SqlException ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = $"Error SQL: {ex.Message}";
            }
            catch (Exception ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = $"Error inesperado: {ex.Message}";
            }

            return View(model);
        }







    }
}
