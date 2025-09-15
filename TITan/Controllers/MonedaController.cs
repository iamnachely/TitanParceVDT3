using Common.Data.Entities;
using Dapper;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Packaging;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using TITan.Helpers;
using TITan.Models;
using X.PagedList.Extensions;
using iTextSharpText = iTextSharp.text;
using OpenXmlWord = DocumentFormat.OpenXml.Wordprocessing;

namespace TITan.Controllers
{
    [Authorize]
    public class MonedaController : Controller
    {
        private readonly IRepository<Moneda> _repository;
        private readonly string _connectionString;
        private readonly IConfiguration _config;
        private readonly IDbConnection _connection;

        public MonedaController(IRepository<Moneda> repository, IConfiguration config, IConfiguration configuration)
        {
            _repository = repository;
            _config = config;
            _connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));

        }


        // Buscar
        public async Task<IActionResult> Index(int? page, string? search)
        {
            try
            {
                var moneda = await _repository.GetAllAsync();

                var monedaViewModel = moneda.Select(p => new MonedaViewModel
                {
                    Id_Moneda = p.Id_Moneda,
                    Nombre = p.Nombre
                }).ToList();

                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();
                    monedaViewModel = monedaViewModel
                        .Where(p => (p.Nombre != null && p.Nombre.ToLower().Contains(search))
                                 || (p.Id_Moneda != null && p.Id_Moneda.ToLower().Contains(search)))
                        .ToList();

                    ViewBag.search = search;
                }

                var pageNumber = page ?? 1;
                var pagedList = monedaViewModel.ToPagedList(pageNumber, 10);

                return View(pagedList);
            }
            catch (Exception ex)
            {
                // puedes loguear el error si quieres
                throw;
            }
        }




        // Acción para crear moneda manualmente
        [HttpGet]
        public IActionResult Create()
        {
            return View(new MonedaViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MonedaViewModel model)
        {
            if (model.CsvFile == null)  // Creación manual
            {
                if (ModelState.IsValid)
                {
                    try
                    {
                        var nuevoMoneda = new Moneda
                        {
                            Id_Moneda = model.Id_Moneda,
                            Nombre = model.Nombre
                        };

                        await _repository.AgregarAsync(nuevoMoneda);

                        TempData["AlertaTipo"] = "success";
                        TempData["AlertaMensaje"] = "Moneda creada exitosamente.";

                        return RedirectToAction(nameof(Index));
                    }
                    catch (Exception ex)
                    {
                        TempData["AlertaTipo"] = "error";
                        TempData["AlertaMensaje"] = $"Error al crear la moneda: {ex.Message}";

                        return RedirectToAction(nameof(Create));
                    }
                }
                else
                {
                    TempData["AlertaTipo"] = "error";
                    TempData["AlertaMensaje"] = "Por favor, complete todos los campos correctamente.";

                    return RedirectToAction(nameof(Create));
                }
            }
            else  // Procesamiento del CSV
            {
                return await UploadCsv(model.CsvFile);
            }
        }





        [HttpGet]
        public async Task<IActionResult> EditarMoneda(string id_moneda, string nombre)
        {
            if (string.IsNullOrEmpty(id_moneda) || string.IsNullOrEmpty(nombre))
            {
                return NotFound();
            }

            var moneda = await _repository.GetAllAsync();
            var posiblesCoincidencias = moneda
                .Where(p => p.Id_Moneda == id_moneda && p.Nombre == nombre)
                .ToList();

            if (posiblesCoincidencias.Count > 1)
            {
                ModelState.AddModelError(string.Empty, "Se encontró más de un registro que coincide con los criterios proporcionados. Por favor, refine la búsqueda.");
                return View("Error");
            }

            var Moneda = posiblesCoincidencias.SingleOrDefault();

            if (moneda == null)
            {
                return NotFound();
            }

            var model = new MonedaViewModel
            {
                Id_Moneda = Moneda.Id_Moneda,
                Nombre = Moneda.Nombre
            };

            return View("Editar", model);
        }



        [HttpPost]
        public async Task<IActionResult> EditarMoneda(MonedaViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var moneda = new Moneda
                    {
                        Id_Moneda = model.Id_Moneda,
                        Nombre = model.Nombre
                    };

                    await _repository.ActualizarAsync(moneda, "Id_Moneda");
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar el moneda.");
                    return View(model);  // Vuelve a mostrar la vista en caso de error
                }
            }

            // Si el modelo no es válido, vuelve a mostrar la vista
            return View(model);
        }



        // Acción para exportar a CSV
        public async Task<IActionResult> DescargarCsv()
        {
            try
            {
                var moneda = await _repository.GetAllAsync();

                var csv = new StringBuilder();
                csv.AppendLine("Id_Moneda,Nombre");

                foreach (var item in moneda)
                {
                    csv.AppendLine($"{item.Id_Moneda},{item.Nombre}");
                }

                var bytes = Encoding.UTF8.GetBytes(csv.ToString());
                var result = new FileContentResult(bytes, "text/csv")
                {
                    FileDownloadName = "monedas.csv"
                };

                return result;
            }
            catch (Exception ex)
            {
                // Manejo de errores
                return BadRequest("Ocurrió un error al generar el archivo CSV.");
            }
        }


        public async Task<IActionResult> DescargarPdf()
        {
            try
            {
                var monedas = await _repository.GetAllAsync();

                using (var memoryStream = new MemoryStream())
                {
                    // Crear un documento PDF
                    var document = new iTextSharpText.Document();
                    PdfWriter.GetInstance(document, memoryStream);
                    document.Open();

                    // Título del documento
                    document.Add(new iTextSharpText.Paragraph("Lista de Monedas"));
                    document.Add(new iTextSharpText.Paragraph(" ")); // Espacio en blanco

                    // Crear una tabla PDF con dos columnas
                    PdfPTable table = new PdfPTable(2);
                    table.AddCell("Id Moneda");
                    table.AddCell("Nombre");

                    // Añadir datos de la lista de monedas a la tabla
                    foreach (var moneda in monedas)
                    {
                        table.AddCell(moneda.Id_Moneda);
                        table.AddCell(moneda.Nombre);
                    }

                    // Agregar la tabla al documento
                    document.Add(table);
                    document.Close();

                    var bytes = memoryStream.ToArray();
                    return File(bytes, "application/pdf", "monedas.pdf");
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores
                return BadRequest("Ocurrió un error al generar el archivo PDF.");
            }
        }







        public async Task<IActionResult> DescargarWord()
        {
            try
            {
                var monedas = await _repository.GetAllAsync();

                using (var memoryStream = new MemoryStream())
                {
                    // Crear el documento de Word
                    using (WordprocessingDocument wordDocument = WordprocessingDocument.Create(memoryStream, WordprocessingDocumentType.Document, true))
                    {
                        MainDocumentPart mainPart = wordDocument.AddMainDocumentPart();
                        mainPart.Document = new OpenXmlWord.Document();
                        OpenXmlWord.Body body = new OpenXmlWord.Body();

                        // Título del documento
                        body.Append(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text("Lista de Monedas"))));
                        body.Append(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text(" ")))); // Espacio en blanco

                        // Añadir los datos de la moneda
                        foreach (var moneda in monedas)
                        {
                            body.Append(new OpenXmlWord.Paragraph(new OpenXmlWord.Run(new OpenXmlWord.Text($"Id Moneda: {moneda.Id_Moneda} - Nombre: {moneda.Nombre}"))));
                        }

                        mainPart.Document.Append(body);
                        mainPart.Document.Save();
                    }

                    var bytes = memoryStream.ToArray();
                    return File(bytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "monedas.docx");
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores
                return BadRequest("Ocurrió un error al generar el archivo de Word.");
            }
        }



        // Acción para mostrar la vista de subida de CSV
        [HttpGet]
        public IActionResult UploadCsvView()
        {
            return View();
        }

        // Acción para subir y procesar el archivo CSV
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadCsv(IFormFile CsvFile)
        {
            if (CsvFile != null && CsvFile.Length > 0)
            {
                try
                {
                    using (var reader = new StreamReader(CsvFile.OpenReadStream()))
                    {
                        string headerLine = await reader.ReadLineAsync(); // Leer el encabezado
                        while (!reader.EndOfStream)
                        {
                            var line = await reader.ReadLineAsync();
                            var values = line.Split(',');

                            var nuevaMoneda = new Moneda
                            {
                                Id_Moneda = values[0].Trim(),
                                Nombre = values[1].Trim()
                            };

                            await _repository.AgregarAsync(nuevaMoneda);
                        }
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    ModelState.AddModelError(string.Empty, "Error al cargar el archivo CSV. Verifique el formato y los datos.");
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Por favor, seleccione un archivo válido.");
            }

            return View("Create");
        }





        [HttpGet]
        public IActionResult DescargarPlantilla()
        {
            // Crear el contenido del archivo CSV con los nombres de las columnas
            var csv = new StringBuilder();
            csv.AppendLine("Id_Moneda,Nombre"); // Encabezado del archivo CSV

            // Convertir el contenido en bytes
            var bytes = Encoding.UTF8.GetBytes(csv.ToString());

            // Devolver el archivo como un archivo descargable
            return File(bytes, "text/csv", "plantilla_moneda.csv");
        }






        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PrevisualizarCsv(IFormFile CsvFile)
        {
            if (CsvFile != null && CsvFile.Length > 0)
            {
                try
                {
                    var previewData = new List<MonedaViewModel>();
                    using (var reader = new StreamReader(CsvFile.OpenReadStream()))
                    {
                        string headerLine = await reader.ReadLineAsync(); // Leer el encabezado
                        while (!reader.EndOfStream)
                        {
                            var line = await reader.ReadLineAsync();
                            var values = line.Split(',');

                            var nuevaMoneda = new MonedaViewModel
                            {
                                Id_Moneda = values[0].Trim(),
                                Nombre = values[1].Trim()
                            };

                            previewData.Add(nuevaMoneda);
                        }
                    }

                    // Pasar los datos a la vista de previsualización
                    return View("PrevisualizarCsv", previewData);
                }
                catch (Exception)
                {
                    ModelState.AddModelError(string.Empty, "Error al procesar el archivo CSV. Verifique el formato y los datos.");
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Por favor, seleccione un archivo válido.");
            }

            return View("Create");
        }






        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarCsv(List<MonedaViewModel> monedas)
        {
            if (monedas != null && monedas.Count > 0)
            {
                var errores = new List<string>();

                foreach (var moneda in monedas)
                {
                    try
                    {
                        var nuevaMoneda = new Moneda
                        {
                            Id_Moneda = moneda.Id_Moneda,
                            Nombre = moneda.Nombre
                        };

                        // Verificar si ya existe una moneda con el mismo Id_Moneda
                        // Si tu método `BuscarAsync` no admite lambdas, podrías usar `GetAllAsync` y luego filtrar
                        var monedas1 = await _repository.GetAllAsync();
                        var monedaExistente = monedas1.FirstOrDefault(m => m.Id_Moneda == nuevaMoneda.Id_Moneda);

                        if (monedaExistente != null)
                        {
                            errores.Add($"La moneda con ID '{nuevaMoneda.Id_Moneda}' ya existe.");
                            continue;  // Saltar a la siguiente moneda
                        }

                        await _repository.AgregarAsync(nuevaMoneda);
                    }
                    catch (Exception ex)
                    {
                        // Agregar mensaje de error si ocurre una excepción
                        errores.Add($"Error al guardar la moneda con ID '{moneda.Id_Moneda}': {ex.Message}");
                    }
                }

                if (errores.Count > 0)
                {
                    // Pasar los errores a la vista
                    ViewBag.Errors = errores;
                    return View("PrevisualizarCsv", monedas);
                }

                return RedirectToAction(nameof(Index));
            }

            // Si no hay monedas en la lista o hay otro error
            ViewBag.Errors = new List<string> { "No se proporcionaron datos válidos para guardar." };
            return View("PrevisualizarCsv", monedas);
        }






        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CancelarCsv()
        {
            return RedirectToAction(nameof(Index));
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarMultiple(List<MonedaViewModel> Monedas)
        {
            if (Monedas != null && Monedas.Count > 0)
            {
                foreach (var moneda in Monedas)
                {
                    if (!string.IsNullOrEmpty(moneda.Id_Moneda) && !string.IsNullOrEmpty(moneda.Nombre))
                    {
                        var nuevaMoneda = new Moneda
                        {
                            Id_Moneda = moneda.Id_Moneda,
                            Nombre = moneda.Nombre
                        };

                        // Guardar cada moneda en la base de datos
                        await _repository.AgregarAsync(nuevaMoneda);
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            // Si no se proporcionaron monedas válidas, vuelve a la vista
            ModelState.AddModelError("", "Por favor, introduce al menos una moneda.");
            return View(new MonedaViewModel());
        }


        [HttpPost]
        public async Task<IActionResult> Eliminar([FromBody] MonedaDeleteRequest request)
        {
            try
            {
                var sql = @"DELETE FROM moneda WHERE id_moneda = @Id_Moneda";

                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                var filasAfectadas = await connection.ExecuteAsync(sql, new { Id_Moneda = request.Id });

                if (filasAfectadas > 0)
                {
                    TempData["AlertaTipo"] = "success";
                    TempData["AlertaMensaje"] = "Moneda eliminada exitosamente.";
                }
                else
                {
                    TempData["AlertaTipo"] = "info";
                    TempData["AlertaMensaje"] = "No se encontró la moneda para eliminar.";
                }
            }
            catch (SqlException ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = $"Error en base de datos al eliminar: {ex.Message}";
            }
            catch (Exception ex)
            {
                TempData["AlertaTipo"] = "error";
                TempData["AlertaMensaje"] = $"Error inesperado al eliminar: {ex.Message}";
            }

            return Json(new { success = true, redirectUrl = Url.Action("Index") });
        }

        public class MonedaDeleteRequest
        {
            public string Id { get; set; }
        }









        [HttpPost]
        public async Task<IActionResult> CrearDesdeModal([FromBody] MonedaViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Id_Moneda) || string.IsNullOrWhiteSpace(model.Nombre))
                return BadRequest();

            model.Id_Moneda = model.Id_Moneda.Trim().ToUpper();
            model.Nombre = model.Nombre.Trim();

            await _repository.AgregarAsync(new Moneda
            {
                Id_Moneda = model.Id_Moneda,
                Nombre = model.Nombre
            });

            return Ok();
        }

        [HttpPost]
        [Route("Moneda/EditarDesdeModal")]
        public async Task<IActionResult> EditarDesdeModal([FromBody] MonedaViewModel model)
        {
            Console.WriteLine("🛠️ LLEGO A EditarDesdeModal");

            if (string.IsNullOrWhiteSpace(model.Id_Moneda) || string.IsNullOrWhiteSpace(model.Nombre))
                return BadRequest();

            await _repository.ActualizarAsync(new Moneda
            {
                Id_Moneda = model.Id_Moneda.Trim().ToUpper(),
                Nombre = model.Nombre.Trim()
            });

            return Ok();
        }



        public async Task EliminarAsync(string id_moneda)
        {
            var sql = "DELETE FROM moneda WHERE id_moneda = @Id";
            await _connection.ExecuteAsync(sql, new { Id = id_moneda });
        }



        public async Task ActualizarAsync(Moneda moneda)
        {
            var sql = "UPDATE moneda SET nombre = @Nombre WHERE id_moneda = @Id_Moneda";
            using var connection = _connection;

            await connection.ExecuteAsync(sql, moneda);
        }




    }
}