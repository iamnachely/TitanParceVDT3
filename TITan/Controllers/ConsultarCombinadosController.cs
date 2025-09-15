using Common.Data.Entities;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.SqlClient;
using TITan.Helpers;
using TITan.Models;


namespace TITan.Controllers
{
    public class ConsultarCombinadosController : Controller
    {
        private readonly string _connectionString;
        private readonly IRepository<Idioma> _idiomaRepository;
        private readonly IRepository<Tipo_Servicio> _tipo_servicioRepository;
        private readonly IRepository<Proveedor> _proveedorRepository;
        private readonly IRepository<Alojamiento> _alojamientoRepository;
        private readonly IRepository<Alojamiento_Habitacion> _alojamiento_habitacionRepository;
        private readonly IRepository<Regimen> _regimenRepository;
        private readonly IRepository<Estacion> _estacionRepository;
        private readonly IRepository<Tasa> _tasaRepository;
        private readonly IUtilsHelpers _utilsHelpers;
        private readonly IRepository<Destino> _destinoRepository;
        private readonly IServicioHelpers _servicioHelpers;
        private readonly IRepository<Campanya> _campanyaRepository;
        private readonly IRepository<Servicio> _servicioRespository;
        private readonly IJolideyApiRepository _jolideyApiRepository;
        private readonly IRepository<Alojamiento_Integracion3> _alojamientoIntegracionRepository;
        private readonly IRepository<Alojamiento_Habitacion> _alojamientoHabitacionRepository;
        private readonly IRepository<Servicio_Habitacion> _servicioHabitacionRepository;
        private readonly IRepository<Pais> _paisRepository;
        private readonly IRepository<Moneda> _monedaRepository;

        public ConsultarCombinadosController(
            IRepository<Idioma> idiomaRepository,
            IRepository<Tipo_Servicio> tipo_servicioRepository,
            IRepository<Proveedor> proveedorRepository,
            IRepository<Alojamiento> alojamientoRepository,
            IRepository<Alojamiento_Habitacion> alojamiento_habitacionRepository,
            IRepository<Regimen> regimenRepository,
            IRepository<Estacion> estacionRepository,
            IRepository<Tasa> tasaRepository,
            IUtilsHelpers utilsHelpers,
            IRepository<Destino> destinoRepository,
            IServicioHelpers servicioHelpers,
            IRepository<Campanya> campanyaRepository,
            IRepository<Servicio> servicioRespository,
            IJolideyApiRepository jolideyApiRepository,
            IRepository<Alojamiento_Integracion3> alojamientoIntegracionRepository,
            IRepository<Alojamiento_Habitacion> alojamientoHabitacionRepository,
            IRepository<Servicio_Habitacion> servicioHabitacionRepository,
            IRepository<Pais> paisRepository,
            IRepository<Moneda> monedaRepository,
            IConfiguration configuration


            )
        {
            _idiomaRepository = idiomaRepository;
            _tipo_servicioRepository = tipo_servicioRepository;
            _proveedorRepository = proveedorRepository;
            _alojamientoRepository = alojamientoRepository;
            _alojamiento_habitacionRepository = alojamiento_habitacionRepository;
            _regimenRepository = regimenRepository;
            _estacionRepository = estacionRepository;
            _tasaRepository = tasaRepository;
            _utilsHelpers = utilsHelpers;
            _destinoRepository = destinoRepository;
            _servicioHelpers = servicioHelpers;
            _campanyaRepository = campanyaRepository;
            _servicioRespository = servicioRespository;
            _jolideyApiRepository = jolideyApiRepository;
            _alojamientoIntegracionRepository = alojamientoIntegracionRepository;
            _alojamientoHabitacionRepository = alojamientoHabitacionRepository;
            _servicioHabitacionRepository = servicioHabitacionRepository;
            _paisRepository = paisRepository;
            _monedaRepository = monedaRepository;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public async Task<IActionResult> Index()
        {
            var idiomas = await _idiomaRepository.GetAllAsync();
            var tipos_servicios = await _tipo_servicioRepository.GetAllAsync();
            var proveedores = await _proveedorRepository.GetAllAsync();
            var proveedoresList = proveedores.Where(p => p.Id_Tipo_Proveedor == "TOUR OPERADOR").ToList();
            var monedas = await _monedaRepository.GetAllAsync();


            // Filtrar alojamientos por idioma "ES"
            var alojamientos = await _alojamientoRepository.GetAllAsync();
            var alojamientosFiltrados = alojamientos.Where(a => a.Id_Idioma == "ES").ToList();

            // Filtrar régimen por idioma "ES"
            var regimen = await _regimenRepository.GetAllAsync();
            var regimenFiltrados = regimen.Where(r => r.Id_Idioma == "ES").ToList();

            // Filtrar destinos por idioma "ES"
            var destinos = await _destinoRepository.BuscarAsync("id_idioma ='ES'");
            //var destinosFiltrados = destinos.Where(d => d.Id_Idioma == "ES").ToList();

            // Filtrar campañas por idioma "ES"
            var campanyas = await _campanyaRepository.GetAllAsync();
            var campanyasFiltradas = campanyas.Where(c => c.Id_Idioma == "ES").ToList();

            // Obtener solo un destino por grupo (manteniendo el filtro de idioma "ES")
            var origenesFiltrados = destinos
                .GroupBy(d => d.Id_Destino)
                .Select(g => g.First())
                .ToList();

            var model = new ConsultarCombinadosViewModel
            {
                //Idiomas = new SelectList(idiomas, "Id_Idioma", "Nombre"),
                //Tipos_Servicios = new SelectList(tipos_servicios, "Id_Tipo_Servicio", "Id_Tipo_Servicio"),
                //Proveedores = new SelectList(proveedores, "Id_Proveedor", "Nombre"),
                //Alojamientos = new SelectList(alojamientosFiltrados, "Id_Alojamiento", "Nombre"),
                //Regimenes = new SelectList(regimenFiltrados, "Id_Regimen", "Descripcion"),
                //Origenes = new SelectList(origenesFiltrados, "Id_Destino", "Id_Destino"),
                //CampanyasList = new SelectList(campanyasFiltradas, "Id_Campanya", "Nombre")
                ////CampanyasList = new SelectList(campanyaslist, "Id_Campanya", "Nombre")
                ///

                Idiomas = idiomas.Select(i => new SelectListItem
                {
                    Value = i.Id_Idioma.ToString(),
                    Text = i.Nombre
                }).ToList(),

                Provedores = proveedoresList.Select(i => new SelectListItem
                {
                    Value = i.Id_Proveedor.ToString(),
                    Text = i.Nombre
                }).ToList(),


                Destinos = destinos.Select(i => new SelectListItem
                {
                    Value = i.Id_Destino.ToString(),
                    Text = i.Id_Destino
                }).ToList(),

                Alojamientos = alojamientosFiltrados.Select(i => new SelectListItem
                {
                    Value = i.Id_Alojamiento.ToString(),
                    Text = i.Nombre
                }).ToList(),

                Monedas = monedas.Select(i => new SelectListItem
                {
                    Value = i.Id_Moneda.ToString(),
                    Text = i.Nombre
                }).ToList(),
                Regimenes = regimenFiltrados.Select(i => new SelectListItem
                {
                    Value = i.Id_Regimen.ToString(),
                    Text = i.Descripcion
                }).ToList(),
                Campanas = campanyasFiltradas.Select(i => new SelectListItem
                {
                    Value = i.Id_Campanya.ToString(),
                    Text = i.Nombre
                }).ToList(),

            };
            return View(model);
        }



        [HttpGet]
        public async Task<JsonResult> GetHabitacionesPorAlojamiento(int idAlojamiento)
        {
            using (var connection = new SqlConnection(_connectionString)) // 🔹 Definir la conexión aquí
            {
                await connection.OpenAsync();
                var query = @"
            SELECT id_habitacion, nombre 
            FROM ViajeVDT.dbo.alojamiento_habitacion 
            WHERE id_alojamiento = @idAlojamiento 
            AND id_idioma = 'ES'"; // 🔹 Filtra por idioma ES

                var habitaciones = await connection.QueryAsync<Alojamiento_HabitacionViewModel>(query, new { idAlojamiento });

                var habitacionesSelectList = habitaciones.Select(h => new SelectListItem
                {
                    Value = h.Id_Habitacion.ToString(),
                    Text = h.Nombre
                }).ToList();

                return Json(habitacionesSelectList);
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerAerolineas()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"
        SELECT DISTINCT 
            id_proveedor AS IdProveedor, 
            nombre 
        FROM ViajeVDT.dbo.proveedor
        WHERE id_tipo_proveedor = 'AEROLINEA'";  // Filtra solo aerolíneas

                var aerolineas = await connection.QueryAsync(query);

                return Json(aerolineas);
            }
        }
        public IActionResult DuplicarCombinados()
        {
            return PartialView("DuplicarCombinados");
        }
        public IActionResult ModificarCombinados()
        {
            return PartialView("ModificarCombinados");
        }

        public IActionResult EliminarCombinados()
        {
            return PartialView("EliminarCombinados");
        }

    }
}
