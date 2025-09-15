using Azure;
using Common.Data.Entities;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using TITan.Helpers;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;

namespace TITan.Controllers
{
    public class ImagenController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IRepository<Alojamiento_Habitacion> _alojamiento_HabitacionRepository;
        private readonly string connectionString;

        public ImagenController(IConfiguration configuration, IRepository<Alojamiento_Habitacion> alojamientoHabitacionRepository)
        {
            _configuration = configuration;
            _alojamientoHabitacionRepository = alojamientoHabitacionRepository;
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        //private readonly string connectionString = "Server=93.93.117.29;Database=ViajeVDT;User Id=userweb;TrustServerCertificate=True;";

// IMAGENES COMPRIMIDAS
[HttpPost]
    public async Task DescargarImagenesLive()
    {
        Response.ContentType = "text/plain";

        try
        {
            var codigos = await ObtenerCodigosIntegracion();
            if (codigos == null || codigos.Count == 0)
            {
                await Response.WriteAsync("No se encontraron códigos en la tabla.\n");
                await Response.Body.FlushAsync();
                return;
            }

            using (HttpClient client = new HttpClient())
            {
                foreach (var (idIntegracion, idAlojamiento) in codigos)
                {
                    try
                    {
                        await Response.WriteAsync($"Descargando alojamiento {idAlojamiento}...\n");
                        await Response.Body.FlushAsync();

                        var apiResponse = await LlamarApiImagenes(idIntegracion.ToString(), "es_ES");
                        if (apiResponse?.Product?.ImageList == null || apiResponse.Product.ImageList.Count == 0)
                        {
                            await Response.WriteAsync($"No se encontraron imágenes para {idIntegracion}.\n");
                            await Response.Body.FlushAsync();
                            continue;
                        }

                        string carpetaRaiz = @"C:\inetpub\wwwroot\photosVacacional\imagenes\hotel";
                        string carpetaAlojamiento = Path.Combine(carpetaRaiz, idAlojamiento.ToString());
                        string carpetaRoom = Path.Combine(carpetaAlojamiento, "ROOM");

                        Directory.CreateDirectory(carpetaAlojamiento);
                        Directory.CreateDirectory(carpetaRoom);

                        int contadorImagen = 1;
                        int contadorRoomImagen = 1;

                        foreach (var imagen in apiResponse.Product.ImageList)
                        {
                            try
                            {
                                string urlImagen = imagen.Value;
                                byte[] datosImagen = await client.GetByteArrayAsync(urlImagen);

                                using (var ms = new MemoryStream(datosImagen))
                                    using (var image = System.Drawing.Image.FromStream(ms))

                                    {
                                        var jpegEncoder = ImageCodecInfo.GetImageDecoders().FirstOrDefault(c => c.FormatID == ImageFormat.Jpeg.Guid);
                                    if (jpegEncoder != null)
                                    {
                                        var encoderParams = new EncoderParameters(1);
                                        encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, 20L); // calidad baja (0–100)

                                        // Guardar imagen principal
                                        string nombreArchivo = $"{contadorImagen}.jpg";
                                        string rutaCompleta = Path.Combine(carpetaAlojamiento, nombreArchivo);
                                        image.Save(rutaCompleta, jpegEncoder, encoderParams);
                                        contadorImagen++;

                                        // Guardar imagen ROOM
                                        if (imagen.Tipo == "ROOM")
                                        {
                                            string nombreArchivoRoom = $"room_{contadorRoomImagen}.jpg";
                                            string rutaRoomCompleta = Path.Combine(carpetaRoom, nombreArchivoRoom);
                                            image.Save(rutaRoomCompleta, jpegEncoder, encoderParams);
                                            contadorRoomImagen++;
                                        }
                                    }
                                }
                            }
                            catch
                            {
                                // Continuar con la siguiente imagen
                            }
                        }
                    }
                    catch
                    {
                        // Continuar con el siguiente alojamiento
                    }
                }
            }

            await Response.WriteAsync("Proceso finalizado.\n");
            await Response.Body.FlushAsync();
        }
        catch (Exception ex)
        {
            await Response.WriteAsync($"Error general: {ex.Message}\n");
            await Response.Body.FlushAsync();
        }
    }



    private async Task<List<(int IdIntegracion, int IdAlojamiento)>> ObtenerCodigosIntegracion()
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                string query = "SELECT id_integracion, id_alojamiento FROM [ViajeVDT].[dbo].[alojamiento_integracion3]";
                var resultados = await connection.QueryAsync<(int, int)>(query);
                return resultados.ToList();
            }
        }

        private async Task<ApiResponse> LlamarApiImagenes(string codigo, string idioma)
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
            var content = new StringContent(JsonConvert.SerializeObject(requestBody), System.Text.Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://dominicana.avoristravel.com/pack-engine/api/public/product-information", content);
            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResponse>(jsonResponse);
            }
            return null;
        }
        private readonly IRepository<Alojamiento_Habitacion> _alojamientoHabitacionRepository;
        private readonly IConfiguration configuration;

        //public ImagenController(IRepository<Alojamiento_Habitacion> alojamientoHabitacionRepository, IConfiguration configuration)
        //{
        //    _alojamientoHabitacionRepository = alojamientoHabitacionRepository;
        //    _configuration = configuration;
        //}
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> BuscarHabitaciones(int idAlojamiento)
        {
            try
            {
                using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    string query = @"SELECT id_habitacion, nombre , id_idioma
                             FROM [ViajeVDT].[dbo].[alojamiento_habitacion] 
                             WHERE id_alojamiento = @idAlojamiento";
                    var habitaciones = await connection.QueryAsync<HabitacionViewModel>(query, new { idAlojamiento });
                    ViewBag.Habitaciones = habitaciones.ToList();
                    ViewBag.IdAlojamiento = idAlojamiento;
                }
                return View("Create");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error: {ex.Message}");
                return View("Create");
            }
        }
        [HttpGet]
        public async Task<IActionResult> DetallesHabitacion(int idHabitacion)
        {
            try
            {
                using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    string query = @"SELECT id_habitacion, nombre, id_alojamiento, id_idioma, id_tipo_habitacion, codigo, grupo, nota
                             FROM [ViajeVDT].[dbo].[alojamiento_habitacion] 
                             WHERE id_habitacion = @idHabitacion";
                    var habitacion = await connection.QueryFirstOrDefaultAsync<HabitacionViewModel>(query, new { idHabitacion });
                    if (habitacion == null)
                    {
                        return NotFound();
                    }
                    CrearCarpetas(habitacion.Id_Alojamiento, habitacion.Id_Habitacion);
                    var incrementaciones = await ObtenerIntegraciones(habitacion.Id_Alojamiento);
                    var imagenesDisponibles = new List<ImagenIntegracionViewModel>();
                    foreach (var idIncrementacion in incrementaciones)
                    {
                        string carpetaIncrementacion = Path.Combine(@"C:\inetpub\wwwroot\fotosVacacional\imagenes\hotel", idIncrementacion.ToString());
                        if (Directory.Exists(carpetaIncrementacion))
                        {
                            string[] archivosImagen = Directory.GetFiles(carpetaIncrementacion, "*.jpg");
                            foreach (var archivo in archivosImagen)
                            {
                                imagenesDisponibles.Add(new ImagenIntegracionViewModel
                                {
                                    IdIncrementacion = idIncrementacion,
                                    NombreArchivo = Path.GetFileName(archivo),
                                    RutaCompleta = archivo
                                });
                            }
                        }
                    }
                    ViewBag.ImagenesDisponibles = imagenesDisponibles;
                    ViewBag.ImagenPrincipal = null;
                    return View("DetallesHabitacion", habitacion);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error: {ex.Message}");
                return View("Error");
            }
        }
        private void CrearCarpetas(int idAlojamiento, int idHabitacion)
        {
            string carpetaRaiz = @"C:\inetpub\wwwroot\fotosVacacional\imagenes\hotel";
            string carpetaAlojamiento = Path.Combine(carpetaRaiz, idAlojamiento.ToString());
            if (!Directory.Exists(carpetaAlojamiento))
            {
                Directory.CreateDirectory(carpetaAlojamiento);
            }
            string carpetaHabitacion = Path.Combine(carpetaAlojamiento, idHabitacion.ToString());
            if (!Directory.Exists(carpetaHabitacion))
            {
                Directory.CreateDirectory(carpetaHabitacion);
            }
            ViewBag.Message = $"Carpetas creadas o existentes en: {carpetaAlojamiento}\\{idHabitacion}";
        }
        [HttpPost]
        public async Task<IActionResult> MostrarImagenes(int idAlojamiento, int idHabitacion)
        {
            string carpetaRaiz = @"C:\inetpub\wwwroot\fotosVacacional\imagenes\hotel";
            string carpetaHabitacion = Path.Combine(carpetaRaiz, idAlojamiento.ToString(), idHabitacion.ToString());
            try
            {
                using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    string query = @"SELECT id_habitacion, nombre, id_alojamiento, id_idioma, id_tipo_habitacion, codigo, grupo, nota
                             FROM [ViajeVDT].[dbo].[alojamiento_habitacion] 
                             WHERE id_habitacion = @idHabitacion";
                    var habitacion = await connection.QueryFirstOrDefaultAsync<HabitacionViewModel>(query, new { idHabitacion });
                    if (habitacion == null)
                    {
                        return NotFound();
                    }
                    if (!Directory.Exists(carpetaHabitacion))
                    {
                        ModelState.AddModelError(string.Empty, "No se encontró la carpeta con las imágenes.");
                        return View("DetallesHabitacion", habitacion);
                    }
                    string[] imagenes = Directory.GetFiles(carpetaHabitacion, "*.jpg");
                    List<string> rutasImagenes = new List<string>();
                    foreach (var imagen in imagenes)
                    {
                        byte[] imageBytes = System.IO.File.ReadAllBytes(imagen);
                        string base64String = Convert.ToBase64String(imageBytes);
                        rutasImagenes.Add($"data:image/jpg;base64,{base64String}");
                    }
                    ViewBag.Imagenes = rutasImagenes;
                    return View("DetallesHabitacion", habitacion);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error: {ex.Message}");
                return View("DetallesHabitacion");
            }
        }
        private async Task<List<string>> ObtenerImagenesIntegracion(int idIntegracion)
        {
            string carpetaIntegracion = Path.Combine(@"C:\inetpub\wwwroot\fotosVacacional\imagenes\hotel", idIntegracion.ToString());

            List<string> imagenesDisponibles = new List<string>();

            if (Directory.Exists(carpetaIntegracion))
            {
                string[] archivosImagen = Directory.GetFiles(carpetaIntegracion, "*.jpg");

                foreach (var archivo in archivosImagen)
                {
                    imagenesDisponibles.Add(archivo);
                }
            }

            return imagenesDisponibles;
        }

        [HttpPost]
        public async Task<IActionResult> CargarImagenIntegracion(IFormFile imagen, int idAlojamiento, int idHabitacion)
        {
            if (imagen != null && imagen.Length > 0)
            {
                try
                {
                    // Ruta de destino para guardar la imagen seleccionada
                    string carpetaDestino = Path.Combine(@"C:\inetpub\wwwroot\fotosVacacional\imagenes\hotel", idAlojamiento.ToString(), idHabitacion.ToString());

                    // Verificar si la carpeta existe, si no, crearla
                    if (!Directory.Exists(carpetaDestino))
                    {
                        Directory.CreateDirectory(carpetaDestino);
                    }

                    // Crear la ruta de destino completa con el nombre del archivo seleccionado
                    string rutaDestino = Path.Combine(carpetaDestino, imagen.FileName);

                    // Guardar la imagen en la ruta de destino
                    using (var fileStream = new FileStream(rutaDestino, FileMode.Create))
                    {
                        await imagen.CopyToAsync(fileStream);
                    }

                    ViewBag.Message = $"Imagen copiada exitosamente a {rutaDestino}";
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Error al copiar la imagen: {ex.Message}");
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Por favor, seleccione una imagen válida.");
            }

            return RedirectToAction("DetallesHabitacion", new { idHabitacion = idHabitacion });
        }





        // Método para copiar una imagen seleccionada desde la carpeta de integración a la carpeta del alojamiento/habitación
        [HttpPost]
        public IActionResult CopiarImagenSeleccionada(string rutaImagenSeleccionada, int idAlojamiento, int idHabitacion)
        {
            // Ruta donde se guardará la imagen seleccionada
            string carpetaDestino = Path.Combine(@"C:\Users\pc\Desktop\Alojamiento", idAlojamiento.ToString(), idHabitacion.ToString());

            // Verificar si la carpeta de destino existe
            if (!Directory.Exists(carpetaDestino))
            {
                Directory.CreateDirectory(carpetaDestino);
            }

            try
            {
                // Copiar la imagen seleccionada a la carpeta de destino
                string nombreArchivo = Path.GetFileName(rutaImagenSeleccionada);
                string rutaDestino = Path.Combine(carpetaDestino, nombreArchivo);

                System.IO.File.Copy(rutaImagenSeleccionada, rutaDestino, overwrite: true);

                ViewBag.Message = $"Imagen copiada exitosamente a la carpeta {rutaDestino}";
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error al copiar la imagen: {ex.Message}");
            }

            return View("DetallesHabitacion");
        }

        private async Task<List<int>> ObtenerIntegraciones(int idAlojamiento)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                string query = @"SELECT id_integracion FROM [ViajeVDT].[dbo].[alojamiento_integracion3] 
                         WHERE id_alojamiento = @idAlojamiento";

                var integraciones = await connection.QueryAsync<int>(query, new { idAlojamiento });
                return integraciones.ToList();
            }
        }



        [HttpPost]
        public IActionResult CopiarImagenesSeleccionadas(int idAlojamiento, int idHabitacion, string[] rutasImagenes)
        {
            if (rutasImagenes == null || rutasImagenes.Length == 0)
            {
                ModelState.AddModelError(string.Empty, "No se seleccionaron imágenes para copiar.");
                return RedirectToAction("DetallesHabitacion", new { idHabitacion = idHabitacion });
            }

            string carpetaDestino = Path.Combine(@"C:\Users\pc\Desktop\Alojamiento", idAlojamiento.ToString(), idHabitacion.ToString());

            if (!Directory.Exists(carpetaDestino))
            {
                Directory.CreateDirectory(carpetaDestino);
            }

            foreach (var rutaImagen in rutasImagenes)
            {
                try
                {
                    string nombreArchivo = Path.GetFileName(rutaImagen);
                    string rutaDestino = Path.Combine(carpetaDestino, nombreArchivo);

                    System.IO.File.Copy(rutaImagen, rutaDestino, overwrite: true);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Error al copiar la imagen {rutaImagen}: {ex.Message}");
                }
            }

            ViewBag.Message = "Imágenes copiadas exitosamente.";

            return RedirectToAction("DetallesHabitacion", new { idHabitacion = idHabitacion });
        }

        [HttpPost]
        public async Task<IActionResult> CargarImagenPrincipal(IFormFile imagenPrincipal, int idAlojamiento, int idHabitacion)
        {
            if (imagenPrincipal != null && imagenPrincipal.Length > 0)
            {
                try
                {
                    // Ruta de destino para guardar la imagen principal seleccionada
                    string carpetaDestino = Path.Combine(@"C:\Users\pc\Desktop\Alojamiento", idAlojamiento.ToString(), idHabitacion.ToString());

                    // Verificar si la carpeta existe, si no, crearla
                    if (!Directory.Exists(carpetaDestino))
                    {
                        Directory.CreateDirectory(carpetaDestino);
                    }

                    // Crear la ruta de destino completa con el nombre específico para la imagen principal
                    string rutaDestino = Path.Combine(carpetaDestino, "principal.jpg");

                    // Guardar la imagen en la ruta de destino
                    using (var fileStream = new FileStream(rutaDestino, FileMode.Create))
                    {
                        await imagenPrincipal.CopyToAsync(fileStream);
                    }

                    ViewBag.Message = $"Imagen principal cargada exitosamente en {rutaDestino}";
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Error al cargar la imagen principal: {ex.Message}");
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Por favor, selecciona una imagen válida para la imagen principal.");
            }

            // Redirigir a la vista de detalles para mostrar las imágenes cargadas
            return RedirectToAction("DetallesHabitacion", new { idHabitacion = idHabitacion });
        }


        [HttpPost]
        public async Task<IActionResult> MostrarImagenPrincipal(int idAlojamiento, int idHabitacion)
        {

            try
            {
                using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    // Obtener los detalles de la habitación nuevamente para pasarlo al View
                    string query = @"SELECT id_habitacion, nombre, id_alojamiento, id_idioma, id_tipo_habitacion, codigo, grupo, nota
                             FROM [ViajeVDT].[dbo].[alojamiento_habitacion] 
                             WHERE id_habitacion = @idHabitacion";

                    var habitacion = await connection.QueryFirstOrDefaultAsync<HabitacionViewModel>(query, new { idHabitacion });
                    if (habitacion == null)
                    {
                        return NotFound(); // Si no se encuentra la habitación
                    }
                    // Ruta donde debería estar la imagen principal
                    string carpetaPrincipal = Path.Combine(@"C:\Users\pc\Desktop\Alojamiento", idAlojamiento.ToString(), idHabitacion.ToString(), "principal.jpg");

                    if (System.IO.File.Exists(carpetaPrincipal))
                    {
                        byte[] imageBytes = System.IO.File.ReadAllBytes(carpetaPrincipal);
                        string base64String = Convert.ToBase64String(imageBytes);
                        ViewBag.ImagenPrincipal = $"data:image/jpg;base64,{base64String}";
                    }
                    else
                    {
                        ViewBag.ImagenPrincipal = null;
                    }
                    return View("DetallesHabitacion", habitacion);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error: {ex.Message}");
                return View("Error");
            }
        }
        public class HabitacionViewModel
        {
            public int Id_Habitacion { get; set; }
            public string Nombre { get; set; }
            public string Id_Idioma { get; set; }
            public string Id_Tipo_Habitacion { get; set; }
            public string Codigo { get; set; }
            public string Grupo { get; set; }
            public string Nota { get; set; }
            public int Id_Alojamiento { get; set; }

        }
        public class ApiResponse
        {
            public Product Product { get; set; }
        }
        public class Product
        {
            public List<Image> ImageList { get; set; }
        }
        public class Image
        {
            public string Value { get; set; }
            public string Tipo { get; set; }
        }
        public class ImagenIntegracionViewModel
        {
            public int IdIncrementacion { get; set; }
            public string NombreArchivo { get; set; }
            public string RutaCompleta { get; set; }
        }
    }
}
