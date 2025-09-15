using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TITan.Models;



[Route("Hotel")]
public class HotelController : Controller
{
    private readonly IConfiguration _config;
    private readonly string _connectionString;

    public HotelController(IConfiguration config)
    {
        _config = config;
        _connectionString = _config.GetConnectionString("DefaultConnection");
    }

    [HttpGet("Index")]
    public IActionResult Index()
    {
        var paises = new List<SelectListItem>
        {
            new SelectListItem { Text = "Albania", Value = "Albania" },
            new SelectListItem { Text = "Tanzania", Value = "Tanzania" },
            new SelectListItem { Text = "Arabia Saudí", Value = "Arabia Saudi" },
        };

        return View(paises);
    }





[HttpPost("Procesar")]
public async Task<IActionResult> Procesar(string countryName)
{
    var idiomas = new[] { "ES", "FR", "US", "IT", "PT", "RO", "EX" };
    var errores = new List<string>();
    var idsInsertados = new List<int>();
    int nuevoIdAlojamiento;

        if (countryName == "Arabia Saudi")
        {
            countryName = "Arabia Saudí";
        }

        try
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var hoteles = await ObtenerHotelesDesdeApi();

        if (hoteles == null || !hoteles.Any(h =>
                h.lodgingTypeName == "HOTEL" &&
                !string.IsNullOrEmpty(h.countryName) &&
                h.countryName.ToUpper() == countryName.ToUpper()))
        {
            TempData["AlertaTipo"] = "warning";
            TempData["AlertaMensaje"] = $"No se encontraron hoteles tipo 'HOTEL' para el país '{countryName}'.";
            return RedirectToAction("Index");
        }

        nuevoIdAlojamiento = await connection.ExecuteScalarAsync<int>(
            "SELECT ISNULL(MAX(id_alojamiento), 0) + 1 FROM alojamiento", commandTimeout: 120);

        var hotelesFiltrados = hoteles
            .Where(h => h.lodgingTypeName == "HOTEL" &&
                        !string.IsNullOrEmpty(h.countryName) &&
                        h.countryName.ToUpper() == countryName.ToUpper())
            .Take(20)
            .ToList();

        foreach (var hotel in hotelesFiltrados)
        {
            int idAlojamientoActual = nuevoIdAlojamiento;
            bool alojamientoCreadoConExito = false;

            try
            {
                var yaExisteIntegracion = await connection.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM alojamiento_integracion3 WHERE id_integracion = @code",
                    new { code = hotel.code }, commandTimeout: 120);

                if (yaExisteIntegracion > 0)
                {
                    idAlojamientoActual = await connection.ExecuteScalarAsync<int>(
                        "SELECT id_alojamiento FROM alojamiento_integracion3 WHERE id_integracion = @code",
                        new { code = hotel.code }, commandTimeout: 120);
                }

                foreach (var idioma in idiomas)
                {
                    string nombreLimite = LimpiaTexto(hotel.name ?? "SIN NOMBRE", 100);
                    string destinoLimite = LimpiaTexto(hotel.cityName ?? hotel.countryName ?? "DESTINO", 100);
                    string categoriaLimite = LimpiaTexto(hotel.categoryName ?? "SIN CATEGORÍA", 50);

                    var existeDestino = await connection.ExecuteScalarAsync<int>(
                        "SELECT COUNT(*) FROM destino WHERE id_destino = @id_destino AND id_idioma = @id_idioma",
                        new { id_destino = destinoLimite, id_idioma = idioma });

                    if (existeDestino == 0)
                    {
                        try
                        {
                            await connection.ExecuteAsync(@"
                                INSERT INTO destino (id_destino, id_idioma, id_pais, caratula, id, informacion, latitud, longitud)
                                VALUES (@id_destino, @id_idioma, @id_pais, NULL, NULL, NULL, NULL, NULL)",
                                new
                                {
                                    id_destino = destinoLimite,
                                    id_idioma = idioma,
                                    id_pais = hotel.countryCode
                                });
                        }
                        catch (Exception exDestino)
                        {
                            errores.Add($"Error al insertar destino '{destinoLimite}' (hotel: {hotel.name}): {exDestino.Message}");
                            continue;
                        }
                    }

                    try
                    {
                        await connection.ExecuteAsync(@"
                            INSERT INTO alojamiento (
                                id_alojamiento, id_idioma, id_tipo_alojamiento, id_destino, id_pais, nombre,
                                caratula, descripcion, grupo, categoria, latitude, longitude, categoria_circuito, circuito
                            ) VALUES (
                                @id_alojamiento, @id_idioma, 'HOTEL', @id_destino, @id_pais, @nombre,
                                '', '', @grupo, @categoria, @latitude, @longitude, '', ''
                            )", new
                        {
                            id_alojamiento = idAlojamientoActual,
                            id_idioma = idioma,
                            id_destino = destinoLimite,
                            id_pais = hotel.countryCode,
                            nombre = nombreLimite,
                            grupo = idAlojamientoActual,
                            categoria = categoriaLimite,
                            latitude = hotel.latitude,
                            longitude = hotel.longitude
                        }, commandTimeout: 120);

                        alojamientoCreadoConExito = true;
                    }
                    catch (Exception exAloj)
                    {
                        errores.Add($"Error insertando alojamiento '{nombreLimite}' en idioma {idioma}: {exAloj.Message}");
                    }
                }

                // Solo guardar integración si el alojamiento fue creado correctamente
                if (yaExisteIntegracion == 0 && alojamientoCreadoConExito)
                {
                    try
                    {
                        await connection.ExecuteAsync(@"
                            INSERT INTO alojamiento_integracion3 
                            (id_integracion, tipo, id_alojamiento, codigo_newblue)
                            VALUES (@id_integracion, 'Jolidey', @id_alojamiento, NULL)",
                            new
                            {
                                id_integracion = hotel.code,
                                id_alojamiento = idAlojamientoActual
                            }, commandTimeout: 120);

                        idsInsertados.Add(idAlojamientoActual);
                        nuevoIdAlojamiento++;
                    }
                    catch (Exception exInt)
                    {
                        errores.Add($"Error insertando integración para el hotel '{hotel.name}' (code {hotel.code}): {exInt.Message}");
                    }
                }
            }
            catch (Exception exHotel)
            {
                errores.Add($"Error general con el hotel '{hotel.name}' (code {hotel.code}): {exHotel.Message}");
            }
        }

        if (errores.Any())
        {
            TempData["AlertaTipo"] = "error";
            TempData["AlertaMensaje"] = "Hubo errores al guardar algunos hoteles.";
            TempData["Errores"] = string.Join("|", errores);
        }
        else
        {
            TempData["AlertaTipo"] = "success";
            TempData["AlertaMensaje"] = "Todos los hoteles se guardaron correctamente.";
        }

        if (idsInsertados.Any())
        {
            TempData["Errores"] += $"|ID alojamientos insertados: {string.Join(", ", idsInsertados)}";
        }
    }
    catch (Exception ex)
    {
        TempData["AlertaTipo"] = "error";
        TempData["AlertaMensaje"] = $"Error general: {ex.Message}";
    }

    return RedirectToAction("Index");
}

private static string LimpiaTexto(string texto, int maxLength)
{
    if (string.IsNullOrEmpty(texto)) return "x";

    var limpio = new string(texto
        .Select(c => char.IsLetterOrDigit(c) || c == ' ' ? c : 'x')
        .ToArray())
        .Trim();

    return limpio.Length > maxLength ? limpio.Substring(0, maxLength) : limpio;
}

























    private async Task<List<HotelInfo>> ObtenerHotelesDesdeApi()
    {
        var body = new
        {
            authentication = new
            {
                password = "QdU98c9m",
                user = "DOMINICANA01_XML"
            },
            brandCode = "162030",
            categoryCode = "7d599583-d800-40fc",
            locale = "es_ES",
            echo = "DummyEchoToken"
        };

        using var client = new HttpClient();
        var response = await client.PostAsJsonAsync("https://dominicana.avoristravel.com/pack-engine/api/public/hotels", body);

        if (!response.IsSuccessStatusCode) return new List<HotelInfo>();

        var data = await response.Content.ReadFromJsonAsync<HotelApiResponse>();
        return data.hotelInfoList ?? new List<HotelInfo>();
    }


    public class HotelInfo
    {
        public string code { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string postalCode { get; set; }
        public string countryCode { get; set; }
        public string countryName { get; set; }
        public string provinceCode { get; set; }
        public string provinceName { get; set; }
        public string cityCode { get; set; }
        public string cityName { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string lodgingTypeCode { get; set; }
        public string lodgingTypeName { get; set; }
        public string categoryCode { get; set; }
        public string categoryName { get; set; }
    }

    public class HotelApiResponse
    {
        public List<HotelInfo> hotelInfoList { get; set; }
    }



}
