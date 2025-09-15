using Common.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using TITan.Models;
using TITan.Helpers;
using X.PagedList;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data.SqlClient;
using Dapper;
using System.Collections.Generic;

namespace TITan.Controllers
{
    public class ZonaController : Controller
    {
        private readonly string _connectionString;

        public ZonaController(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public async Task<IActionResult> Index(int? page, string? search)
        {
            using var connection = new SqlConnection(_connectionString);
            var zonas = await connection.QueryAsync<Zona>("SELECT * FROM Zona");

            var zonasViewModel = zonas.Select(z => new ZonaViewModel
            {
                Id_Tipo_Zona = z.Id_Tipo_Zona,
                Id_Pais = z.Id_Pais,
                Id_Idioma = z.Id_Idioma
            }).ToList();

            if (!string.IsNullOrEmpty(search))
            {
                zonasViewModel = zonasViewModel
                    .Where(z => z.Id_Tipo_Zona.Contains(search)
                             || z.Id_Pais.Contains(search)
                             || z.Id_Idioma.Contains(search))
                    .ToList();
                ViewBag.search = search;
            }

            var pageNumber = page ?? 1;
            var pageSize = 10;
            var totalItems = zonasViewModel.Count;
            var items = zonasViewModel
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            ViewBag.CurrentPage = pageNumber;

            return View(items);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await CargarListasAsync();
            return View(new ZonaViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ZonaViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    using var connection = new SqlConnection(_connectionString);
                    var sql = "INSERT INTO Zona (Id_Tipo_Zona, Id_Pais, Id_Idioma) VALUES (@Id_Tipo_Zona, @Id_Pais, @Id_Idioma)";
                    await connection.ExecuteAsync(sql, model);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al guardar la zona. Detalles: " + ex.Message);
                }
            }

            await CargarListasAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edictar(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            using var connection = new SqlConnection(_connectionString);
            var zona = await connection.QueryFirstOrDefaultAsync<Zona>(
                "SELECT * FROM Zona WHERE Id_Zona = @Id_Zona", new { Id_Zona = id });

            if (zona == null)
                return NotFound();

            await CargarListasAsync();

            var model = new ZonaViewModel
            {
                Id_Zona = zona.Id_Zona,
                Id_Tipo_Zona = zona.Id_Tipo_Zona,
                Id_Pais = zona.Id_Pais,
                Id_Idioma = zona.Id_Idioma
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edictar(ZonaViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    using var connection = new SqlConnection(_connectionString);
                    var sql = "UPDATE Zona SET Id_Tipo_Zona = @Id_Tipo_Zona, Id_Pais = @Id_Pais, Id_Idioma = @Id_Idioma WHERE Id_Zona = @Id_Zona";
                    await connection.ExecuteAsync(sql, model);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar la zona. Detalles: " + ex.Message);
                }
            }

            await CargarListasAsync();
            return View(model);
        }

        private async Task CargarListasAsync()
        {
            using var connection = new SqlConnection(_connectionString);

            var tiposZona = await connection.QueryAsync<dynamic>("SELECT id_tipo_zona FROM tipo_zona");
            ViewBag.TiposZona = tiposZona.Select(t => new SelectListItem
            {
                Value = t.id_tipo_zona.ToString(),
                Text = t.id_tipo_zona.ToString()
            }).ToList();

            var paises = await connection.QueryAsync<dynamic>("SELECT id_pais, nombre, id_idioma FROM pais");
            ViewBag.Paises = paises.Select(p => new SelectListItem
            {
                Value = p.id_pais.ToString(),
                Text = $"{p.nombre} ({p.id_idioma})"
            }).ToList();

            var idiomas = await connection.QueryAsync<dynamic>("SELECT id_idioma, nombre FROM idioma");
            ViewBag.Idiomas = idiomas.Select(i => new SelectListItem
            {
                Value = i.id_idioma.ToString(),
                Text = i.nombre.ToString()
            }).ToList();
        }
    }
}
