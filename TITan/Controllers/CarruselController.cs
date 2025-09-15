using Common.Data.Entities;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using TITan.Helpers;
using TITan.Models;


namespace TITan.Controllers
{
    public class CarruselController : Controller
    {
        private readonly IConfiguration _config;
        private readonly IRepository<Idioma> _idiomaRepository;
        private readonly string _connectionString;

        public CarruselController(IConfiguration config, IRepository<Idioma> idiomaRepository)
        {
            _config = config;
            _idiomaRepository = idiomaRepository;

        }

















        public async Task<IActionResult> Index(int? estado)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var query = @"
        SELECT 
            id_carrusel AS IdCarrusel,
            id_idioma AS IdIdioma,
            orden AS Orden,
            orientacion AS Orientacion,
            ruta AS Ruta,
            activo AS Activo,
            formato AS Formato
        FROM carrusel
        WHERE formato = '1'";

            if (estado.HasValue)
                query += " AND activo = @Estado";

            var carruselData = await connection.QueryAsync<CarruselViewModel>(query, new { Estado = estado });

            ViewBag.EstadoSeleccionado = estado; // Para mantener el select seleccionado

            return View(carruselData.ToList());
        }







        public async Task<IActionResult> Index2(int? estado)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var query = @"
        SELECT 
            id_carrusel AS IdCarrusel,
            id_idioma AS IdIdioma,
            orden AS Orden,
            orientacion AS Orientacion,
            ruta AS Ruta,
            activo AS Activo,
            formato AS Formato
        FROM carrusel
        WHERE formato = '2'";

            if (estado.HasValue)
                query += " AND activo = @Estado";

            var carruselData = await connection.QueryAsync<CarruselViewModel>(query, new { Estado = estado });

            ViewBag.EstadoSeleccionado = estado; // Para mantener el select seleccionado

            return View(carruselData.ToList());
        }

        public async Task<IActionResult> Index3(int? estado)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var query = @"
        SELECT 
            id_carrusel AS IdCarrusel,
            id_idioma AS IdIdioma,
            orden AS Orden,
            orientacion AS Orientacion,
            ruta AS Ruta,
            activo AS Activo,
            formato AS Formato
        FROM carrusel
        WHERE formato = '3'";

            if (estado.HasValue)
                query += " AND activo = @Estado";

            var carruselData = await connection.QueryAsync<CarruselViewModel>(query, new { Estado = estado });

            ViewBag.EstadoSeleccionado = estado; // Para mantener el select seleccionado

            return View(carruselData.ToList());
        }




















        //public async Task<IActionResult> Index2()
        //{
        //    using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        //    var carruselData = await connection.QueryAsync<CarruselViewModel>(
        //        @"SELECT 
        //    id_carrusel AS IdCarrusel,
        //    id_idioma AS IdIdioma,
        //    orden AS Orden,
        //    orientacion AS Orientacion,
        //    ruta AS Ruta,
        //    activo AS Activo,
        //    formato AS Formato
        //FROM carrusel"
        //    );

        //    return View(carruselData.ToList());
        //}

        //public async Task<IActionResult> Index3()
        //{
        //    using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        //    var carruselData = await connection.QueryAsync<CarruselViewModel>(
        //        @"SELECT 
        //    id_carrusel AS IdCarrusel,
        //    id_idioma AS IdIdioma,
        //    orden AS Orden,
        //    orientacion AS Orientacion,
        //    ruta AS Ruta,
        //    activo AS Activo,
        //    formato AS Formato
        //FROM carrusel"
        //    );

        //    return View(carruselData.ToList());
        //}


        public IActionResult Create()
        {
            return View();
        }
        public IActionResult CreateEscritorio()
        {
            return View();
        }
        public IActionResult CreateMovil()
        {
            return View();
        }


        public IActionResult CreateTodo()
        {
            return View();
        }






        [HttpPost]
        public async Task<IActionResult> EditarCarrusel([FromBody] CarruselViewModel model)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));


                var sql = @"UPDATE carrusel
                SET orden = @Orden,
                    orientacion = @Orientacion,
                    ruta = @Ruta,
                    activo = @Activo
                WHERE id_carrusel = @Id_Carrusel";

            var result = await connection.ExecuteAsync(sql, model);
            return Json(new { success = result > 0 });
        }



        [HttpPost]
        public async Task<IActionResult> CrearCarrusel(CarruselViewModel model)

        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();
                using var transaction = connection.BeginTransaction();

                var ordenDeseado = model.Orden;

                // Obtener el orden original que tenía el input antes de intercambiar (si lo usas)
                // Aquí asumimos que el nuevo carrusel tenía el último orden disponible
                var ordenOriginalNuevo = await connection.ExecuteScalarAsync<int>(
                    "SELECT ISNULL(MAX(orden), 0) + 1 FROM carrusel", transaction: transaction);

                // Buscar si existe otro carrusel con el orden deseado
                var carruselExistente = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "SELECT id_carrusel FROM carrusel WHERE orden = @Orden AND id_idioma = @Id_Idioma",
                    new { Orden = ordenDeseado, model.Id_Idioma }, transaction);

                // Insertar el nuevo carrusel con orden temporal
                var sqlInsert = @"INSERT INTO carrusel (id_idioma, orden, orientacion, ruta, activo, formato)
          VALUES (@Id_Idioma, -1, @Orientacion, @Ruta, @Activo, @Formato);
          SELECT CAST(SCOPE_IDENTITY() AS INT);";


                int nuevoCarruselId = await connection.ExecuteScalarAsync<int>(sqlInsert, model, transaction);

                if (carruselExistente != null)
                {
                    // Mover el existente al orden original que tendría el nuevo
                    await connection.ExecuteAsync(
                        "UPDATE carrusel SET orden = @NuevoOrden WHERE id_carrusel = @IdExistente",
                        new { NuevoOrden = ordenOriginalNuevo, IdExistente = carruselExistente.id_carrusel }, transaction);
                }

                // Asignar el orden deseado al nuevo carrusel
                await connection.ExecuteAsync(
                    "UPDATE carrusel SET orden = @OrdenFinal WHERE id_carrusel = @IdNuevo",
                    new { OrdenFinal = ordenDeseado, IdNuevo = nuevoCarruselId }, transaction);

                await transaction.CommitAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "❌ No se puede crear el carrusel porque la posición ya está ocupada o ocurrió un error."
                });
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateEscritorio([FromBody] CarruselViewModel model)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();
                using var transaction = connection.BeginTransaction();

                var ordenDeseado = model.Orden;

                // Obtener el orden original que tenía el input antes de intercambiar (si lo usas)
                // Aquí asumimos que el nuevo carrusel tenía el último orden disponible
                var ordenOriginalNuevo = await connection.ExecuteScalarAsync<int>(
                    "SELECT ISNULL(MAX(orden), 0) + 1 FROM carrusel", transaction: transaction);

                // Buscar si existe otro carrusel con el orden deseado
                var carruselExistente = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "SELECT id_carrusel FROM carrusel WHERE orden = @Orden AND id_idioma = @Id_Idioma",
                    new { Orden = ordenDeseado, model.Id_Idioma }, transaction);

                // Insertar el nuevo carrusel con orden temporal
                var sqlInsert = @"INSERT INTO carrusel (id_idioma, orden, orientacion, ruta, activo)
                          VALUES (@Id_Idioma, -1, @Orientacion, @Ruta, @Activo);
                          SELECT CAST(SCOPE_IDENTITY() AS INT);";

                int nuevoCarruselId = await connection.ExecuteScalarAsync<int>(sqlInsert, model, transaction);

                if (carruselExistente != null)
                {
                    // Mover el existente al orden original que tendría el nuevo
                    await connection.ExecuteAsync(
                        "UPDATE carrusel SET orden = @NuevoOrden WHERE id_carrusel = @IdExistente",
                        new { NuevoOrden = ordenOriginalNuevo, IdExistente = carruselExistente.id_carrusel }, transaction);
                }

                // Asignar el orden deseado al nuevo carrusel
                await connection.ExecuteAsync(
                    "UPDATE carrusel SET orden = @OrdenFinal WHERE id_carrusel = @IdNuevo",
                    new { OrdenFinal = ordenDeseado, IdNuevo = nuevoCarruselId }, transaction);

                await transaction.CommitAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "❌ No se puede crear el carrusel porque la posición ya está ocupada o ocurrió un error."
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateMovil([FromBody] CarruselViewModel model)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();
                using var transaction = connection.BeginTransaction();

                var ordenDeseado = model.Orden;

                // Obtener el orden original que tenía el input antes de intercambiar (si lo usas)
                // Aquí asumimos que el nuevo carrusel tenía el último orden disponible
                var ordenOriginalNuevo = await connection.ExecuteScalarAsync<int>(
                    "SELECT ISNULL(MAX(orden), 0) + 1 FROM carrusel", transaction: transaction);

                // Buscar si existe otro carrusel con el orden deseado
                var carruselExistente = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    "SELECT id_carrusel FROM carrusel WHERE orden = @Orden AND id_idioma = @Id_Idioma",
                    new { Orden = ordenDeseado, model.Id_Idioma }, transaction);

                // Insertar el nuevo carrusel con orden temporal
                var sqlInsert = @"INSERT INTO carrusel (id_idioma, orden, orientacion, ruta, activo)
                          VALUES (@Id_Idioma, -1, @Orientacion, @Ruta, @Activo);
                          SELECT CAST(SCOPE_IDENTITY() AS INT);";

                int nuevoCarruselId = await connection.ExecuteScalarAsync<int>(sqlInsert, model, transaction);

                if (carruselExistente != null)
                {
                    // Mover el existente al orden original que tendría el nuevo
                    await connection.ExecuteAsync(
                        "UPDATE carrusel SET orden = @NuevoOrden WHERE id_carrusel = @IdExistente",
                        new { NuevoOrden = ordenOriginalNuevo, IdExistente = carruselExistente.id_carrusel }, transaction);
                }

                // Asignar el orden deseado al nuevo carrusel
                await connection.ExecuteAsync(
                    "UPDATE carrusel SET orden = @OrdenFinal WHERE id_carrusel = @IdNuevo",
                    new { OrdenFinal = ordenDeseado, IdNuevo = nuevoCarruselId }, transaction);

                await transaction.CommitAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "❌ No se puede crear el carrusel porque la posición ya está ocupada o ocurrió un error."
                });
            }
        }



        [HttpPost]
        public async Task<IActionResult> CrearCarruselConImagen(IFormFile imagen, [FromForm] CarruselViewModel model)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();
                using var transaction = connection.BeginTransaction();

                var ordenDeseado = model.Orden;
                var ordenOriginalNuevo = await connection.ExecuteScalarAsync<int>(
                    "SELECT ISNULL(MAX(orden), 0) + 1 FROM carrusel", transaction: transaction);

                var idiomas = Request.Form.Keys
                    .Where(k => k.StartsWith("rutas["))
                    .Select(k => k.Replace("rutas[", "").Replace("]", ""))
                    .ToList();

                foreach (var idIdioma in idiomas)
                {
                    var ruta = Request.Form[$"rutas[{idIdioma}]"];
                    var archivo = Request.Form.Files[$"imagenes[{idIdioma}]"];

                    if (archivo == null || archivo.Length == 0 || string.IsNullOrWhiteSpace(ruta))
                    {
                        await transaction.RollbackAsync();
                        return Json(new { success = false, message = $"❌ Faltan datos para el idioma {idIdioma}." });
                    }

                    string nombreArchivo = ruta;
                    // ⬇ Se usa el idIdioma como parte de la carpeta (ej: slider/es, slider/fr, etc.)
                    // string folderPath = $@"C:\inetpub\wwwroot\photosVacacional\imagenes\slider\{idIdioma.ToLower()}";

                    string folderPath = $@"C:\inetpub\wwwroot\photosVacacional\imagenes\slider\ES";
                    //  string folderPath = $@"C:\Users\nrodriguez\Desktop\Hi\IMG\{idIdioma.ToLower()}";
                    string fullPath = Path.Combine(folderPath, nombreArchivo);

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    if (System.IO.File.Exists(fullPath))
                    {
                        await transaction.RollbackAsync();
                        return Json(new { success = false, message = $"Ya existe una imagen llamada {nombreArchivo}." });
                    }

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await archivo.CopyToAsync(stream);
                    }

                    var carruselExistente = await connection.QueryFirstOrDefaultAsync<dynamic>(
                        "SELECT id_carrusel FROM carrusel WHERE orden = @Orden AND id_idioma = @Id_Idioma",
                        new { Orden = ordenDeseado, Id_Idioma = idIdioma }, transaction);

                    var sqlInsert = @"INSERT INTO carrusel (id_idioma, orden, orientacion, ruta, activo, formato)
                  VALUES (@Id_Idioma, -1, @Orientacion, @Ruta, @Activo, @Formato);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    int nuevoCarruselId = await connection.ExecuteScalarAsync<int>(sqlInsert, new
                    {
                        Id_Idioma = idIdioma,
                        Ruta = nombreArchivo,
                        Orientacion = model.Orientacion,
                        Activo = model.Activo,
                        Formato = model.Formato ?? "1" // si viene null, usar "1"
                    }, transaction);


                    if (carruselExistente != null)
                    {
                        await connection.ExecuteAsync(
                            "UPDATE carrusel SET orden = @NuevoOrden WHERE id_carrusel = @IdExistente",
                            new { NuevoOrden = ordenOriginalNuevo, IdExistente = carruselExistente.id_carrusel }, transaction);
                    }

                    await connection.ExecuteAsync(
                        "UPDATE carrusel SET orden = @OrdenFinal WHERE id_carrusel = @IdNuevo",
                        new { OrdenFinal = ordenDeseado, IdNuevo = nuevoCarruselId }, transaction);
                }

                await transaction.CommitAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error inesperado: {ex.Message}" });
            }
        }























        [HttpPost]
        public async Task<IActionResult> CrearCarruselConImagenC(IFormFile imagen, [FromForm] CarruselViewModel model)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();
                using var transaction = connection.BeginTransaction();

                var ordenDeseado = model.Orden;
                var ordenOriginalNuevo = await connection.ExecuteScalarAsync<int>(
                    "SELECT ISNULL(MAX(orden), 0) + 1 FROM carrusel", transaction: transaction);

                var idiomas = Request.Form.Keys
                    .Where(k => k.StartsWith("rutas["))
                    .Select(k => k.Replace("rutas[", "").Replace("]", ""))
                    .ToList();

                foreach (var idIdioma in idiomas)
                {
                    var ruta = Request.Form[$"rutas[{idIdioma}]"];
                    var archivo = Request.Form.Files[$"imagenes[{idIdioma}]"];

                    if (archivo == null || archivo.Length == 0 || string.IsNullOrWhiteSpace(ruta))
                    {
                        await transaction.RollbackAsync();
                        return Json(new { success = false, message = $"❌ Faltan datos para el idioma {idIdioma}." });
                    }

                    string nombreArchivo = ruta;
                    // string folderPath = $@"C:\inetpub\wwwroot\photosVacacional\imagenes\slider\{idIdioma.ToLower()}\sm";
                    string folderPath = $@"C:\inetpub\wwwroot\photosVacacional\imagenes\slider\ES\sm";
                    //string folderPath = $@"C:\Users\nrodriguez\Desktop\Hi\MOVIL\{idIdioma.ToLower()}";
                    string fullPath = Path.Combine(folderPath, nombreArchivo);

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    if (System.IO.File.Exists(fullPath))
                    {
                        await transaction.RollbackAsync();
                        return Json(new { success = false, message = $"Ya existe una imagen llamada {nombreArchivo}." });
                    }

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await archivo.CopyToAsync(stream);
                    }

                    var carruselExistente = await connection.QueryFirstOrDefaultAsync<dynamic>(
                        "SELECT id_carrusel FROM carrusel WHERE orden = @Orden AND id_idioma = @Id_Idioma",
                        new { Orden = ordenDeseado, Id_Idioma = idIdioma }, transaction);

                    var sqlInsert = @"INSERT INTO carrusel (id_idioma, orden, orientacion, ruta, activo, formato)
                  VALUES (@Id_Idioma, -1, @Orientacion, @Ruta, @Activo, @Formato);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    int nuevoCarruselId = await connection.ExecuteScalarAsync<int>(sqlInsert, new
                    {
                        Id_Idioma = idIdioma,
                        Ruta = nombreArchivo,
                        Orientacion = model.Orientacion,
                        Activo = model.Activo,
                        Formato = model.Formato ?? "3" // si viene null, usar "3"
                    }, transaction);


                    if (carruselExistente != null)
                    {
                        await connection.ExecuteAsync(
                            "UPDATE carrusel SET orden = @NuevoOrden WHERE id_carrusel = @IdExistente",
                            new { NuevoOrden = ordenOriginalNuevo, IdExistente = carruselExistente.id_carrusel }, transaction);
                    }

                    await connection.ExecuteAsync(
                        "UPDATE carrusel SET orden = @OrdenFinal WHERE id_carrusel = @IdNuevo",
                        new { OrdenFinal = ordenDeseado, IdNuevo = nuevoCarruselId }, transaction);
                }

                await transaction.CommitAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error inesperado: {ex.Message}" });
            }
        }


        [HttpPost]
        public async Task<IActionResult> CrearCarruselConImagenB(IFormFile imagen, [FromForm] CarruselViewModel model)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();
                using var transaction = connection.BeginTransaction();

                var ordenDeseado = model.Orden;
                var ordenOriginalNuevo = await connection.ExecuteScalarAsync<int>(
                    "SELECT ISNULL(MAX(orden), 0) + 1 FROM carrusel", transaction: transaction);

                var idiomas = Request.Form.Keys
                    .Where(k => k.StartsWith("rutas["))
                    .Select(k => k.Replace("rutas[", "").Replace("]", ""))
                    .ToList();

                foreach (var idIdioma in idiomas)
                {
                    var ruta = Request.Form[$"rutas[{idIdioma}]"];
                    var archivo = Request.Form.Files[$"imagenes[{idIdioma}]"];

                    if (archivo == null || archivo.Length == 0 || string.IsNullOrWhiteSpace(ruta))
                    {
                        await transaction.RollbackAsync();
                        return Json(new { success = false, message = $"❌ Faltan datos para el idioma {idIdioma}." });
                    }

                    string nombreArchivo = ruta;
                    // string folderPath = $@"C:\inetpub\wwwroot\photosVacacional\imagenes\slider\{idIdioma.ToLower()}\md";
                    string folderPath = $@"C:\inetpub\wwwroot\photosVacacional\imagenes\slider\ES\md";
                    //string folderPath = $@"C:\Users\nrodriguez\Desktop\Hi\ESCRITORIO\{idIdioma.ToLower()}";
                    string fullPath = Path.Combine(folderPath, nombreArchivo);

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    if (System.IO.File.Exists(fullPath))
                    {
                        await transaction.RollbackAsync();
                        return Json(new { success = false, message = $"Ya existe una imagen llamada {nombreArchivo}." });
                    }

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await archivo.CopyToAsync(stream);
                    }

                    var carruselExistente = await connection.QueryFirstOrDefaultAsync<dynamic>(
                        "SELECT id_carrusel FROM carrusel WHERE orden = @Orden AND id_idioma = @Id_Idioma",
                        new { Orden = ordenDeseado, Id_Idioma = idIdioma }, transaction);

                    var sqlInsert = @"INSERT INTO carrusel (id_idioma, orden, orientacion, ruta, activo, formato)
                  VALUES (@Id_Idioma, -1, @Orientacion, @Ruta, @Activo, @Formato);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    int nuevoCarruselId = await connection.ExecuteScalarAsync<int>(sqlInsert, new
                    {
                        Id_Idioma = idIdioma,
                        Ruta = nombreArchivo,
                        Orientacion = model.Orientacion,
                        Activo = model.Activo,
                        Formato = model.Formato ?? "2" // si viene null, usar "2"
                    }, transaction);

                    if (carruselExistente != null)
                    {
                        await connection.ExecuteAsync(
                            "UPDATE carrusel SET orden = @NuevoOrden WHERE id_carrusel = @IdExistente",
                            new { NuevoOrden = ordenOriginalNuevo, IdExistente = carruselExistente.id_carrusel }, transaction);
                    }

                    await connection.ExecuteAsync(
                        "UPDATE carrusel SET orden = @OrdenFinal WHERE id_carrusel = @IdNuevo",
                        new { OrdenFinal = ordenDeseado, IdNuevo = nuevoCarruselId }, transaction);
                }

                await transaction.CommitAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error inesperado: {ex.Message}" });
            }
        }





        [HttpPost]
        public async Task<IActionResult> CrearCarruselConImagenABC(IFormFile imagen, [FromForm] CarruselViewModel model)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();
                using var transaction = connection.BeginTransaction();

                var ordenDeseado = model.Orden;
                var ordenOriginalNuevo = await connection.ExecuteScalarAsync<int>(
                    "SELECT ISNULL(MAX(orden), 0) + 1 FROM carrusel", transaction: transaction);

                var idiomas = Request.Form.Keys
                    .Where(k => k.StartsWith("rutas["))
                    .Select(k => k.Replace("rutas[", "").Replace("]", ""))
                    .ToList();

                foreach (var idIdioma in idiomas)
                {
                    var rutaBase = Request.Form[$"rutas[{idIdioma}]"];
                    var archivoWeb = Request.Form.Files[$"imagenesWeb[{idIdioma}]"];
                    var archivoMd = Request.Form.Files[$"imagenesMd[{idIdioma}]"];
                    var archivoSm = Request.Form.Files[$"imagenesSm[{idIdioma}]"];

                    if (archivoWeb == null || archivoMd == null || archivoSm == null ||
                        archivoWeb.Length == 0 || archivoMd.Length == 0 || archivoSm.Length == 0 ||
                        string.IsNullOrWhiteSpace(rutaBase))
                    {
                        await transaction.RollbackAsync();
                        return Json(new { success = false, message = $"❌ Faltan datos para el idioma {idIdioma}." });
                    }

                    var formatosConArchivo = new List<(IFormFile Archivo, string Carpeta, string Formato)>
            {
                        //(archivoWeb, @"C:\\Users\\nrodriguez\\Desktop\\web1", "1"),
                        //(archivoMd, @"C:\\Users\\nrodriguez\\Desktop\\escritorio1", "2"),
                        //(archivoSm, @"C:\\Users\\nrodriguez\\Desktop\\movil1", "3")



                        (archivoWeb, @"C:\inetpub\wwwroot\photosVacacional\imagenes\slider\ES", "1"),
                        (archivoMd, @"C:\inetpub\wwwroot\photosVacacional\imagenes\slider\ES\md", "2"),
                        (archivoSm, @"C:\inetpub\wwwroot\photosVacacional\imagenes\slider\ES\sm", "3")



                    };

                    foreach (var (archivo, folderPath, formato) in formatosConArchivo)
                    {
                        string fullPath = Path.Combine(folderPath, rutaBase);

                        if (!Directory.Exists(folderPath))
                            Directory.CreateDirectory(folderPath);

                        if (System.IO.File.Exists(fullPath))
                        {
                            await transaction.RollbackAsync();
                            return Json(new { success = false, message = $"Ya existe una imagen llamada {rutaBase} en el formato {formato}." });
                        }

                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await archivo.CopyToAsync(stream);
                        }

                        var sqlInsert = @"INSERT INTO carrusel (id_idioma, orden, orientacion, ruta, activo, formato)
                                  VALUES (@Id_Idioma, -1, @Orientacion, @Ruta, @Activo, @Formato);
                                  SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int nuevoCarruselId = await connection.ExecuteScalarAsync<int>(sqlInsert, new
                        {
                            Id_Idioma = idIdioma,
                            Ruta = rutaBase,
                            Orientacion = model.Orientacion,
                            Activo = model.Activo,
                            Formato = formato
                        }, transaction);

                        if (formato == "1")
                        {
                            var carruselExistente = await connection.QueryFirstOrDefaultAsync<dynamic>(
                                "SELECT id_carrusel FROM carrusel WHERE orden = @Orden AND id_idioma = @Id_Idioma",
                                new { Orden = ordenDeseado, Id_Idioma = idIdioma }, transaction);

                            if (carruselExistente != null)
                            {
                                await connection.ExecuteAsync(
                                    "UPDATE carrusel SET orden = @NuevoOrden WHERE id_carrusel = @IdExistente",
                                    new { NuevoOrden = ordenOriginalNuevo, IdExistente = carruselExistente.id_carrusel }, transaction);
                            }

                            await connection.ExecuteAsync(
                                "UPDATE carrusel SET orden = @OrdenFinal WHERE id_carrusel = @IdNuevo",
                                new { OrdenFinal = ordenDeseado, IdNuevo = nuevoCarruselId }, transaction);
                        }
                    }
                }

                await transaction.CommitAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error inesperado: {ex.Message}" });
            }
        }










        [HttpGet]
        public async Task<IActionResult> ObtenerSiguienteOrden()
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                var maxOrden = await connection.ExecuteScalarAsync<int>("SELECT ISNULL(MAX(orden), 0) FROM carrusel");
                return Json(new { siguienteOrden = maxOrden + 1 });
            }
            catch (Exception ex)
            {
                return Json(new { siguienteOrden = 1, error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetOrdenesOcupadas()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var ordenes = await connection.QueryAsync<int>(
                "SELECT Orden FROM carrusel ORDER BY Orden"
            );

            return Json(ordenes);
        }

        //Eliminar
        [HttpDelete]
        public async Task<IActionResult> EliminarCarrusel(int id)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                var result = await connection.ExecuteAsync("DELETE FROM carrusel WHERE Id_Carrusel = @id", new { id });

                return Json(new { success = result > 0 });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetIdiomas()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var idiomas = await connection.QueryAsync<dynamic>(
                @"SELECT id_idioma, nombre 
          FROM idioma 
          ORDER BY nombre"
            );

            return Json(idiomas);
        }





    }
}
