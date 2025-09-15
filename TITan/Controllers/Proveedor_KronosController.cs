using System.Data.SqlClient;
using Common.Data.Entities;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TITan.Helpers;
using TITan.Models;
using X.PagedList.Extensions;

namespace TITan.Controllers
{
    public class Proveedor_KronosController : Controller
    {
        private readonly IRepository<AlojamientoViaje> _alojamientoviajeRepository;
        private readonly IRepository<Tipo_Alojamiento> _tipo_alojamientoRepository;
        private readonly IRepository<Destino> _destinoRepository;
        private readonly IRepository<Idioma> _idiomaRepository;
        private readonly IRepository<Pais> _paisRepository;
        private readonly IRepository<Proveedor> _proveedorRepository;
        private readonly IRepository<Proveedor_Kronos> _proveedor_KronosRepository;
        private readonly string _connectionString;
        private readonly IConfiguration _config;


        public Proveedor_KronosController(
             IRepository<AlojamientoViaje> alojamientoviajeRepository,
             IRepository<Tipo_Alojamiento> tipo_alojamientoRepository,
             IRepository<Destino> destinoRepository,
             IRepository<Idioma> idiomaRepository,
             IRepository<Pais> paisRepository,
             IRepository<Proveedor> proveedorRepository,
             IRepository<Proveedor_Kronos> proveedor_KronosRepository,
             IConfiguration config
             )
        {
            _alojamientoviajeRepository = alojamientoviajeRepository;
            _tipo_alojamientoRepository = tipo_alojamientoRepository;
            _destinoRepository = destinoRepository;
            _idiomaRepository = idiomaRepository;
            _paisRepository = paisRepository;
            _proveedorRepository = proveedorRepository;
            _proveedor_KronosRepository = proveedor_KronosRepository;
            _config = config;
        }
        public async Task<IActionResult> Index(int? page, string? search)
        {
            try
            {
                var proveedor_kronos = await _proveedor_KronosRepository.GetAllAsync();
                var proveedor_kronosViewModel = proveedor_kronos.Select(r => new Proveedor_KronosViewModel
                {
                    Id_Proveedor = r.Id_Proveedor,
                    Id_Empresa = r.Id_Empresa,
                    Id_Kronos = r.Id_Kronos

                }).ToList();
                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();
                    bool isNumeric = int.TryParse(search, out int Id_Proveedor);
                    proveedor_kronosViewModel = proveedor_kronosViewModel
                        .Where(r => r.Id_Empresa.ToLower().Contains(search)
                                 || r.Id_Kronos.ToLower().Contains(search)
                                 || r.Id_Proveedor.ToLower().Contains(search)
                                 )
                        .ToList();
                    ViewBag.search = search;
                }
                var pageNumber = page ?? 1;
                var pagedList = proveedor_kronosViewModel.ToPagedList(pageNumber, 5);

                return View(pagedList);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new Proveedor_KronosViewModel
            {
                Proveedores = new SelectList(await _proveedorRepository.GetAllAsync(), "Id_Proveedor", "Nombre"),
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Proveedor_KronosViewModel model)
        {
            bool errorEnGuardar = false;

            if (ModelState.IsValid)
            {
                try
                {
                    var proveedor_kronosExistente = await _proveedor_KronosRepository.ObtenerPorIdAsync(model.Id_Proveedor, "Id_Proveedor");

                    if (proveedor_kronosExistente != null)
                    {
                        TempData["AlertaTipo"] = "error";
                        TempData["AlertaMensaje"] = "Ya existe un registro con este proveedor.";
                        errorEnGuardar = true;
                    }
                    else
                    {
                        var nuevo_Proveedor = new Proveedor_Kronos
                        {
                            Id_Proveedor = model.Id_Proveedor,
                            Id_Empresa = model.Id_Empresa,
                            Id_Kronos = model.Id_Kronos
                        };

                        await _proveedor_KronosRepository.AgregarAsync(nuevo_Proveedor);

                        TempData["AlertaTipo"] = "success";
                        TempData["AlertaMensaje"] = "Proveedor Kronos creado exitosamente.";

                        // limpiar modelo solo si fue éxito
                        model = new Proveedor_KronosViewModel();
                    }
                }
                catch (SqlException ex)
                {
                    TempData["AlertaTipo"] = "error";

                    if (ex.Message.Contains("PRIMARY KEY") || ex.Message.Contains("UNIQUE"))
                    {
                        TempData["AlertaMensaje"] = "Ya existe un registro con este identificador (clave duplicada).";
                    }
                    else if (ex.Message.Contains("FOREIGN KEY"))
                    {
                        TempData["AlertaMensaje"] = "Error de clave foránea: asegurese de que el proveedor y la empresa existan.";
                    }
                    else
                    {
                        TempData["AlertaMensaje"] = $"Error en la base de datos: {ex.Message}";
                    }

                    errorEnGuardar = true;
                }
                catch (Exception ex)
                {
                    TempData["AlertaTipo"] = "error";
                    TempData["AlertaMensaje"] = $"Ocurrió un error inesperado: {ex.Message}";
                    errorEnGuardar = true;
                }
            }
            else
            {
                TempData["AlertaTipo"] = "info";
                TempData["AlertaMensaje"] = "Por favor, complete correctamente todos los campos.";
                errorEnGuardar = true;
            }

            // 💥 Este bloque garantiza que la lista siempre esté disponible
            try
            {
                var proveedores = await _proveedorRepository.GetAllAsync();
                model.Proveedores = new SelectList(proveedores, "Id_Proveedor", "Nombre");
            }
            catch (Exception ex)
            {
                // si falla incluso aquí, asigna una lista vacía para no romper la vista
                model.Proveedores = new SelectList(Enumerable.Empty<SelectListItem>());

                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = $"Error critico: no se pudieron cargar los proveedores. {ex.Message}";
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar([FromBody] ProveedorKronosKey key)
        {
            try
            {
                var sql = @"DELETE FROM proveedor_kronos 
            WHERE id_proveedor = @Id_Proveedor 
              AND id_empresa = @Id_Empresa 
              AND id_kronos = @Id_Kronos";

                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                var filasAfectadas = await connection.ExecuteAsync(sql, new
                {
                    Id_Proveedor = key.Id_Proveedor,
                    Id_Empresa = key.Id_Empresa,
                    Id_Kronos = key.Id_Kronos
                });


                if (filasAfectadas > 0)
                {
                    TempData["AlertaTipo"] = "success";
                    TempData["AlertaMensaje"] = "Proveedor Kronos eliminado exitosamente.";
                }
                else
                {
                    TempData["AlertaTipo"] = "info";
                    TempData["AlertaMensaje"] = "No se encontro el registro para eliminar.";
                }
            }
            catch (SqlException ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = $"Error en base de datos al eliminar: {ex.Message}";
            }
            catch (Exception ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = $"Error inesperado al eliminar: {ex.Message}";
            }

            return Json(new { success = true, redirectUrl = Url.Action("Index") });
        }


        // Clase auxiliar (puedes ponerla arriba del controlador o en un archivo separado)
        public class ProveedorKronosKey
        {
            public string Id_Proveedor { get; set; }  // ahora es string
            public string Id_Empresa { get; set; }
            public string Id_Kronos { get; set; }
        }









    }
}

