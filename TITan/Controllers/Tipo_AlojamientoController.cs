using Common.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data.SqlClient;
using TITan.Helpers;
using TITan.Models;
using X.PagedList.Extensions;


/*
 * Comentarios : 
 */
namespace TITan.Controllers
{
    [Authorize]
    public class Tipo_AlojamientoController : Controller
    {
        private readonly IRepository<Tipo_Alojamiento> _tipo_alojamientoRepository;




        public Tipo_AlojamientoController(
             IRepository<Tipo_Alojamiento> tipo_alojamientoRepository


             )
        {
            _tipo_alojamientoRepository = tipo_alojamientoRepository;

        }

        // Buscar
        public async Task<IActionResult> Index(int? page, string? search)
        {
            try
            {
                var tipo_alojamiento = await _tipo_alojamientoRepository.GetAllAsync();

                // Mapeo de filtro alojamiento a Alojamiento_FiltroViewModel antes de paginar
                var tipo_alojamientoViewModel = tipo_alojamiento.Select(r => new Tipo_AlojamientoViewModel
                {
                        Id_Tipo_Alojamiento = r.Id_Tipo_Alojamiento,
                        Descripcion = r.Descripcion,

                }).ToList();


                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();

                    // Validar si la búsqueda es numérica para Id_Alojamiento
                   // bool isNumeric = int.TryParse(search, out int codigoAlojamiento);

                    tipo_alojamientoViewModel = tipo_alojamientoViewModel
                        .Where(r => r.Id_Tipo_Alojamiento.ToLower().Contains(search) 
                                 || r.Descripcion.ToLower().Contains(search) 
                                  
                                 )
                        .ToList();

                    ViewBag.search = search;
                }

                var pageNumber = page ?? 1;
                var pagedList = tipo_alojamientoViewModel.ToPagedList(pageNumber, 5);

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
            var model = new Tipo_AlojamientoViewModel
            {

            };

            return View(model);
        }





        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Tipo_AlojamientoViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Verificar si el Id_Alojamiento ya existe
                    var tipo_alojamientoExistente = await _tipo_alojamientoRepository.ObtenerPorIdAsync(model.Id_Tipo_Alojamiento, "Id_Tipo_Alojamiento");

                    if (tipo_alojamientoExistente != null)
                    {
                        // Si el Id_Alojamiento ya existe, agregar un error al ModelState
                        ModelState.AddModelError(string.Empty, "El Codigo de Tipo alojamiento ya existe. Por favor, elija un Id diferente.");
                        return View(model);  // Retornar la vista con el error
                    }

                    // Si no existe, generar el nuevo Id_Alojamiento
                   // int ultimoIdAlojamiento = (await _alojamientoviajeRepository.GetAllAsync()).Max(a => a.CodigoAlojamiento) + 1;

                    var nuevo_Alojamiento = new Tipo_Alojamiento
                    {
                        Id_Tipo_Alojamiento = model.Id_Tipo_Alojamiento,
                        Descripcion = model.Descripcion,
                    };

                    await _tipo_alojamientoRepository.AgregarAsync(nuevo_Alojamiento);
                    return RedirectToAction(nameof(Index));
                }
                catch (SqlException ex)
                {
                    if (ex.Message.Contains("FOREIGN KEY constraint"))
                    {
                        ModelState.AddModelError(string.Empty, $"Error en la base de datos: {ex.Message}");
                        //ModelState.AddModelError(string.Empty, "El Id de alojamiento no es válido. Por favor, asegúrese de que el Id de alojamiento existe.");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Ocurrió un error al crear el Tipo alojamiento. Por favor, inténtelo de nuevo.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Ocurrió un error inesperado: {ex.Message}");
                }
            }

          

            return View(model);
        }







        // GET: AlojamientoHabitacion/Editar
        // GET: Alojamiento/Editar
        [HttpGet]
        public async Task<IActionResult> EditarTipo_Alojamiento( string id_tipo_alojamiento, string descripcion)
        {
            if (string.IsNullOrEmpty(id_tipo_alojamiento) || string.IsNullOrEmpty(descripcion))
            {
                return NotFound();
            }

            // Fetch the alojamiento record
            var alojamientos = await _tipo_alojamientoRepository.GetAllAsync();
            var alojamiento = alojamientos
                .FirstOrDefault(a => a.Id_Tipo_Alojamiento == id_tipo_alojamiento && a.Descripcion == descripcion );

            if (alojamiento == null)
            {
                return NotFound();
            }

            // Create the ViewModel with the current data
            var model = new Tipo_AlojamientoViewModel
            {
                Id_Tipo_Alojamiento = alojamiento.Id_Tipo_Alojamiento,  // Generar el nuevo Codigo
                Descripcion = alojamiento.Descripcion,



            };

            return View("Editar", model);  // Return the "Editar" view with the model
        }






        // POST: AlojamientoHabitacion/Editar
        // POST: Alojamiento/Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarTipo_Alojamiento(Tipo_AlojamientoViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Find the existing record
                    var alojamientos = await _tipo_alojamientoRepository.GetAllAsync();
                    var alojamientoToUpdate = alojamientos.FirstOrDefault(a =>
                        a.Id_Tipo_Alojamiento == model.Id_Tipo_Alojamiento );

                    if (alojamientoToUpdate == null)
                    {
                        return NotFound();
                    }

                    // Update the entity with new values
                    alojamientoToUpdate.Descripcion = model.Descripcion;


                    // Update the record in the database
                    await _tipo_alojamientoRepository.ActualizarAsync(alojamientoToUpdate, "Id_Tipo_Alojamiento");

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Ocurrió un error al intentar actualizar: {ex.Message}");
                }
            }

            // If the model is invalid, return the view with the current data
            return View("Editar", model);
        }

















    }
}


