using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Dapper;
using System.Data;

namespace TITan.Controllers
{
    public class ActualizarXContenedorController : Controller
    {
        private readonly IConfiguration _configuration;

        public ActualizarXContenedorController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: /ActualizarXContenedor/
        public async Task<IActionResult> Index()
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

            ViewBag.TipoServicio = await connection.QueryAsync("SELECT id_tipo_servicio, id_tipo_servicio FROM tipo_servicio");
            ViewBag.Campanyas = await connection.QueryAsync("SELECT id_campanya, nombre FROM campanya");
            ViewBag.Destinos = await connection.QueryAsync("SELECT id_destino FROM destino WHERE id_idioma = 'ES'");
            ViewBag.Origenes = await connection.QueryAsync("SELECT id_destino FROM destino WHERE id_idioma = 'ES'");
            ViewBag.Monedas = await connection.QueryAsync("SELECT id_moneda, nombre FROM moneda");
            ViewBag.Paises = await connection.QueryAsync("SELECT id_pais, nombre FROM pais WHERE id_idioma = 'ES'");

            var sql = "SELECT * FROM Alojamiento_DestinoXContenedor"; // sin ORDER BY si no hay columna id
            var contenidos = await connection.QueryAsync<dynamic>(sql);
            ViewBag.Contenidos = contenidos.ToList();


            var sqlInicio = "SELECT * FROM Actualizar_InicioXContenedor ORDER BY Tipo_Contenedor";
            var contenidosInicio = await connection.QueryAsync<dynamic>(sqlInicio);
            ViewBag.ContenidosInicio = contenidosInicio.ToList();
            return View();
        }



        // POST: /ActualizarXContenedor/
        [HttpPost]
        public IActionResult Index(string selectContenedor, string tituloContenedor, string descripcionContenedor, string activoContenedor)
        {
            // Aquí podrías procesar el formulario en el futuro si decides guardar los datos
            // Por ahora no hace nada porque es solo diseño
            ViewBag.Mensaje = "Formulario recibido visualmente.";
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> GuardarInicioContenedor(
      int? Tipo_Contenedor,
      string Tipo_Servicio,
      int? Campanya,
      string Destino,
      string Idioma,
      string Moneda,
      string Origen,
      string Pais_Origen,
      int Estado)
        {
            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                // ✅ Validar si ya existe (ignorando el campo Estado)
                var existe = await connection.QueryFirstOrDefaultAsync<int>(@"
            SELECT COUNT(1)
            FROM Actualizar_InicioXContenedor
            WHERE Tipo_Contenedor = @Tipo_Contenedor
              AND Tipo_Servicio = @Tipo_Servicio
              AND Campanya = @Campanya
              AND Destino = @Destino
              AND Idioma = @Idioma
              AND Moneda = @Moneda
              AND Origen = @Origen
              AND Pais_Origen = @Pais_Origen
        ", new
                {
                    Tipo_Contenedor,
                    Tipo_Servicio,
                    Campanya,
                    Destino,
                    Idioma,
                    Moneda,
                    Origen,
                    Pais_Origen
                });

                if (existe > 0)
                {
                    TempData["Error"] = "Ya existe un registro con los mismos datos (sin tomar en cuenta el campo Estado).";
                    return RedirectToAction("Index");
                }

                // ✅ Insertar (id_actualizar_inicio se autogenera)
                var sql = @"
            INSERT INTO Actualizar_InicioXContenedor
            (Tipo_Contenedor, Tipo_Servicio, Campanya, Destino, Idioma, Moneda, Origen, Pais_Origen, Estado)
            VALUES (@Tipo_Contenedor, @Tipo_Servicio, @Campanya, @Destino, @Idioma, @Moneda, @Origen, @Pais_Origen, @Estado)";

                await connection.ExecuteAsync(sql, new
                {
                    Tipo_Contenedor,
                    Tipo_Servicio,
                    Campanya,
                    Destino,
                    Idioma,
                    Moneda,
                    Origen,
                    Pais_Origen,
                    Estado
                });

                TempData["Success"] = "Datos guardados correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al guardar: " + ex.Message;
            }

            return RedirectToAction("Index");
        }






        [HttpPost]
        public async Task<IActionResult> GuardarAlojamientoContenedor(
      int? Tipo_Contenedor,
      string Id_idioma,
      string Tipo_Servicio,
      int? Campanya,
      string Moneda,
      string Pais_Origen,
      string Origen,
      string Pais_Destino,
      string Destino,
      int Estado)
        {
            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                // ✅ Verificar si ya existe el mismo registro SIN validar Estado
                var existe = await connection.QueryFirstOrDefaultAsync<int>(@"
            SELECT COUNT(1)
            FROM Alojamiento_DestinoXContenedor
            WHERE Tipo_Contenedor = @Tipo_Contenedor
              AND Id_idioma = @Id_idioma
              AND Tipo_Servicio = @Tipo_Servicio
              AND Campanya = @Campanya
              AND Moneda = @Moneda
              AND Pais_Origen = @Pais_Origen
              AND Origen = @Origen
              AND Pais_Destino = @Pais_Destino
              AND Destino = @Destino
        ", new
                {
                    Tipo_Contenedor,
                    Id_idioma,
                    Tipo_Servicio,
                    Campanya,
                    Moneda,
                    Pais_Origen,
                    Origen,
                    Pais_Destino,
                    Destino
                });

                if (existe > 0)
                {
                    TempData["Error"] = " Ya existe un registro con los mismos datos (sin tomar en cuenta el campo Estado).";
                    return RedirectToAction("Index");
                }

                // ✅ Insertar si no existe
                var sql = @"
            INSERT INTO Alojamiento_DestinoXContenedor
            (Tipo_Contenedor, Id_idioma, Tipo_Servicio, Campanya, Moneda, Pais_Origen, Origen, Pais_Destino, Destino, Estado)
            VALUES (@Tipo_Contenedor, @Id_idioma, @Tipo_Servicio, @Campanya, @Moneda, @Pais_Origen, @Origen, @Pais_Destino, @Destino, @Estado)";

                await connection.ExecuteAsync(sql, new
                {
                    Tipo_Contenedor,
                    Id_idioma,
                    Tipo_Servicio,
                    Campanya,
                    Moneda,
                    Pais_Origen,
                    Origen,
                    Pais_Destino,
                    Destino,
                    Estado
                });

                TempData["Success"] = " Datos de alojamiento guardados correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = " Error al guardar alojamiento: " + ex.Message;
            }

            return RedirectToAction("Index");
        }





        [HttpPost]
        public async Task<IActionResult> EjecutarAlojamientoDestinoDesdeContenedor(string Id_idioma, int Tipo_Contenedor)
        {
            var exitosos = new List<string>();
            var fallidos = new List<string>();

            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                // ✅ Traer solo registros con Estado = 1
                var registros = await connection.QueryAsync(@"
            SELECT * 
            FROM Alojamiento_DestinoXContenedor 
            WHERE Id_idioma = @idioma 
              AND Tipo_Contenedor = @contenedor 
              AND Estado = 1",
                    new { idioma = Id_idioma, contenedor = Tipo_Contenedor });

                foreach (var item in registros)
                {
                    try
                    {
                        var parameters = new DynamicParameters();
                        parameters.Add("@idIdioma", item.Id_idioma);
                        parameters.Add("@idTipoServicio", item.Tipo_Servicio);
                        parameters.Add("@idCampanya", item.Campanya);
                        parameters.Add("@idMoneda", item.Moneda);
                        parameters.Add("@idPaisOrigen", item.Pais_Origen);
                        parameters.Add("@idOrigen", item.Origen);
                        parameters.Add("@idPaisDestino", item.Pais_Destino);
                        parameters.Add("@idDestino", item.Destino);

                        await connection.ExecuteAsync(
                            "spActualizaAlojamientoDestino",
                            parameters,
                            commandType: CommandType.StoredProcedure,
                            commandTimeout: 300
                        );

                        exitosos.Add(item.Destino?.ToString() ?? "¿?");
                    }
                    catch (Exception)
                    {
                        fallidos.Add(item.Destino?.ToString() ?? "¿?");
                    }
                }

                var mensaje = $"<b>✅ {exitosos.Count} Destino(s) actualizado(s):</b><br>" +
                              string.Join("<br>", exitosos.Select(x => $"• {x}"));

                if (fallidos.Any())
                {
                    mensaje += $"<br><br><b>❌ {fallidos.Count} Destino(s) fallido(s):</b><br>" +
                               string.Join("<br>", fallidos.Select(x => $"• {x}"));
                }

                TempData["AlertaMensajeHtml"] = mensaje;
            }
            catch (Exception ex)
            {
                TempData["AlertaMensaje"] = $"❌ Error general: {ex.Message}";
            }

            return RedirectToAction("Index");
        }








        [HttpPost]
        public async Task<IActionResult> EjecutarInicioDesdeContenedor(string Id_idioma, int Tipo_Contenedor)
        {
            var exitosos = new List<string>();
            var fallidos = new List<string>();

            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                // ✅ 1. Buscar solo registros con Estado = 1
                var registros = await connection.QueryAsync(@"
            SELECT * 
            FROM Actualizar_InicioXContenedor
            WHERE Idioma = @idioma AND Tipo_Contenedor = @contenedor AND Estado = 1",
                    new { idioma = Id_idioma, contenedor = Tipo_Contenedor });

                foreach (var item in registros)
                {
                    try
                    {
                        var parameters = new DynamicParameters();
                        parameters.Add("@tipoServicio", item.Tipo_Servicio);
                        parameters.Add("@idCampanya", item.Campanya);
                        parameters.Add("@destino", item.Destino);
                        parameters.Add("@idIdioma", item.Idioma);
                        parameters.Add("@idMoneda", item.Moneda);
                        parameters.Add("@origen", item.Origen);
                        parameters.Add("@idPaisOrigen", item.Pais_Origen);

                        await connection.ExecuteAsync(
                            "spActualizaInicio",
                            parameters,
                            commandType: CommandType.StoredProcedure,
                            commandTimeout: 300
                        );

                        exitosos.Add(item.Destino?.ToString() ?? "¿?");
                    }
                    catch
                    {
                        fallidos.Add(item.Destino?.ToString() ?? "¿?");
                    }
                }

                // 3. Mensaje
                var mensaje = $"<b>✅ {exitosos.Count} Destino(s) actualizado(s):</b><br>" +
                              string.Join("<br>", exitosos.Select(x => $"• {x}"));

                if (fallidos.Any())
                {
                    mensaje += $"<br><br><b>❌ {fallidos.Count} Destino(s) fallido(s):</b><br>" +
                               string.Join("<br>", fallidos.Select(x => $"• {x}"));
                }

                TempData["AlertaMensajeHtml"] = mensaje;
            }
            catch (Exception ex)
            {
                TempData["AlertaMensajeHtml"] = $"<b>❌ Error general:</b><br>{ex.Message}";
            }

            return RedirectToAction("Index");
        }




        [HttpPost]
        public async Task<IActionResult> EliminarInicioContenedor(int id_actualizar_inicio)
        {
            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                var sql = "DELETE FROM Actualizar_InicioXContenedor WHERE id_actualizar_inicio = @id_actualizar_inicio";

                var filasAfectadas = await connection.ExecuteAsync(sql, new { id_actualizar_inicio });

                TempData["Success"] = filasAfectadas > 0
                    ? "Registro eliminado correctamente."
                    : "No se encontro el registro para eliminar.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "❌ Error al eliminar: " + ex.Message;
            }

            return RedirectToAction("Index");
        }







        [HttpPost]
        public async Task<IActionResult> EliminarAlojamientoContenedor(int id_alojamiento_destino)
        {
            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                string sql = @"DELETE FROM Alojamiento_DestinoXContenedor WHERE id_alojamiento_destino = @id";
                await connection.ExecuteAsync(sql, new { id = id_alojamiento_destino });

                TempData["Success"] = " Registro eliminado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = " Error al eliminar: " + ex.Message;
            }

            return RedirectToAction("Index");
        }




        [HttpPost]
        public async Task<IActionResult> CambiarEstado(int id, int estado)
        {
            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                string query = @"UPDATE Actualizar_InicioXContenedor
                         SET Estado = @estado
                         WHERE id_actualizar_inicio = @id";

                await connection.ExecuteAsync(query, new { id, estado });

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }





        [HttpPost]
        public async Task<IActionResult> CambiarEstadoDestino(int id, int estado)
        {
            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                string sql = @"UPDATE Alojamiento_DestinoXContenedor
                       SET Estado = @NuevoEstado
                       WHERE id_alojamiento_destino = @Id";

                await connection.ExecuteAsync(sql, new
                {
                    NuevoEstado = estado,
                    Id = id
                });

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }







        [HttpPost]
        public async Task<IActionResult> EjecutarInicioIndividual(int id)
        {
            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                var item = await connection.QueryFirstOrDefaultAsync<dynamic>(@"
            SELECT * FROM Actualizar_InicioXContenedor
            WHERE id_actualizar_inicio = @id", new { id });

                if (item == null)
                {
                    return Json(new { success = false, message = "No se encontró el registro." });
                }

                if ((int)item.Estado == 0)
                {
                    return Json(new { success = false, message = "Registro INACTIVO. No se puede actualizar. Activa el Registro." });
                }

                var parameters = new DynamicParameters();
                parameters.Add("@tipoServicio", (string)item.Tipo_Servicio);
                parameters.Add("@idCampanya", (int)item.Campanya);
                parameters.Add("@destino", (string)item.Destino);
                parameters.Add("@idIdioma", (string)item.Idioma);
                parameters.Add("@idMoneda", (string)item.Moneda);
                parameters.Add("@origen", (string)item.Origen);
                parameters.Add("@idPaisOrigen", (string)item.Pais_Origen);

                await connection.ExecuteAsync(
                    "spActualizaInicio",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                     commandTimeout: 300 // ⏱ Agregado aquí
                );

                return Json(new { success = true, message = "Inicio actualizado correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error al actualizar: {ex.Message}" });
            }
        }



        [HttpPost]
        public async Task<IActionResult> EjecutarAlojamientoDestinoIndividual(int id)
        {
            try
            {
                using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                var item = await connection.QueryFirstOrDefaultAsync<dynamic>(@"
            SELECT * FROM Alojamiento_DestinoXContenedor
            WHERE id_alojamiento_destino = @id", new { id });

                if (item == null)
                {
                    return Json(new { success = false, message = "No se encontró el registro." });
                }

                if ((int)item.Estado == 0)
                {
                    return Json(new { success = false, message = "Registro INACTIVO. No se puede actualizar." });
                }

                var parameters = new DynamicParameters();
                parameters.Add("@idIdioma", (string)item.Id_idioma);
                parameters.Add("@idTipoServicio", (string)item.Tipo_Servicio);
                parameters.Add("@idCampanya", (int)item.Campanya);
                parameters.Add("@idMoneda", (string)item.Moneda);
                parameters.Add("@idPaisOrigen", (string)item.Pais_Origen);
                parameters.Add("@idOrigen", (string)item.Origen);
                parameters.Add("@idPaisDestino", (string)item.Pais_Destino);
                parameters.Add("@idDestino", (string)item.Destino);

                await connection.ExecuteAsync(
                    "spActualizaAlojamientoDestino",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 300 // ⏱ Agregado aquí
                );

                return Json(new { success = true, message = "✅ Alojamiento destino actualizado correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"❌ Error al actualizar: {ex.Message}" });
            }
        }


    }
}
