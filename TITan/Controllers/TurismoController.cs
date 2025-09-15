using Common.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using TITan.Helpers;
using TITan.Models;
using X.PagedList.Extensions;
using System.Data.SqlClient;
using Dapper;


namespace TITan.Controllers
{
    public class TurismoController : Controller
    {
        private readonly IRepository<Turismo> _repository;
        private readonly string _connectionString;

        public TurismoController(IRepository<Turismo> repository, IConfiguration config)
        {
            _repository = repository;
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        // Buscar
        public async Task<IActionResult> Index(int? page, string? search)
        {
            try
            {
                var turismos = await _repository.GetAllAsync();

                // Mapeo de Turismo a TurismoViewModel antes de paginar
                var turismosViewModel = turismos.Select(t => new TurismoViewModel
                {
                    Id_Idioma = t.Id_Idioma,
                    Nombre = t.Nombre
                }).ToList();

                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();
                    turismosViewModel = turismosViewModel
                        .Where(t => t.Nombre.ToLower().Contains(search)
                                 || t.Id_Idioma.ToLower().Contains(search))
                        .ToList();
                    ViewBag.search = search;
                }

                var pageNumber = page ?? 1;
                var pagedList = turismosViewModel.ToPagedList(pageNumber, 10);

                return View(pagedList);
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                throw;
            }
        }

        // GET: Turismo/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new TurismoViewModel());
        }

        // POST: Turismo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TurismoViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var nuevoTurismo = new Turismo
                    {
                        Id_Idioma = model.Id_Idioma,
                        Nombre = model.Nombre
                    };

                    await _repository.AgregarAsync(nuevoTurismo);

                    return RedirectToAction(nameof(Index));  // Redirige a la lista de turismos después de crearlo
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, "Parámetros incorrectos, por favor intente de nuevo con otros valores adecuados.");
                }
            }

            // Si el modelo no es válido, se vuelve a mostrar la vista de creación con los datos proporcionados
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditarTurismo(string id_idioma, string nombre)
        {
            if (string.IsNullOrEmpty(id_idioma) || string.IsNullOrEmpty(nombre))
            {
                return NotFound();
            }

            var turismos = await _repository.GetAllAsync();
            var posiblesCoincidencias = turismos
                .Where(t => t.Id_Idioma == id_idioma && t.Nombre == nombre)
                .ToList();

            if (posiblesCoincidencias.Count > 1)
            {
                ModelState.AddModelError(string.Empty, "Se encontró más de un registro que coincide con los criterios proporcionados. Por favor, refine la búsqueda.");
                return View("Error");
            }

            var turismo = posiblesCoincidencias.SingleOrDefault();

            if (turismo == null)
            {
                return NotFound();
            }

            var model = new TurismoViewModel
            {
                Id_Idioma = turismo.Id_Idioma,
                Nombre = turismo.Nombre
            };

            return View("Edictar", model); // Aquí se cambia a "Edictar"
        }

        [HttpPost]
        public async Task<IActionResult> EditarTurismo(TurismoViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var turismo = new Turismo
                    {
                        Id_Idioma = model.Id_Idioma,
                        Nombre = model.Nombre
                    };

                    await _repository.ActualizarAsync(turismo, "Id_Idioma");
                    return RedirectToAction(nameof(Index));  // Redirige a la lista de turismos después de editar
                }
                catch (Exception)
                {
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar el turismo.");
                    return View(model);  // Vuelve a mostrar la vista en caso de error
                }
            }

            // Si el modelo no es válido, vuelve a mostrar la vista
            return View(model);
        }


        public class TurismoDeleteRequest
        {
            public string Id_Idioma { get; set; }
            public string Nombre { get; set; }
        }


        [HttpPost]
        public async Task<IActionResult> EliminarTurismo([FromBody] TurismoDeleteRequest data)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);

                var sql = "DELETE FROM turismo WHERE id_idioma = @Id_Idioma AND nombre = @Nombre";

                var rowsAffected = await connection.ExecuteAsync(sql, new { Id_Idioma = data.Id_Idioma, Nombre = data.Nombre });

                if (rowsAffected > 0)
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, message = "No se encontró el turismo para eliminar." });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar turismo: {ex.Message}");
                return Json(new { success = false, message = "Error al eliminar el turismo." });
            }
        }



    }
}
