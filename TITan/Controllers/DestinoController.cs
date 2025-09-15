using System.Data.SqlClient;
using System.Text;
using Common.Data.Entities;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using TITan.Helpers;
using TITan.Models;
using X.PagedList.Extensions;
using System.Data.SqlClient;
using Common.Data.Entities;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TITan.Helpers;
using TITan.Models;
using X.PagedList.Extensions;


namespace TITan.Controllers
{
    [Authorize]
    public class DestinoController : Controller
    {
        private readonly IRepository<Destino> _repository;
        private readonly IRepository<Pais> _repositoryPais;
        private readonly IRepository<Idioma> _idiomaRepository;
        private readonly string _connectionString;
        private readonly IConfiguration _configuration;
        private readonly IRepository<Pais> _paisRepository;


        public DestinoController(IRepository<Destino> repository, IRepository<Pais> repositoryPais, IRepository<Idioma> idiomaRepository, IConfiguration configuration, IRepository<Pais> paisRepository)
        {
            _repository = repository;
            _repositoryPais = repositoryPais;
            _idiomaRepository = idiomaRepository;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _configuration = configuration;
            _paisRepository = paisRepository;
        }

        public async Task<IActionResult> Index(int? page, string? idDestino, string? idPais, int? id)
        {
            var destinos = await _repository.InnerJoinAsync<Destino, Pais, DestinoViewModel>(
                "destino",
                "pais",
                "destino.id_pais = pais.id_pais AND destino.id_idioma = pais.id_idioma",
                (destino, pais) => new DestinoViewModel
                {
                    Id_Destino = destino.Id_Destino,
                    Id_Idioma = destino.Id_Idioma,
                    Id_Pais = destino.Id_Pais,
                    NombrePais = pais.Nombre,
                    Id = destino.Id,
                    Latitud = destino.Latitud,
                    Longitud = destino.Longitud
                },
                "id_pais"
            );

            // Guardar en ViewBag para mantener los valores en el formulario
            ViewBag.IdDestino = idDestino;
            ViewBag.IdPais = idPais;
            ViewBag.Id = id;

            // Aplicar filtros dinámicos
            bool hayFiltro = false;

            if (!string.IsNullOrEmpty(idDestino))
            {
                destinos = destinos.Where(x => x.Id_Destino.ToLower().Contains(idDestino.ToLower())).ToList();
                hayFiltro = true;
            }

            if (!string.IsNullOrEmpty(idPais))
            {
                destinos = destinos.Where(x => x.NombrePais.ToLower().Contains(idPais.ToLower())).ToList();
                hayFiltro = true;
            }

            if (id.HasValue)
            {
                destinos = destinos.Where(x => x.Id == id.Value).ToList();
                hayFiltro = true;
            }

            // Si hay filtro, mostrar todo en una sola página
            int pageSize = hayFiltro ? int.MaxValue : 10;
            var pagedList = destinos.ToPagedList(page ?? 1, pageSize);
            return View(pagedList);
        }



        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var paieses = await _repositoryPais.GetAllAsync();

            ViewBag.pais = new SelectList(paieses.Where(e => e.Id_Idioma == "ES"), "Id_Pais", "Nombre");


            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(List<DestinoViewModel> model)
        {
            if (model.Count > 0)
            {
                try
                {


                    model.ForEach(async e =>
                    {
                        await _repository.AgregarAsync(new Destino
                        {
                            Caratula = e.Caratula,
                            Id_Destino = e.Id_Destino,
                            Id_Idioma = e.Id_Idioma,
                            Id_Pais = e.Id_Pais
                        });
                    });
                }
                catch (Exception ex)
                {

                    throw;
                }

            }

            return View(model);
        }


        //[HttpGet]
        //public async Task<IActionResult> Edictar(string id_destino, string id_dioma)
        //{
        //    var paieses = await _repositoryPais.GetAllAsync();

        //    ViewBag.pais = new SelectList(paieses.Where(e => e.Id_Idioma == "ES"), "Id_Pais", "Nombre");

        //    var destino = await _repository.ObtenerPorIdAsync(id_destino, "id_destino");


        //    return View(destino);
        //}
        //[HttpPost]
        //public async Task<IActionResult> Edictar(Destino model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            await _repository.ActualizarAsync(model, "id_destino");
        //        }
        //        catch (Exception)
        //        {

        //            throw;
        //        }
        //    }

        //    return RedirectToAction(nameof(Index));
        //}

        [HttpGet]
        public async Task<IActionResult> Edictar(string id_destino, string id_idioma)
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

            var query = "SELECT * FROM destino WHERE id_destino = @id_destino AND id_idioma = @id_idioma";
            var destino = await connection.QueryFirstOrDefaultAsync<Destino>(query, new { id_destino, id_idioma });

            if (destino == null)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Destino no encontrado.";
                return RedirectToAction("Index");
            }

            var idiomas = await _idiomaRepository.GetAllAsync();
            var paises = (await _paisRepository.GetAllAsync())
                .Where(p => p.Id_Idioma == "ES")
                .ToList();

            var model = new DestinoViewModel
            {
                Id = destino.Id,
                Id_Destino = destino.Id_Destino,
                Id_Idioma = destino.Id_Idioma,
                Id_Pais = destino.Id_Pais,
                Caratula = destino.Caratula,
                Latitud = destino.Latitud,
                Longitud = destino.Longitud,
                Informacion = destino.Informacion,
                Idiomas = new SelectList(idiomas, "Id_Idioma", "Nombre"),
                Paises = new SelectList(paises, "Id_Pais", "Nombre", destino.Id_Pais)
            };

            return View("Edictar", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edictar(DestinoViewModel model, List<IFormFile>? Imagen)
        {
            if (!ModelState.IsValid)
            {
                model.Idiomas = new SelectList(await _idiomaRepository.GetAllAsync(), "Id_Idioma", "Nombre");
                model.Paises = new SelectList((await _paisRepository.GetAllAsync()).Where(p => p.Id_Idioma == "ES"), "Id_Pais", "Nombre", model.Id_Pais);
                return View(model);
            }

            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

            // Si no tiene ID, se genera uno nuevo automáticamente
            if (!model.Id.HasValue || model.Id == 0)
            {
                model.Id = await connection.ExecuteScalarAsync<int>("SELECT ISNULL(MAX(id), 0) + 1 FROM destino");
            }

            var updateSql = @"
        UPDATE destino SET 
            id = @Id,
            id_pais = @Id_Pais,
            informacion = @Informacion,
            latitud = @Latitud,
            longitud = @Longitud
        WHERE id_destino = @Id_Destino AND id_idioma = @Id_Idioma";

            await connection.ExecuteAsync(updateSql, model);

            // Subida de imagen
            if (Imagen != null && Imagen.Any())
            {
                var ruta = Path.Combine(@"C:\Users\Nachely\Desktop\Destino", model.Id_Destino);
                if (!Directory.Exists(ruta))
                    Directory.CreateDirectory(ruta);

                int contador = 1;
                foreach (var archivo in Imagen)
                {
                    if (archivo.Length > 0)
                    {
                        var rutaImagen = Path.Combine(ruta, $"{contador}{Path.GetExtension(archivo.FileName)}");
                        using var stream = new FileStream(rutaImagen, FileMode.Create);
                        await archivo.CopyToAsync(stream);
                        contador++;
                    }
                }
            }

            TempData["AlertaTipo"] = "success";
            TempData["AlertaMensaje"] = "Destino actualizado correctamente.";
            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> ObtenerNuevoId()
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            var nuevoId = await connection.ExecuteScalarAsync<int>("SELECT ISNULL(MAX(id), 0) + 1 FROM destino");
            return Json(nuevoId);
        }



























        [HttpGet]
        public async Task<IActionResult> CreateManual()
        {
            var idiomas = await _idiomaRepository.GetAllAsync();
            var paises = (await _paisRepository.GetAllAsync())
                            .Where(p => p.Id_Idioma == "ES")
                            .ToList();

            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            var nuevoId = await connection.ExecuteScalarAsync<int>("SELECT ISNULL(MAX(id), 0) + 1 FROM destino");

            var model = new DestinoViewModel
            {
                Id = nuevoId,
                Idiomas = new SelectList(idiomas, "Id_Idioma", "Nombre"),
                Paises = new SelectList(paises, "Id_Pais", "Nombre")
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateManual(DestinoViewModel model, List<IFormFile>? Imagen)
        {
            if (!ModelState.IsValid)
            {
                model.Idiomas = new SelectList(await _idiomaRepository.GetAllAsync(), "Id_Idioma", "Nombre");
                model.Paises = new SelectList(
                    (await _paisRepository.GetAllAsync()).Where(p => p.Id_Idioma == "ES").ToList(),
                    "Id_Pais", "Nombre"
                );
                return View(model);
            }

            try
            {
                var idiomas = new[] { "ES", "EX", "PT", "FR", "IT", "RO", "US" };

                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();

                int ultimoId = await connection.ExecuteScalarAsync<int>("SELECT ISNULL(MAX(id), 0) FROM destino");

                if (model.Id == null || model.Id <= ultimoId)
                    model.Id = ultimoId + 1;

                string rutaCarpeta = $@"C:\Users\Nachely\Desktop\Destino\{model.Id_Destino}";
                string nombreArchivo = "1.jpg";

                var sql = @"
INSERT INTO destino 
(id, id_destino, id_idioma, id_pais, caratula, informacion, latitud, longitud)
VALUES 
(@Id, @Id_Destino, @Id_Idioma, @Id_Pais, @Caratula, @Informacion, @Latitud, @Longitud)";

                foreach (var idioma in idiomas)
                {
                    await connection.ExecuteAsync(sql, new
                    {
                        Id = model.Id,
                        Id_Destino = model.Id_Destino,
                        Id_Idioma = idioma,
                        Id_Pais = model.Id_Pais,
                        Caratula = (string?)null,
                        Informacion = ObtenerInformacionPorIdioma(model, idioma),
                        Latitud = model.Latitud,
                        Longitud = model.Longitud
                    });
                }

                // Subida de imagen
                if (Imagen != null && Imagen.Any())
                {
                    if (!Directory.Exists(rutaCarpeta))
                        Directory.CreateDirectory(rutaCarpeta);

                    int contador = 1;
                    foreach (var archivo in Imagen)
                    {
                        if (archivo.Length > 0)
                        {
                            var rutaImagen = Path.Combine(rutaCarpeta, $"{contador}{Path.GetExtension(archivo.FileName)}");
                            using var stream = new FileStream(rutaImagen, FileMode.Create);
                            await archivo.CopyToAsync(stream);
                            contador++;
                        }
                    }
                }

                TempData["AlertaTipo"] = "success";
                TempData["AlertaMensaje"] = "Destino creado correctamente en los 7 idiomas.";

                // Preparar nuevo modelo limpio con nuevo ID
                int nuevoId = await connection.ExecuteScalarAsync<int>("SELECT ISNULL(MAX(id), 0) + 1 FROM destino");

                var nuevoModel = new DestinoViewModel
                {
                    Id = nuevoId,
                    Idiomas = new SelectList(await _idiomaRepository.GetAllAsync(), "Id_Idioma", "Nombre"),
                    Paises = new SelectList(
                        (await _paisRepository.GetAllAsync()).Where(p => p.Id_Idioma == "ES").ToList(),
                        "Id_Pais", "Nombre"
                    )
                };

                ModelState.Clear();
                return View(nuevoModel);
            }
            catch (SqlException ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = $"Error SQL: {ex.Message}";
            }
            catch (Exception ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = $"Error inesperado: {ex.Message}";
            }

            model.Idiomas = new SelectList(await _idiomaRepository.GetAllAsync(), "Id_Idioma", "Nombre");
            model.Paises = new SelectList(
                (await _paisRepository.GetAllAsync()).Where(p => p.Id_Idioma == "ES").ToList(),
                "Id_Pais", "Nombre"
            );
            return View(model);
        }





        private string? ObtenerInformacionPorIdioma(DestinoViewModel model, string idioma)
        {
            return idioma switch
            {
                "ES" => model.Informacion,
                "EX" => model.InformacionEX,
                "FR" => model.InformacionFR,
                "US" => model.InformacionUS,
                "PT" => model.InformacionPT,
                "IT" => model.InformacionIT,
                "RO" => model.InformacionRO,
                _ => null
            };
        }











        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(string id_destino, string id_idioma)
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

            var sql = "DELETE FROM destino WHERE id_destino = @id_destino AND id_idioma = @id_idioma";
            var filasAfectadas = await connection.ExecuteAsync(sql, new { id_destino, id_idioma });

            if (filasAfectadas > 0)
            {
                TempData["AlertaTipo"] = "success";
                TempData["AlertaMensaje"] = "Destino eliminado correctamente.";
            }
            else
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "No se encontró el destino o ya fue eliminado.";
            }

            return RedirectToAction("Index");
        }








        // GET: Destino/CreateOrUpdate
        [HttpGet]
        public async Task<IActionResult> CreateOrUpdate(string? idDestino = null)
        {
            var idiomasTotales = await _idiomaRepository.GetAllAsync(); // ES, EX, PT, FR, IT, RO, US
            var paisesES = (await _paisRepository.GetAllAsync())
                                .Where(p => p.Id_Idioma == "ES").ToList();

            IEnumerable<string> idiomasCreados = Enumerable.Empty<string>();
            if (!string.IsNullOrWhiteSpace(idDestino))
            {
                idiomasCreados = (await _repository.GetAllAsync())
                    .Where(d => d.Id_Destino == idDestino)
                    .Select(d => d.Id_Idioma);
            }

            var idiomasFaltantes = idiomasTotales
                                    .Where(i => !idiomasCreados.Contains(i.Id_Idioma))
                                    .ToList();

            using var cnn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            var nuevoId = await cnn.ExecuteScalarAsync<int>("SELECT ISNULL(MAX(id),0)+1 FROM destino");

            var vm = new DestinoViewModel
            {
                Id_Destino = idDestino,
                Id = nuevoId,
                Idiomas = new SelectList(idiomasFaltantes, "Id_Idioma", "Nombre"),
                Paises = new SelectList(paisesES, "Id_Pais", "Nombre")
            };

            return View("CreateOrUpdate", vm);
        }










        // POST: Destino/CreateOrUpdate
        // POST: Destino/CreateOrUpdate (para un solo idioma)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrUpdate(DestinoViewModel model, List<IFormFile>? Imagen)
        {
            if (!ModelState.IsValid || model.IdiomasSeleccionados == null || !model.IdiomasSeleccionados.Any())
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "❌ Debe completar los campos obligatorios y seleccionar al menos un idioma.";
                await RellenarSelects(model);
                return View(model);
            }

            try
            {
                using var cnn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                await cnn.OpenAsync();

                var idExistente = await cnn.ExecuteScalarAsync<int?>(
                    "SELECT TOP 1 id FROM destino WHERE id_destino = @dest", new { dest = model.Id_Destino });

                int nextId = idExistente ?? model.Id ?? await cnn.ExecuteScalarAsync<int>(
                    "SELECT ISNULL(MAX(id),0)+1 FROM destino");

                const string sql = @"
INSERT INTO destino
(id, id_destino, id_idioma, id_pais, caratula, informacion, latitud, longitud)
VALUES
(@Id, @Id_Destino, @Id_Idioma, @Id_Pais, @Caratula, @Informacion, @Latitud, @Longitud);";

                foreach (var idioma in model.IdiomasSeleccionados)
                {
                    // Validar si ya existe
                    var yaExiste = await cnn.ExecuteScalarAsync<int>(
                        "SELECT COUNT(*) FROM destino WHERE id_destino = @dest AND id_idioma = @idioma",
                        new { dest = model.Id_Destino, idioma });

                    if (yaExiste > 0)
                        continue;

                    await cnn.ExecuteAsync(sql, new
                    {
                        Id = nextId,
                        Id_Destino = model.Id_Destino!.Trim(),
                        Id_Idioma = idioma,
                        Id_Pais = model.Id_Pais,
                        Caratula = (string?)null,
                        Informacion = ObtenerInformacionPorIdioma(model, idioma),
                        Latitud = model.Latitud,
                        Longitud = model.Longitud
                    });
                }

                // Subir imagen
                if (Imagen != null && Imagen.Any())
                {
                    string rutaCarpeta = $@"C:\Users\Nachely\Desktop\Destino\{model.Id_Destino}";
                    if (!Directory.Exists(rutaCarpeta))
                        Directory.CreateDirectory(rutaCarpeta);

                    int contador = 1;
                    foreach (var archivo in Imagen)
                    {
                        if (archivo.Length > 0)
                        {
                            var rutaImagen = Path.Combine(rutaCarpeta, $"{contador}{Path.GetExtension(archivo.FileName)}");
                            using var stream = new FileStream(rutaImagen, FileMode.Create);
                            await archivo.CopyToAsync(stream);
                            contador++;
                        }
                    }
                }

                TempData["AlertaTipo"] = "success";
                TempData["AlertaMensaje"] = "Destino guardado correctamente en los idiomas seleccionados.";
                return RedirectToAction(nameof(CreateOrUpdate));

            }
            catch (Exception ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = $"❌ Error: {ex.Message}";
                await RellenarSelects(model);
                return View(model);
            }
        }













        // Helper para recargar selects si falla la validación
        // Helper para recargar selects
        private async Task RellenarSelects(DestinoViewModel model)
        {
            var idiomasTotales = await _idiomaRepository.GetAllAsync();
            var paisesES = (await _paisRepository.GetAllAsync())
                            .Where(p => p.Id_Idioma == "ES").ToList();

            model.Idiomas = new SelectList(idiomasTotales, "Id_Idioma", "Nombre");
            model.Paises = new SelectList(paisesES, "Id_Pais", "Nombre");
        }











        [HttpGet]
        public async Task<JsonResult> BuscarIdDestino(string term)
        {
            var data = await _repository.GetAllAsync();
            var results = data
                .Where(x => x.Id_Destino.ToLower().Contains(term.ToLower()))
                .Select(x => new { value = x.Id_Destino, text = x.Id_Destino })
                .Distinct()
                .Take(10)
                .ToList();

            return Json(results);
        }




        [HttpGet]
        public async Task<JsonResult> BuscarIdPais(string term)
        {
            var data = await _paisRepository.GetAllAsync();
            var results = data
                .Where(x => x.Nombre.ToLower().Contains(term.ToLower()))
                .Select(x => new { value = x.Nombre, text = x.Nombre })
                .Distinct()
                .Take(10)
                .ToList();

            return Json(results);
        }





        [HttpGet]
        public async Task<JsonResult> BuscarIdDestinoInt(string term)
        {
            var data = await _repository.GetAllAsync();
            var results = data
                .Where(x => x.Id.ToString().Contains(term))
                .Select(x => new { value = x.Id.ToString(), text = x.Id.ToString() })
                .Distinct()
                .Take(10)
                .ToList();

            return Json(results);
        }










    }
}
