using Common.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using TITan.Helpers;
using TITan.Models;
using TITan.Repositories;
using X.PagedList.Extensions;

namespace TITan.Controllers
{
    public class Servicio_HabitacionController : Controller
    {
        private readonly IRepository<Servicio_Habitacion> _servicio_habitacionRepository;
        private readonly IRepository<Alojamiento> _alojamientoRepository;
        private readonly IRepository<Idioma> _idiomaRepository;
        private readonly IRepository<Alojamiento_Habitacion> _alojamientoHabitacionRepository;
        private readonly IRepository<Servicio_Detalle> _servicio_detalleRepository;
        public Servicio_HabitacionController(
            IRepository<Servicio_Habitacion> servicio_habitacionRepository,
            IRepository<Alojamiento> alojamientoRepository,
            IRepository<Idioma> idiomaRepository,
            IRepository<Alojamiento_Habitacion> alojamientoHabitacionRepository,
            IRepository<Servicio_Detalle> servicio_detalleRepository)
        {
            _servicio_habitacionRepository = servicio_habitacionRepository;
            _alojamientoRepository = alojamientoRepository;
            _idiomaRepository = idiomaRepository;
            _alojamientoHabitacionRepository = alojamientoHabitacionRepository;
            _servicio_detalleRepository = servicio_detalleRepository;
        }
        public async Task<IActionResult> Index(int? page)
        {
            var servicioHabitaciones = await _servicio_habitacionRepository.GetAllAsync();
            var servicioHabitacionViewModels = servicioHabitaciones.Select(s => new Servicio_HabitacionViewModel
            {
                Id_Servicio = s.Id_Servicio,
                Secuencia = s.Secuencia,
                Id_Alojamiento = s.Id_Alojamiento,
                Id_Idioma = s.Id_Idioma,
                Id_Habitacion = s.Id_Habitacion,
                Precio = s.Precio
            }).ToList();
            int pageSize = 5;
            int pageNumber = page ?? 1;
            var pagedList = servicioHabitacionViewModels.ToPagedList(pageNumber, pageSize);
            return View(pagedList);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var alojamientosUnicos = (await _alojamientoRepository.GetAllAsync())
                                        .GroupBy(a => a.Id_Alojamiento)
                                        .Select(g => g.First());
            var servicios = await _servicio_detalleRepository.GetAllAsync();
            var model = new Servicio_HabitacionViewModel
            {
                Servicios = new SelectList(servicios, "Id_Servicio", "Id_Servicio"),
                Alojamientos = new SelectList(alojamientosUnicos, "Id_Alojamiento", "Nombre"),
                Idiomas = new SelectList(await _idiomaRepository.GetAllAsync(), "Id_Idioma", "Nombre"),
                Habitaciones = new SelectList(Enumerable.Empty<SelectListItem>(), "Id_Habitacion", "Nombre")
            };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Servicio_HabitacionViewModel model)
        {
            if (ModelState.IsValid)
            {
                var nuevaServicioHabitacion = new Servicio_Habitacion
                {
                    Id_Servicio = model.Id_Servicio,
                    Secuencia = model.Secuencia,
                    Id_Alojamiento = model.Id_Alojamiento,
                    Id_Idioma = model.Id_Idioma,
                    Id_Habitacion = model.Id_Habitacion,
                    Precio = model.Precio
                };

                await _servicio_habitacionRepository.AgregarAsync(nuevaServicioHabitacion);
                return RedirectToAction(nameof(Index));
            }
            var alojamientosUnicos = (await _alojamientoRepository.GetAllAsync())
                                        .GroupBy(a => a.Id_Alojamiento)
                                        .Select(g => g.First());
            var servicios = await _servicio_detalleRepository.GetAllAsync();
            model.Servicios = new SelectList(servicios, "Id_Servicio", "Id_Servicio");
            model.Alojamientos = new SelectList(alojamientosUnicos, "Id_Alojamiento", "Nombre");
            model.Idiomas = new SelectList(await _idiomaRepository.GetAllAsync(), "Id_Idioma", "Nombre");
            model.Habitaciones = new SelectList(await _alojamientoHabitacionRepository.GetAllAsync(), "Id_Habitacion", "Nombre");
            return View(model);
        }
        [HttpGet]
        public async Task<JsonResult> GetHabitaciones(int idAlojamiento, string idIdioma)
        {
            var habitaciones = await _alojamientoHabitacionRepository.GetAllAsync();
            var habitacionesFiltradas = habitaciones
                .Where(h => h.Id_Alojamiento == idAlojamiento && h.Id_Idioma == idIdioma)
                .Select(h => new { value = h.Id_Habitacion, text = h.Nombre })
                .ToList();
            return Json(habitacionesFiltradas);
        }
        [HttpGet]
        public async Task<JsonResult> GetPrecioByHabitacion(int idHabitacion)
        {
            var habitacion = await _alojamientoHabitacionRepository.ObtenerPorIdAsync(idHabitacion, "Id_Habitacion");
            if (habitacion != null)
            {
                return Json(habitacion.Precio);
            }
            return Json(0); 
        }
        [HttpGet]
        public async Task<JsonResult> GetServicioDetalles(int id_Servicio)
        {
            var servicio_Detalle = await _servicio_detalleRepository.ObtenerPorIdAsync(id_Servicio, "Id_Servicio");
            if (servicio_Detalle != null)
            {
                return Json(new
                {
                    secuencia = servicio_Detalle.Secuencia,
                    idAlojamiento = servicio_Detalle.Id_Alojamiento,
                    idIdioma = servicio_Detalle.Id_Idioma
                });
            }
            return Json(null);
        }
    }
}
