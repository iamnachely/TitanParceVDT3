using Common.Data.Entities;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Text;
using TITan.Helpers;
using TITan.Models;
using X.PagedList.Extensions;
using static TITan.Controllers.AlojamientoController;

namespace TITan.Controllers
{
    [Authorize]
    public class Alojamiento_FiltroController : Controller
    {
        private readonly IRepository<Alojamiento_Filtro> _alojamiento_filtrorepository;
        private readonly IRepository<Filtro> _filtroRepository;  
        private readonly IRepository<Alojamiento> _alojamientorepository;
        private readonly IConfiguration _configuration;
        public Alojamiento_FiltroController(
            IRepository<Alojamiento_Filtro> alojamiento_filtrorepository, 
            IRepository<Filtro> filtroRepository,
            IRepository<Alojamiento> alojamientorepository,
            IConfiguration configuration
            )
        {
            _alojamiento_filtrorepository = alojamiento_filtrorepository;
            _filtroRepository = filtroRepository;  
            _alojamientorepository = alojamientorepository;
            _configuration = configuration;
        }
        public async Task<IActionResult> Index(int? page, string? search)
        {
            try
            {
                var alojamiento_filtro = await _alojamiento_filtrorepository.GetAllAsync();
                var alojamiento_filtroViewModel = alojamiento_filtro.Select(r => new Alojamiento_FiltroViewModel
                {
                    Id_Alojamiento = r.Id_Alojamiento,
                    Id_Idioma = r.Id_Idioma,
                    Nombre_Filtro = r.Nombre_Filtro
                }).ToList();
                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();
                    bool isNumeric = int.TryParse(search, out int codigoAlojamiento);
                    alojamiento_filtroViewModel = alojamiento_filtroViewModel
                        .Where(r => r.Id_Idioma.ToLower().Contains(search) 
                                 || r.Nombre_Filtro.ToLower().Contains(search) 
                                 || (isNumeric && r.Id_Alojamiento == codigoAlojamiento)) 
                        .ToList();
                    ViewBag.search = search;
                }
                var pageNumber = page ?? 1;
                var pagedList = alojamiento_filtroViewModel.ToPagedList(pageNumber, 10);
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
            var filtros = await _filtroRepository.GetAllAsync();
            var model = new Alojamiento_FiltroViewModel
            {
                Filtros = filtros.Select(f => new SelectListItem
                {
                    Value = f.Nombre_Filtro,  
                    Text = f.Nombre_Filtro    
                }).ToList()
            };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Alojamiento_FiltroViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existingAlojamiento = await _alojamiento_filtrorepository.GetAllAsync();
                    if (existingAlojamiento.Any(af => af.Id_Alojamiento == model.Id_Alojamiento))
                    {                    
                        ModelState.AddModelError(string.Empty, "El Código de Alojamiento ya existe. Por favor, elija un código diferente.");
                        var filtros = await _filtroRepository.GetAllAsync();
                        model.Filtros = filtros.Select(f => new SelectListItem
                        {
                            Value = f.Nombre_Filtro,
                            Text = f.Nombre_Filtro
                        }).ToList();

                        return View(model);
                    }
                    var nuevo_Alojamiento_filtro = new Alojamiento_Filtro
                    {
                        Id_Alojamiento = model.Id_Alojamiento, 
                        Id_Idioma = model.Id_Idioma,
                        Nombre_Filtro = model.Nombre_Filtro  
                    };
                    await _alojamiento_filtrorepository.AgregarAsync(nuevo_Alojamiento_filtro);
                    return RedirectToAction(nameof(Index));  
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al crear el alojamiento. Puede que el Idioma y el Nombre Filtro no sean compatibles.");
                    ModelState.AddModelError(string.Empty, "Intentalo de nuevo.");
                }
            }
            var filtrosOnError = await _filtroRepository.GetAllAsync();
            model.Filtros = filtrosOnError.Select(f => new SelectListItem
            {
                Value = f.Nombre_Filtro,
                Text = f.Nombre_Filtro
            }).ToList();
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> AutocompletarAlojamientos()
        {
            var model = new Alojamiento_FiltroViewModel();  
            int registrosInsertados = 0; 
            int registrosNoInsertados = 0; 
            try
            {
                var codigosAlojamiento = await ObtenerCodigosAlojamiento();
                var idiomasApi = new[] { "es_ES", "fr_FR", "pt_PT", "us_US" };
                foreach (var codigo in codigosAlojamiento) 
                {
                    foreach (var idiomaApi in idiomasApi) 
                    {
                        var idiomaProyecto = ConvertirIdiomaProyecto(idiomaApi);
                        var apiResponse = await LlamarApiAlojamiento(codigo, idiomaApi);
                        if (apiResponse?.Product == null) 
                        {
                            ModelState.AddModelError(string.Empty, "Error retrieving data from the API.");
                            continue;
                        }
                        try
                        {
                            if (apiResponse.Product.amenityList != null)
                            {
                                foreach (var amenityList in apiResponse.Product.amenityList)
                                {
                                    if (amenityList.type == "HOTEL" || amenityList.type == "ROOM" || amenityList.type == "SERVICES") 
                                    {
                                        try
                                        {
                                            var filtroExistente = await ObtenerPorNombreFiltroAsync(amenityList.amenityName, idiomaProyecto);
                                            if (filtroExistente != null)
                                            {                    
                                                var alojamientoFiltroExistente = await _alojamiento_filtrorepository.BuscarAsync($"Id_Alojamiento = {codigo} AND Id_Idioma = '{idiomaProyecto}' AND Nombre_Filtro = '{amenityList.amenityName}'");
                                                if (!alojamientoFiltroExistente.Any())
                                                {
                                                    var alojamientoFiltro = new Alojamiento_Filtro    
                                                    {
                                                        Id_Alojamiento = Convert.ToInt32(codigo), 
                                                        Id_Idioma = idiomaProyecto, 
                                                        Nombre_Filtro = amenityList.amenityName, 
                                                        Grupo = Convert.ToInt32(codigo) 
                                                    };
                                                    await _alojamiento_filtrorepository.AgregarAsync(alojamientoFiltro); 
                                                    registrosInsertados++; 
                                                }
                                                else
                                                { continue;}
                                            }
                                            else
                                            {                                             
                                                registrosNoInsertados++;
                                                continue; 
                                            }
                                        }
                                        catch
                                        {
                                            registrosNoInsertados++;
                                            continue; 
                                        }
                                    }
                                } 
                            }
                        }
                        catch (Exception){}
                    }                
                }
                ViewBag.Message = "Autocompletado exitoso.";
                return View("Create", model);   
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error: {ex.Message}");
                return View("Create", model);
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
        private async Task<List<string>> ObtenerCodigosAlojamiento()
        {
           var alojamientos =await _alojamientorepository.GetAllAsync();
           var listaId = new List<string>();
            if (alojamientos.Any())
            {
               var id =  alojamientos.Where(e =>e.Id_Idioma =="ES").Select(e =>e.Id_Alojamiento.ToString()).ToList();
                listaId.AddRange(id);
            }
            return listaId;
        }
        public async Task<Filtro> ObtenerPorNombreFiltroAsync(string nombreFiltro, string idIdioma)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                var query = "SELECT * FROM filtro WHERE Nombre_Filtro = @Nombre_Filtro AND Id_Idioma = @Id_Idioma";
                return await connection.QueryFirstOrDefaultAsync<Filtro>(query, new { Nombre_Filtro = nombreFiltro, Id_Idioma = idIdioma });
            }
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

            public List<AmenityList> amenityList { get; set; }
        }
        public class AmenityList
        {
            public string type { get; set; }
            public string amenityName { get; set; }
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

    }
}
