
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
    public class Tipo_ProveedorController : Controller
    {
        private readonly IRepository<Tipo_Proveedor> _tipo_proveedorRepository;




        public Tipo_ProveedorController(
             IRepository<Tipo_Proveedor> tipo_proveedorRepository


             )
        {
            _tipo_proveedorRepository = tipo_proveedorRepository;

        }

        // Buscar
        public async Task<IActionResult> Index(int? page, string? search)
        {
            try
            {
                var tipo_proveedor = await _tipo_proveedorRepository.GetAllAsync();

                // Mapeo de filtro alojamiento a Alojamiento_FiltroViewModel antes de paginar
                var tipo_proveedorViewModel = tipo_proveedor.Select(r => new Tipo_ProveedorViewModel
                {
                    Id_Tipo_Proveedor = r.Id_Tipo_Proveedor,


                }).ToList();


                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();

                    // Validar si la búsqueda es numérica para Id_Alojamiento
                    //bool isNumeric = int.TryParse(search, out int codigoAlojamiento);

                    tipo_proveedorViewModel = tipo_proveedorViewModel
                        .Where(r => r.Id_Tipo_Proveedor.ToLower().Contains(search) // Buscar por nombre
                                ) // Busca por código de alojamiento si es numérico
                        .ToList();

                    ViewBag.search = search;
                }

                var pageNumber = page ?? 1;
                var pagedList = tipo_proveedorViewModel.ToPagedList(pageNumber, 5);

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
            var model = new Tipo_ProveedorViewModel
            {

            };

            return View(model);
        }





        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Tipo_ProveedorViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Verificar si el Id_Alojamiento ya existe
                    var tipo_proveedorExistente = await _tipo_proveedorRepository.ObtenerPorIdAsync(model.Id_Tipo_Proveedor, "Id_Tipo_Proveedor");

                    if (tipo_proveedorExistente != null)
                    {
                        // Si el Id_Alojamiento ya existe, agregar un error al ModelState
                        ModelState.AddModelError(string.Empty, "El Codigo de Tipo Proveedor ya existe. Por favor, elija un Id diferente.");
                        return View(model);  // Retornar la vista con el error
                    }

                    // Si no existe, generar el nuevo Id_Alojamiento
                   // int ultimoIdtipo_proveedor = (await _alojamientoviajeRepository.GetAllAsync()).Max(a => a.CodigoAlojamiento) + 1;

                    var nuevo_tipo_proveedor = new Tipo_Proveedor
                    {
                        Id_Tipo_Proveedor = model.Id_Tipo_Proveedor,  // Generar el nuevo Codigo

                    };

                    await _tipo_proveedorRepository.AgregarAsync(nuevo_tipo_proveedor);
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
                        ModelState.AddModelError(string.Empty, "Ocurrió un error al crear el Tipo Proveedor. Por favor, inténtelo de nuevo.");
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
        public async Task<IActionResult> EditarTipo_Proveedor( string id_tipo_proveedor)
        {
            if (string.IsNullOrEmpty(id_tipo_proveedor))
            {
                return NotFound();
            }

            // Fetch the alojamiento record
            var tipo_proveedors = await _tipo_proveedorRepository.GetAllAsync();
            var tipo_proveedor = tipo_proveedors
                .FirstOrDefault(a => a.Id_Tipo_Proveedor == id_tipo_proveedor);

            if (tipo_proveedor == null)
            {
                return NotFound();
            }

            // Create the ViewModel with the current data
            var model = new Tipo_ProveedorViewModel
            {
                Id_Tipo_Proveedor = tipo_proveedor.Id_Tipo_Proveedor,  // Generar el nuevo Codigo



            };

            return View("Editar", model);  // Return the "Editar" view with the model
        }






        // POST: AlojamientoHabitacion/Editar
        // POST: Alojamiento/Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarTipo_Proveedor(Tipo_ProveedorViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Find the existing record
                    var proveedors = await _tipo_proveedorRepository.GetAllAsync();
                    var tipo_proveedorToUpdate = proveedors.FirstOrDefault(a =>
                        a.Id_Tipo_Proveedor == model.Id_Tipo_Proveedor);

                    if (tipo_proveedorToUpdate == null)
                    {
                        return NotFound();
                    }

                    // Update the entity with new values
                    tipo_proveedorToUpdate.Id_Tipo_Proveedor = model.Id_Tipo_Proveedor;


                    // Update the record in the database
                    await _tipo_proveedorRepository.ActualizarAsync(tipo_proveedorToUpdate, "Id_Tipo_Proveedor");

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


