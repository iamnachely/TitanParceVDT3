using Common.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data.SqlClient;
using TITan.Helpers;
using TITan.Models;
using X.PagedList.Extensions;

namespace TITan.Controllers
{
    [Authorize]
    public class AlojamientoViajeController : Controller
    {
        //Comentarios
        private readonly IRepository<AlojamientoViaje> _alojamientoviajeRepository;
        private readonly IRepository<Tipo_Alojamiento> _tipo_alojamientoRepository;
        private readonly IRepository<Destino> _destinoRepository;
        private readonly IRepository<Idioma> _idiomaRepository;
        private readonly IRepository<Pais> _paisRepository;
        public AlojamientoViajeController(
             IRepository<AlojamientoViaje> alojamientoviajeRepository,
             IRepository<Tipo_Alojamiento> tipo_alojamientoRepository,
             IRepository<Destino> destinoRepository,
             IRepository<Idioma> idiomaRepository,
             IRepository<Pais> paisRepository
             )
        {
            _alojamientoviajeRepository = alojamientoviajeRepository;
            _tipo_alojamientoRepository = tipo_alojamientoRepository;
            _destinoRepository = destinoRepository;
            _idiomaRepository = idiomaRepository;
            _paisRepository = paisRepository;
        }
        public async Task<IActionResult> Index(int? page, string? search)
        {
            try
            {
                var alojamientoviaje = await _alojamientoviajeRepository.GetAllAsync();
                var alojamientoviajeViewModel = alojamientoviaje.Select(r => new AlojamientoViajeViewModel
                {
                    CodigoAlojamiento = r.CodigoAlojamiento,
                    NombreTipoAlojamiento = r.NombreTipoAlojamiento,
                    NombreDestino = r.NombreDestino,
                    CodigoIdioma = r.CodigoIdioma,
                    CodigoPais = r.CodigoPais,
                    Nombre = r.Nombre,
                    Referencia1 = r.Referencia1,
                    Caratula = r.Caratula,
                    Descripcion = r.Descripcion,
                    Referencia2 = r.Referencia2,
                    Grupo = r.Grupo,
                    Categoria = r.Categoria,
                }).ToList();
                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();
                    bool isNumeric = int.TryParse(search, out int codigoAlojamiento);
                    alojamientoviajeViewModel = alojamientoviajeViewModel
                        .Where(r => r.Nombre.ToLower().Contains (search)
                                 || r.CodigoIdioma.ToLower().Contains(search) 
                                 || r.NombreTipoAlojamiento.ToLower().Contains(search) 
                                 || (isNumeric && r.CodigoAlojamiento == codigoAlojamiento)) 
                        .ToList();
                    ViewBag.search = search;
                }
                var pageNumber = page ?? 1;
                var pagedList = alojamientoviajeViewModel.ToPagedList(pageNumber, 5);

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
            var model = new AlojamientoViajeViewModel
            {
                Tipos_Alojamiento = new SelectList(await _tipo_alojamientoRepository.GetAllAsync(), "Id_Tipo_Alojamiento", "Descripcion"),
                Destinos = new SelectList(await _destinoRepository.GetAllAsync(), "Id_Destino", "Id_Destino"),
                Idiomas = new SelectList(await _idiomaRepository.GetAllAsync(), "Id_Idioma", "Nombre"),
                Paises = new SelectList(await _paisRepository.GetAllAsync(), "Id_Pais", "Nombre")
            };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AlojamientoViajeViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var alojamientoExistente = await _alojamientoviajeRepository.ObtenerPorIdAsync(model.CodigoAlojamiento, "CodigoAlojamiento");
                    if (alojamientoExistente != null)
                    {
                        ModelState.AddModelError(string.Empty, "El Codigo de alojamiento ya existe. Por favor, elija un Id diferente.");
                        return View(model);
                    }
                    int ultimoIdAlojamiento = (await _alojamientoviajeRepository.GetAllAsync()).Max(a => a.CodigoAlojamiento) + 1;
                    var nuevo_Alojamiento = new AlojamientoViaje
                    {
                        CodigoAlojamiento = model.CodigoAlojamiento,  
                        NombreTipoAlojamiento = model.NombreTipoAlojamiento,
                        NombreDestino = model.NombreDestino,
                        CodigoIdioma = model.CodigoIdioma,
                        CodigoPais = model.CodigoPais,
                        Nombre = model.Nombre,
                        Referencia1 = model.Referencia1,
                        Caratula = model.Caratula,
                        Descripcion = model.Descripcion,
                        Referencia2 = model.Referencia2,
                        Grupo = model.Grupo,
                        Categoria = model.Categoria,
                    };
                    await _alojamientoviajeRepository.AgregarAsync(nuevo_Alojamiento);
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
                        ModelState.AddModelError(string.Empty, "Ocurrió un error al crear el alojamiento. Por favor, inténtelo de nuevo.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Ocurrió un error inesperado: {ex.Message}");
                }
            }
            model.Tipos_Alojamiento = new SelectList(await _tipo_alojamientoRepository.GetAllAsync(), "Id_Tipo_Alojamiento", "Descripcion");
            model.Destinos = new SelectList(await _destinoRepository.GetAllAsync(), "Id_Destino", "Id_Destino");
            model.Idiomas = new SelectList(await _idiomaRepository.GetAllAsync(), "Id_Idioma", "Nombre");
            model.Paises = new SelectList(await _paisRepository.GetAllAsync(), "Id_Pais", "Nombre");
            return View(model);
        }        
    }
}

