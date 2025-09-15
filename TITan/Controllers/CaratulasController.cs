using Dapper;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using TITan.Models; // Ajusta el namespace de acuerdo a tu proyecto

public class CaratulasController : Controller
{
    private readonly IWebHostEnvironment _env;  // Inyectamos IWebHostEnvironment
    private readonly string _connectionString;  // Para la conexión a la base de datos

    // Constructor único que acepta todas las dependencias necesarias
    public CaratulasController(IWebHostEnvironment env, IConfiguration configuration)
    {
        _env = env;
        _connectionString = configuration.GetConnectionString("DefaultConnection"); // Inyecta la cadena de conexión
    }
    public IActionResult Index()
    {
        return View(); // Esto devolverá la vista Index.cshtml por defecto
    }
    // Acción para cargar una imagen
    [HttpPost]
    public IActionResult CargarImagen(IFormFile file, int idAlojamiento, int idHabitacion)
    {
        if (file != null && file.Length > 0)
        {
            // Ruta de la carpeta donde se guardará la imagen
            string pathBase = Path.Combine(_env.WebRootPath, $"Alojamientos/{idAlojamiento}/Habitacion{idHabitacion}/");
            if (!Directory.Exists(pathBase))
            {
                Directory.CreateDirectory(pathBase);
            }

            // Verificar el número de la siguiente imagen a guardar
            var existingFiles = Directory.GetFiles(pathBase, "*.jpg");
            int nextImageNumber = existingFiles.Length + 1;
            string fileName = $"imagen_{nextImageNumber}.jpg";
            string filePath = Path.Combine(pathBase, fileName);

            // Guardar la imagen
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }
        }

        return RedirectToAction("Index");
    }

    // Ejemplo para obtener habitaciones usando Dapper
    [HttpPost]
    public async Task<ActionResult> ObtenerHabitaciones(int idAlojamiento)
    {
        // Depuración temporal para verificar si se está llamando a la acción
        Console.WriteLine($"Obteniendo habitaciones para el alojamiento ID: {idAlojamiento}");

        using (var connection = new SqlConnection(_connectionString))
        {
            var habitaciones = await connection.QueryAsync<HabitacionModel>(
                @"SELECT id_habitacion, nombre 
              FROM alojamiento_habitacion 
              WHERE id_alojamiento = @IdAlojamiento",
                new { IdAlojamiento = idAlojamiento });

            var model = new CaratulasModel
            {
                IdAlojamiento = idAlojamiento,
                Habitaciones = habitaciones.ToList()
            };

            return PartialView("_ListaHabitaciones", model); // Devolverá un partial con las habitaciones
        }
    }

}
