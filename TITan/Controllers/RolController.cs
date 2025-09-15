using System.Data.SqlClient;
using Common.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TITan.Helpers;
using TITan.Models;
using X.PagedList.Extensions;
using Dapper;


namespace TITan.Controllers
{
    [Authorize]
    public class RolController : Controller
    {
        private readonly IRepository<Rol> _repository;
        private readonly string _connectionString;

        public RolController(IRepository<Rol> repository, IConfiguration config)
        {
            _repository = repository;
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        // Buscar
        public async Task<IActionResult> Index(int? page, string? search)
        {
            try
            {
                var roles = await _repository.GetAllAsync();

                var rolesViewModel = roles.Select(r => new RolViewModel
                {
                    codigoRol = r.codigoRol
                }).ToList();

                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();
                    rolesViewModel = rolesViewModel
                        .Where(r => r.codigoRol.ToLower().Contains(search))
                        .ToList();
                    ViewBag.search = search;
                }

                var pageNumber = page ?? 1;
                var pagedList = rolesViewModel.ToPagedList(pageNumber, 10);

                return View(pagedList);
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                throw;
            }
        }

        // GET: Rol/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new RolViewModel());
        }

        // POST: Rol/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RolViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var nuevoRol = new Rol
                    {
                        codigoRol = model.codigoRol
                    };

                    await _repository.AgregarAsync(nuevoRol);

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, "Parámetros incorrectos, por favor intente de nuevo con otros valores adecuados.");
                }
            }

            return View(model);
        }

        // GET: Rol/Editar
        [HttpGet]
        public async Task<IActionResult> EditarRol(string codigoRol)
        {
            if (string.IsNullOrEmpty(codigoRol))
            {
                return NotFound();
            }

            var roles = await _repository.GetAllAsync();
            var rol = roles.SingleOrDefault(r => r.codigoRol == codigoRol);

            if (rol == null)
            {
                return NotFound();
            }

            var model = new RolViewModel
            {
                codigoRol = rol.codigoRol
            };

            return View("Editar", model);
        }

        // POST: Rol/Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarRol(RolViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Aquí puedes validar otros campos si los agregas en el futuro
                    using var connection = new SqlConnection(_connectionString);
                    var sql = @"SELECT COUNT(*) FROM rol WHERE codigoRol = @CodigoRol";
                    int exists = await connection.ExecuteScalarAsync<int>(sql, new { CodigoRol = model.codigoRol });

                    if (exists == 0)
                    {
                        TempData["Error"] = "El rol no existe.";
                        return RedirectToAction(nameof(Index));
                    }

                    // Si agregas columnas adicionales al modelo, actualízalas aquí
                    // var updateSql = "UPDATE rol SET nombre = @Nombre WHERE codigoRol = @CodigoRol";
                    // await connection.ExecuteAsync(updateSql, new { model.Nombre, model.codigoRol });

                    TempData["Success"] = "Rol actualizado correctamente (sin cambios visibles).";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error al actualizar el rol: {ex.Message}";
                }
            }

            return View(model);
        }








        [HttpGet]
        public async Task<IActionResult> EliminarRol(string codigoRol)
        {
            if (string.IsNullOrEmpty(codigoRol))
            {
                TempData["Error"] = "Código de rol inválido.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                using var connection = new SqlConnection(_connectionString);
                var sql = "DELETE FROM rol WHERE codigoRol = @CodigoRol";

                int result = await connection.ExecuteAsync(sql, new { CodigoRol = codigoRol });

                if (result > 0)
                    TempData["Success"] = "Rol eliminado correctamente.";
                else
                    TempData["Error"] = "No se encontró el rol para eliminar.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al eliminar el rol: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }




    }
}
