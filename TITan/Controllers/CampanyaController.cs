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
    public class CampanyaController : Controller
    {

        private readonly IRepository<Campanya> _repository;
        private readonly IRepository<Idioma> _idiomaRepository;
        private readonly IRepository<Tipo_Servicio> _tipoServicioRepository;
        private readonly string _connectionString;

        public CampanyaController(IRepository<Campanya> repository,
            IRepository<Idioma> idiomaRepository,
            IRepository<Tipo_Servicio> tipoServicioRepository,
            IConfiguration config)
        {
            _repository = repository;
            _idiomaRepository = idiomaRepository;
            _tipoServicioRepository = tipoServicioRepository;
            _connectionString = config.GetConnectionString("DefaultConnection");  // ✅ aquí se asigna
        }

        public async Task<IActionResult> Index(int? page, string? idCampanya, string? idIdioma, string? idTipoServicio, string? nombre)
        {
            try
            {
                var campanyas = await _repository.GetAllAsync();

                var campanyasViewModel = campanyas.Select(c => new CampanyaViewModel
                {
                    Id_Campanya = c.Id_Campanya,
                    Id_Idioma = c.Id_Idioma,
                    Id_Tipo_Servicio = c.Id_Tipo_Servicio,
                    Nombre = c.Nombre,
                    Descripcion = c.Descripcion
                }).ToList();

                bool hayBusqueda = false;

                if (!string.IsNullOrWhiteSpace(idCampanya))
                {
                    campanyasViewModel = campanyasViewModel
                        .Where(c => c.Id_Campanya != null &&
                                    c.Id_Campanya.ToString().Contains(idCampanya))
                        .ToList();
                    hayBusqueda = true;
                }


                if (!string.IsNullOrWhiteSpace(idIdioma))
                {
                    campanyasViewModel = campanyasViewModel
                        .Where(c => c.Id_Idioma != null && c.Id_Idioma.ToLower().Contains(idIdioma.ToLower()))
                        .ToList();
                    hayBusqueda = true;
                }

                if (!string.IsNullOrWhiteSpace(idTipoServicio))
                {
                    campanyasViewModel = campanyasViewModel
                        .Where(c => c.Id_Tipo_Servicio != null && c.Id_Tipo_Servicio.ToLower().Contains(idTipoServicio.ToLower()))
                        .ToList();
                    hayBusqueda = true;
                }

                if (!string.IsNullOrWhiteSpace(nombre))
                {
                    campanyasViewModel = campanyasViewModel
                        .Where(c => c.Nombre != null && c.Nombre.ToLower().Contains(nombre.ToLower()))
                        .ToList();
                    hayBusqueda = true;
                }

                ViewBag.IdCampanya = idCampanya;
                ViewBag.IdIdioma = idIdioma;
                ViewBag.IdTipoServicio = idTipoServicio;
                ViewBag.Nombre = nombre;

                var pageNumber = 1;
                var pageSize = hayBusqueda ? int.MaxValue : 10;

                var pagedList = campanyasViewModel.ToPagedList(pageNumber, pageSize);
                return View(pagedList);
            }
            catch (Exception)
            {
                throw;
            }
        }







        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await CargarIdiomas();
            await CargarTiposServicio();

            var campanyas = await _repository.GetAllAsync();
            short ultimoId = campanyas.Any() ? (short)(campanyas.Max(c => c.Id_Campanya) + 1) : (short)1;

            var model = new CampanyaViewModel
            {
                Id_Campanya = ultimoId
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CampanyaViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var nuevaCampanya = new Campanya
                    {
                        Id_Campanya = (short)model.Id_Campanya,
                        Id_Idioma = model.Id_Idioma,
                        Id_Tipo_Servicio = model.Id_Tipo_Servicio,
                        Nombre = model.Nombre,
                        Descripcion = model.Descripcion
                    };
                    await _repository.AgregarAsync(nuevaCampanya);

                    TempData["SuccessMessage"] = "Perfecto, todo creado correctamente.";
                    return RedirectToAction(nameof(Create));
                }
                catch
                {
                    TempData["ErrorMessage"] = "Hubo un problema al guardar.";
                }
            }
            else
            {
                TempData["ErrorMessage"] = "No puedes dejar campos vacíos, todos son necesarios.";
            }

            await CargarIdiomas();
            await CargarTiposServicio();
            return View(model);
        }















        [HttpGet]
        public async Task<IActionResult> EdictarCampanya(short id_campanya, string id_idioma)
        {
            if (string.IsNullOrEmpty(id_idioma))
                return NotFound();

            var campanyas = await _repository.GetAllAsync();
            var campanya = campanyas.SingleOrDefault(c => c.Id_Campanya == id_campanya && c.Id_Idioma == id_idioma);


            if (campanya == null)
                return NotFound();

            await CargarIdiomas();
            await CargarTiposServicio();

            var model = new CampanyaViewModel
            {
                Id_Campanya = campanya.Id_Campanya,
                Id_Idioma = campanya.Id_Idioma,
                Id_Tipo_Servicio = campanya.Id_Tipo_Servicio,
                Nombre = campanya.Nombre,
                Descripcion = campanya.Descripcion
            };

            return View("Edictar", model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edictar(CampanyaViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var campanyas = await _repository.GetAllAsync();
                    var campanya = campanyas
                        .FirstOrDefault(c => c.Id_Campanya == model.Id_Campanya && c.Id_Idioma == model.Id_Idioma);

                    if (campanya == null)
                    {
                        TempData["AlertaTipo"] = "error";
                        TempData["AlertaMensaje"] = "No se encontró la campaña para editar.";
                        return RedirectToAction(nameof(Index));
                    }

                    // Actualizar campos
                    campanya.Id_Tipo_Servicio = model.Id_Tipo_Servicio;
                    campanya.Nombre = model.Nombre;
                    campanya.Descripcion = model.Descripcion;

                    using var connection = new SqlConnection(_connectionString);

                    var sql = @"UPDATE campanya 
                        SET id_tipo_servicio = @Id_Tipo_Servicio,
                            nombre = @Nombre,
                            descripcion = @Descripcion
                        WHERE id_campanya = @Id_Campanya AND id_idioma = @Id_Idioma";

                    await connection.ExecuteAsync(sql, new
                    {
                        campanya.Id_Tipo_Servicio,
                        campanya.Nombre,
                        campanya.Descripcion,
                        campanya.Id_Campanya,
                        campanya.Id_Idioma
                    });

                    TempData["AlertaTipo"] = "success";
                    TempData["AlertaMensaje"] = "Campaña actualizada correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["AlertaTipo"] = "error";
                    TempData["AlertaMensaje"] = "Error al actualizar: " + ex.Message;
                    return RedirectToAction(nameof(Index));
                }
            }

            await CargarIdiomas();
            await CargarTiposServicio();
            return View("Edictar", model);
        }




        private async Task CargarIdiomas()
        {
            var idiomas = await _idiomaRepository.GetAllAsync();
            ViewBag.Idiomas = idiomas
                .Select(i => new SelectListItem
                {
                    Value = i.Id_Idioma,
                    Text = i.Nombre
                }).ToList();
        }
        private async Task CargarTiposServicio()
        {
            var tipos = await _tipoServicioRepository.GetAllAsync();
            ViewBag.TiposServicio = tipos
                .Select(t => new SelectListItem
                {
                    Value = t.Id_Tipo_Servicio,
                    Text = t.Id_Tipo_Servicio
                }).ToList();
        }




        private async Task ActualizarCampanyaExacta(Campanya campanya)
        {
            using var connection = new SqlConnection(_connectionString);
            string query = @"
        UPDATE campanya
        SET id_tipo_servicio = @Id_Tipo_Servicio,
            nombre = @Nombre,
            descripcion = @Descripcion
        WHERE id_campanya = @Id_Campanya AND id_idioma = @Id_Idioma";

            await connection.ExecuteAsync(query, new
            {
                campanya.Id_Tipo_Servicio,
                campanya.Nombre,
                campanya.Descripcion,
                campanya.Id_Campanya,
                campanya.Id_Idioma
            });
        }

        private async Task EliminarCampanyaExacta(short idCampanya, string idIdioma)
        {
            using var connection = new SqlConnection(_connectionString);
            string query = "DELETE FROM campanya WHERE id_campanya = @idCampanya AND id_idioma = @idIdioma";
            await connection.ExecuteAsync(query, new { idCampanya, idIdioma });
        }

        public class CampanyaDeleteRequest
        {
            public int Id_Campanya { get; set; }  
            public string Id_Idioma { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar([FromBody] CampanyaDeleteRequest request)
        {
            try
            {
                Console.WriteLine($"Recibido eliminar: Id_Campanya={request.Id_Campanya}, Id_Idioma={request.Id_Idioma}");

                using var connection = new SqlConnection(_connectionString);

                string query = @"DELETE FROM campanya WHERE id_campanya = @Id_Campanya AND id_idioma = @Id_Idioma";

                var filas = await connection.ExecuteAsync(query, new
                {
                    Id_Campanya = request.Id_Campanya,
                    Id_Idioma = request.Id_Idioma.Trim().ToUpper()
                });

                if (filas > 0)
                {
                    return Json(new { success = true, message = "Campaña eliminada correctamente." });
                }
                else
                {
                    return Json(new { success = false, message = "No se encontró la campaña con ese ID e idioma." });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar campaña: {ex.Message}");
                return Json(new { success = false, message = "Error técnico al eliminar la campaña: " + ex.Message });
            }
        }

















        [HttpGet]
        public async Task<JsonResult> BuscarIdCampanya(string term)
        {
            var data = await _repository.GetAllAsync();
            var results = data
                .Where(x => x.Id_Campanya.ToString().Contains(term))
                .Select(x => new { value = x.Id_Campanya.ToString(), text = x.Id_Campanya.ToString() })
                .Distinct()
                .Take(10)
                .ToList();

            return Json(results);
        }

        [HttpGet]
        public async Task<JsonResult> BuscarIdTipoServicio(string term)
        {
            var data = await _repository.GetAllAsync();
            var results = data
                .Where(x => x.Id_Tipo_Servicio != null && x.Id_Tipo_Servicio.ToLower().Contains(term.ToLower()))
                .Select(x => new { value = x.Id_Tipo_Servicio, text = x.Id_Tipo_Servicio })
                .Distinct()
                .Take(10)
                .ToList();

            return Json(results);
        }

        [HttpGet]
        public async Task<JsonResult> BuscarNombreCampanya(string term)
        {
            var data = await _repository.GetAllAsync();
            var results = data
                .Where(x => x.Nombre != null && x.Nombre.ToLower().Contains(term.ToLower()))
                .Select(x => new { value = x.Nombre, text = x.Nombre })
                .Distinct()
                .Take(10)
                .ToList();

            return Json(results);
        }



        [HttpGet]
        public JsonResult BuscarIdiomas(string term)
        {
            var idiomas = new[] { "ES", "FR", "PT", "US", "IT", "RO", "EX" };

            var resultados = idiomas
                .Where(i => i.ToLower().Contains(term.ToLower()))
                .Select(i => new { value = i, text = i })
                .ToList();

            return Json(resultados);
        }










    }
}
