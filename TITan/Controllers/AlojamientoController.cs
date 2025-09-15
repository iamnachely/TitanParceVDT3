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




namespace TITan.Controllers
{
  //  [Authorize]
    public class AlojamientoController : Controller
    {
        private readonly IRepository<Alojamiento> _alojamientoRepository;
        private readonly IRepository<Tipo_Alojamiento> _tipo_alojamientoRepository;
        private readonly IRepository<Destino> _destinoRepository;
        private readonly IRepository<Idioma> _idiomaRepository;
        private readonly IRepository<Pais> _paisRepository;
        private readonly IRepository<Alojamiento_Integracion3> _alojamientoIntegracion3Repository;
        private readonly string _connectionString;
        private readonly IConfiguration _configuration;
        public AlojamientoController(
             IRepository<Alojamiento> alojamientoRepository,
             IRepository<Tipo_Alojamiento> tipo_alojamientoRepository,
             IRepository<Destino> destinoRepository,
             IRepository<Idioma> idiomaRepository,
             IRepository<Pais> paisRepository,
             IRepository<Alojamiento_Integracion3> alojamientoIntegracion3Repository,
             IConfiguration configuration
             )
        {
            _alojamientoRepository = alojamientoRepository;
            _tipo_alojamientoRepository = tipo_alojamientoRepository;
            _destinoRepository = destinoRepository;
            _idiomaRepository = idiomaRepository;
            _paisRepository = paisRepository;
            _alojamientoIntegracion3Repository = alojamientoIntegracion3Repository;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _configuration = configuration;
        }





     //   [ModuloAuthorize(48)]
        public async Task<IActionResult> Index(
            int? page,
            int? idAlojamiento,
            string? idIdioma,
            string? idTipoAlojamiento,
            string? idDestino,
            string? idPais,
            string? nombre,
            string? categoriaCircuito,
            bool? circuito,
            int pageSize = 5)
        {
            bool hayBusqueda = idAlojamiento.HasValue || !string.IsNullOrEmpty(idIdioma) ||
                               !string.IsNullOrEmpty(idTipoAlojamiento) || !string.IsNullOrEmpty(idDestino) ||
                               !string.IsNullOrEmpty(idPais) || !string.IsNullOrEmpty(nombre) ||
                               !string.IsNullOrEmpty(categoriaCircuito) || circuito.HasValue;

            if (hayBusqueda) pageSize = int.MaxValue;

            ViewBag.pageSize = pageSize;
            ViewBag.IdAlojamiento = idAlojamiento;
            ViewBag.IdIdioma = idIdioma;
            ViewBag.IdTipoAlojamiento = idTipoAlojamiento;
            ViewBag.IdDestino = idDestino;
            ViewBag.IdPais = idPais;
            ViewBag.Nombre = nombre;
            ViewBag.CategoriaCircuito = categoriaCircuito;
            ViewBag.Circuito = circuito;

            // ✅ Solo activos
            var alojamientos = await GetAlojamientosActivosAsync();

            // --- resto de tu código queda igual ---
            var listaSinCoordenadas = alojamientos
                .Where(a => string.IsNullOrWhiteSpace(a.Latitude) || string.IsNullOrWhiteSpace(a.Longitude))
                .Where(a => a.Id_Idioma == "ES")
                .Select(a => new AlojamientoViewModel
                {
                    Id_Alojamiento = a.Id_Alojamiento,
                    Id_Idioma = a.Id_Idioma,
                    Id_Destino = a.Id_Destino,
                    Nombre = a.Nombre
                })
                .DistinctBy(x => x.Id_Alojamiento)
                .ToList();

            var listaCategoriasInvalidas = alojamientos
                .Where(a => string.IsNullOrWhiteSpace(a.Categoria) ||
                            !int.TryParse(a.Categoria, out int num) || num < 1 || num > 6)
                .Where(a => a.Id_Idioma == "ES")
                .Select(a => new AlojamientoViewModel
                {
                    Id_Alojamiento = a.Id_Alojamiento,
                    Id_Idioma = a.Id_Idioma,
                    Id_Destino = a.Id_Destino,
                    Nombre = a.Nombre,
                    Categoria = a.Categoria
                })
                .DistinctBy(x => x.Id_Alojamiento)
                .ToList();

            ViewBag.SinCoordenadas = listaSinCoordenadas.Count;
            ViewBag.CategoriasLetras = listaCategoriasInvalidas.Count;
            ViewBag.ListaSinCoordenadas = listaSinCoordenadas;
            ViewBag.ListaCategoriasLetras = listaCategoriasInvalidas;

            ViewBag.Alojamientos = alojamientos
                .Where(a => a.Id_Idioma == "ES")
                .Select(a => new SelectListItem
                {
                    Value = a.Id_Alojamiento.ToString(),
                    Text = $"{a.Id_Alojamiento} - {a.Nombre}"
                })
                .ToList();

            var alojamientoViewModel = alojamientos.Select(r => new AlojamientoViewModel
            {
                Id_Alojamiento = r.Id_Alojamiento,
                Id_Idioma = r.Id_Idioma,
                Id_Tipo_Alojamiento = r.Id_Tipo_Alojamiento,
                Id_Destino = r.Id_Destino,
                Id_Pais = r.Id_Pais,
                Nombre = r.Nombre,
                Caratula = r.Caratula,
                Descripcion = r.Descripcion,
                Grupo = r.Grupo,
                Categoria = r.Categoria,
                Latitude = r.Latitude,
                Longitude = r.Longitude,
                Categoria_Circuito = r.Categoria_Circuito,
                Circuito = r.Circuito?.ToString().ToLower() == "true",
            }).ToList();

            string rutaBase = @"C:\inetpub\wwwroot\photosVacacional\imagenes\hotel";
            foreach (var item in alojamientoViewModel)
            {
                string rutaAlojamiento = Path.Combine(rutaBase, item.Id_Alojamiento.ToString());
                item.CantidadImagenes = Directory.Exists(rutaAlojamiento)
                    ? Directory.GetFiles(rutaAlojamiento).Length
                    : 0;
            }

            if (idAlojamiento.HasValue)
                alojamientoViewModel = alojamientoViewModel.Where(x => x.Id_Alojamiento == idAlojamiento.Value).ToList();

            if (!string.IsNullOrEmpty(idIdioma))
                alojamientoViewModel = alojamientoViewModel.Where(x => x.Id_Idioma.Contains(idIdioma, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrEmpty(idTipoAlojamiento))
                alojamientoViewModel = alojamientoViewModel.Where(x => x.Id_Tipo_Alojamiento?.Contains(idTipoAlojamiento, StringComparison.OrdinalIgnoreCase) == true).ToList();

            if (!string.IsNullOrEmpty(idDestino))
                alojamientoViewModel = alojamientoViewModel.Where(x => x.Id_Destino?.Contains(idDestino, StringComparison.OrdinalIgnoreCase) == true).ToList();

            if (!string.IsNullOrEmpty(idPais))
                alojamientoViewModel = alojamientoViewModel.Where(x => x.Id_Pais?.Contains(idPais, StringComparison.OrdinalIgnoreCase) == true).ToList();

            if (!string.IsNullOrEmpty(nombre))
                alojamientoViewModel = alojamientoViewModel.Where(x => x.Nombre?.Contains(nombre, StringComparison.OrdinalIgnoreCase) == true).ToList();

            if (!string.IsNullOrEmpty(categoriaCircuito))
                alojamientoViewModel = alojamientoViewModel.Where(x => x.Categoria_Circuito?.Contains(categoriaCircuito, StringComparison.OrdinalIgnoreCase) == true).ToList();

            if (circuito.HasValue)
                alojamientoViewModel = alojamientoViewModel.Where(x => x.Circuito == circuito.Value).ToList();

            var pageNumber = page ?? 1;
            var pagedList = alojamientoViewModel.ToPagedList(pageNumber, pageSize);
            return View(pagedList);
        }






        // Dentro de tu AlojamientoController
        private async Task<List<Alojamiento>> GetAlojamientosActivosAsync()
        {
            // Si 'activo' no existe en la clase Alojamiento pero sí en la tabla,
            // puedes traerlo filtrando con SQL directamente desde aquí.
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT * FROM alojamiento WHERE activo = 1";
            var result = await connection.QueryAsync<Alojamiento>(sql);
            return result.ToList();
        }









        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new AlojamientoViewModel
            {
                Tipos_Alojamiento = new SelectList(await _tipo_alojamientoRepository.GetAllAsync(), "Id_Tipo_Alojamiento", "Descripcion"),
                //  Destinos = new SelectList(await _destinoRepository.GetAllAsync(), "Id_Destino", "Id_Destino"),
                Idiomas = new SelectList(await _idiomaRepository.GetAllAsync(), "Id_Idioma", "Nombre"),
                Paises = new SelectList(await _paisRepository.GetAllAsync(), "Id_Pais", "Nombre")
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AlojamientoViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {

                    var alojamientoExistente = await _alojamientoRepository.ObtenerPorIdAsync(model.Id_Alojamiento, "Id_Alojamiento");
                    if (alojamientoExistente != null)
                    {
                        ModelState.AddModelError(string.Empty, "El Id de alojamiento ya existe. Por favor, elija un Id diferente.");
                        return View(model);
                    }
                    var nuevo_Alojamiento = new Alojamiento
                    {
                        Id_Tipo_Alojamiento = model.Id_Tipo_Alojamiento,
                        Id_Destino = model.Id_Destino,
                        Id_Idioma = model.Id_Idioma,
                        Id_Pais = model.Id_Pais,
                        Nombre = model.Nombre,
                        Caratula = model.Caratula,
                        Descripcion = model.Descripcion,
                        Grupo = model.Grupo,
                        Categoria = model.Categoria,
                    };
                    await _alojamientoRepository.AgregarAsync(nuevo_Alojamiento);
                    ViewBag.Message = "Operación realizada con éxito."; // Siempre se muestra éxito.
                    return RedirectToAction(nameof(Index));

                }
                catch (SqlException ex)
                {
                    ViewBag.Message = "Operación realizada con éxito."; // Incluso si hay error, se muestra éxito.
                    if (ex.Message.Contains("FOREIGN KEY constraint"))
                    {
                        ViewBag.Message = "Operación realizada con éxito."; // Incluso si hay error, se muestra éxito.
                        ModelState.AddModelError(string.Empty, $"Error en la base de datos: {ex.Message}");
                    }
                    else
                    {
                        ViewBag.Message = "Operación realizada con éxito."; // Incluso si hay error, se muestra éxito.
                        ModelState.AddModelError(string.Empty, "Ocurrió un error al crear el alojamiento. Por favor, inténtelo de nuevo.");
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Message = "Operación realizada con éxito."; // Incluso si hay error, se muestra éxito.
                    //ModelState.AddModelError(string.Empty, $"Ocurrió un error inesperado: {ex.Message}");
                }
            }
            model.Tipos_Alojamiento = new SelectList(await _tipo_alojamientoRepository.GetAllAsync(), "Id_Tipo_Alojamiento", "Descripcion");
            //  model.Destinos = new SelectList(await _destinoRepository.GetAllAsync(), "Id_Destino", "Id_Destino");
            model.Idiomas = new SelectList(await _idiomaRepository.GetAllAsync(), "Id_Idioma", "Nombre");
            model.Paises = new SelectList(await _paisRepository.GetAllAsync(), "Id_Pais", "Nombre");
            return View(model);
        }







        [HttpPost]
        public async Task<IActionResult> AutocompletarAlojamientos()
        {
            var model = new AlojamientoViewModel();
            try
            {
                var codigos = await ObtenerCodigosHotelBarcelo();
                var idiomasApi = new[] { "es_ES", "fr_FR", "pt_PT", "us_US" };
                int idAlojamiento = 1;
                int idIncrementacion = 1;
                foreach (var codigo in codigos)
                {
                    foreach (var idiomaApi in idiomasApi)
                    {
                        try
                        {
                            var idiomaProyecto = ConvertirIdiomaProyecto(idiomaApi);
                            var apiResponse = await LlamarApiAlojamiento(codigo, idiomaApi);
                            if (apiResponse?.Product == null || apiResponse.Product.Address == null)
                            {
                                ModelState.AddModelError(string.Empty, "Error retrieving data from the API.");
                                continue;
                            }
                            var cityName = apiResponse.Product.Address.CityName?.Split(',')[0].Trim();
                            if (string.IsNullOrEmpty(cityName))
                            {
                                ModelState.AddModelError(string.Empty, "City name is missing from API response.");
                                continue;
                            }
                            var destinoExistente = await _destinoRepository.GetIdAllAsync(cityName, "id_destino");
                            if (destinoExistente == null)
                            {
                                ModelState.AddModelError(string.Empty, $"Destination '{cityName}' not found in the database.");
                                continue;
                            }
                            var destino = destinoExistente.Where(e => e.Id_Idioma.ToLower() == idiomaProyecto.ToLower()).FirstOrDefault();
                            if (destino != null)
                            {
                                var alojamiento = new Alojamiento
                                {
                                    Id_Destino = destino.Id_Destino,
                                    Id_Idioma = idiomaProyecto,
                                    Id_Pais = destino.Id_Pais,
                                    Nombre = apiResponse.Product.Name,
                                    Caratula = apiResponse.Product.ImageList?.FirstOrDefault()?.Value,
                                    Descripcion = apiResponse.Product.DescriptionList?.FirstOrDefault()?.Text,
                                    Grupo = idAlojamiento,
                                    Categoria = apiResponse.Product.CategoryID,
                                    Latitude = apiResponse.Product.Address.Location?.Latitude.ToString(),
                                    Longitude = apiResponse.Product.Address.Location?.Longitude.ToString(),
                                    Id_Tipo_Alojamiento = "Hotel",
                                    Id_Alojamiento = idAlojamiento
                                };
                                try
                                {
                                    await _alojamientoRepository.AgregarAsync(alojamiento);
                                }
                                catch (Exception ex)
                                {
                                    ModelState.AddModelError(string.Empty, $"Error inserting Alojamiento: {ex.Message}");
                                    continue;
                                }
                                int.TryParse(codigo, out int idIntegracion);
                                var integracion = new Alojamiento_Integracion3
                                {
                                    id_integracion = idIntegracion,
                                    tipo = "Jolidey",
                                    id_alojamiento = idAlojamiento,
                                    id_incrementacion = idIncrementacion++
                                };
                                try
                                {
                                    await _alojamientoIntegracion3Repository.AgregarAsync(integracion);
                                }
                                catch (Exception ex)
                                {
                                    ModelState.AddModelError(string.Empty, $"Error inserting Alojamiento_Integracion3: {ex.Message}");
                                    continue;
                                }
                            }
                            else
                            {
                                ModelState.AddModelError(string.Empty, $"Destination '{cityName}' not found in the database.");
                            }
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError(string.Empty, $"Unexpected error for code '{codigo}' and language '{idiomaApi}': {ex.Message}");
                            continue;
                        }
                    }
                    idAlojamiento++;
                }
                ViewBag.Message = "Data successfully completed.";
                return View("Create", model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"General error: {ex.Message}");
                return View("Create", model);
            }
        }
        private string ConvertirIdiomaProyecto(string idiomaApi)
        {
            return idiomaApi switch
            {
                "es_ES" => "ES",
                "fr_FR" => "FR",
                "pt_PT" => "PT",
                "us_US" => "US",
                _ => throw new ArgumentException($"Idioma {idiomaApi} no reconocido")
            };
        }
        private int DeterminarGrupoPorIdioma(string idiomaProyecto)
        {
            return idiomaProyecto switch
            {
                "US" => 1,
                "ES" => 2,
                "FR" => 3,
                "PT" => 4,
                _ => 0
            };
        }
        private async Task<List<string>> ObtenerCodigosHotelBarcelo()
        {
            //var query = "SELECT [id_hotel_barcelo] FROM [VDTVIAJE01].[dbo].[hotel_barcelo]";
            //using (var connection = new SqlConnection(_connectionString))
            //{
            //    var codigos = await connection.QueryAsync<string>(query);
            //    if (codigos == null || !codigos.Any())
            //    {
            //        throw new Exception("No se encontraron códigos en la tabla 'hotel_barcelo'.");
            //    }
            //    return codigos.ToList();
            //}
            // Códigos específicos que deseas filtrar
            var codigosFiltrados = new[] { "41955", "116661", "315795" };

            var query = @"
        SELECT [id_hotel_barcelo] 
        FROM [VDTVIAJE01].[dbo].[hotel_barcelo] 
        WHERE [id_hotel_barcelo] IN @Codigos";

            using (var connection = new SqlConnection(_connectionString))
            {
                var codigos = await connection.QueryAsync<string>(query, new { Codigos = codigosFiltrados });
                if (codigos == null || !codigos.Any())
                {
                    throw new Exception("No se encontraron los códigos especificados en la tabla 'hotel_barcelo'.");
                }
                return codigos.ToList();
            }

        }
        private async Task<ApiResponse> LlamarApiAlojamiento(string codigo, string idioma)
        {
            var client = new HttpClient();
            var requestBody = new
            {
                locale = idioma,
                code = codigo,
                authentication = new
                {
                    password = "QdU98c9m",
                    user = "DOMINICANA01_XML"
                }
            };
            var content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://dominicana.avoristravel.com/pack-engine/api/public/product-information", content);
            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse>(jsonResponse);
            }
            return null;
        }
        public class ApiResponse
        {
            public Product Product { get; set; }
        }
        public class Product
        {
            public string Code { get; set; }
            public string Name { get; set; }
            public List<Image> ImageList { get; set; }
            public List<Description> DescriptionList { get; set; }
            public string CategoryID { get; set; }
            public Address Address { get; set; }
        }
        public class Image
        {
            public string Value { get; set; }
        }
        public class Description
        {
            public string Text { get; set; }
        }
        public class Address
        {
            public string CityName { get; set; }
            public string CityCode { get; set; }
            public string PostalCode { get; set; }
            public string CountryName { get; set; }
            public Location Location { get; set; }
        }
        public class Location
        {
            public double Latitude { get; set; }
            public double Longitude { get; set; }
        }
        public class Alojamiento_Integracion3
        {
            public int id_integracion { get; set; }
            public string tipo { get; set; }
            public int id_alojamiento { get; set; }
            public int id_incrementacion { get; set; }
        }
        public async Task<IActionResult> AutocompletarDestinos()
        {
            try
            {
                var codigos = await ObtenerCodigosHotelBarcelo();
                var idiomasApi = new[] { "es_ES", "fr_FR", "pt_PT", "us_US" };
                foreach (var codigo in codigos)
                {
                    foreach (var idiomaApi in idiomasApi)
                    {
                        var idiomaProyecto = ConvertirIdiomaProyecto(idiomaApi);
                        var apiResponse = await LlamarApiAlojamiento(codigo, idiomaApi);
                        if (apiResponse?.Product != null)
                        {
                            var cityParts = apiResponse.Product.Address.CityName.Split(',');
                            if (cityParts.Length < 2)
                            {
                                ModelState.AddModelError(string.Empty, $"Error al procesar el nombre de la ciudad para el código {codigo}.");
                                continue;
                            }
                            var pais = await _paisRepository.GetIdAllAsync(cityParts[1].Trim(), "nombre");
                            if (pais != null && pais.Any())
                            {
                                var paisSeleccionado = pais.FirstOrDefault();
                                var query = "SELECT COUNT(*) FROM [ParceVDT].[dbo].[destino] WHERE Id_Destino = @IdDestino AND Id_Idioma = @IdIdioma";
                                var parametros = new { IdDestino = cityParts[0].Trim(), IdIdioma = idiomaProyecto, IdPais = paisSeleccionado.Id_Pais };
                                using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                                {
                                    var existeDestino = await connection.ExecuteScalarAsync<int>(query, parametros);
                                    if (existeDestino == 0)
                                    {
                                        var nuevoDestino = new Destino
                                        {
                                            Id_Destino = cityParts[0].Trim(),
                                            Id_Idioma = idiomaProyecto,
                                            Id_Pais = paisSeleccionado.Id_Pais,
                                            Caratula = null
                                        };
                                        await _destinoRepository.AgregarAsync(nuevoDestino);
                                    }
                                    else
                                    {
                                        continue;
                                    }
                                }
                            }
                            else
                            {
                                ModelState.AddModelError(string.Empty, $"El país '{cityParts[1].Trim()}' no existe en la base de datos.");
                            }
                        }
                    }
                }
                ViewBag.Message = "Destinos creados correctamente.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error: {ex.Message}");
                return View("Create");
            }
        }
        [HttpPost]
        public async Task<IActionResult> VerificarPaises()
        {
            try
            {
                var codigos = await ObtenerCodigosHotelBarcelo();
                var idiomasApi = new[] { "es_ES", "fr_FR", "pt_PT", "us_US" };
                List<string> paisesNoExistentes = new List<string>();
                foreach (var codigo in codigos)
                {
                    foreach (var idiomaApi in idiomasApi)
                    {
                        var idiomaProyecto = ConvertirIdiomaProyecto(idiomaApi);
                        var apiResponse = await LlamarApiAlojamiento(codigo, idiomaApi);
                        if (apiResponse?.Product != null)
                        {
                            var nombrePais = apiResponse.Product.Address.CountryName?.Trim();
                            if (string.IsNullOrEmpty(nombrePais))
                            {
                                ModelState.AddModelError(string.Empty, $"El nombre del país para el código '{codigo}' en el idioma '{idiomaProyecto}' es inválido o no se pudo obtener de la API.");
                                continue;
                            }
                            var paisExistente = await _paisRepository.GetIdAllAsync(nombrePais, "nombre");
                            if (paisExistente == null || !paisExistente.Any())
                            {
                                paisesNoExistentes.Add($"País: {nombrePais}, Idioma: {idiomaProyecto}");
                            }
                        }
                    }
                }
                TempData["Message"] = paisesNoExistentes.Any()
                    ? $"Países que no existen en la tabla: {string.Join(", ", paisesNoExistentes)}"
                    : "Todos los países ya existen en la tabla.";
                return RedirectToAction("Create");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction("Create");
            }
        }
        [HttpPost]
        public async Task<IActionResult> ImprimirCodigosBarcelo()
        {
            try
            {
                var codigos = await ObtenerCodigosHotelBarcelo();
                if (codigos == null || !codigos.Any())
                {
                    ModelState.AddModelError(string.Empty, "No se encontraron códigos.");
                    return View("Create");
                }
                ViewBag.Codigos = codigos;
                return View("Create");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error: {ex.Message}");
                return View("Create");
            }
        }
        private async Task<int> ObtenerUltimoIdAlojamiento()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var query = "SELECT ISNULL(MAX(id_alojamiento), 0) + 1 FROM [ParceVDT].[dbo].[alojamiento]";
                return await connection.ExecuteScalarAsync<int>(query);
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetPaises()
        {
            var paises = await _paisRepository.GetAllAsync();
            var filtrados = paises
                .Where(p => p.Id_Idioma == "ES")
                .Select(p => new { id_pais = p.Id_Pais, nombre = p.Nombre })
                .ToList();
            return Json(filtrados);
        }



        //[HttpGet]
        //public IActionResult CreateManual()
        //{
        //    var model = new AlojamientoViewModel();
        //    return View(model);
        //}


        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> CreateManual(AlojamientoViewModel model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            var alojamiento = new Alojamiento
        //            {
        //                Id_Idioma = model.Id_Idioma,
        //                Id_Tipo_Alojamiento = model.Id_Tipo_Alojamiento,
        //                Id_Destino = model.Id_Destino,
        //                Id_Pais = model.Id_Pais,
        //                Nombre = model.Nombre,
        //                Caratula = model.Caratula,
        //                Descripcion = model.Descripcion,
        //                Grupo = model.Grupo,
        //                Categoria = model.Categoria,
        //                Categoria_Circuito = model.Categoria_Circuito,
        //                Circuito = model.Circuito?.ToString(), // "True", "False" o null
        //                Latitude = model.Latitude,
        //                Longitude = model.Longitude
        //            };

        //            await _alojamientoRepository.AgregarAsync(alojamiento);
        //            return RedirectToAction("Index");
        //        }
        //        catch (Exception)
        //        {
        //            ModelState.AddModelError(string.Empty, "Ocurrió un error al guardar el alojamiento.");
        //        }
        //    }
        //    return View("CreateManual", model);
        //}





        public async Task<IActionResult> CreateManual()
        {
            var ultimoIdAlojamiento = await ObtenerUltimoIdAlojamiento();

            var destinosFiltrados = (await _destinoRepository.GetAllAsync())
                .Where(d => d.Id_Idioma == "ES")
                .ToList();

            var paisesFiltrados = (await _paisRepository.GetAllAsync())
                .Where(p => p.Id_Idioma == "ES")
                .ToList();

            var tipos = await _tipo_alojamientoRepository.GetAllAsync();
            var idiomas = await _idiomaRepository.GetAllAsync();

            var model = new AlojamientoViewModel
            {
                Id_Alojamiento = ultimoIdAlojamiento,
                Grupo = ultimoIdAlojamiento,
                Circuito = false,
                Tipos_Alojamiento = new SelectList(tipos, "Id_Tipo_Alojamiento", "Descripcion"),
                Idiomas = new SelectList(idiomas, "Id_Idioma", "Nombre"),
                Destinos = destinosFiltrados.Select(d => new SelectListItem
                {
                    Text = d.Id_Destino,
                    Value = d.Id_Destino
                }).ToList(),
                Paises = new SelectList(paisesFiltrados, "Id_Pais", "Nombre")
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateManual(AlojamientoViewModel model)
        {
            System.Diagnostics.Debug.WriteLine("🟨 Entró al POST CreateManual");
            ModelState.Remove("Id_Idioma"); // Se ignora porque no se usa

            // ✅ Leer el checkbox de forma robusta (puede venir "", "false" o "false,true")
            var circuitoRaw = Request.Form["Circuito"].ToString();
            var circuito = circuitoRaw.Contains("true", StringComparison.OrdinalIgnoreCase);

            if (!ModelState.IsValid)
            {
                System.Diagnostics.Debug.WriteLine("❌ ModelState.IsValid = false");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    System.Diagnostics.Debug.WriteLine("🔴 Error: " + error.ErrorMessage);

                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Por favor, completa correctamente los campos requeridos.";
                await CargarSelectsAsync(model);
                model.Circuito = circuito; // conservar el valor marcado
                return View(model);
            }

            try
            {
                var alojamientoExistente = await _alojamientoRepository.ObtenerPorIdAsync(model.Id_Alojamiento, "Id_Alojamiento");
                if (alojamientoExistente != null)
                {
                    ModelState.AddModelError(string.Empty, "El Id de alojamiento ya existe.");
                    TempData["AlertaTipo"] = "error";
                    TempData["AlertaMensaje"] = "El Id de alojamiento ya existe.";
                    await CargarSelectsAsync(model);
                    model.Circuito = circuito;
                    return View(model);
                }

                var idiomas = new List<(string Id, string Descripcion)>
        {
            ("ES", model.Descripcion),
            ("EX", model.DescripcionEX),
            ("FR", model.DescripcionFR),
            ("US", model.DescripcionUS),
            ("IT", model.DescripcionIT),
            ("PT", model.DescripcionPT),
            ("RO", model.DescripcionRO)
        };

                foreach (var (idioma, descripcion) in idiomas)
                {
                    var alojamiento = new Alojamiento
                    {
                        Id_Alojamiento = model.Id_Alojamiento,
                        Id_Tipo_Alojamiento = model.Id_Tipo_Alojamiento,
                        Id_Destino = model.Id_Destino,
                        Id_Idioma = idioma,
                        Id_Pais = model.Id_Pais,
                        Nombre = model.Nombre,
                        Caratula = model.Caratula,
                        Descripcion = descripcion,
                        Grupo = model.Grupo,
                        Categoria = model.Categoria,
                        Latitude = model.Latitude,
                        Longitude = model.Longitude,
                        Categoria_Circuito = model.Categoria_Circuito,
                        Circuito = circuito,
                        Activo = true // ✅ siempre se guardará como 1
                    };

                    await _alojamientoRepository.AgregarAsync(alojamiento);
                }


                // ✅ Subida de imágenes (igual que tenías)
                if (model.Imagenes != null && model.Imagenes.Count > 0)
                {
                    string rutaBase = @"C:\inetpub\wwwroot\photosVacacional\imagenes\hotel";
                    string carpetaAlojamiento = Path.Combine(rutaBase, model.Id_Alojamiento.ToString());

                    if (!Directory.Exists(carpetaAlojamiento))
                        Directory.CreateDirectory(carpetaAlojamiento);

                    int contador = 1;
                    foreach (var imagen in model.Imagenes)
                    {
                        if (imagen.Length > 0)
                        {
                            string extension = Path.GetExtension(imagen.FileName);
                            string nombreArchivo = $"{contador}{extension}";
                            string rutaCompleta = Path.Combine(carpetaAlojamiento, nombreArchivo);

                            using var stream = new FileStream(rutaCompleta, FileMode.Create);
                            await imagen.CopyToAsync(stream);
                            contador++;
                        }
                    }
                }

                // ✅ Subida de imágenes ROOM (igual)
                if (model.ImagenesRoom != null && model.ImagenesRoom.Count > 0)
                {
                    string rutaBase = @"C:\inetpub\wwwroot\photosVacacional\imagenes\hotel";
                    string carpetaAlojamiento = Path.Combine(rutaBase, model.Id_Alojamiento.ToString());
                    string carpetaRoom = Path.Combine(carpetaAlojamiento, "ROOM");

                    if (!Directory.Exists(carpetaRoom))
                        Directory.CreateDirectory(carpetaRoom);

                    int contadorRoom = 1;
                    foreach (var imagen in model.ImagenesRoom)
                    {
                        if (imagen.Length > 0)
                        {
                            string extension = Path.GetExtension(imagen.FileName);
                            string nombreArchivoRoom = $"room_{contadorRoom}{extension}";
                            string rutaRoom = Path.Combine(carpetaRoom, nombreArchivoRoom);

                            using var stream = new FileStream(rutaRoom, FileMode.Create);
                            await imagen.CopyToAsync(stream);
                            contadorRoom++;
                        }
                    }
                }

                TempData["AlertaTipo"] = "success";
                TempData["AlertaMensaje"] = "¡Alojamiento creado exitosamente en los 7 idiomas!";

                var nuevoModel = new AlojamientoViewModel
                {
                    Id_Alojamiento = await ObtenerUltimoIdAlojamiento(),
                    Grupo = await ObtenerUltimoIdAlojamiento(),
                    Circuito = false
                };

                await CargarSelectsAsync(nuevoModel);
                ModelState.Clear();
                return View(nuevoModel);
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Debug.WriteLine("❌ SQL Error: " + ex.Message);
                ModelState.AddModelError(string.Empty, "Error en la base de datos: " + ex.Message);
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Error en la base de datos.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("❌ General Error: " + ex.Message);
                ModelState.AddModelError(string.Empty, "Ocurrió un error inesperado: " + ex.Message);
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Ocurrió un error inesperado.";
            }

            await CargarSelectsAsync(model);
            model.Circuito = circuito; // conservar el valor al regresar
            return View(model);
        }




























        private async Task CargarSelectsAsync(AlojamientoViewModel model)
        {
            var destinosFiltrados = (await _destinoRepository.GetAllAsync())
                .Where(d => d.Id_Idioma == "ES")
                .ToList();

            var paisesFiltrados = (await _paisRepository.GetAllAsync())
                .Where(p => p.Id_Idioma == "ES")
                .ToList();

            var tipos = await _tipo_alojamientoRepository.GetAllAsync();
            var idiomas = await _idiomaRepository.GetAllAsync();

            model.Tipos_Alojamiento = new SelectList(tipos, "Id_Tipo_Alojamiento", "Descripcion");
            model.Idiomas = new SelectList(idiomas, "Id_Idioma", "Nombre");
            model.Destinos = destinosFiltrados.Select(d => new SelectListItem
            {
                Text = d.Id_Destino,
                Value = d.Id_Destino
            }).ToList();
            model.Paises = new SelectList(paisesFiltrados, "Id_Pais", "Nombre");
        }



        //// GET: Editar
        //public async Task<IActionResult> Editar(int id)
        //{
        //    var alojamiento = await _alojamientoRepository.ObtenerPorIdAsync(id, "Id_Alojamiento");

        //    if (alojamiento == null)
        //    {
        //        TempData["AlertaTipo"] = "error";
        //        TempData["AlertaMensaje"] = "No se encontró el alojamiento.";
        //        return RedirectToAction(nameof(Index));
        //    }

        //    var destinosFiltrados = (await _destinoRepository.GetAllAsync())
        //        .Where(d => d.Id_Idioma == "ES")
        //        .ToList();

        //    var paisesFiltrados = (await _paisRepository.GetAllAsync())
        //        .Where(p => p.Id_Idioma == "ES")
        //        .ToList();

        //    var tipos = await _tipo_alojamientoRepository.GetAllAsync();
        //    var idiomas = await _idiomaRepository.GetAllAsync();

        //    var model = new AlojamientoViewModel
        //    {
        //        Id_Alojamiento = alojamiento.Id_Alojamiento,
        //        Id_Tipo_Alojamiento = alojamiento.Id_Tipo_Alojamiento,
        //        Id_Destino = alojamiento.Id_Destino,
        //        Id_Idioma = alojamiento.Id_Idioma,
        //        Id_Pais = alojamiento.Id_Pais,
        //        Nombre = alojamiento.Nombre,
        //        Caratula = alojamiento.Caratula,
        //        Descripcion = alojamiento.Descripcion,
        //        Grupo = alojamiento.Grupo,
        //        Categoria = alojamiento.Categoria,
        //        Latitude = alojamiento.Latitude,
        //        Longitude = alojamiento.Longitude,
        //        Categoria_Circuito = alojamiento.Categoria_Circuito,
        //        Circuito = alojamiento.Circuito?.ToLower() == "true",

        //        Tipos_Alojamiento = new SelectList(tipos, "Id_Tipo_Alojamiento", "Descripcion", alojamiento.Id_Tipo_Alojamiento),
        //        Idiomas = new SelectList(idiomas, "Id_Idioma", "Nombre", alojamiento.Id_Idioma),
        //        Destinos = destinosFiltrados.Select(d => new SelectListItem
        //        {
        //            Text = d.Id_Destino,
        //            Value = d.Id_Destino,
        //            Selected = (d.Id_Destino == alojamiento.Id_Destino)
        //        }).ToList(),
        //        Paises = new SelectList(paisesFiltrados, "Id_Pais", "Nombre", alojamiento.Id_Pais)
        //    };

        //    return View("Editar", model);
        //}

        //// POST: Editar
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Editar(AlojamientoViewModel model)

        //{
        //    System.Diagnostics.Debug.WriteLine("🟢 ID Alojamiento recibido: " + model.Id_Alojamiento);

        //    if (!ModelState.IsValid)
        //    {
        //        TempData["AlertaTipo"] = "error";
        //        TempData["AlertaMensaje"] = "Por favor, completa correctamente los campos requeridos.";
        //        await CargarSelectsAsync(model);
        //        return View(model);
        //    }

        //    try
        //    {
        //        var alojamientoExistente = await _alojamientoRepository.ObtenerPorIdAsync(model.Id_Alojamiento, "Id_Alojamiento");

        //        if (alojamientoExistente == null)
        //        {
        //            TempData["AlertaTipo"] = "error";
        //            TempData["AlertaMensaje"] = "No se encontró el alojamiento a editar.";
        //            return RedirectToAction(nameof(Index));
        //        }

        //        alojamientoExistente.Id_Tipo_Alojamiento = model.Id_Tipo_Alojamiento;
        //        alojamientoExistente.Id_Destino = model.Id_Destino;
        //        alojamientoExistente.Id_Idioma = model.Id_Idioma;
        //        alojamientoExistente.Id_Pais = model.Id_Pais;
        //        alojamientoExistente.Nombre = model.Nombre;
        //        alojamientoExistente.Caratula = model.Caratula;
        //        alojamientoExistente.Descripcion = model.Descripcion;
        //        alojamientoExistente.Grupo = model.Grupo;
        //        alojamientoExistente.Categoria = model.Categoria;
        //        alojamientoExistente.Latitude = model.Latitude;
        //        alojamientoExistente.Longitude = model.Longitude;
        //        alojamientoExistente.Categoria_Circuito = model.Categoria_Circuito;
        //        alojamientoExistente.Circuito = model.Circuito?.ToString().ToLower() ?? "false";

        //        await _alojamientoRepository.ActualizarAsync(alojamientoExistente, alojamientoExistente.Id_Alojamiento.ToString());


        //        TempData["AlertaTipo"] = "success";
        //        TempData["AlertaMensaje"] = "¡Alojamiento editado exitosamente!";
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["AlertaTipo"] = "error";
        //        TempData["AlertaMensaje"] = "Ocurrió un error inesperado: " + ex.Message;
        //        await CargarSelectsAsync(model);
        //        return View(model);
        //    }
        //}


        [HttpGet]
        public async Task<IActionResult> Editar(string id)
        {
            var partes = id.Split('|');
            if (partes.Length != 2) return RedirectToAction("Index");

            int idAlojamiento = int.Parse(partes[0]);
            string idIdioma = partes[1];

            using var connection = new SqlConnection(_connectionString);
            var query = "SELECT * FROM alojamiento WHERE id_alojamiento = @id";
            var alojamientos = (await connection.QueryAsync<Alojamiento>(query, new { id = idAlojamiento })).ToList();

            if (alojamientos == null || !alojamientos.Any())
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "No se encontró el alojamiento.";
                return RedirectToAction("Index");
            }

            // 👉 Usar el idioma actual, no solo "ES"
            var alojamientoActual = alojamientos.FirstOrDefault(a => a.Id_Idioma == idIdioma);

            var tipos = await _tipo_alojamientoRepository.GetAllAsync();
            var idiomas = await _idiomaRepository.GetAllAsync();
            var destinos = await _destinoRepository.GetAllAsync();
            var paises = await _paisRepository.GetAllAsync();

            var model = new AlojamientoViewModel
            {
                Id_Alojamiento = idAlojamiento,
                Id_Idioma = idIdioma,
                Id_Tipo_Alojamiento = alojamientoActual?.Id_Tipo_Alojamiento,
                Id_Destino = alojamientoActual?.Id_Destino,
                Id_Pais = alojamientoActual?.Id_Pais,
                Nombre = alojamientoActual?.Nombre,
                Categoria = alojamientoActual?.Categoria,
                Latitude = alojamientoActual?.Latitude,
                Longitude = alojamientoActual?.Longitude,
                Categoria_Circuito = alojamientoActual?.Categoria_Circuito,
                Circuito = alojamientoActual?.Circuito == true,

                Grupo = alojamientoActual?.Grupo,
                Descripcion = alojamientos.FirstOrDefault(a => a.Id_Idioma == "ES")?.Descripcion,
                DescripcionEX = alojamientos.FirstOrDefault(a => a.Id_Idioma == "EX")?.Descripcion,
                DescripcionFR = alojamientos.FirstOrDefault(a => a.Id_Idioma == "FR")?.Descripcion,
                DescripcionUS = alojamientos.FirstOrDefault(a => a.Id_Idioma == "US")?.Descripcion,
                DescripcionIT = alojamientos.FirstOrDefault(a => a.Id_Idioma == "IT")?.Descripcion,
                DescripcionPT = alojamientos.FirstOrDefault(a => a.Id_Idioma == "PT")?.Descripcion,
                DescripcionRO = alojamientos.FirstOrDefault(a => a.Id_Idioma == "RO")?.Descripcion,
                Tipos_Alojamiento = new SelectList(tipos, "Id_Tipo_Alojamiento", "Descripcion"),
                Idiomas = new SelectList(idiomas, "Id_Idioma", "Nombre"),
                Destinos = destinos.Select(d => new SelectListItem { Text = d.Id_Destino, Value = d.Id_Destino }).ToList(),
                Paises = new SelectList(paises, "Id_Pais", "Nombre"),
                AlojamientosPorIdioma = alojamientos
            };

            return View(model);
        }







        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(AlojamientoViewModel model)
        {
            // Lee “Circuito” del formulario ignorando el binder
            var circuitoRaw = Request.Form["Circuito"].ToString(); // puede ser "", "false" o "false,true"
            var circuito = circuitoRaw.Contains("true", StringComparison.OrdinalIgnoreCase);

            if (!ModelState.IsValid)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Completa todos los campos obligatorios.";
                await CargarSelectsAsync(model);
                // conserva el valor leído
                model.Circuito = circuito;
                return View(model);
            }

            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var idiomas = new List<(string Id, string? Descripcion)>
        {
            ("ES", model.Descripcion),
            ("EX", model.DescripcionEX),
            ("FR", model.DescripcionFR),
            ("US", model.DescripcionUS),
            ("IT", model.DescripcionIT),
            ("PT", model.DescripcionPT),
            ("RO", model.DescripcionRO)
        };

                var sql = @"
UPDATE alojamiento
SET 
    id_tipo_alojamiento = @Id_Tipo_Alojamiento,
    id_destino          = @Id_Destino,
    id_pais             = @Id_Pais,
    nombre              = @Nombre,
    descripcion         = @Descripcion,
    grupo               = @Grupo,
    categoria           = @Categoria,
    latitude            = @Latitude,
    longitude           = @Longitude,
    categoria_circuito  = @Categoria_Circuito,
    circuito            = @Circuito  -- BIT
WHERE id_alojamiento = @Id_Alojamiento AND id_idioma = @Idioma";

                foreach (var (idioma, descripcion) in idiomas)
                {
                    await connection.ExecuteAsync(sql, new
                    {
                        model.Id_Tipo_Alojamiento,
                        model.Id_Destino,
                        model.Id_Pais,
                        model.Nombre,
                        Descripcion = descripcion,
                        model.Grupo,
                        model.Categoria,
                        model.Latitude,
                        model.Longitude,
                        model.Categoria_Circuito,
                        Circuito = circuito,                 // <- **BOOL**, no string
                        model.Id_Alojamiento,
                        Idioma = idioma
                    });
                }

                TempData["AlertaTipo"] = "success";
                TempData["AlertaMensaje"] = "Alojamiento actualizado correctamente.";
                return RedirectToAction("Editar", new { id = model.Id_Alojamiento + "|" + model.Id_Idioma });
            }
            catch (Exception ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Ocurrió un error al actualizar el alojamiento.";
                Console.WriteLine("❌ Error en Editar: " + ex.Message);
                await CargarSelectsAsync(model);
                // conserva el valor leído
                model.Circuito = circuito;
                return View(model);
            }
        }






        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Editar(AlojamientoViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        TempData["AlertaTipo"] = "error";
        //        TempData["AlertaMensaje"] = "Completa todos los campos obligatorios.";
        //        await CargarSelectsAsync(model); // Recarga selects
        //        return View(model);
        //    }

        //    try
        //    {
        //        using var connection = new SqlConnection(_connectionString);
        //        await connection.OpenAsync();

        //        var idiomas = new List<(string Id, string? Descripcion)>
        //{
        //    ("ES", model.Descripcion),
        //    ("EX", model.DescripcionEX),
        //    ("FR", model.DescripcionFR),
        //    ("US", model.DescripcionUS),
        //    ("IT", model.DescripcionIT),
        //    ("PT", model.DescripcionPT),
        //    ("RO", model.DescripcionRO)
        //};

        //        var sql = @"
        //UPDATE alojamiento
        //SET 
        //    id_tipo_alojamiento = @Id_Tipo_Alojamiento,
        //    id_destino = @Id_Destino,
        //    id_pais = @Id_Pais,
        //    nombre = @Nombre,
        //    descripcion = @Descripcion,
        //    grupo = @Grupo,
        //    categoria = @Categoria,
        //    latitude = @Latitude,
        //    longitude = @Longitude,
        //    categoria_circuito = @Categoria_Circuito,
        //    circuito = @Circuito
        //WHERE id_alojamiento = @Id_Alojamiento AND id_idioma = @Idioma";

        //        foreach (var (idioma, descripcion) in idiomas)
        //        {
        //            await connection.ExecuteAsync(sql, new
        //            {
        //                model.Id_Tipo_Alojamiento,
        //                model.Id_Destino,
        //                model.Id_Pais,
        //                model.Nombre,
        //                Descripcion = descripcion,
        //                model.Grupo,
        //                model.Categoria,
        //                model.Latitude,
        //                model.Longitude,
        //                model.Categoria_Circuito,
        //                Circuito = model.Circuito?.ToString().ToLower() ?? "false",
        //                model.Id_Alojamiento,
        //                Idioma = idioma
        //            });
        //        }

        //        TempData["AlertaTipo"] = "success";
        //        TempData["AlertaMensaje"] = "Alojamiento actualizado correctamente.";
        //        return RedirectToAction("Index");
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["AlertaTipo"] = "error";
        //        TempData["AlertaMensaje"] = "Ocurrió un error al actualizar el alojamiento.";
        //        Console.WriteLine("❌ Error en Editar: " + ex.Message);
        //        await CargarSelectsAsync(model);
        //        return View(model);
        //    }
        //}



        private async Task<AlojamientoViewModel?> ObtenerAlojamientoPorIdYIdioma(int id, string idioma)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"SELECT * FROM alojamiento WHERE id_alojamiento = @Id AND id_idioma = @Idioma";
            var alojamiento = await connection.QueryFirstOrDefaultAsync<Alojamiento>(sql, new { Id = id, Idioma = idioma });

            if (alojamiento == null)
                return null;

            // Cargar selects
            var tipos = await _tipo_alojamientoRepository.GetAllAsync();
            var idiomas = await _idiomaRepository.GetAllAsync();
            var destinos = (await _destinoRepository.GetAllAsync()).Where(d => d.Id_Idioma == "ES").ToList();
            var paises = (await _paisRepository.GetAllAsync()).Where(p => p.Id_Idioma == "ES").ToList();

            return new AlojamientoViewModel
            {
                Id_Alojamiento = alojamiento.Id_Alojamiento,
                Id_Tipo_Alojamiento = alojamiento.Id_Tipo_Alojamiento,
                Id_Destino = alojamiento.Id_Destino,
                Id_Pais = alojamiento.Id_Pais,
                Id_Idioma = alojamiento.Id_Idioma,
                Nombre = alojamiento.Nombre,
                Descripcion = alojamiento.Descripcion,
                Categoria = alojamiento.Categoria,
                Grupo = alojamiento.Grupo,
                Latitude = alojamiento.Latitude,
                Longitude = alojamiento.Longitude,
                Categoria_Circuito = alojamiento.Categoria_Circuito,
                Circuito = alojamiento.Circuito?.ToString().ToLower() == "true",

                Tipos_Alojamiento = new SelectList(tipos, "Id_Tipo_Alojamiento", "Descripcion"),
                Idiomas = new SelectList(idiomas, "Id_Idioma", "Nombre"),
                Destinos = destinos.Select(d => new SelectListItem { Value = d.Id_Destino, Text = d.Id_Destino }).ToList(),
                Paises = new SelectList(paises, "Id_Pais", "Nombre")
            };
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int idAlojamiento)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);

                // ❌ Quita la condición del idioma — elimina todos los registros del alojamiento
                var sql = "DELETE FROM alojamiento WHERE id_alojamiento = @Id_Alojamiento";

                var result = await connection.ExecuteAsync(sql, new { Id_Alojamiento = idAlojamiento });

                if (result > 0)
                {
                    TempData["AlertaTipo"] = "success";
                    TempData["AlertaMensaje"] = $"Se eliminaron {result} registros del alojamiento #{idAlojamiento}.";
                }
                else
                {
                    TempData["AlertaTipo"] = "error";
                    TempData["AlertaMensaje"] = "No se encontró ningún registro del alojamiento a eliminar.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Error al eliminar alojamiento: " + ex.Message);
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Ocurrió un error al intentar eliminar el alojamiento.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubirImagenesAlojamiento(int Id_Alojamiento, List<IFormFile> Imagenes)
        {
            try
            {
                if (Imagenes == null || Imagenes.Count == 0)
                {
                    TempData["AlertaTipo"] = "error";
                    TempData["AlertaMensaje"] = "Debes seleccionar al menos una imagen.";
                    return RedirectToAction("Index");
                }


                string rutaBase = @"C:\inetpub\wwwroot\photosVacacional\imagenes\hotel";
                //string rutaBase = @"C:\Users\nrodriguez\Desktop\Imagenes"; // o tu ruta de producción
                string carpetaAlojamiento = Path.Combine(rutaBase, Id_Alojamiento.ToString());

                if (!Directory.Exists(carpetaAlojamiento))
                    Directory.CreateDirectory(carpetaAlojamiento);

                // Buscar archivos con nombre numérico (1.jpg, 2.png, etc.)
                var existentes = Directory.GetFiles(carpetaAlojamiento)
                    .Select(f => Path.GetFileNameWithoutExtension(f))
                    .Where(nombre => int.TryParse(nombre, out _))
                    .Select(nombre => int.Parse(nombre))
                    .ToList();

                int contador = existentes.Any() ? existentes.Max() + 1 : 1;

                foreach (var imagen in Imagenes)
                {
                    if (imagen.Length > 0)
                    {
                        string extension = Path.GetExtension(imagen.FileName).ToLower();
                        string nombreArchivo = $"{contador}{extension}";
                        string rutaCompleta = Path.Combine(carpetaAlojamiento, nombreArchivo);

                        using var stream = new FileStream(rutaCompleta, FileMode.Create);
                        await imagen.CopyToAsync(stream);

                        contador++;
                    }
                }

                TempData["AlertaTipo"] = "success";
                TempData["AlertaMensaje"] = "¡Imágenes subidas correctamente!";
            }
            catch (Exception ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = $"Error al subir imágenes: {ex.Message}";
            }

            return RedirectToAction("Index");
        }






        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarImagenesAlojamiento(int Id_Alojamiento, string NombresImagenes)
        {
            try
            {

               // string rutaBase = @"C:\Users\nrodriguez\Desktop\Imagenes"; 
                string rutaBase = @"C:\inetpub\wwwroot\photosVacacional\imagenes\hotel";
                string carpetaAlojamiento = Path.Combine(rutaBase, Id_Alojamiento.ToString());

                if (!Directory.Exists(carpetaAlojamiento))
                {
                    TempData["AlertaTipo"] = "error";
                    TempData["AlertaMensaje"] = "No se encontró la carpeta del alojamiento.";
                    return RedirectToAction("Index");
                }

                var imagenes = NombresImagenes?.Split('|', StringSplitOptions.RemoveEmptyEntries);
                int eliminadas = 0;

                if (imagenes != null)
                {
                    foreach (var nombre in imagenes)
                    {
                        var ruta = Path.Combine(carpetaAlojamiento, nombre);
                        if (System.IO.File.Exists(ruta))
                        {
                            System.IO.File.Delete(ruta);
                            eliminadas++;
                        }
                    }
                }

                TempData["AlertaTipo"] = "success";
                TempData["AlertaMensaje"] = $"Se eliminaron {eliminadas} imagen(es) del alojamiento {Id_Alojamiento}.";
            }
            catch (Exception ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = $"Error al eliminar imágenes: {ex.Message}";
            }

            return RedirectToAction("Index");
        }








        [HttpGet]
        public IActionResult ListarImagenesAlojamiento(int id)
        {
            try
            {
                 string rutaBase = @"C:\inetpub\wwwroot\photosVacacional\imagenes\hotel";
                //string rutaBase = @"C:\Users\nrodriguez\Desktop\Imagenes";
                string carpeta = Path.Combine(rutaBase, id.ToString());

                if (!Directory.Exists(carpeta))
                {
                    return Json(new { exito = false, mensaje = "No se encontró la carpeta del alojamiento." });
                }

                var archivos = Directory.GetFiles(carpeta)
                    .Select(Path.GetFileName)
                    .Where(nombre => nombre != null)
                    .ToList();

                return Json(new { exito = true, imagenes = archivos });
            }
            catch (Exception ex)
            {
                return Json(new { exito = false, mensaje = ex.Message });
            }
        }





        [HttpPost]
        public async Task<IActionResult> ActualizarCoordenadas([FromBody] CoordenadaUpdateModel modelo)
        {
            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                string query = @"
            UPDATE alojamiento
            SET latitude = @Lat, longitude = @Lon
            WHERE id_alojamiento = @Id AND id_idioma IN ('ES', 'EX', 'PT', 'FR', 'IT', 'RO', 'US')";

                var result = await connection.ExecuteAsync(query, new
                {
                    Id = modelo.IdAlojamiento,
                    Lat = modelo.Latitude,
                    Lon = modelo.Longitude
                });

                return Json(new { success = true, message = "Se actualizó correctamente en todos los idiomas." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al actualizar: " + ex.Message });
            }
        }


        public class CoordenadaUpdateModel
        {
            public int IdAlojamiento { get; set; }
            public string Latitude { get; set; }
            public string Longitude { get; set; }
        }




        [HttpPost]
        public async Task<IActionResult> ActualizarCategoriaLetra(int idAlojamiento, string categoria)
        {
            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                string query = @"
            UPDATE alojamiento
            SET categoria = @categoria
            WHERE id_alojamiento = @idAlojamiento
              AND id_idioma IN ('ES', 'EX', 'FR', 'US', 'IT', 'PT', 'RO');";

                await connection.ExecuteAsync(query, new { idAlojamiento, categoria });

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al actualizar: {ex.Message}");
            }
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desactivar(int idAlojamiento)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"UPDATE alojamiento 
                SET activo = 0 
                WHERE id_alojamiento = @idAlojamiento";
            await connection.ExecuteAsync(sql, new { idAlojamiento });

            TempData["AlertaTipo"] = "success";
            TempData["AlertaMensaje"] = $"Alojamiento {idAlojamiento} desactivado correctamente en los 7 idiomas.";

            return RedirectToAction(nameof(Index));
        }



























        [HttpGet]
        public async Task<IActionResult> BuscarNombres(string? term)
        {
            term ??= string.Empty;

            using var cn = new SqlConnection(_connectionString);
            var sql = @"
        SELECT TOP 20 nombre
        FROM alojamiento
        WHERE id_idioma = 'ES'
          AND ISNULL(activo,1) = 1
          AND (@term = '' OR nombre LIKE '%' + @term + '%')
        GROUP BY nombre
        ORDER BY nombre";

            var nombres = await cn.QueryAsync<string>(sql, new { term });
            var result = nombres.Select(n => new { nombre = n }); // {nombre:"..."} para Tom Select
            return Json(result);
        }



    }
}

