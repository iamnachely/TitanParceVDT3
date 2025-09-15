using System.Data.SqlClient;
using Common.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TITan.Helpers;
using TITan.Models;
using X.PagedList.Extensions;
using Dapper;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TITan.Controllers
{
    [Authorize]
    public class TasaController : Controller
    {
        private readonly IRepository<Tasa> _repository;
        private readonly IRepository<Idioma> _idiomaRepository;
        private readonly string _connectionString;

        public TasaController(IRepository<Tasa> repository, IConfiguration config, IRepository<Idioma> idiomaRepository)
        {
            _repository = repository;
            _connectionString = config.GetConnectionString("DefaultConnection");
            _idiomaRepository = idiomaRepository;
        }

        // Buscar
        public async Task<IActionResult> Index(int? page, string? idTasa, string? idIdioma, string? idTipoTasa)
        {
            var tasas = await _repository.GetAllAsync();

            var tasasViewModel = tasas.Select(t => new TasaViewModel
            {
                Id_Tasa = t.Id_Tasa,
                Id_Idioma = t.Id_Idioma,
                Id_Tipo_Tasa = t.Id_Tipo_Tasa
            }).ToList();

            if (!string.IsNullOrWhiteSpace(idTasa))
                tasasViewModel = tasasViewModel.Where(t => t.Id_Tasa.Contains(idTasa)).ToList();

            if (!string.IsNullOrWhiteSpace(idIdioma))
                tasasViewModel = tasasViewModel.Where(t => t.Id_Idioma.Contains(idIdioma)).ToList();

            if (!string.IsNullOrWhiteSpace(idTipoTasa))
                tasasViewModel = tasasViewModel.Where(t => t.Id_Tipo_Tasa.Contains(idTipoTasa)).ToList();

            ViewBag.IdTasa = idTasa;
            ViewBag.IdIdioma = idIdioma;
            ViewBag.IdTipoTasa = idTipoTasa;

            var pageNumber = page ?? 1;
            var pageSize = !string.IsNullOrWhiteSpace(idTasa) || !string.IsNullOrWhiteSpace(idIdioma) || !string.IsNullOrWhiteSpace(idTipoTasa)
                ? int.MaxValue : 10;

            return View(tasasViewModel.ToPagedList(pageNumber, pageSize));
        }





        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var idiomasAll = await _idiomaRepository.GetAllAsync();
            var vm = new TasaViewModel
            {
                Idiomas = idiomasAll.Select(x => new SelectListItem
                {
                    Value = x.Id_Idioma,
                    Text = x.Nombre
                })
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TasaViewModel model)
        {
            // Validar que haya idiomas seleccionados
            if (model.IdiomasSeleccionados == null || model.IdiomasSeleccionados.Count == 0)
                ModelState.AddModelError(nameof(model.IdiomasSeleccionados), "Selecciona al menos un idioma.");

            if (!ModelState.IsValid)
            {
                var idiomasAll = await _idiomaRepository.GetAllAsync();
                var seleccion = new HashSet<string>(model.IdiomasSeleccionados ?? new());

                // Reconstruir lista marcando seleccionados
                model.Idiomas = idiomasAll.Select(x => new SelectListItem
                {
                    Value = x.Id_Idioma,
                    Text = x.Nombre,
                    Selected = seleccion.Contains(x.Id_Idioma)
                });

                return View(model);
            }

            try
            {
                int creados = 0, duplicados = 0;

                foreach (var idioma in model.IdiomasSeleccionados)
                {
                    var existe = (await _repository.GetAllAsync())
                                 .Any(t => t.Id_Tasa == model.Id_Tasa && t.Id_Idioma == idioma);

                    if (existe) { duplicados++; continue; }

                    await _repository.AgregarAsync(new Tasa
                    {
                        Id_Tasa = model.Id_Tasa,
                        Id_Idioma = idioma,
                        Id_Tipo_Tasa = model.Id_Tipo_Tasa
                    });

                    creados++;
                }

                if (creados > 0)
                {
                    TempData["AlertaTipo"] = "success";
                    TempData["AlertaMensaje"] = $"{creados} registro(s) creado(s). {(duplicados > 0 ? $"{duplicados} duplicado(s) omitido(s)." : "")}";
                }
                else
                {
                    TempData["AlertaTipo"] = "info";
                    TempData["AlertaMensaje"] = "No se creó ningún registro. Todos eran duplicados.";
                }

                return RedirectToAction(nameof(Create)); // PRG
            }
            catch
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Ocurrió un error al crear la tasa. Verifique los datos.";
                return RedirectToAction(nameof(Create));
            }
        }









        // GET: Tasa/Editar
        [HttpGet]
        public async Task<IActionResult> EditarTasa(string id_tasa, string id_idioma)
        {
            if (string.IsNullOrEmpty(id_tasa) || string.IsNullOrEmpty(id_idioma))
            {
                return NotFound();
            }

            var tasas = await _repository.GetAllAsync();
            var posiblesCoincidencias = tasas
                .Where(t => t.Id_Tasa == id_tasa && t.Id_Idioma == id_idioma)
                .ToList();

            if (posiblesCoincidencias.Count > 1)
            {
                ModelState.AddModelError(string.Empty, "Se encontró más de un registro que coincide con los criterios proporcionados. Por favor, refine la búsqueda.");
                return View("Error");
            }

            var tasa = posiblesCoincidencias.SingleOrDefault();

            if (tasa == null)
            {
                return NotFound();
            }

            var model = new TasaViewModel
            {
                Id_Tasa = tasa.Id_Tasa,
                Id_Idioma = tasa.Id_Idioma
            };

            return View("Editar", model);

            // Aquí se cambia a "Edictar"
        }

        // POST: Tasa/Editar
        [HttpPost]
        public async Task<IActionResult> EditarTasa(TasaViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    using var connection = new SqlConnection(_connectionString);
                    var sql = "UPDATE tasa SET id_idioma = @Id_Idioma WHERE id_tasa = @Id_Tasa";

                    int result = await connection.ExecuteAsync(sql, new
                    {
                        Id_Tasa = model.Id_Tasa,
                        Id_Idioma = model.Id_Idioma
                    });

                    TempData[result > 0 ? "Success" : "Error"] =
                        result > 0 ? "Tasa actualizada correctamente." : "No se encontró la tasa para actualizar.";

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error al actualizar la tasa: {ex.Message}";
                }
            }

            return View(model);
        }





        [HttpGet]
        public async Task<IActionResult> EliminarTasa(string id_tasa, string id_idioma)
        {
            if (string.IsNullOrEmpty(id_tasa) || string.IsNullOrEmpty(id_idioma))
            {
                TempData["Error"] = "Parámetros inválidos.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                using var connection = new SqlConnection(_connectionString);
                var sql = "DELETE FROM tasa WHERE id_tasa = @Id_Tasa AND id_idioma = @Id_Idioma";

                int result = await connection.ExecuteAsync(sql, new
                {
                    Id_Tasa = id_tasa,
                    Id_Idioma = id_idioma
                });

                TempData[result > 0 ? "Success" : "Error"] =
                    result > 0 ? "Tasa eliminada correctamente." : "No se encontró la tasa para eliminar.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al eliminar la tasa: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }






        [HttpGet]
        public async Task<IActionResult> BuscarIdTasa(string term)
        {
            var tasas = await _repository.GetAllAsync();
            var resultado = tasas
                .Where(t => t.Id_Tasa.Contains(term, StringComparison.OrdinalIgnoreCase))
                .Select(t => new { value = t.Id_Tasa })
                .Distinct()
                .Take(10);
            return Json(resultado);
        }

        [HttpGet]
        public async Task<IActionResult> BuscarIdioma(string term)
        {
            var tasas = await _repository.GetAllAsync();
            var resultado = tasas
                .Where(t => t.Id_Idioma.Contains(term, StringComparison.OrdinalIgnoreCase))
                .Select(t => new { value = t.Id_Idioma })
                .Distinct()
                .Take(10);
            return Json(resultado);
        }

        [HttpGet]
        public async Task<IActionResult> BuscarTipoTasa(string term)
        {
            var tasas = await _repository.GetAllAsync();
            var resultado = tasas
                .Where(t => t.Id_Tipo_Tasa.Contains(term, StringComparison.OrdinalIgnoreCase))
                .Select(t => new { value = t.Id_Tipo_Tasa })
                .Distinct()
                .Take(10);
            return Json(resultado);
        }





    }
}
