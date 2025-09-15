using Common.Data.Entities;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using TITan.Models;
using X.PagedList;
using X.PagedList.Extensions;

namespace TITan.Controllers
{
    public class Servicio_DescripcionController : Controller
    {
        private readonly IConfiguration _config;

        public Servicio_DescripcionController(IConfiguration configuration)
        {
            _config = configuration;
        }

        public async Task<IActionResult> Index(string busqueda, int? page)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var query = @"
    SELECT 
        codigo AS Codigo,
        id_idioma AS Id_Idioma,
        nota AS Nota,
        incluye AS Incluye,
        no_incluye AS No_Incluye,
        itinerario AS Itinerario,
        imagen AS Imagen,
        oferta_especial AS Oferta_Especial
    FROM Servicio_Descripcion
    ORDER BY codigo, id_idioma";


            var lista = (await connection.QueryAsync<Servicio_DescripcionViewModel>(query)).ToList();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                lista = lista
                    .Where(x => x.Codigo.Contains(busqueda, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            int pageNumber = page ?? 1;
            int pageSize = 10;
            var pagedList = lista.ToPagedList(pageNumber, pageSize);

            ViewBag.Busqueda = busqueda;
            return View(pagedList);
        }


        public IActionResult CreateManual()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var idiomas = await connection.QueryAsync<Idioma>("SELECT id_idioma, nombre FROM idioma WHERE activo = 1");

            var codigos = await connection.QueryAsync<string>(
                "SELECT DISTINCT codigo FROM servicio WHERE codigo IS NOT NULL ORDER BY codigo");

            var model = new Servicio_DescripcionViewModel
            {
                Idiomas = new SelectList(idiomas, "id_idioma", "nombre"),
                Codigos = new SelectList(codigos, "id_servicio", "nombre"),
            };

            return View(model);
        }



        [HttpPost]
        public async Task<IActionResult> CreateMultiple(IFormCollection form, IFormFile ArchivoImagen)
        {
            var codigo = form["Codigo"].ToString().Trim();
            var nombreImagen = form["NombreImagen"].ToString().Trim(); // Puede estar vacío

            // Validar solo el código
            if (string.IsNullOrEmpty(codigo))
            {
                TempData["Error"] = "El código es obligatorio.";
                return RedirectToAction("Index");
            }

            // Si se adjunta imagen y se indica nombre, guardar
            if (!string.IsNullOrEmpty(nombreImagen) && ArchivoImagen != null && ArchivoImagen.Length > 0)
            {
                var carpetaDestino = @"C:\inetpub\wwwroot\photosVacacional\imagenes\slider\ES";
                var rutaCompleta = Path.Combine(carpetaDestino, nombreImagen);

                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await ArchivoImagen.CopyToAsync(stream);
                }
            }

            var idiomas = new[] { "ES", "EX", "FR", "US", "IT", "PT", "RO" };
            var registros = new List<Servicio_DescripcionViewModel>();

            foreach (var lang in idiomas)
            {
                var model = new Servicio_DescripcionViewModel
                {
                    Codigo = codigo,
                    Id_Idioma = lang,
                    Nota = form[$"Idiomas[{lang}].Nota"],
                    Incluye = form[$"Idiomas[{lang}].Incluye"],
                    No_Incluye = form[$"Idiomas[{lang}].No_Incluye"],
                    Itinerario = form[$"Idiomas[{lang}].Itinerario"],
                    Imagen = string.IsNullOrEmpty(nombreImagen) ? null : nombreImagen,
                    Oferta_Especial = form[$"Idiomas[{lang}].Oferta_Especial"]
                };

                registros.Add(model);
            }

            var sql = @"
    INSERT INTO Servicio_Descripcion
    (codigo, id_idioma, nota, incluye, no_incluye, itinerario, imagen, oferta_especial)
    VALUES
    (@Codigo, @Id_Idioma, @Nota, @Incluye, @No_Incluye, @Itinerario, @Imagen, @Oferta_Especial)";

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            foreach (var registro in registros)
            {
                await connection.ExecuteAsync(sql, registro);
            }

            TempData["Success"] = "Las descripciones se guardaron correctamente.";
            return RedirectToAction("Index");
        }








        // Función reutilizable para obtener los idiomas
        private async Task<SelectList> ObtenerIdiomasAsync()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var idiomas = await connection.QueryAsync<Idioma>("SELECT id_idioma, nombre FROM idioma WHERE activo = 1");
            return new SelectList(idiomas, "id_idioma", "nombre");
        }








        [HttpGet]
        public async Task<IActionResult> Editar(string codigo, string id_idioma)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var sql = @"SELECT * FROM Servicio_Descripcion 
                WHERE codigo = @codigo AND id_idioma = @id_idioma";

            var model = await connection.QueryFirstOrDefaultAsync<Servicio_DescripcionViewModel>(sql, new { codigo, id_idioma });

            if (model == null)
                return NotFound();

            var idiomas = await connection.QueryAsync<Idioma>("SELECT id_idioma, nombre FROM idioma WHERE activo = 1");
            model.Idiomas = new SelectList(idiomas, "id_idioma", "nombre");

            return View("Editar", model);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Servicio_DescripcionViewModel model, IFormFile ArchivoImagen)
        {
            if (!ModelState.IsValid)
            {
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                var idiomas = await conn.QueryAsync<Idioma>("SELECT id_idioma, nombre FROM idioma WHERE activo = 1");
                model.Idiomas = new SelectList(idiomas, "id_idioma", "nombre");
                return View("Editar", model);
            }

            if (ArchivoImagen != null && ArchivoImagen.Length > 0)
            {
                var carpetaDestino = @"C:\inetpub\wwwroot\photosVacacional\imagenes\slider\ES";
                var ruta = Path.Combine(carpetaDestino, model.Imagen ?? ArchivoImagen.FileName);
                using var stream = new FileStream(ruta, FileMode.Create);
                await ArchivoImagen.CopyToAsync(stream);
            }

            var sql = @"
        UPDATE Servicio_Descripcion
        SET nota = @Nota,
            incluye = @Incluye,
            no_incluye = @No_Incluye,
            itinerario = @Itinerario,
            imagen = @Imagen,
            oferta_especial = @Oferta_Especial
        WHERE codigo = @Codigo AND id_idioma = @Id_Idioma";

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.ExecuteAsync(sql, model);

            TempData["Success"] = "La descripción se actualizó correctamente.";
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> EditarMultiple(IFormCollection form, IFormFile ArchivoImagen)

        {
            var codigo = form["Codigo"].ToString().Trim();
            var nombreImagen = form["NombreImagen"].ToString().Trim();

            if (string.IsNullOrEmpty(codigo) || string.IsNullOrEmpty(nombreImagen))
                return BadRequest("Código o nombre de imagen vacío.");

            // Subir imagen si se adjuntó una nueva
            if (ArchivoImagen != null && ArchivoImagen.Length > 0)
            {
                var carpetaDestino = @"C:\inetpub\wwwroot\photosVacacional\imagenes\slider\ES";
                var ruta = Path.Combine(carpetaDestino, nombreImagen);
                using var stream = new FileStream(ruta, FileMode.Create);
                await ArchivoImagen.CopyToAsync(stream);
            }

            var idiomas = new[] { "ES", "EX", "FR", "US", "IT", "PT", "RO" };
            var registros = new List<Servicio_DescripcionViewModel>();

            foreach (var lang in idiomas)
            {
                var model = new Servicio_DescripcionViewModel
                {
                    Codigo = codigo,
                    Id_Idioma = lang,
                    Nota = form[$"Descripciones[{lang}].Nota"],
                    Incluye = form[$"Descripciones[{lang}].Incluye"],
                    No_Incluye = form[$"Descripciones[{lang}].No_Incluye"],
                    Itinerario = form[$"Descripciones[{lang}].Itinerario"],
                    Oferta_Especial = form[$"Descripciones[{lang}].Oferta_Especial"],
                    Imagen = string.IsNullOrEmpty(nombreImagen) ? null : nombreImagen,
                };

                registros.Add(model);
            }

            var sql = @"
        UPDATE Servicio_Descripcion SET 
            nota = @Nota,
            incluye = @Incluye,
            no_incluye = @No_Incluye,
            itinerario = @Itinerario,
            imagen = @Imagen,
            oferta_especial = @Oferta_Especial
        WHERE codigo = @Codigo AND id_idioma = @Id_Idioma";

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            foreach (var registro in registros)
            {
                await connection.ExecuteAsync(sql, registro);
            }

            return Ok();
        }








        [HttpGet]
        public async Task<IActionResult> GetByCodigo(string codigo)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var sql = @"SELECT * FROM Servicio_Descripcion WHERE codigo = @codigo";
            var datos = await connection.QueryAsync(sql, new { codigo });

            var resultado = datos
                .GroupBy(d => (string)d.id_idioma)
                .ToDictionary(
                    g => g.Key,
                    g => new {
                        nota = g.FirstOrDefault()?.nota,
                        incluye = g.FirstOrDefault()?.incluye,
                        no_incluye = g.FirstOrDefault()?.no_incluye,
                        itinerario = g.FirstOrDefault()?.itinerario,
                        imagen = g.FirstOrDefault()?.imagen,
                        oferta_especial = g.FirstOrDefault()?.oferta_especial
                    }
                );

            return Json(resultado);
        }











        [HttpPost]
        public async Task<IActionResult> EliminarPorCodigo(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                return BadRequest("Código inválido.");

            var sql = "DELETE FROM Servicio_Descripcion WHERE codigo = @codigo";

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.ExecuteAsync(sql, new { codigo });

            return Ok();
        }





    }
}
