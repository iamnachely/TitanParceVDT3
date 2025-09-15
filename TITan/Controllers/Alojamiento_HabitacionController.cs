using Common.Data.Entities;
using Dapper;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using TITan.Helpers;
using TITan.Models;
using X.PagedList;
using X.PagedList.Extensions;
using iTextSharpText = iTextSharp.text;
using OpenXmlWord = DocumentFormat.OpenXml.Wordprocessing;

namespace TITan.Controllers
{
    [Authorize]
    public class Alojamiento_HabitacionController : Controller
    {
        private readonly IRepository<Alojamiento_Habitacion> _alojamiento_habitacionrepository;
        private readonly IRepository<Alojamiento> _alojamientoRepository;
        private readonly IRepository<Idioma> _idiomaRepository;
        private readonly ILogger<Alojamiento_HabitacionController> _logger;
        private readonly IConfiguration _configuration;
        private readonly IRepository<Tipo_Habitacion> _tipo_habitacionrepository;
        private readonly string _connectionString;
        public Alojamiento_HabitacionController(
            IRepository<Alojamiento_Habitacion> alojamiento_habitacionrepository,
            IRepository<Alojamiento> alojamientoRepository,
            IRepository<Idioma> idiomaRepository,
            ILogger<Alojamiento_HabitacionController> logger,
            IConfiguration configuration,
            IRepository<Tipo_Habitacion> tipo_habitacionrepository

        )
        {
            _alojamiento_habitacionrepository = alojamiento_habitacionrepository;
            _alojamientoRepository = alojamientoRepository;
            _idiomaRepository = idiomaRepository;
            _logger = logger;
            _configuration = configuration;
            _tipo_habitacionrepository = tipo_habitacionrepository;
        }
        public async Task<IActionResult> Index(
           int? page,
           int? idAlojamiento,
           int? idHabitacion,
           string? codigo,
           string? nombre,
               string? codigoNewblue,   // ← nuevo
    string? nombreNewblue,   // ← nuevo
           int pageSize = 5)
        {
            // 👇 Detectar si es búsqueda
            bool esBusqueda = idAlojamiento.HasValue || idHabitacion.HasValue || !string.IsNullOrWhiteSpace(codigo) || !string.IsNullOrWhiteSpace(nombre);

            if (esBusqueda)
            {
                page = 1;
                pageSize = int.MaxValue;
            }
            else
            {
                if (pageSize == 0)
                    pageSize = 5;
            }

            ViewBag.pageSize = pageSize;
            ViewBag.IdAlojamiento = idAlojamiento;
            ViewBag.IdHabitacion = idHabitacion;
            ViewBag.Codigo = codigo;
            ViewBag.Nombre = nombre;
            ViewBag.CodigoNewblue = codigoNewblue;
            ViewBag.NombreNewblue = nombreNewblue;


            var alojamientos = await _alojamientoRepository.GetAllAsync();
            ViewBag.Alojamientos = alojamientos
                .Where(a => a.Id_Idioma == "ES")
                .Select(a => new SelectListItem
                {
                    Value = a.Id_Alojamiento.ToString(),
                    Text = $"{a.Id_Alojamiento} - {a.Nombre}"
                })
                .ToList();

            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                var parametros = new DynamicParameters();
                var where = new StringBuilder("WHERE 1=1");

                if (idAlojamiento.HasValue)
                {
                    where.Append(" AND Id_Alojamiento = @IdAlojamiento");
                    parametros.Add("@IdAlojamiento", idAlojamiento);
                }

                if (idHabitacion.HasValue)
                {
                    where.Append(" AND Id_Habitacion = @IdHabitacion");
                    parametros.Add("@IdHabitacion", idHabitacion);
                }

                if (!string.IsNullOrWhiteSpace(codigo))
                {
                    where.Append(" AND LOWER(Codigo) LIKE @Codigo");
                    parametros.Add("@Codigo", $"%{codigo.ToLower()}%");
                }

                if (!string.IsNullOrWhiteSpace(nombre))
                {
                    where.Append(" AND LOWER(Nombre) LIKE @Nombre");
                    parametros.Add("@Nombre", $"%{nombre.ToLower()}%");
                }

                if (!string.IsNullOrWhiteSpace(codigoNewblue))
                {
                    where.Append(" AND LOWER(Codigo_Newblue) LIKE @CodigoNewblue");
                    parametros.Add("@CodigoNewblue", $"%{codigoNewblue.ToLower()}%");
                }

                if (!string.IsNullOrWhiteSpace(nombreNewblue))
                {
                    where.Append(" AND LOWER(Nombre_Newblue) LIKE @NombreNewblue");
                    parametros.Add("@NombreNewblue", $"%{nombreNewblue.ToLower()}%");
                }


                var offset = ((page ?? 1) - 1) * pageSize;
                parametros.Add("@offset", offset);
                parametros.Add("@pageSize", pageSize);

                var query = $@"
            SELECT * FROM alojamiento_habitacion
            {where}
            ORDER BY Id_Habitacion
            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;

            SELECT COUNT(*) FROM alojamiento_habitacion {where};";

                using var multi = await connection.QueryMultipleAsync(query, parametros);
                var results = (await multi.ReadAsync<Alojamiento_Habitacion>()).ToList();
                var totalCount = await multi.ReadFirstAsync<int>();

                var viewModelList = results.Select(r => new Alojamiento_HabitacionViewModel
                {
                    Id_Alojamiento = r.Id_Alojamiento,
                    Id_Habitacion = r.Id_Habitacion,
                    Id_Idioma = r.Id_Idioma,
                    Id_Tipo_Habitacion = r.Id_Tipo_Habitacion,
                    Codigo = r.Codigo,
                    Nombre = r.Nombre,
                    Grupo = r.Grupo,
                    Nota = r.Nota,
                    Precio = (decimal?)r.Precio,
                    Codigo_Newblue = r.Codigo_NewBlue,
                    Nombre_Newblue = r.Nombre_Newblue
                }).ToList();

                var pagedList = new StaticPagedList<Alojamiento_HabitacionViewModel>(
                    viewModelList, page ?? 1, pageSize, totalCount);

                return View(pagedList);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al listar alojamientos: {ex.Message}");
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Ocurrió un error al cargar las habitaciones.";
                return RedirectToAction("Index");
            }
        }





        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var ultimoIdHabitacion = await ObtenerUltimoIdHabitacion();
            var tipos = await _tipo_habitacionrepository.GetAllAsync();
            var idiomas = await _idiomaRepository.GetAllAsync();
            var alojamientos = await _alojamientoRepository.GetAllAsync();

            var model = new Alojamiento_HabitacionViewModel
            {
                Id_Habitacion = ultimoIdHabitacion,
                Grupo = ultimoIdHabitacion,
                Precio = 0, // ✅ Asignación por defecto
                Alojamientos = new SelectList(
                    alojamientos.Where(a => a.Id_Idioma == "ES")
                                .Select(a => new {
                                    Id_Alojamiento = a.Id_Alojamiento,
                                    Nombre = $"{a.Id_Alojamiento} - {a.Nombre}"
                                }),
                    "Id_Alojamiento",
                    "Nombre"
                ),
                Tipos_Habitacion = new SelectList(
                    tipos.Where(t => t.Id_Idioma == "ES")
                         .DistinctBy(t => t.Id_Tipo_Habitacion),
                    "Id_Tipo_Habitacion",
                    "Id_Tipo_Habitacion"
                )
            };

            return View("Create", model);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Alojamiento_HabitacionViewModel model)
        {
            System.Diagnostics.Debug.WriteLine("🟨 Entró al POST Create");

            ModelState.Remove("Id_Idioma");

            if (!ModelState.IsValid)
            {
                System.Diagnostics.Debug.WriteLine("❌ ModelState inválido");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    System.Diagnostics.Debug.WriteLine("🔴 Error: " + error.ErrorMessage);

                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Campos inválidos: " + string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                await CargarSelectsHabitacion(model);
                return View("Create", model);
            }

            try
            {
                var nuevoIdHabitacion = await ObtenerUltimoIdHabitacion();

                var notasPorIdioma = new Dictionary<string, string?>
        {
            { "ES", model.Nota_ES },
            { "EX", model.Nota_EX },
            { "FR", model.Nota_FR },
            { "US", model.Nota_US },
            { "IT", model.Nota_IT },
            { "PT", model.Nota_PT },
            { "RO", model.Nota_RO }
        };

                foreach (var idioma in notasPorIdioma.Keys)
                {
                    var habitacion = new Alojamiento_Habitacion
                    {
                        Id_Alojamiento = model.Id_Alojamiento ?? 0,
                        Id_Habitacion = nuevoIdHabitacion,
                        Id_Idioma = idioma,
                        Id_Tipo_Habitacion = model.Id_Tipo_Habitacion,
                        Codigo = model.Codigo,
                        Nombre = model.Nombre,
                        Grupo = model.Id_Habitacion ?? 0,
                        Nota = notasPorIdioma[idioma] ?? "",
                        Codigo_NewBlue = model.Codigo_Newblue ?? "",
                        Nombre_Newblue = model.Nombre_Newblue ?? "",
                        Precio = (double)model.Precio
                    };

                    await _alojamiento_habitacionrepository.AgregarAsync(habitacion);
                }

                // ✅ Subida de imágenes ROOM
                if (model.ImagenesRoom != null && model.ImagenesRoom.Count > 0)
                {
                    string rutaBase = @"C:\inetpub\wwwroot\photosVacacional\imagenes\hotel";
                   // string rutaBase = @"C:\Users\nrodriguez\Desktop\Imagenes";
                    string carpetaAlojamiento = Path.Combine(rutaBase, model.Id_Alojamiento.ToString());
                    string carpetaRoom = Path.Combine(carpetaAlojamiento, "ROOM");

                    // Crear carpeta Alojamiento si no existe
                    if (!Directory.Exists(carpetaAlojamiento))
                        Directory.CreateDirectory(carpetaAlojamiento);

                    // Crear carpeta ROOM si no existe
                    if (!Directory.Exists(carpetaRoom))
                        Directory.CreateDirectory(carpetaRoom);

                    // Buscar número máximo existente de imágenes tipo room_#
                    var existentes = Directory.GetFiles(carpetaRoom, "room_*")
                        .Select(f => Path.GetFileNameWithoutExtension(f))
                        .Select(nombre => {
                            var partes = nombre.Split('_');
                            return partes.Length == 2 && int.TryParse(partes[1], out var n) ? n : 0;
                        }).ToList();

                    int contadorRoom = (existentes.Any() ? existentes.Max() : 0) + 1;

                    foreach (var imagen in model.ImagenesRoom)
                    {
                        if (imagen.Length > 0)
                        {
                            string extension = Path.GetExtension(imagen.FileName);
                            string nombreArchivoRoom = $"room_{contadorRoom}{extension}";
                            string rutaRoom = Path.Combine(carpetaRoom, nombreArchivoRoom);

                            using (var stream = new FileStream(rutaRoom, FileMode.Create))
                            {
                                await imagen.CopyToAsync(stream);
                            }

                            contadorRoom++;
                        }
                    }
                }

                TempData["AlertaTipo"] = "success";
                TempData["AlertaMensaje"] = "¡Habitación creada exitosamente en los 7 idiomas!";

                var nuevoModel = new Alojamiento_HabitacionViewModel
                {
                    Id_Habitacion = await ObtenerUltimoIdHabitacion(),
                    Id_Alojamiento = model.Id_Alojamiento,
                    Precio = model.Precio
                };

                await CargarSelectsHabitacion(nuevoModel);
                ModelState.Clear();
                return View("Create", nuevoModel);
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Debug.WriteLine("❌ SQL Error: " + ex.Message);
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Error en la base de datos: " + ex.Message;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("❌ Error general: " + ex.Message);
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Ocurrió un error inesperado: " + ex.Message;
            }

            await CargarSelectsHabitacion(model);
            return View("Create", model);
        }



        private async Task CargarSelectsHabitacion(Alojamiento_HabitacionViewModel model)
        {
            var tipos = await _tipo_habitacionrepository.GetAllAsync();
            var alojamientos = await _alojamientoRepository.GetAllAsync();

            model.Alojamientos = new SelectList(
                alojamientos
                    .Where(a => a.Id_Idioma == "ES")
                    .Select(a => new {
                        Id_Alojamiento = a.Id_Alojamiento,
                        Nombre = $"{a.Id_Alojamiento} - {a.Nombre}"
                    }),
                "Id_Alojamiento",
                "Nombre"
            );

            model.Tipos_Habitacion = new SelectList(
                tipos
                    .Where(t => t.Id_Idioma == "ES")
                    .Select(t => new { t.Id_Tipo_Habitacion }) // solo muestra el código
                    .Distinct(),
                "Id_Tipo_Habitacion",
                "Id_Tipo_Habitacion"
            );
        }
  
        


        private async Task<int> ObtenerUltimoIdHabitacion()
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            var query = "SELECT ISNULL(MAX(id_habitacion), 0) + 1 FROM alojamiento_habitacion";
            return await connection.ExecuteScalarAsync<int>(query);
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubirImagenesRoom(int Id_Alojamiento, List<IFormFile> ImagenesRoom)
        {
            try
            {
                if (ImagenesRoom == null || ImagenesRoom.Count == 0)
                {
                    TempData["AlertaTipo"] = "error";
                    TempData["AlertaMensaje"] = "Debes seleccionar al menos una imagen para subir.";
                    return RedirectToAction("Index");
                }

                string rutaBase = @"C:\inetpub\wwwroot\photosVacacional\imagenes\hotel";
                // string rutaBase = @"C:\Users\nrodriguez\Desktop\Imagenes";
                string carpetaAlojamiento = Path.Combine(rutaBase, Id_Alojamiento.ToString());
                string carpetaRoom = Path.Combine(carpetaAlojamiento, "ROOM");

                if (!Directory.Exists(carpetaAlojamiento))
                    Directory.CreateDirectory(carpetaAlojamiento);

                if (!Directory.Exists(carpetaRoom))
                    Directory.CreateDirectory(carpetaRoom);

                var existentes = Directory.GetFiles(carpetaRoom, "room_*")
                    .Select(f => Path.GetFileNameWithoutExtension(f))
                    .Select(nombre => {
                        var partes = nombre.Split('_');
                        return partes.Length == 2 && int.TryParse(partes[1], out var n) ? n : 0;
                    }).ToList();

                int contadorRoom = (existentes.Any() ? existentes.Max() : 0) + 1;

                foreach (var imagen in ImagenesRoom)
                {
                    if (imagen.Length > 0)
                    {
                        string extension = Path.GetExtension(imagen.FileName);
                        string nombreArchivoRoom = $"room_{contadorRoom}{extension}";
                        string rutaRoom = Path.Combine(carpetaRoom, nombreArchivoRoom);

                        using (var stream = new FileStream(rutaRoom, FileMode.Create))
                        {
                            await imagen.CopyToAsync(stream);
                        }

                        contadorRoom++;
                    }
                }

                TempData["AlertaTipo"] = "success";
                TempData["AlertaMensaje"] = "¡Imágenes ROOM subidas correctamente!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = $"Error al subir imágenes: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

















        [HttpGet]
        public async Task<IActionResult> GetIdiomas()
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            var idiomas = await connection.QueryAsync("SELECT id_idioma, nombre FROM idioma");
            return Json(idiomas);
        }

        [HttpPost]
        public async Task<IActionResult> CrearTipoHabitacion([FromForm] Tipo_HabitacionViewModel model)
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            var query = "INSERT INTO tipo_habitacion (id_idioma, id_tipo_habitacion) VALUES (@Id_Idioma, @Id_Tipo_Habitacion)";
            await connection.ExecuteAsync(query, model);
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> ListaTipoHabitacion(int page = 1, string search = "")
        {
            int pageSize = 5;
            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

            var where = "WHERE 1=1";
            if (!string.IsNullOrWhiteSpace(search))
                where += " AND (id_tipo_habitacion LIKE @search OR id_idioma LIKE @search)";

            var totalQuery = $"SELECT COUNT(*) FROM tipo_habitacion {where}";
            var total = await connection.ExecuteScalarAsync<int>(totalQuery, new { search = $"%{search}%" });

            var query = $@"
        SELECT th.id_tipo_habitacion, th.id_idioma, i.nombre
        FROM tipo_habitacion th
        LEFT JOIN idioma i ON i.id_idioma = th.id_idioma
        {where}
        ORDER BY th.id_tipo_habitacion
        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";

            var result = await connection.QueryAsync(query, new
            {
                offset = (page - 1) * pageSize,
                pageSize,
                search = $"%{search}%"
            });

            Response.Headers["X-Total-Pages"] = ((int)Math.Ceiling((double)total / pageSize)).ToString();
            return PartialView("_TipoHabitacionRows", result);
        }


















        [HttpGet]
        public JsonResult ListarImagenesRoom(int id)
        {
            try
            {
                // string rutaBase = @"C:\Users\nrodriguez\Desktop\Imagenes";
                string rutaBase = @"C:\inetpub\wwwroot\photosVacacional\imagenes\hotel";
                string carpetaRoom = Path.Combine(rutaBase, id.ToString(), "ROOM");

                if (!Directory.Exists(carpetaRoom))
                    return Json(new { exito = false });

                var imagenes = Directory.GetFiles(carpetaRoom)
                                        .Select(f => Path.GetFileName(f))
                                        .ToList();

                return Json(new { exito = true, imagenes });
            }
            catch
            {
                return Json(new { exito = false });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarImagenesSeleccionadas(int Id_Alojamiento, string NombresImagenes)
        {
            try
            {
                // string rutaBase = @"C:\Users\nrodriguez\Desktop\Imagenes";
                string rutaBase = @"C:\inetpub\wwwroot\photosVacacional\imagenes\hotel";
                string carpetaRoom = Path.Combine(rutaBase, Id_Alojamiento.ToString(), "ROOM");

                if (!Directory.Exists(carpetaRoom))
                {
                    TempData["AlertaTipo"] = "error";
                    TempData["AlertaMensaje"] = "No se encontró la carpeta ROOM.";
                    return RedirectToAction("Index");
                }

                var imagenes = NombresImagenes?.Split('|', StringSplitOptions.RemoveEmptyEntries);
                int eliminadas = 0;

                if (imagenes != null)
                {
                    foreach (var nombre in imagenes)
                    {
                        var ruta = Path.Combine(carpetaRoom, nombre);
                        if (System.IO.File.Exists(ruta))
                        {
                            System.IO.File.Delete(ruta);
                            eliminadas++;
                        }
                    }
                }

                TempData["AlertaTipo"] = "success";
                TempData["AlertaMensaje"] = $"Se eliminaron {eliminadas} imagen(es) ROOM del alojamiento {Id_Alojamiento}.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = $"Error al eliminar imágenes: {ex.Message}";
                return RedirectToAction("Index");
            }
        }











     






































        // Acción para exportar a CSV
        public async Task<IActionResult> DescargarAlojamiento_HabitacionCsv()
        {
            try
            {
                var alojamiento_habitacion = await _alojamiento_habitacionrepository.GetAllAsync();

                var csv = new StringBuilder();
                csv.AppendLine("Id_Alojamiento,Id_Habitacion,Id_Idioma,Id_Tipo_Habitacion,Codigo,Nombre,Grupo,Precio");

                foreach (var item in alojamiento_habitacion)
                {
                    csv.AppendLine($"{item.Id_Alojamiento},{item.Id_Habitacion},{item.Id_Idioma},{item.Id_Tipo_Habitacion},{item.Codigo},{item.Nombre},{item.Grupo},{item.Precio}");
                }

                var bytes = Encoding.UTF8.GetBytes(csv.ToString());
                var result = new FileContentResult(bytes, "text/csv")
                {
                    FileDownloadName = "Alojamiento_Habitacion.csv"
                };

                return result;
            }
            catch (Exception ex)
            {
                // Manejo de errores
                return BadRequest("Ocurrió un error al generar el archivo CSV.");
            }
        }


        public async Task<IActionResult> DescargarAlojamiento_HabitacionPdf()
        {
            try
            {
                var alojamientos = await _alojamiento_habitacionrepository.GetAllAsync();

                using (var memoryStream = new MemoryStream())
                {
                    // Crear un documento PDF
                    var document = new iTextSharpText.Document();
                    PdfWriter.GetInstance(document, memoryStream);
                    document.Open();

                    // Título del documento
                    document.Add(new iTextSharpText.Paragraph("Lista de Alojamientos Habitación"));
                    document.Add(new iTextSharpText.Paragraph(" ")); // Espacio en blanco

                    // Crear una tabla PDF con columnas según los campos requeridos
                    PdfPTable table = new PdfPTable(7);
                    table.AddCell("Id Alojamiento");
                    table.AddCell("Id Habitación");
                    table.AddCell("Id Idioma");
                    table.AddCell("Id Tipo Habitación");
                    table.AddCell("Codigo");
                    table.AddCell("Nombre");
                    table.AddCell("Grupo");

                    // Añadir datos de la lista de alojamientos a la tabla
                    foreach (var alojamiento in alojamientos)
                    {
                        table.AddCell(alojamiento.Id_Alojamiento.ToString());
                        table.AddCell(alojamiento.Id_Habitacion.ToString());
                        table.AddCell(alojamiento.Id_Idioma);
                        table.AddCell(alojamiento.Id_Tipo_Habitacion);
                        table.AddCell(alojamiento.Codigo);
                        table.AddCell(alojamiento.Nombre);
                        table.AddCell(alojamiento.Grupo.ToString());
                    }

                    // Agregar la tabla al documento
                    document.Add(table);
                    document.Close();

                    var bytes = memoryStream.ToArray();
                    return File(bytes, "application/pdf", "Alojamientos_Habitacion.pdf");
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores
                return BadRequest("Ocurrió un error al generar el archivo PDF.");
            }
        }




        public async Task<IActionResult> DescargarAlojamiento_HabitacionWord()
        {
            try
            {
                var alojamientos = await _alojamiento_habitacionrepository.GetAllAsync();

                using (var memoryStream = new MemoryStream())
                {
                    // Crear el documento de Word
                    using (WordprocessingDocument wordDocument = WordprocessingDocument.Create(memoryStream, WordprocessingDocumentType.Document, true))
                    {
                        MainDocumentPart mainPart = wordDocument.AddMainDocumentPart();
                        mainPart.Document = new OpenXmlWord.Document();
                        OpenXmlWord.Body body = new OpenXmlWord.Body();

                        // Título del documento
                        body.Append(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text("Lista de Alojamientos Habitación"))));
                        body.Append(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text(" ")))); // Espacio en blanco

                        // Crear la tabla
                        var table = new OpenXmlWord.Table();

                        // Definir las propiedades de la tabla
                        var tableProperties = new OpenXmlWord.TableProperties(
                            new OpenXmlWord.TableBorders(
                                new OpenXmlWord.TopBorder { Val = OpenXmlWord.BorderValues.Single, Size = 6 },
                                new OpenXmlWord.BottomBorder { Val = OpenXmlWord.BorderValues.Single, Size = 6 },
                                new OpenXmlWord.LeftBorder { Val = OpenXmlWord.BorderValues.Single, Size = 6 },
                                new OpenXmlWord.RightBorder { Val = OpenXmlWord.BorderValues.Single, Size = 6 },
                                new OpenXmlWord.InsideHorizontalBorder { Val = OpenXmlWord.BorderValues.Single, Size = 6 },
                                new OpenXmlWord.InsideVerticalBorder { Val = OpenXmlWord.BorderValues.Single, Size = 6 }
                            )
                        );

                        table.AppendChild(tableProperties);

                        // Crear la fila de encabezado
                        var headerRow = new OpenXmlWord.TableRow();
                        headerRow.Append(
                            new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text("Id Alojamiento")))),
                            new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text("Id Habitación")))),
                            new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text("Id Idioma")))),
                            new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text("Id Tipo Habitación")))),
                            new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text("Codigo")))),
                            new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text("Nombre")))),
                            new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text("Grupo"))))
                        );
                        table.Append(headerRow);

                        // Agregar los datos de `Alojamiento_Habitacion` a la tabla
                        foreach (var alojamiento in alojamientos)
                        {
                            var dataRow = new OpenXmlWord.TableRow();
                            dataRow.Append(
                                new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text(alojamiento.Id_Alojamiento.ToString())))),
                                new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text(alojamiento.Id_Habitacion.ToString())))),
                                new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text(alojamiento.Id_Idioma)))),
                                new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text(alojamiento.Id_Tipo_Habitacion)))),
                                new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text(alojamiento.Codigo)))),
                                new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text(alojamiento.Nombre)))),
                                new OpenXmlWord.TableCell(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text(alojamiento.Grupo.ToString()))))
                            );
                            table.Append(dataRow);
                        }

                        // Agregar la tabla al cuerpo del documento
                        body.Append(table);
                        mainPart.Document.Append(body);
                        mainPart.Document.Save();
                    }

                    var bytes = memoryStream.ToArray();
                    return File(bytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "Alojamientos_Habitacion.docx");
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores
                return BadRequest("Ocurrió un error al generar el archivo de Word.");
            }
        }






        [HttpGet]
        public async Task<IActionResult> Editar(int idHabitacion)
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            var query = "SELECT * FROM alojamiento_habitacion WHERE id_habitacion = @id";
            var habitaciones = (await connection.QueryAsync<Alojamiento_Habitacion>(query, new { id = idHabitacion })).ToList();

            if (!habitaciones.Any())
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "No se encontró la habitación.";
                return RedirectToAction("Index");
            }

            var habitacionES = habitaciones.FirstOrDefault(h => h.Id_Idioma == "ES");

            var model = new Alojamiento_HabitacionViewModel
            {
                Id_Habitacion = habitacionES.Id_Habitacion,
                Id_Alojamiento = habitacionES.Id_Alojamiento,
                Id_Tipo_Habitacion = habitacionES.Id_Tipo_Habitacion,
                Codigo = habitacionES.Codigo,
                Nombre = habitacionES.Nombre,
                Grupo = habitacionES.Grupo,
                Precio = (decimal?)habitacionES.Precio,
                Codigo_Newblue = habitacionES.Codigo_NewBlue,
                Nombre_Newblue = habitacionES.Nombre_Newblue,
                Nota_ES = habitaciones.FirstOrDefault(h => h.Id_Idioma == "ES")?.Nota,
                Nota_EX = habitaciones.FirstOrDefault(h => h.Id_Idioma == "EX")?.Nota,
                Nota_FR = habitaciones.FirstOrDefault(h => h.Id_Idioma == "FR")?.Nota,
                Nota_IT = habitaciones.FirstOrDefault(h => h.Id_Idioma == "IT")?.Nota,
                Nota_PT = habitaciones.FirstOrDefault(h => h.Id_Idioma == "PT")?.Nota,
                Nota_RO = habitaciones.FirstOrDefault(h => h.Id_Idioma == "RO")?.Nota,
                Nota_US = habitaciones.FirstOrDefault(h => h.Id_Idioma == "US")?.Nota
            };

            await CargarSelectsHabitacion(model);
            return View("Editar", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Alojamiento_HabitacionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                foreach (var kvp in ModelState)
                {
                    foreach (var error in kvp.Value.Errors)
                    {
                        System.Diagnostics.Debug.WriteLine($"Campo: {kvp.Key} => Error: {error.ErrorMessage}");
                    }
                }

                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Revisa los campos obligatorios.";
                await CargarSelectsHabitacion(model);
                return View("Editar", model);
            }


            try
            {
                var notasPorIdioma = new Dictionary<string, string?>
        {
            { "ES", model.Nota_ES },
            { "EX", model.Nota_EX },
            { "FR", model.Nota_FR },
            { "IT", model.Nota_IT },
            { "PT", model.Nota_PT },
            { "RO", model.Nota_RO },
            { "US", model.Nota_US }
        };

                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                foreach (var idioma in notasPorIdioma.Keys)
                {
                    var updateQuery = @"
                UPDATE alojamiento_habitacion
                SET 
                    id_tipo_habitacion = @IdTipo,
                    codigo = @Codigo,
                    nombre = @Nombre,
                    grupo = @Grupo,
                    nota = @Nota,
                    precio = @Precio,
                    codigo_newblue = @CodigoNB,
                    nombre_newblue = @NombreNB
                WHERE id_habitacion = @IdHabitacion AND id_idioma = @Idioma";

                    await connection.ExecuteAsync(updateQuery, new
                    {
                        IdHabitacion = model.Id_Habitacion,
                        Idioma = idioma,
                        IdTipo = model.Id_Tipo_Habitacion,
                        Codigo = model.Codigo,
                        Nombre = model.Nombre,
                        Grupo = model.Grupo,
                        Nota = notasPorIdioma[idioma] ?? "",
                        Precio = (double?)model.Precio,
                        CodigoNB = model.Codigo_Newblue,
                        NombreNB = model.Nombre_Newblue
                    });
                }

                TempData["AlertaTipo"] = "success";
                TempData["AlertaMensaje"] = "¡Habitación actualizada correctamente!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Error al actualizar: " + ex.Message;
                await CargarSelectsHabitacion(model);
                return View("Editar", model);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int idHabitacion)
        {
            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                var query = "DELETE FROM alojamiento_habitacion WHERE id_habitacion = @idHabitacion";

                int rowsAffected = await connection.ExecuteAsync(query, new { idHabitacion });

                if (rowsAffected > 0)
                {
                    TempData["AlertaTipo"] = "success";
                    TempData["AlertaMensaje"] = "Habitación eliminada correctamente en todos los idiomas.";
                }
                else
                {
                    TempData["AlertaTipo"] = "info";
                    TempData["AlertaMensaje"] = "No se encontraron registros para eliminar.";
                }
            }
            catch (Exception ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = "Error al eliminar la habitación: " + ex.Message;
            }

            return RedirectToAction("Index");
        }


















    }
}
