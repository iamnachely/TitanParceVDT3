using System.Data.SqlClient;
using Common.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using TITan.Helpers;
using TITan.Models;
using X.PagedList.Extensions;
using Dapper;


namespace TITan.Controllers
{
    public class IdiomaController : Controller
    {
        private readonly IRepository<Idioma> _repository;
        private readonly string _connectionString;
        public IdiomaController(IRepository<Idioma> repository, IConfiguration config)
        {
            _repository = repository;
            _connectionString = config.GetConnectionString("DefaultConnection");
        }
        public async Task<IActionResult> Index(int? page, string? codigo, string? nombre)
        {
            try
            {
                var idiomas = await _repository.GetAllAsync();
                var idiomasViewModel = idiomas.Select(i => new IdiomaViewModel
                {
                    Id_Idioma = i.Id_Idioma,
                    Nombre = i.Nombre
                }).ToList();

                if (!string.IsNullOrEmpty(codigo))
                {
                    idiomasViewModel = idiomasViewModel
                        .Where(i => i.Id_Idioma.ToLower().Contains(codigo.ToLower()))
                        .ToList();
                    ViewBag.codigo = codigo;
                }

                if (!string.IsNullOrEmpty(nombre))
                {
                    idiomasViewModel = idiomasViewModel
                        .Where(i => i.Nombre.ToLower().Contains(nombre.ToLower()))
                        .ToList();
                    ViewBag.nombre = nombre;
                }

                var pageNumber = page ?? 1;
                var pagedList = idiomasViewModel.ToPagedList(pageNumber, 10);
                return View(pagedList);
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View(new IdiomaViewModel());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IdiomaViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var nuevoIdioma = new Idioma
                    {
                        Id_Idioma = model.Id_Idioma,
                        Nombre = model.Nombre
                    };
                    await _repository.AgregarAsync(nuevoIdioma);
                    return RedirectToAction(nameof(Index));  
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, "Parámetros incorrectos, por favor intente de nuevo con otros valores adecuados.");
                }
            }
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> EditarIdioma(string id_idioma)
        {
            if (string.IsNullOrEmpty(id_idioma))
            {
                return NotFound();
            }
            var idiomas = await _repository.GetAllAsync();
            var idioma = idiomas.SingleOrDefault(i => i.Id_Idioma == id_idioma);
            if (idioma == null)
            {
                return NotFound();
            }
            var model = new IdiomaViewModel
            {
                Id_Idioma = idioma.Id_Idioma,
                Nombre = idioma.Nombre
            };
            return View("Edictar", model); 
        }
        [HttpPost]
        public async Task<IActionResult> EditarIdioma(IdiomaViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var idioma = new Idioma
                    {
                        Id_Idioma = model.Id_Idioma,
                        Nombre = model.Nombre
                    };
                    await _repository.ActualizarAsync(idioma, "Id_Idioma");
                    return RedirectToAction(nameof(Index));  
                }
                catch (Exception)
                {
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar el idioma.");
                    return View(model);  
                }
            }
            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> EliminarIdioma([FromBody] IdiomaViewModel data)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                var sql = "DELETE FROM idioma WHERE id_idioma = @Id_Idioma";
                var rowsAffected = await connection.ExecuteAsync(sql, new { data.Id_Idioma });

                if (rowsAffected > 0)
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, message = "No se encontró el idioma para eliminar." });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar idioma: {ex.Message}");
                return Json(new { success = false, message = "Error al eliminar el idioma." });
            }
        }














        // POST desde modal con fetch (sin antiforgery, recibe JSON)
        [HttpPost]
        public async Task<IActionResult> CrearDesdeModal([FromBody] Idioma model)
        {
            if (string.IsNullOrWhiteSpace(model.Id_Idioma) || string.IsNullOrWhiteSpace(model.Nombre))
                return BadRequest("Datos incompletos");

            try
            {
                await _repository.AgregarAsync(model);
                return Ok();
            }
            catch (Exception)
            {
                return StatusCode(500, "Error al guardar en base de datos.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditarIdioma2([FromBody] IdiomaViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var idioma = new Idioma
                    {
                        Id_Idioma = model.Id_Idioma,
                        Nombre = model.Nombre
                    };
                    await _repository.ActualizarAsync(idioma, "Id_Idioma");
                    return Ok();
                }
                catch (Exception)
                {
                    return StatusCode(500, "Ocurrió un error al actualizar.");
                }
            }
            return BadRequest("Modelo inválido");
        }


    }
}
