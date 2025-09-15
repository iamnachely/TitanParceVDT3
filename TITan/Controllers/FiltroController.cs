using Common.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TITan.Helpers;
using TITan.Models;
using X.PagedList.Extensions;

namespace TITan.Controllers
{
    [Authorize]
    public class FiltroController : Controller
    {
        private readonly IRepository<Filtro> _repository;
        public FiltroController(IRepository<Filtro> repository)
        {
            _repository = repository;
        }
        public async Task<IActionResult> Index(int? page, string? search)
        {
            try
            {
                var filtros = await _repository.GetAllAsync();
                var filtrosViewModel = filtros.Select(f => new FiltroViewModel
                {
                    Id_Idioma = f.Id_Idioma,
                    Nombre_Filtro = f.Nombre_Filtro,
                    Tipo = f.Tipo
                }).ToList();
                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();
                    filtrosViewModel = filtrosViewModel
                        .Where(f => f.Nombre_Filtro.ToLower().Contains(search)
                                 || f.Id_Idioma.ToLower().Contains(search)
                                 || f.Tipo.ToLower().Contains(search))
                        .ToList();
                    ViewBag.search = search;
                }
                var pageNumber = page ?? 1;
                var pagedList = filtrosViewModel.ToPagedList(pageNumber, 10);
                return View(pagedList);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View(new FiltroViewModel());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FiltroViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var nuevoFiltro = new Filtro
                    {
                        Id_Idioma = model.Id_Idioma,
                        Nombre_Filtro = model.Nombre_Filtro,
                        Tipo = model.Tipo
                    };
                    await _repository.AgregarAsync(nuevoFiltro);
                    return RedirectToAction(nameof(Index));  
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, "Parámetros incorrectos, por favor intente de nuevo con otros valores adecuados.");
                }
            }
            return View(model);
        }



        [HttpGet]
        public async Task<IActionResult> EditarFiltro(string id_idioma, string nombre_filtro)
        {
            if (string.IsNullOrEmpty(id_idioma) || string.IsNullOrEmpty(nombre_filtro))
            {
                return NotFound();
            }

            var filtros = await _repository.GetAllAsync();
            var filtro = filtros.SingleOrDefault(f => f.Id_Idioma == id_idioma && f.Nombre_Filtro == nombre_filtro);
            if (filtro == null)
            {
                return NotFound();
            }
            var model = new FiltroViewModel
            {
                Id_Idioma = filtro.Id_Idioma,
                Nombre_Filtro = filtro.Nombre_Filtro,
                Tipo = filtro.Tipo,
                Nombre_Filtro_Original = filtro.Nombre_Filtro // ✅ Llenamos aquí el original
            };


            return View("Edictar", model);  // ✅ Correcto: Edictar
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarFiltro(FiltroViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Por favor, revisa los campos obligatorios.";
                return View("Edictar", model);
            }

            try
            {
                var filtros = await _repository.GetAllAsync();

                // ✅ Si Nombre_Filtro_Original llega vacío, usamos Nombre_Filtro
                var filtroBuscado = filtros.SingleOrDefault(f =>
                    f.Id_Idioma == model.Id_Idioma &&
                    (f.Nombre_Filtro == model.Nombre_Filtro_Original || f.Nombre_Filtro == model.Nombre_Filtro)
                );

                if (filtroBuscado == null)
                {
                    TempData["AlertaTipo"] = "error";
                    TempData["AlertaMensaje"] = "El filtro no existe.";
                    return RedirectToAction(nameof(Index));
                }

                // Actualizamos campos editables
                filtroBuscado.Nombre_Filtro = model.Nombre_Filtro;
                filtroBuscado.Tipo = model.Tipo;

                await _repository.ActualizarAsync(filtroBuscado, filtroBuscado.Id_Idioma);

                TempData["AlertaTipo"] = "success";
                TempData["AlertaMensaje"] = "¡Filtro actualizado exitosamente!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Error inesperado: " + ex.Message;
                return View("Edictar", model);
            }
        }


















    }
}
