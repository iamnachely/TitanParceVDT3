using Common.Data.Entities;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.SqlClient;
using TITan.Helpers;
using TITan.Models;
using X.PagedList.Extensions;

namespace TITan.Controllers
{
    [Authorize]
    public class PaisController : Controller
    {
        private readonly IRepository<Pais> _repository;
        private readonly IRepository<Idioma> _idiomaRepository;
        private readonly string _connectionString;
    
        private readonly IConfiguration _configuration;

        public PaisController(IRepository<Pais> repository, IConfiguration config, IConfiguration configuration, IRepository<Idioma> idiomaRepository)
        {
            _repository = repository;
            _connectionString = config.GetConnectionString("DefaultConnection");
            _configuration = configuration;
            _idiomaRepository = idiomaRepository;
        }


        // Buscar
        public async Task<IActionResult> Index(int? page, string? idPais, string? nombre, string? continente)
        {
            try
            {
                var paises = await _repository.GetAllAsync();

                var paisesViewModel = paises.Select(p => new PaisViewModel
                {
                    Id_Pais = p.Id_Pais,
                    Id_Idioma = p.Id_Idioma,
                    Nombre_Continente = p.Nombre_Continente,
                    Nombre = p.Nombre
                }).ToList();

                // Aplicar filtros si hay búsqueda
                if (!string.IsNullOrWhiteSpace(idPais))
                {
                    paisesViewModel = paisesViewModel
                        .Where(p => p.Id_Pais != null && p.Id_Pais.ToLower().Contains(idPais.ToLower()))
                        .ToList();
                }

                if (!string.IsNullOrWhiteSpace(nombre))
                {
                    paisesViewModel = paisesViewModel
                        .Where(p => p.Nombre != null && p.Nombre.ToLower().Contains(nombre.ToLower()))
                        .ToList();
                }

                if (!string.IsNullOrWhiteSpace(continente))
                {
                    paisesViewModel = paisesViewModel
                        .Where(p => p.Nombre_Continente != null && p.Nombre_Continente.ToLower().Contains(continente.ToLower()))
                        .ToList();
                }

                // Mantener los filtros en la vista
                ViewBag.IdPais = idPais;
                ViewBag.Nombre = nombre;
                ViewBag.Continente = continente;

                // Si hay filtros activos, mostrar todos los resultados (sin paginación)
                bool hayBusqueda = !string.IsNullOrWhiteSpace(idPais) || !string.IsNullOrWhiteSpace(nombre) || !string.IsNullOrWhiteSpace(continente);
                int pageSize = hayBusqueda ? int.MaxValue : 10;
                int pageNumber = page ?? 1;

                var pagedList = paisesViewModel.ToPagedList(pageNumber, pageSize);
                return View(pagedList);
            }
            catch (Exception)
            {
                throw;
            }
        }



        // GET: Pais/Create
        // GET: Pais/Create
        // GET: Pais/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new PaisViewModel
            {
                Idiomas = new SelectList(await _idiomaRepository.GetAllAsync(), "Id_Idioma", "Nombre")
            };
            return View(vm);
        }

        // POST: Pais/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PaisViewModel model)
        {
            // Validar selección múltiple
            if (model.IdiomasSeleccionados == null || model.IdiomasSeleccionados.Count == 0)
                ModelState.AddModelError(nameof(model.IdiomasSeleccionados), "Selecciona al menos un idioma.");

            if (!ModelState.IsValid)
            {
                var idiomasAll = await _idiomaRepository.GetAllAsync();
                model.Idiomas = new SelectList(idiomasAll, "Id_Idioma", "Nombre", model.IdiomasSeleccionados);
                return View(model);
            }

            try
            {
                int creados = 0, duplicados = 0;

                foreach (var idioma in model.IdiomasSeleccionados)
                {
                    var existe = (await _repository.GetAllAsync())
                                .Any(p => p.Id_Pais == model.Id_Pais && p.Id_Idioma == idioma);

                    if (existe) { duplicados++; continue; }

                    await _repository.AgregarAsync(new Pais
                    {
                        Id_Pais = model.Id_Pais,
                        Id_Idioma = idioma,
                        Nombre_Continente = model.Nombre_Continente,
                        Nombre = model.Nombre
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
                TempData["AlertaMensaje"] = "Ocurrió un error inesperado al crear el país. Verifica los datos e inténtalo nuevamente.";
                return RedirectToAction(nameof(Create));
            }
        }









        [HttpGet]
        public async Task<IActionResult> GetIdiomas()
        {
            using var connection = new SqlConnection(_connectionString);

            var idiomas = await connection.QueryAsync<dynamic>(
                @"SELECT id_idioma, nombre 
          FROM idioma 
          ORDER BY nombre"
            );

            return Json(idiomas);
        }

        [HttpPost]
        public async Task<IActionResult> EliminarPais([FromBody] PaisEliminarDto data)
        {
            try
            {
                string idPais = data.Id_Pais;
                string idIdioma = data.Id_Idioma;

                using var connection = new SqlConnection(_connectionString);

                var sql = @"DELETE FROM pais WHERE id_pais = @Id_Pais AND id_idioma = @Id_Idioma";

                var rows = await connection.ExecuteAsync(sql, new { Id_Pais = idPais, Id_Idioma = idIdioma });

                if (rows > 0)
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, message = "No se encontró el país para eliminar." });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar: {ex.Message}");
                return Json(new { success = false, message = "Error técnico: " + ex.Message });
            }
        }
        public class PaisEliminarDto
        {
            public string Id_Pais { get; set; }
            public string Id_Idioma { get; set; }
        }


        [HttpPost]
        public async Task<IActionResult> EditarPais([FromBody] Pais model)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                var sql = @"
            UPDATE pais
            SET nombre_continente = @Nombre_Continente, nombre = @Nombre
            WHERE id_pais = @Id_Pais AND id_idioma = @Id_Idioma";

                var rows = await connection.ExecuteAsync(sql, model);

                if (rows > 0)
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, message = "No se encontró el registro para actualizar." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }















        [HttpGet]
        public IActionResult CreateManual()
        {
            return View(new PaisViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateManual(PaisViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Por favor completa correctamente todos los campos requeridos.";
                return View(model);
            }

            var idiomas = new[] { "ES", "EX", "FR", "PT", "IT", "RO", "US" };

            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();

                foreach (var idioma in idiomas)
                {
                    var existe = await connection.ExecuteScalarAsync<int>(
                        "SELECT COUNT(*) FROM pais WHERE id_pais = @id AND id_idioma = @idioma",
                        new { id = model.Id_Pais, idioma });

                    if (existe == 0)
                    {
                        var sql = @"INSERT INTO pais (id_pais, id_idioma, nombre_continente, nombre)
                            VALUES (@Id_Pais, @Id_Idioma, @Nombre_Continente, @Nombre)";
                        await connection.ExecuteAsync(sql, new
                        {
                            Id_Pais = model.Id_Pais,
                            Id_Idioma = idioma,
                            Nombre_Continente = model.Nombre_Continente,
                            Nombre = model.Nombre
                        });
                    }
                }

                TempData["AlertaTipo"] = "success";
                TempData["AlertaMensaje"] = "País creado correctamente en los 7 idiomas.";
                return RedirectToAction("CreateManual");
            }
            catch (Exception ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = $"Error inesperado: {ex.Message}";
                return View(model);
            }
        }











        [HttpGet]
        public async Task<IActionResult> BuscarIdPais(string term)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
        SELECT DISTINCT id_pais AS value, id_pais AS text
        FROM ParceVDT.dbo.pais
        WHERE id_pais IS NOT NULL AND id_pais LIKE @Term";
            var resultados = await connection.QueryAsync(sql, new { Term = $"%{term}%" });
            return Json(resultados);
        }

        [HttpGet]
        public async Task<IActionResult> BuscarNombre(string term)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
        SELECT DISTINCT nombre AS value, nombre AS text
        FROM ParceVDT.dbo.pais
        WHERE nombre IS NOT NULL AND nombre LIKE @Term";
            var resultados = await connection.QueryAsync(sql, new { Term = $"%{term}%" });
            return Json(resultados);
        }

        [HttpGet]
        public async Task<IActionResult> BuscarContinente(string term)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
        SELECT DISTINCT nombre_continente AS value, nombre_continente AS text
        FROM ParceVDT.dbo.pais
        WHERE nombre_continente IS NOT NULL AND nombre_continente LIKE @Term";
            var resultados = await connection.QueryAsync(sql, new { Term = $"%{term}%" });
            return Json(resultados);
        }



    }
}