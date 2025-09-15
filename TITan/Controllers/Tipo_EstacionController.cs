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
    public class Tipo_EstacionController : Controller
    {
        private readonly IRepository<Tipo_Estacion> _tipo_estacionRepository;




        public Tipo_EstacionController(
             IRepository<Tipo_Estacion> tipo_estacionRepository


             )
        {
            _tipo_estacionRepository = tipo_estacionRepository;

        }

        // Buscar
        public async Task<IActionResult> Index(int? page, string? search)
        {
            try
            {
                var tipo_estacion = await _tipo_estacionRepository.GetAllAsync();

                // Mapeo de filtro alojamiento a Alojamiento_FiltroViewModel antes de paginar
                var tipo_estacionViewModel = tipo_estacion.Select(r => new Tipo_EstacionViewModel
                {
                    Id_Tipo_Estacion = r.Id_Tipo_Estacion,
                   

                }).ToList();


                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();

                    // Validar si la búsqueda es numérica para Id_Alojamiento
                    // bool isNumeric = int.TryParse(search, out int codigoAlojamiento);

                    tipo_estacionViewModel = tipo_estacionViewModel
                        .Where(r => r.Id_Tipo_Estacion.ToLower().Contains(search)
                                 
                                 )
                        .ToList();

                    ViewBag.search = search;
                }

                var pageNumber = page ?? 1;
                var pagedList = tipo_estacionViewModel.ToPagedList(pageNumber, 5);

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
            var model = new Tipo_EstacionViewModel
            {

            };

            return View(model);
        }





        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Tipo_EstacionViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Verificar si el Id_Alojamiento ya existe
                    var tipo_estacionExistente = await _tipo_estacionRepository.ObtenerPorIdAsync(model.Id_Tipo_Estacion, "Id_Tipo_Estacion");

                    if (tipo_estacionExistente != null)
                    {
                        // Si el Id_Alojamiento ya existe, agregar un error al ModelState
                        ModelState.AddModelError(string.Empty, "El Codigo de Tipo Estacion ya existe. Por favor, elija un Id diferente.");
                        return View(model);  // Retornar la vista con el error
                    }

                    // Si no existe, generar el nuevo Id_Alojamiento
                    // int ultimoIdAlojamiento = (await _alojamientoviajeRepository.GetAllAsync()).Max(a => a.CodigoAlojamiento) + 1;

                    var nuevo_Estacion = new Tipo_Estacion
                    {
                        Id_Tipo_Estacion = model.Id_Tipo_Estacion,
                        
                    };

                    await _tipo_estacionRepository.AgregarAsync(nuevo_Estacion);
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
                        ModelState.AddModelError(string.Empty, "Ocurrió un error al crear el Tipo Estación. Por favor, inténtelo de nuevo.");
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
        public async Task<IActionResult> EditarTipo_Estacion( string id_tipo_estacion)
        {
            if ( string.IsNullOrEmpty(id_tipo_estacion) )
            {
                return NotFound();
            }

            // Fetch the alojamiento record
            var estacions = await _tipo_estacionRepository.GetAllAsync();
            var estacion = estacions
                .FirstOrDefault(a => a.Id_Tipo_Estacion == id_tipo_estacion);

            if (estacion == null)
            {
                return NotFound();
            }

            // Create the ViewModel with the current data
            var model = new Tipo_EstacionViewModel
            {
                Id_Tipo_Estacion = estacion.Id_Tipo_Estacion,  // Generar el nuevo Codigo


 
            };

            return View("Editar", model);  // Return the "Editar" view with the model
        }






        // POST: AlojamientoHabitacion/Editar
        // POST: Alojamiento/Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarTipo_estacion(Tipo_EstacionViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Find the existing record
                    var estacions = await _tipo_estacionRepository.GetAllAsync();
                    var estacionToUpdate = estacions.FirstOrDefault(a =>
                        a.Id_Tipo_Estacion == model.Id_Tipo_Estacion);

                    if (estacionToUpdate == null)
                    {
                        return NotFound();
                    }

                    estacionToUpdate.Id_Tipo_Estacion = model.Id_Tipo_Estacion;


                    // Update the record in the database
                    await _tipo_estacionRepository.ActualizarAsync(estacionToUpdate, "Id_Tipo_Estacion");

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


