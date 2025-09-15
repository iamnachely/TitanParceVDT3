using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using TITan.Models;
using X.PagedList;
using X.PagedList.Extensions;

namespace TITan.Controllers
{
    public class Inicio2Controller : Controller
    {
        private readonly IConfiguration _config;

        public Inicio2Controller(IConfiguration config)
        {
            _config = config;
        }

        public async Task<IActionResult> Index(
     int? page,
     int? idServicio,
     string? idIdioma,
     string? tipoServicio,
     int? campanya,
     string? origen,
     string? destino,
     string? contenedor)
        {
            ViewBag.IdServicio = idServicio;
            ViewBag.IdIdioma = idIdioma;
            ViewBag.TipoServicio = tipoServicio;
            ViewBag.Campanya = campanya;
            ViewBag.Origen = origen;
            ViewBag.Destino = destino;
            ViewBag.Contenedor = contenedor;

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var query = @"SELECT
    i.id_servicio AS Id_Servicio,
    i.id_idioma AS Id_Idioma,
    i.tipo_servicio AS Tipo_Servicio,
    i.id_campanya AS Id_Campanya,
    c.nombre AS Nombre_Campanya, -- <== NUEVO
    i.id_moneda AS Id_Moneda,
    i.id_pais_origen AS Id_Pais_Origen,
    i.origen AS Origen,
    i.id_paisDestino AS Id_PaisDestino,
    i.id_destino AS Id_Destino,
    i.caratulaDestino AS CaratulaDestino,
    i.descripcion AS Descripcion,
    i.latitud AS Latitud,
    i.longitud AS Longitud,
    i.precioWeb AS PrecioWeb,
    i.id_contenedor AS Id_Contenedor,
    i.contenedor AS Contenedor,
    i.posicion_contenedor AS Posicion_Contenedor,
    i.posicion_destino AS Posicion_Destino
FROM inicio i
LEFT JOIN campanya c ON i.id_campanya = c.id_campanya AND i.id_idioma = c.id_idioma
ORDER BY i.id_servicio DESC
";

            var datos = (await connection.QueryAsync<Inicio2ViewModel>(query)).ToList();

            // Aplicar filtros manualmente
            if (idServicio.HasValue)
                datos = datos.Where(x => x.Id_Servicio == idServicio.Value).ToList();

            if (!string.IsNullOrWhiteSpace(idIdioma))
                datos = datos.Where(x => x.Id_Idioma.Contains(idIdioma, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrWhiteSpace(tipoServicio))
                datos = datos.Where(x => x.Tipo_Servicio?.Contains(tipoServicio, StringComparison.OrdinalIgnoreCase) == true).ToList();

            if (campanya.HasValue)
                datos = datos.Where(x => x.Id_Campanya == campanya.Value).ToList();

            if (!string.IsNullOrWhiteSpace(origen))
                datos = datos.Where(x => x.Origen?.Contains(origen, StringComparison.OrdinalIgnoreCase) == true).ToList();

            if (!string.IsNullOrWhiteSpace(destino))
                datos = datos.Where(x => x.Id_Destino?.Contains(destino, StringComparison.OrdinalIgnoreCase) == true).ToList();

            if (!string.IsNullOrWhiteSpace(contenedor))
                datos = datos.Where(x => x.Contenedor?.Contains(contenedor, StringComparison.OrdinalIgnoreCase) == true).ToList();

            int pageSize = 10;
            int pageNumber = page ?? 1;
            return View(datos.ToPagedList(pageNumber, pageSize));
        }




        [HttpGet]
        public async Task<IActionResult> GetById(int id, string idioma)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var query = @"SELECT
            id_servicio AS Id_Servicio,
            id_idioma AS Id_Idioma,
            tipo_servicio AS Tipo_Servicio,
            id_campanya AS Id_Campanya,
            id_moneda AS Id_Moneda,
            id_pais_origen AS Id_Pais_Origen,
            origen AS Origen,
            id_paisDestino AS Id_PaisDestino,
            id_destino AS Id_Destino,
            caratulaDestino AS CaratulaDestino,
            descripcion AS Descripcion,
            latitud AS Latitud,
            longitud AS Longitud,
            precioWeb AS PrecioWeb,
            id_contenedor AS Id_Contenedor,
            contenedor AS Contenedor,
            posicion_contenedor AS Posicion_Contenedor,
            posicion_destino AS Posicion_Destino
        FROM inicio
        WHERE id_servicio = @id AND id_idioma = @idioma";

            var resultado = await connection.QueryFirstOrDefaultAsync<Inicio2ViewModel>(query, new { id, idioma });

            if (resultado == null)
                return NotFound();

            return Json(resultado);
        }






        [HttpPost]
        public async Task<IActionResult> Editar(IFormCollection form)
        {
            try
            {
                var model = new Inicio2ViewModel
                {
                    Id_Servicio = int.Parse(form["Id_Servicio"]),
                    Id_Idioma = form["Id_Idioma"],
                    Tipo_Servicio = form["Tipo_Servicio"],
                    Id_Campanya = int.TryParse(form["Id_Campanya"], out var camp) ? camp : (int?)null,
                    Id_Moneda = form["Id_Moneda"],
                    Id_Pais_Origen = form["Id_Pais_Origen"],
                    Origen = form["Origen"],
                    Id_PaisDestino = form["Id_PaisDestino"],
                    Id_Destino = form["Id_Destino"],
                    CaratulaDestino = form["CaratulaDestino"],
                    Descripcion = form["Descripcion"],
                    Latitud = decimal.TryParse(form["Latitud"], out var lat) ? lat : (decimal?)null,
                    Longitud = decimal.TryParse(form["Longitud"], out var lng) ? lng : (decimal?)null,
                    PrecioWeb = decimal.TryParse(form["PrecioWeb"], out var pw) ? Math.Round(pw, 0, MidpointRounding.AwayFromZero) : (decimal?)null,

                    Id_Contenedor = int.TryParse(form["Id_Contenedor"], out var cont) ? cont : (int?)null,
                    Contenedor = form["Contenedor"],
                    Posicion_Contenedor = int.TryParse(form["Posicion_Contenedor"], out var pc) ? pc : (int?)null,
                    Posicion_Destino = int.TryParse(form["Posicion_Destino"], out var pd) ? pd : (int?)null
                };

                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                var query = @"UPDATE inicio SET
            tipo_servicio = @Tipo_Servicio,
            id_campanya = @Id_Campanya,
            id_moneda = @Id_Moneda,
            id_pais_origen = @Id_Pais_Origen,
            origen = @Origen,
            id_paisDestino = @Id_PaisDestino,
            id_destino = @Id_Destino,
            caratulaDestino = @CaratulaDestino,
            descripcion = @Descripcion,
            latitud = @Latitud,
            longitud = @Longitud,
            precioWeb = @PrecioWeb,
            id_contenedor = @Id_Contenedor,
            contenedor = @Contenedor,
            posicion_contenedor = @Posicion_Contenedor,
            posicion_destino = @Posicion_Destino
        WHERE id_servicio = @Id_Servicio AND id_idioma = @Id_Idioma";

                await connection.ExecuteAsync(query, model);

                TempData["AlertaTipo"] = "success";
                TempData["AlertaMensaje"] = "Los datos se han actualizado correctamente.";
                return Json(model); // ✅ Envía el objeto actualizado al frontend
            }
            catch (Exception ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "❌ Error al guardar los cambios.";
                return RedirectToAction("Index");
            }
        }






        [HttpPost]
        public async Task<IActionResult> Eliminar(int id, string idioma)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                var query = @"DELETE FROM inicio WHERE id_servicio = @Id_Servicio AND id_idioma = @Id_Idioma";

                await connection.ExecuteAsync(query, new { Id_Servicio = id, Id_Idioma = idioma });

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al eliminar el registro.");
            }
        }




















        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubirImagenDestino(string NombreImagen, IFormFile Imagen)
        {
            try
            {
                if (Imagen == null || Imagen.Length == 0 || string.IsNullOrWhiteSpace(NombreImagen))
                {
                    TempData["AlertaTipo"] = "error";
                    TempData["AlertaMensaje"] = "Debes ingresar un nombre válido y seleccionar una imagen.";
                    return RedirectToAction("Index");
                }

                 string rutaBase = @"C:\inetpub\wwwroot\photosVacacional\imagenes\destinos";
               // string rutaBase = @"C:\Users\nrodriguez\Desktop\Imagenes\Destinos";
                string rutaCompleta = Path.Combine(rutaBase, NombreImagen);

                using var stream = new FileStream(rutaCompleta, FileMode.Create);
                await Imagen.CopyToAsync(stream);

                TempData["AlertaTipo"] = "success";
                TempData["AlertaMensaje"] = "Imagen subida correctamente.";
            }
            catch (Exception ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = $"Error al subir imagen: {ex.Message}";
            }

            return RedirectToAction("Index");
        }





























    }
}
