using Common.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TITan.Helpers;
using TITan.Models;
using X.PagedList.Extensions;
using System.Data.SqlClient;
using Dapper;

namespace TITan.Controllers
{
    [Authorize]
    public class RegimenController : Controller
    {
        private readonly IRepository<Regimen> _repository;
        private readonly string _connectionString;

        public RegimenController(IRepository<Regimen> repository, IConfiguration config)
        {
            _repository = repository;
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        // Buscar
        public async Task<IActionResult> Index(int? page, string? search)
        {
            try
            {
                var regimenes = await _repository.GetAllAsync();

                // Mapeo de Regimen a RegimenViewModel antes de paginar
                var regimenesViewModel = regimenes.Select(r => new RegimenViewModel
                {
                    Id_Regimen = r.Id_Regimen,
                    Id_Idioma = r.Id_Idioma,
                    Descripcion = r.Descripcion
                }).ToList();

                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();
                    regimenesViewModel = regimenesViewModel
                        .Where(r => r.Descripcion.ToLower().Contains(search)
                                 || r.Id_Regimen.ToLower().Contains(search)
                                 || r.Id_Idioma.ToLower().Contains(search))
                        .ToList();
                    ViewBag.search = search;
                }

                var pageNumber = page ?? 1;
                var pagedList = regimenesViewModel.ToPagedList(pageNumber, 10);

                return View(pagedList);
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                throw;
            }
        }

        // GET: Regimen/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new RegimenViewModel());
        }

        // POST: Regimen/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegimenViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var nuevoRegimen = new Regimen
                    {
                        Id_Regimen = model.Id_Regimen,
                        Id_Idioma = model.Id_Idioma,
                        Descripcion = model.Descripcion
                    };

                    await _repository.AgregarAsync(nuevoRegimen);

                    TempData["Success"] = "Régimen creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Parámetros incorrectos, por favor intente de nuevo.";
                }
            }

            return View(model);
        }




        // GET: Regimen/Editar
        [HttpGet]
        public async Task<IActionResult> EditarRegimen(string id_regimen, string id_idioma)
        {
            if (string.IsNullOrEmpty(id_regimen) || string.IsNullOrEmpty(id_idioma))
            {
                return NotFound();
            }

            var regimenes = await _repository.GetAllAsync();
            var posiblesCoincidencias = regimenes
                .Where(r => r.Id_Regimen == id_regimen && r.Id_Idioma == id_idioma)
                .ToList();

            if (posiblesCoincidencias.Count > 1)
            {
                ModelState.AddModelError(string.Empty, "Se encontró más de un registro que coincide con los criterios proporcionados. Por favor, refine la búsqueda.");
                return View("Error");
            }

            var regimen = posiblesCoincidencias.SingleOrDefault();

            if (regimen == null)
            {
                return NotFound();
            }

            var model = new RegimenViewModel
            {
                Id_Regimen = regimen.Id_Regimen,
                Id_Idioma = regimen.Id_Idioma,
                Descripcion = regimen.Descripcion
            };

            return View("Editar", model); // Aquí se cambia a "Edictar"
        }

        // POST: Regimen/Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarRegimen(RegimenViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var regimen = new Regimen
                    {
                        Id_Regimen = model.Id_Regimen,
                        Id_Idioma = model.Id_Idioma,
                        Descripcion = model.Descripcion
                    };

                    await _repository.ActualizarAsync(regimen, "Id_Regimen");

                    TempData["Success"] = "Régimen actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    TempData["Error"] = "Ocurrió un error al actualizar el régimen.";
                    return View(model);
                }
            }

            return View(model);
        }


        [HttpGet]
        public async Task<IActionResult> EliminarRegimen(string id_regimen, string id_idioma)
        {
            if (string.IsNullOrEmpty(id_regimen) || string.IsNullOrEmpty(id_idioma))
            {
                TempData["Error"] = "Parámetros inválidos para eliminar el régimen.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                using var connection = new SqlConnection(_connectionString);
                string sql = @"DELETE FROM regimen 
                       WHERE id_regimen = @Id_Regimen 
                         AND id_idioma = @Id_Idioma";

                int filas = await connection.ExecuteAsync(sql, new
                {
                    Id_Regimen = id_regimen,
                    Id_Idioma = id_idioma
                });

                if (filas > 0)
                {
                    TempData["Success"] = "Régimen eliminado correctamente.";
                }
                else
                {
                    TempData["Error"] = "No se encontró el régimen a eliminar.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al eliminar el régimen: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
