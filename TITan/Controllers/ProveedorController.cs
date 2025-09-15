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
    public class ProveedorController : Controller
    {
        private readonly IRepository<Proveedor> _proveedorRepository;
        private readonly IRepository<Tipo_Proveedor> _tipo_proveedorRepository;
        private readonly string _connectionString;
        private readonly IConfiguration _configuration;





        public ProveedorController(
             IRepository<Proveedor> proveedorRepository,
             IRepository<Tipo_Proveedor> tipo_proveedorRepository,
             IConfiguration config,
              IConfiguration configuration


             )
        {
            _proveedorRepository = proveedorRepository;
            _tipo_proveedorRepository = tipo_proveedorRepository;
            _connectionString = config.GetConnectionString("DefaultConnection");
            _configuration = configuration;

        }

        // Buscar
        public async Task<IActionResult> Index(int? page, string? idProveedor, string? tipoProveedor, string? nombre)
        {
            try
            {
                var proveedor = await _proveedorRepository.GetAllAsync();

                var proveedorViewModel = proveedor.Select(r => new ProveedorViewModel
                {
                    Id_Proveedor = r.Id_Proveedor,
                    Id_Tipo_Proveedor = r.Id_Tipo_Proveedor,
                    Nombre = r.Nombre,
                }).ToList();

                // Filtros aplicados
                bool esBusqueda = !string.IsNullOrWhiteSpace(idProveedor)
                               || !string.IsNullOrWhiteSpace(tipoProveedor)
                               || !string.IsNullOrWhiteSpace(nombre);

                if (!string.IsNullOrWhiteSpace(idProveedor))
                {
                    proveedorViewModel = proveedorViewModel
                        .Where(r => r.Id_Proveedor.ToLower().Contains(idProveedor.ToLower()))
                        .ToList();
                }

                if (!string.IsNullOrWhiteSpace(tipoProveedor))
                {
                    proveedorViewModel = proveedorViewModel
                        .Where(r => r.Id_Tipo_Proveedor.ToLower().Contains(tipoProveedor.ToLower()))
                        .ToList();
                }

                if (!string.IsNullOrWhiteSpace(nombre))
                {
                    proveedorViewModel = proveedorViewModel
                        .Where(r => r.Nombre.ToLower().Contains(nombre.ToLower()))
                        .ToList();
                }

                // Para mantener los valores en los inputs
                ViewBag.IdProveedor = idProveedor;
                ViewBag.TipoProveedor = tipoProveedor;
                ViewBag.Nombre = nombre;

                var pageSize = esBusqueda ? int.MaxValue : 10;
                var pageNumber = 1;

                var pagedList = proveedorViewModel.ToPagedList(pageNumber, pageSize);
                return View(pagedList);
            }
            catch (Exception ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Error al cargar proveedores.";
                return RedirectToAction("Index");
            }
        }




        // GET: Alojamiento Filtro/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new ProveedorViewModel
            {

                Tipos_Proveedor = new SelectList(await _tipo_proveedorRepository.GetAllAsync(), "Id_Tipo_Proveedor", "Id_Tipo_Proveedor")


            };

            return View(model);
        }





        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProveedorViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Verificar si el Id_Proveedor ya existe
                    var proveedorExistente = await _proveedorRepository.ObtenerPorIdAsync(model.Id_Proveedor, "Id_Proveedor");

                    if (proveedorExistente != null)
                    {
                        ModelState.AddModelError(string.Empty, "El Código de Id Proveedor ya existe. Por favor, elija un Id diferente.");
                        return View(model);
                    }

                    var nuevo_proveedor = new Proveedor
                    {
                        Id_Proveedor = model.Id_Proveedor,
                        Id_Tipo_Proveedor = model.Id_Tipo_Proveedor,
                        Nombre = model.Nombre,
                    };

                    await _proveedorRepository.AgregarAsync(nuevo_proveedor);

                    TempData["AlertaTipo"] = "success";
                    TempData["AlertaMensaje"] = "Proveedor creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (SqlException ex)
                {
                    if (ex.Message.Contains("FOREIGN KEY constraint"))
                    {
                        ModelState.AddModelError(string.Empty, $"Error en la base de datos: {ex.Message}");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Ocurrió un error al crear el proveedor. Por favor, inténtelo de nuevo.");
                    }

                    TempData["AlertaTipo"] = "error";
                    TempData["AlertaMensaje"] = "Error al crear el proveedor.";
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Ocurrió un error inesperado: {ex.Message}");

                    TempData["AlertaTipo"] = "error";
                    TempData["AlertaMensaje"] = "Error inesperado al crear el proveedor.";
                }
            }

            model.Tipos_Proveedor = new SelectList(await _tipo_proveedorRepository.GetAllAsync(), "Id_Tipo_Proveedor", "Id_Tipo_Proveedor");

            return View(model);
        }








        // GET: AlojamientoHabitacion/Editar
        // GET: Alojamiento/Editar
        [HttpGet]
        public async Task<IActionResult> EditarProveedor(string id_proveedor, string id_tipo_proveedor, string nombre)
        {
            if (string.IsNullOrEmpty(id_proveedor) || string.IsNullOrEmpty(id_tipo_proveedor) || string.IsNullOrEmpty(nombre))
            {
                return NotFound();
            }

            // Fetch the alojamiento record
            var proveedors = await _proveedorRepository.GetAllAsync();
            var proveedor = proveedors
                .FirstOrDefault(a => a.Id_Proveedor == id_proveedor && a.Id_Tipo_Proveedor == id_tipo_proveedor && a.Nombre == nombre);

            if (proveedor == null)
            {
                return NotFound();
            }

            // Create the ViewModel with the current data
            var model = new ProveedorViewModel
            {
                Id_Proveedor = proveedor.Id_Proveedor,  // Generar el nuevo Codigo
                Id_Tipo_Proveedor = proveedor.Id_Tipo_Proveedor,
                Nombre = proveedor.Nombre,


                // Populate dropdown lists
                Tipos_Proveedor = new SelectList(await _tipo_proveedorRepository.GetAllAsync(), "Id_Tipo_Proveedor", "Id_Tipo_Proveedor"),

            };

            return View("Editar", model);  // Return the "Editar" view with the model
        }






        // POST: AlojamientoHabitacion/Editar
        // POST: Alojamiento/Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarProveedor(ProveedorViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Buscar el proveedor existente
                    var proveedors = await _proveedorRepository.GetAllAsync();
                    var proveedorToUpdate = proveedors.FirstOrDefault(a =>
                        a.Id_Tipo_Proveedor == model.Id_Tipo_Proveedor);

                    if (proveedorToUpdate == null)
                    {
                        return NotFound();
                    }

                    // Actualizar datos
                    proveedorToUpdate.Nombre = model.Nombre;
                    proveedorToUpdate.Id_Proveedor = model.Id_Proveedor;

                    // Guardar cambios
                    await _proveedorRepository.ActualizarAsync(proveedorToUpdate, "Id_Proveedor");

                    TempData["AlertaTipo"] = "success";
                    TempData["AlertaMensaje"] = "Proveedor editado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Ocurrió un error al intentar actualizar: {ex.Message}");

                    TempData["AlertaTipo"] = "error";
                    TempData["AlertaMensaje"] = "Error al editar el proveedor.";
                }
            }

            // Recargar selects si falla
            model.Tipos_Proveedor = new SelectList(await _tipo_proveedorRepository.GetAllAsync(), "Id_Tipo_Proveedor", "Id_Tipo_Proveedor");

            return View("Editar", model);
        }










        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarProveedor(string id_proveedor)
        {
            if (string.IsNullOrEmpty(id_proveedor))
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "ID de proveedor no válido.";
                return RedirectToAction("Index");
            }

            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                var query = "DELETE FROM proveedor WHERE id_proveedor = @id";
                var rows = await connection.ExecuteAsync(query, new { id = id_proveedor });

                if (rows > 0)
                {
                    TempData["AlertaTipo"] = "success";
                    TempData["AlertaMensaje"] = "Proveedor eliminado correctamente.";
                }
                else
                {
                    TempData["AlertaTipo"] = "warning";
                    TempData["AlertaMensaje"] = "No se encontró el proveedor para eliminar.";
                }
            }
            catch (Exception ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Error al eliminar: " + ex.Message;
            }

            return RedirectToAction("Index");
        }























        [HttpGet]
        public async Task<JsonResult> BuscarIdProveedor(string term)
        {
            var lista = await _proveedorRepository.GetAllAsync();
            var datos = lista
                .Where(x => x.Id_Proveedor.ToLower().Contains(term.ToLower()))
                .Select(x => new { value = x.Id_Proveedor, text = x.Id_Proveedor })
                .Distinct()
                .Take(10)
                .ToList();
            return Json(datos);
        }

        [HttpGet]
        public async Task<JsonResult> BuscarTipoProveedor(string term)
        {
            var tipos = await _tipo_proveedorRepository.GetAllAsync();
            var datos = tipos
                .Where(x => x.Id_Tipo_Proveedor.ToLower().Contains(term.ToLower()))
                .Select(x => new { value = x.Id_Tipo_Proveedor, text = x.Id_Tipo_Proveedor })
                .Distinct()
                .Take(10)
                .ToList();
            return Json(datos);
        }

        [HttpGet]
        public async Task<JsonResult> BuscarNombreProveedor(string term)
        {
            var lista = await _proveedorRepository.GetAllAsync();
            var datos = lista
                .Where(x => x.Nombre.ToLower().Contains(term.ToLower()))
                .Select(x => new { value = x.Nombre, text = x.Nombre })
                .Distinct()
                .Take(10)
                .ToList();
            return Json(datos);
        }








    }
}

