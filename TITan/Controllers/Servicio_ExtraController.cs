using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using Dapper;
using TITan.Models;
using System.IO;
using X.PagedList.Extensions;

namespace TITan.Controllers
{
    public class Servicio_ExtraController : Controller
    {
        private readonly IConfiguration _config;

        public Servicio_ExtraController(IConfiguration configuration)
        {
            _config = configuration;
        }

        public async Task<IActionResult> Index(string busqueda, int? page)
        {
           using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var query = @"
        SELECT 
            nombre AS Nombre, 
            COUNT(*) AS Cantidad
        FROM servicio_extra
        GROUP BY nombre
        ORDER BY Cantidad DESC";

            var lista = (await connection.QueryAsync<ServicioExtraAgrupadoViewModel>(query)).ToList();

            // Filtrar por nombre si hay búsqueda
            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                lista = lista
                    .Where(x => x.Nombre.Contains(busqueda, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Ruta de imágenes
            var rutaImagenes = @$"{_config.GetValue<string>("rutaImagen")}\excursion";
            var caracteresInvalidos = Path.GetInvalidFileNameChars();

            foreach (var item in lista)
            {
                var nombreLimpio = new string(item.Nombre
                    .Where(c => !caracteresInvalidos.Contains(c))
                    .ToArray())
                    .Replace(" ", "");

                var rutaArchivo = Path.Combine(rutaImagenes, $"{nombreLimpio}.jpg");
                item.TieneImagen = System.IO.File.Exists(rutaArchivo);
            }

            int pageNumber = page ?? 1;
            int pageSize = 10;
            var pagedList = lista.ToPagedList(pageNumber, pageSize);

            ViewBag.Busqueda = busqueda;
            return View(pagedList);
        }


        [HttpPost]
        public async Task<IActionResult> SubirImagen(IFormFile imagen, string nombre)
        {
            if (imagen == null || imagen.Length == 0 || string.IsNullOrWhiteSpace(nombre))
            {
                return BadRequest("Imagen o nombre no válido.");
            }

            // Eliminar caracteres inválidos y espacios
            var caracteresInvalidos = Path.GetInvalidFileNameChars();
            var nombreLimpio = new string(nombre
                .Where(c => !caracteresInvalidos.Contains(c))
                .ToArray())
                .Replace(" ", "");

            var rutaCarpeta = @$"{_config.GetValue<string>("rutaImagen")}\excursion";
            var nombreArchivo = $"{nombreLimpio}.jpg";
            var rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);

            try
            {
                if (!Directory.Exists(rutaCarpeta))
                    Directory.CreateDirectory(rutaCarpeta);

                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await imagen.CopyToAsync(stream);
                }

                return Ok($"Imagen guardada como {nombreArchivo}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al guardar imagen: {ex.Message}");
            }
        }


    }

}



