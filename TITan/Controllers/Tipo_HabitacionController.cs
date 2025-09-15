using Common.Data.Entities;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data.SqlClient;
using TITan.Helpers;
using TITan.Models;
using X.PagedList.Extensions;
//using static Org.BouncyCastle.Math.EC.ECCurve;


/*
 * Comentarios : 
 */
namespace TITan.Controllers
{
    [Authorize]
    public class Tipo_HabitacionController : Controller
    {
        private readonly IRepository<Tipo_Habitacion> _tipo_habitacionRepository;

        private readonly IRepository<Idioma> _idiomaRepository;
        private readonly IConfiguration _configuration;





        public Tipo_HabitacionController(
             IRepository<Tipo_Habitacion> tipo_habitacionRepository,

             IRepository<Idioma> idiomaRepository,
             IConfiguration configuration


             )
        {
            _tipo_habitacionRepository = tipo_habitacionRepository;

            _idiomaRepository = idiomaRepository;
            _configuration = configuration;

        }

        // Buscar
        public async Task<IActionResult> Index(int? page, string? search)
        {
            try
            {
                var tipo_habitacion = await _tipo_habitacionRepository.GetAllAsync();

                // Mapeo de filtro alojamiento a Alojamiento_FiltroViewModel antes de paginar
                var tipo_habitacionViewModel = tipo_habitacion.Select(r => new Tipo_HabitacionViewModel
                {
                    Id_Tipo_Habitacion = r.Id_Tipo_Habitacion,

                    Id_Idioma = r.Id_Idioma,
     

                }).ToList();


                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();

                    // Validar si la búsqueda es numérica para Id_Alojamiento
                   // bool isNumeric = int.TryParse(search, out strin);

                    tipo_habitacionViewModel = tipo_habitacionViewModel
                        .Where(r => r.Id_Tipo_Habitacion.ToLower().Contains(search) // Buscar por nombre
                                 || r.Id_Idioma.ToLower().Contains(search) // Busca por idioma
                                 
                                ) 
                        .ToList();

                    ViewBag.search = search;
                }

                var pageNumber = page ?? 1;
                var pagedList = tipo_habitacionViewModel.ToPagedList(pageNumber, 10);

                return View(pagedList);
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                throw;
            }
        }


        // GET: Alojamiento Filtro/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new Tipo_HabitacionViewModel{ Idiomas = new SelectList(await _idiomaRepository.GetAllAsync(), "Id_Idioma", "Nombre"), };

            return View(model);
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Tipo_HabitacionViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Verifica si el Id_Tipo_Habitacion ya existe (en cualquier idioma)
                    var existente = await _tipo_habitacionRepository.ObtenerPorIdAsync(model.Id_Tipo_Habitacion, "Id_Tipo_Habitacion");
                    if (existente != null)
                    {
                        ModelState.AddModelError(string.Empty, "El Código de Tipo Habitación ya existe. Por favor, elija un ID diferente.");
                        model.Idiomas = new SelectList(await _idiomaRepository.GetAllAsync(), "Id_Idioma", "Nombre");
                        return View(model);
                    }

                    // Lista de idiomas a insertar
                    var idiomas = new List<string> { "ES", "EX", "FR", "US", "IT", "PT", "RO" };

                    foreach (var idioma in idiomas)
                    {
                        var nuevo = new Tipo_Habitacion
                        {
                            Id_Tipo_Habitacion = model.Id_Tipo_Habitacion,
                            Id_Idioma = idioma
                        };

                        await _tipo_habitacionRepository.AgregarAsync(nuevo);
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (SqlException ex)
                {
                    ModelState.AddModelError(string.Empty, $"Error SQL: {ex.Message}");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Error inesperado: {ex.Message}");
                }
            }

            model.Idiomas = new SelectList(await _idiomaRepository.GetAllAsync(), "Id_Idioma", "Nombre");
            return View(model);
        }







        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id_tipo_habitacion)
        {
            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                // Buscar todos los registros con ese Id_Tipo_Habitacion
                var registros = await connection.QueryAsync<Tipo_Habitacion>(
                    "SELECT * FROM tipo_habitacion WHERE Id_Tipo_Habitacion = @valor",
                    new { valor = id_tipo_habitacion });

                if (registros != null && registros.Any())
                {
                    foreach (var registro in registros)
                    {
                        await connection.ExecuteAsync(
                            "DELETE FROM tipo_habitacion WHERE Id_Tipo_Habitacion = @id AND Id_Idioma = @idioma",
                            new { id = registro.Id_Tipo_Habitacion, idioma = registro.Id_Idioma });
                    }

                    TempData["Success"] = "Tipo de habitación eliminado correctamente en todos los idiomas.";
                }
                else
                {
                    TempData["Error"] = "No se encontraron registros para eliminar.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al eliminar: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
















        // GET: AlojamientoHabitacion/Editar
        // GET: Alojamiento/Editar
        //[HttpGet]
        //public async Task<IActionResult> EditarTipo_Habitacion(string id_tipo_habitacion, string id_idioma)
        //{
        //    if (string.IsNullOrEmpty(id_tipo_habitacion) || string.IsNullOrEmpty(id_idioma))
        //    {
        //        return NotFound();
        //    }

        //    // Fetch the alojamiento record
        //    var tipo_habitacions = await _tipo_habitacionRepository.GetAllAsync();
        //    var tipo_habitacion = tipo_habitacions
        //        .FirstOrDefault(a => a.Id_Tipo_Habitacion == id_tipo_habitacion && a.Id_Idioma == id_idioma );

        //    if (tipo_habitacion == null)
        //    {
        //        return NotFound();
        //    }

        //    // Create the ViewModel with the current data
        //    var model = new Tipo_HabitacionViewModel
        //    {
        //        Id_Tipo_Habitacion = tipo_habitacion.Id_Tipo_Habitacion, // Generar el nuevo Codigo
        //        Id_Idioma = tipo_habitacion.Id_Idioma,

        //        Idiomas = new SelectList(await _idiomaRepository.GetAllAsync(), "Id_Idioma", "Nombre"),

        //    };

        //    return View("Editar", model);  // Return the "Editar" view with the model
        //}






        // POST: AlojamientoHabitacion/Editar
        // POST: Alojamiento/Editar
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> EditarTipo_Habitacion(Tipo_HabitacionViewModel model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            // Find the existing record
        //            var tipo_habitacions = await _tipo_habitacionRepository.GetAllAsync();
        //            var tipo_habitacionToUpdate = tipo_habitacions.FirstOrDefault(a =>
        //                a.Id_Tipo_Habitacion == model.Id_Tipo_Habitacion);

        //            if (tipo_habitacionToUpdate == null)
        //            {
        //                return NotFound();
        //            }

        //            // Update the entity with new values
        //            tipo_habitacionToUpdate.Id_Idioma = model.Id_Idioma;


        //            // Update the record in the database
        //            await _tipo_habitacionRepository.ActualizarAsync(tipo_habitacionToUpdate, "Id_Tipo_Habitacion");

        //            return RedirectToAction(nameof(Index));
        //        }
        //        catch (Exception ex)
        //        {
        //            ModelState.AddModelError(string.Empty, $"Ocurrió un error al intentar actualizar: {ex.Message}");
        //        }
        //    }

        //    // If the model is invalid, return the view with the current data
        //    return View("Editar", model);
        //}

















    }
}

