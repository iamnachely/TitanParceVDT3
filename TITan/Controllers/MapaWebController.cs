using Common.Data.Entities;
using Dapper;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Presentation;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using TITan.Helpers;
using TITan.Models;

namespace TITan.Controllers
{
    public class MapaWebController : Controller
    {
        private readonly string _connectionString;
        private readonly IConfiguration _configuration;

        public MapaWebController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Detalle()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetInicio()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"SELECT * FROM inicio";
                var resultados = await connection.QueryAsync(query);
                return Json(resultados);
            }
        }

        // Obtener datos del Home
        [HttpGet]
        public async Task<IActionResult> GetHomeContenido()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"
                    SELECT hc.*, c.nombre AS NombreContenedor
                    FROM home_contenido hc
                    INNER JOIN contenedores c ON hc.id_contenedor = c.id_contenedor
                    ORDER BY hc.id_contenedor, hc.posicion;";
                var resultados = await connection.QueryAsync(query);
                return Json(resultados);
            }
        }

        // Obtener todos los destinos usando LIKE
        [HttpGet]
        public async Task<IActionResult> GetDestinos(string search)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT id AS IdCiudad, id_destino AS IdDestino FROM destino WHERE id_idioma = 'ES' AND id_destino LIKE @Search + '%'";

                var destinos = await connection.QueryAsync(query, new { Search = search });

                return Json(destinos);
            }
        }

        // Obtener todos los contenedores
        [HttpGet]
        public async Task<IActionResult> GetContenedores()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT id_contenedor AS IdContenedor, nombre, posicion, estado FROM contenedores";

                var contenedores = await connection.QueryAsync(query);

                return Json(contenedores);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetContenedoresActivo()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT id_contenedor AS IdContenedor, nombre, posicion FROM contenedores WHERE estado = 1";

                var contenedores = await connection.QueryAsync(query);

                return Json(contenedores);
            }
        }

        // Obtener todas las ciudades by contenedor
        [HttpGet]
        public async Task<IActionResult> GetCiudadesPorContenedor(int idContenedor)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT zh.id_ciudad AS IdCiudad, zh.nombre,  c.id_contenedor AS IdContenedor 
                    FROM zona_home zh
                    INNER JOIN contenedores c ON c.id_contenedor = zh.id_contenedor
                    WHERE c.id_contenedor = @idContenedor";

                var ciudades = await connection.QueryAsync(query, new { idContenedor });

                return Json(ciudades);
            }
        }

        // Obtener todas las campañas
        [HttpGet]
        public async Task<IActionResult> GetCampanya()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT id_campanya AS IdCampanya, nombre FROM campanya";

                var campanya = await connection.QueryAsync(query);

                return Json(campanya);
            }
        }


        // Obtener todos los idiomas
        [HttpGet]
        public async Task<IActionResult> GetIdiomas()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT id_idioma AS IdIdioma, nombre FROM idioma";
                var idiomas = await connection.QueryAsync(query);
                return Json(idiomas);
            }
        }

        // Obtener todas las monedas
        [HttpGet]
        public async Task<IActionResult> GetMonedas()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT id_moneda AS IdMoneda, nombre FROM moneda";
                var monedas = await connection.QueryAsync(query);
                return Json(monedas);
            }
        }

        // Buscar países con datalist
        [HttpGet]
        public async Task<IActionResult> GetPaisesBusqueda(string search)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT id_pais AS IdPais, id_idioma, nombre FROM pais WHERE nombre LIKE @Search + '%'";
                var paises = await connection.QueryAsync(query, new { Search = search });
                return Json(paises);
            }
        }

        // Obtener orígenes por país e idioma
        [HttpGet]
        public async Task<IActionResult> GetOrigenes(string idPais, string idIdioma)
        {
            if (string.IsNullOrEmpty(idPais) || string.IsNullOrEmpty(idIdioma))
            {
                return Json(new List<dynamic>());
            }

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT id AS IdOrigen, id_destino AS Nombre FROM destino WHERE id_pais = @IdPais AND id_idioma = @IdIdioma ORDER BY id_destino";
                var origenes = await connection.QueryAsync(query, new { IdPais = idPais, IdIdioma = idIdioma });
                return Json(origenes);
            }
        }

        // Obtener la siguiente posición de contenedores
        [HttpGet]
        public async Task<IActionResult> GetSiguientePosicion()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT ISNULL(MAX(Posicion), 0) + 1 FROM Contenedores";
                int siguientePosicion = await connection.ExecuteScalarAsync<int>(query);

                return Json(new { success = true, posicion = siguientePosicion });
            }
        }

        // Obtener la siguiente posición de home contenido
        [HttpGet]
        public async Task<IActionResult> GetSiguientePosicionHome(int idContenedor, string idIdioma)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT ISNULL(MAX(Posicion), 0) + 1 FROM home_contenido WHERE id_contenedor = @idContenedor AND id_idioma = @idIdioma";
                int nuevaPosicion = await connection.ExecuteScalarAsync<int>(query, new { idContenedor, idIdioma });

                return Json(new { success = true, posicion = nuevaPosicion });
            }
        }

        // Validar la posición del contenedor
        [HttpGet]
        public async Task<IActionResult> ValidarPosicion(int posicion)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT COUNT(1) FROM Contenedores WHERE Posicion = @Posicion";
                bool posicionOcupada = await connection.ExecuteScalarAsync<int>(query, new { Posicion = posicion }) > 0;

                return Json(new { disponible = !posicionOcupada });
            }
        }

        // Validar la posición del home contenido
        [HttpGet]
        public async Task<IActionResult> ValidarPosicionHome(int idContenedor, int posicion, string idIdioma)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT COUNT(*) FROM home_contenido WHERE id_contenedor = @idContenedor AND posicion = @posicion AND id_idioma = @idIdioma";
                int count = await connection.ExecuteScalarAsync<int>(query, new { posicion, idContenedor, idIdioma });

                return Json(new { valida = count == 0 });
            }
        }

        [HttpPost]
        public async Task<IActionResult> InsertarContenedor([FromBody] ContenedorViewModel model)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // Verificar si ya existe un contenedor con el mismo nombre
                    string verificarQuery = @"
                        SELECT COUNT(1) 
                        FROM contenedores 
                        WHERE nombre = @Nombre";

                    int existeRegistro = await connection.ExecuteScalarAsync<int>(verificarQuery, new { model.Nombre });

                    if (existeRegistro > 0)
                    {
                        // Si ya existe un contenedor con este nombre, informamos al usuario
                        return Json(new
                        {
                            success = false,
                            message = "Ya existe un contenedor con este nombre. No se realizó ninguna inserción."
                        });
                    }

                    // Si no existe, procedemos con la inserción
                    string insertQuery = @"
                        INSERT INTO contenedores (nombre, posicion, estado) 
                        VALUES (@Nombre, @Posicion, @Estado); 
                        SELECT CAST(SCOPE_IDENTITY() as int);";

                    int newId = await connection.ExecuteScalarAsync<int>(insertQuery, model);

                    if (newId > 0)
                    {
                        return Json(new
                        {
                            success = true,
                            message = "Contenedor insertado correctamente."
                        });
                    }
                    else
                    {
                        return Json(new
                        {
                            success = false,
                            message = "No se pudo insertar el contenedor."
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> InsertarZonaHome([FromBody] ZonaHomeViewModel model)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // Verificar si ya existe una zona home con los mismos parámetros
                    string verificarQuery = @"
                        SELECT COUNT(1) 
                        FROM zona_home 
                        WHERE id_ciudad = @Id_Ciudad 
                        AND nombre = @Nombre 
                        AND id_contenedor = @Id_Contenedor";

                    int existeRegistro = await connection.ExecuteScalarAsync<int>(verificarQuery, model);

                    if (existeRegistro > 0)
                    {
                        // Si ya existe una zona home con estos parámetros, informamos al usuario
                        return Json(new
                        {
                            success = false,
                            message = "Ya existe una zona home con estos mismos parámetros. No se realizó ninguna inserción."
                        });
                    }

                    // Si no existe, procedemos con la inserción
                    string insertQuery = @"
                        INSERT INTO zona_home (id_ciudad, nombre, id_contenedor) 
                        VALUES (@Id_Ciudad, @Nombre, @Id_Contenedor);
                        SELECT CAST(SCOPE_IDENTITY() as int);";

                    int newId = await connection.ExecuteScalarAsync<int>(insertQuery, model);

                    if (newId > 0)
                    {
                        return Json(new
                        {
                            success = true,
                            message = "Zona home insertada correctamente."
                        });
                    }
                    else
                    {
                        return Json(new
                        {
                            success = false,
                            message = "No se pudo insertar la zona home."
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> InsertarHomeContenido([FromBody] HomeContenidoViewModel model)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // Primero verificamos si ya existe un registro con los mismos parámetros
                    string verificarQuery = @"
                        SELECT COUNT(1) 
                        FROM home_contenido 
                        WHERE id_idioma = @IdIdioma 
                        AND id_contenedor = @IdContenedor 
                        AND id_campanya = @IdCampanya 
                        AND id_moneda = @IdMoneda 
                        AND id_pais_origen = @IdPaisOrigen 
                        AND origen = @Origen 
                        AND id_destino = @IdDestino";

                    int existeRegistro = await connection.ExecuteScalarAsync<int>(verificarQuery, model);

                    // Obtener el nombre del contenedor
                    string nombreContenedor = await ObtenerNombreContenedor(model.IdContenedor);

                    // Mapear tipoServicio según el nombre del contenedor
                    string tipoServicio = nombreContenedor.Equals("combinado", StringComparison.OrdinalIgnoreCase) ? "combinado"
                                        : nombreContenedor.Equals("circuito", StringComparison.OrdinalIgnoreCase) ? "circuito"
                                        : "OFERTA";

                    // Crear modelo para ActualizarInicio
                    var modeloInicio = new InicioViewModel
                    {
                        tipoServicio = tipoServicio,
                        idCampanya = model.IdCampanya,
                        destino = model.IdDestino,
                        idIdioma = model.IdIdioma,
                        idMoneda = model.IdMoneda,
                        origen = model.Origen,
                        idPaisOrigen = model.IdPaisOrigen
                    };

                    if (existeRegistro > 0)
                    {
                        await ActualizarInicio(modeloInicio);

                        // Si ya existe un registro con estos parámetros, informamos al usuario
                        return Json(new
                        {
                            success = false,
                            message = "Ya existe un registro con estos mismos parámetros. No se realizó ninguna inserción."
                        });
                    }

                    // Si no existe, procedemos con la inserción
                    string insertQuery = @"
                        INSERT INTO home_contenido (id_idioma, id_contenedor, id_campanya, id_moneda, id_pais_origen, origen, id_destino, posicion, oferta_especial) 
                        VALUES (@IdIdioma, @IdContenedor, @IdCampanya, @IdMoneda, @IdPaisOrigen, @Origen, @IdDestino, @Posicion, @OfertaEspecial);";

                    int rowsAffected = await connection.ExecuteAsync(insertQuery, model);

                    if (rowsAffected > 0)
                    {
                        // Llamar a ActualizarInicio
                        await ActualizarInicio(modeloInicio);

                        return Json(new { success = rowsAffected > 0 });
                    }
                    else
                    {
                        return Json(new
                        {
                            success = false,
                            message = "No se pudo insertar el registro."
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetHomeContenidoPorId(int id)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string query = @"
                        SELECT hc.*, c.nombre AS nombre_contenedor
                        FROM home_contenido hc
                        INNER JOIN contenedores c ON hc.id_contenedor = c.id_contenedor
                        WHERE id_home_contenido = @Id";

                    var homeContenido = await connection.QueryFirstOrDefaultAsync(query, new { Id = id });
                    if (homeContenido == null)
                    {
                        return NotFound(new { success = false, message = "Contenido no encontrado" });
                    }

                    return Json(homeContenido);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarHomeContenido([FromBody] HomeContenidoEditModel modelo)
        {
            InicioViewModel modeloInicioOtro = null;
            InicioViewModel modeloInicioPrincipal = null;

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    using (var transaction = await connection.BeginTransactionAsync())
                    {
                        try
                        {
                            string nombreContenedor = await ObtenerNombreContenedor(modelo.Id_Contenedor);
                            string tipoServicio = nombreContenedor.Equals("combinado", StringComparison.OrdinalIgnoreCase) ? "combinado"
                                                : nombreContenedor.Equals("circuito", StringComparison.OrdinalIgnoreCase) ? "circuito"
                                                : "OFERTA";

                            // Si se solicita intercambiar posiciones
                            if (modelo.Intercambiar_Posicion && modelo.Posicion != modelo.Posicion_Anterior)
                            {
                                string queryCheckPosicion = @"
                                    SELECT * 
                                    FROM home_contenido 
                                    WHERE id_contenedor = @IdContenedor AND Posicion = @Posicion AND id_idioma = @IdIdioma AND Id_Home_Contenido != @Id";

                                var contenidoEnPosicion = await connection.QueryFirstOrDefaultAsync<HomeContenidoEditModel>(
                                    queryCheckPosicion,
                                    new { IdContenedor = modelo.Id_Contenedor, Posicion = modelo.Posicion, IdIdioma = modelo.Id_Idioma, Id = modelo.Id_Home_Contenido },
                                    transaction);

                                if (contenidoEnPosicion != null)
                                {
                                    // Intercambiar posiciones asignando temporalmente -1
                                    string queryUpdateTemp = "UPDATE home_contenido SET Posicion = -1 WHERE id_contenedor = @IdContenedor AND id_idioma = @IdIdioma AND Id_Home_Contenido = @Id";
                                    await connection.ExecuteAsync(queryUpdateTemp, new { IdContenedor = modelo.Id_Contenedor, IdIdioma = modelo.Id_Idioma, Id = contenidoEnPosicion.Id_Home_Contenido }, transaction);

                                    string queryUpdateNewPos = "UPDATE home_contenido SET Posicion = @PosicionAnterior WHERE id_contenedor = @IdContenedor AND id_idioma = @IdIdioma AND Id_Home_Contenido = @Id";
                                    await connection.ExecuteAsync(queryUpdateNewPos, new { PosicionAnterior = modelo.Posicion_Anterior, IdContenedor = modelo.Id_Contenedor, IdIdioma = modelo.Id_Idioma, Id = contenidoEnPosicion.Id_Home_Contenido }, transaction);

                                    // Llamar a ActualizarInicio para el otro contenido
                                    modeloInicioOtro = new InicioViewModel
                                    {
                                        tipoServicio = tipoServicio,
                                        idCampanya = contenidoEnPosicion.Id_Campanya,
                                        destino = contenidoEnPosicion.Id_Destino,
                                        idIdioma = contenidoEnPosicion.Id_Idioma,
                                        idMoneda = contenidoEnPosicion.Id_Moneda,
                                        origen = contenidoEnPosicion.Origen,
                                        idPaisOrigen = contenidoEnPosicion.Id_Pais_Origen
                                    };
                                }
                            }

                            // Actualizar el contenido
                            string queryUpdate = @"
                                UPDATE home_contenido 
                                SET 
                                    Id_Campanya = @Id_Campanya,
                                    Posicion = @Posicion
                                WHERE Id_Home_Contenido = @Id";

                            int filasAfectadas = await connection.ExecuteAsync(queryUpdate, new
                            {
                                Id = modelo.Id_Home_Contenido,
                                Id_Campanya = modelo.Id_Campanya,
                                Posicion = modelo.Posicion
                            }, transaction);

                            if (filasAfectadas == 0)
                            {
                                await transaction.RollbackAsync();
                                return NotFound(new { success = false, message = "Contenido no encontrado" });
                            }

                            // Llamar a ActualizarInicio para el contenido principal
                            modeloInicioPrincipal = new InicioViewModel
                            {
                                tipoServicio = tipoServicio,
                                idCampanya = modelo.Id_Campanya,
                                destino = modelo.Id_Destino,
                                idIdioma = modelo.Id_Idioma,
                                idMoneda = modelo.Id_Moneda,
                                origen = modelo.Origen,
                                idPaisOrigen = modelo.Id_Pais_Origen
                            };

                            await transaction.CommitAsync();

                            // Ejecutar después del commit para evitar conflictos con la transacción
                            if (modeloInicioOtro != null)
                                await ActualizarInicio(modeloInicioOtro);

                            if (modeloInicioPrincipal != null)
                                await ActualizarInicio(modeloInicioPrincipal);

                            return Json(new { success = true, message = "Contenido actualizado correctamente" });
                        }
                        catch (Exception ex)
                        {
                            await transaction.RollbackAsync();
                            return StatusCode(500, new { success = false, message = ex.Message });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> EliminarHomeContenido([FromBody] HomeContenidoEditModel modelo)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    using (var transaction = await connection.BeginTransactionAsync())
                    {
                        // Verificar si el registro existe
                        string querySelect = "SELECT COUNT(1) FROM home_contenido WHERE Id_Home_Contenido = @Id";
                        var existe = await connection.ExecuteScalarAsync<bool>(
                            querySelect,
                            new { Id = modelo.Id_Home_Contenido },
                            transaction
                        );

                        if (!existe)
                        {
                            await transaction.RollbackAsync();
                            return NotFound(new { success = false, message = "Contenido no encontrado" });
                        }

                        // Eliminar el registro
                        string queryDelete = "DELETE FROM home_contenido WHERE Id_Home_Contenido = @Id";
                        await connection.ExecuteAsync(
                            queryDelete,
                            new { Id = modelo.Id_Home_Contenido },
                            transaction
                        );

                        await transaction.CommitAsync();
                        return Json(new { success = true, message = "Contenido eliminado correctamente" });
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetContenedorPorId(int id)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string query = @"
                        SELECT *
                        FROM contenedores 
                        WHERE id_contenedor = @Id";

                    var contenedor = await connection.QueryFirstOrDefaultAsync(query, new { Id = id });
                    if (contenedor == null)
                    {
                        return NotFound(new { success = false, message = "Contenido no encontrado" });
                    }

                    return Json(contenedor);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarContenedor([FromBody] ContenedorEditModel modelo)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    using (var transaction = await connection.BeginTransactionAsync())
                    {
                        try
                        {
                            int? idContenedorOtro = null;
                            string nombreContenedorOtro = null;
                            int? posicionAnterior = null;

                            // Si se solicita intercambiar posiciones
                            if (modelo.Intercambiar_Posicion && modelo.Posicion != modelo.Posicion_Anterior)
                            {
                                string queryCheckPosicion = @"
                                    SELECT id_contenedor, nombre
                                    FROM contenedores 
                                    WHERE Posicion = @Posicion AND id_contenedor != @Id";

                                var contenidoEnPosicion = await connection.QueryFirstOrDefaultAsync<dynamic>(
                                    queryCheckPosicion,
                                    new { Posicion = modelo.Posicion, Id = modelo.Id_Contenedor },
                                    transaction);

                                if (contenidoEnPosicion != null)
                                {
                                    idContenedorOtro = contenidoEnPosicion.id_contenedor;
                                    nombreContenedorOtro = contenidoEnPosicion.nombre;
                                    posicionAnterior = modelo.Posicion_Anterior;

                                    // Intercambiar posiciones asignando temporalmente -1
                                    string queryUpdateTemp = "UPDATE contenedores SET Posicion = -1 WHERE id_contenedor = @Id";
                                    await connection.ExecuteAsync(queryUpdateTemp, new { Id = idContenedorOtro }, transaction);

                                    string queryUpdateNewPos = "UPDATE contenedores SET Posicion = @PosicionAnterior WHERE id_contenedor = @Id";
                                    await connection.ExecuteAsync(queryUpdateNewPos, new { PosicionAnterior = modelo.Posicion_Anterior, Id = idContenedorOtro }, transaction);
                                }
                            }

                            // Obtener el nombre del contenedor actual
                            string queryGetNombre = "SELECT nombre FROM contenedores WHERE id_contenedor = @Id";
                            var nombreContenedor = await connection.QueryFirstOrDefaultAsync<string>(
                                queryGetNombre, new { Id = modelo.Id_Contenedor }, transaction);

                            // Actualizar el contenido
                            string queryUpdate = @"
                                UPDATE contenedores 
                                SET 
                                    Posicion = @Posicion,
                                    Estado = @Estado
                                WHERE id_contenedor = @Id";

                            int filasAfectadas = await connection.ExecuteAsync(queryUpdate, new
                            {
                                Id = modelo.Id_Contenedor,
                                Posicion = modelo.Posicion, 
                                Estado = modelo.Estado
                            }, transaction);

                            if (filasAfectadas == 0)
                            {
                                await transaction.RollbackAsync();
                                return NotFound(new { success = false, message = "Contenido no encontrado" });
                            }

                            await transaction.CommitAsync();

                            // Actualizar el contenedor principal
                            await ActualizarPosicionContenedorEnInicio(modelo.Id_Contenedor, modelo.Posicion, nombreContenedor);

                            // Actualizar el otro contenedor si hubo intercambio
                            if (idContenedorOtro.HasValue)
                            {
                                await ActualizarPosicionContenedorEnInicio(idContenedorOtro.Value, posicionAnterior.Value, nombreContenedorOtro);
                            }

                            return Json(new { success = true, message = "Contenido actualizado correctamente" });
                        }
                        catch (Exception ex)
                        {
                            await transaction.RollbackAsync();
                            return StatusCode(500, new { success = false, message = ex.Message });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> EliminarContenedor([FromBody] ContenedorEditModel modelo)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    using (var transaction = await connection.BeginTransactionAsync())
                    {
                        // Verificar si el registro existe
                        string querySelect = "SELECT COUNT(1) FROM contenedores WHERE id_contenedor = @Id";
                        var existe = await connection.ExecuteScalarAsync<bool>(
                            querySelect,
                            new { Id = modelo.Id_Contenedor },
                            transaction
                        );

                        if (!existe)
                        {
                            await transaction.RollbackAsync();
                            return NotFound(new { success = false, message = "Contenido no encontrado" });
                        }

                        // Eliminar contenido de el contenedor
                        string deleteHomeContenido = "DELETE FROM home_contenido WHERE id_contenedor = @Id";
                        await connection.ExecuteAsync(deleteHomeContenido, new { Id = modelo.Id_Contenedor }, transaction);

                        // Eliminar registro de las zonas
                        string deleteZonas = "DELETE FROM zona_home WHERE id_contenedor = @Id";
                        await connection.ExecuteAsync(deleteZonas, new { Id = modelo.Id_Contenedor }, transaction);

                        // Eliminar el registro de contenedor
                        string queryDelete = "DELETE FROM contenedores WHERE id_contenedor = @Id";
                        await connection.ExecuteAsync(
                            queryDelete,
                            new { Id = modelo.Id_Contenedor },
                            transaction
                        );

                        await transaction.CommitAsync();
                        return Json(new { success = true, message = "Contenido eliminado correctamente" });
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarInicio([FromBody] InicioViewModel modelo)
        {
            try
            {
                var parametrosBusqueda = new
                {
                    tipoServicio = modelo.tipoServicio,
                    idCampanya = modelo.idCampanya,
                    destino = modelo.destino,
                    idIdioma = modelo.idIdioma,
                    idMoneda = modelo.idMoneda,
                    origen = modelo.origen,
                    idPaisOrigen = modelo.idPaisOrigen
                };

                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    var inicioFila = await connection.QueryFirstOrDefaultAsync<dynamic>(
                        @"SELECT * 
                              FROM inicio 
                              WHERE tipo_servicio = @tipoServicio 
                              AND id_campanya = @idCampanya 
                              AND id_destino = @destino 
                              AND id_idioma = @idIdioma 
                              AND id_moneda = @idMoneda 
                              AND origen = @origen 
                              AND id_pais_origen = @idPaisOrigen",
                        parametrosBusqueda);

                    if (inicioFila == null)
                    {
                        return Json(new { success = false, message = "No se encontró la fila a actualizar en la tabla inicio." });
                    }

                    var infoContenido = await connection.QueryFirstOrDefaultAsync<dynamic>(
                        @"SELECT hc.id_contenedor, c.nombre AS nombre_contenedor, c.posicion AS posicion_contenedor, hc.posicion AS posicion_destino 
                                FROM home_contenido hc
                                INNER JOIN contenedores c ON hc.id_contenedor = c.id_contenedor
                                WHERE hc.id_destino = @idDestino AND hc.id_idioma = @idIdioma AND hc.id_campanya = @idCampanya AND hc.id_moneda = @idMoneda 
                                AND hc.id_pais_origen = @idPaisOrigen AND hc.origen = @origen",
                        new { idDestino = inicioFila.id_destino, idIdioma = inicioFila.id_idioma, idCampanya = inicioFila.id_campanya, idMoneda = inicioFila.id_moneda,
                            idPaisOrigen = inicioFila.id_pais_origen,  origen = inicioFila.origen,
                        });

                    if (infoContenido == null)
                    {
                        return Json(new { success = false, message = "No se encontró información en home_contenido para el destino indicado." });
                    }

                    var resultado = await connection.ExecuteAsync(
                        @"UPDATE inicio 
                          SET id_contenedor = @idContenedor,
                              contenedor = @contenedor,
                              posicion_contenedor = @posicionContenedor,
                              posicion_destino = @posicionDestino
                          WHERE id_servicio = @idServicio",
                        new
                        {
                            idContenedor = infoContenido.id_contenedor,
                            contenedor = infoContenido.nombre_contenedor,
                            posicionContenedor = infoContenido.posicion_contenedor,
                            posicionDestino = infoContenido.posicion_destino,
                            idServicio = inicioFila.id_servicio
                        });

                    if (resultado == 0)
                    {
                        return Json(new { success = false, message = "No se pudo actualizar los datos." });
                    }

                    return Json(new
                    {
                        success = true,
                        message = "Datos actualizados correctamente.",
                        data = new
                        {
                            id_contenedor = infoContenido.id_contenedor,
                            contenedor = infoContenido.contenedor,
                            posicion_contenedor = infoContenido.posicion_contenedor,
                            posicion_destino = infoContenido.posicion_destino
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        public async Task<string> ObtenerNombreContenedor(int idContenedor)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                const string sql = "SELECT nombre FROM contenedores WHERE id_contenedor = @Id";
                await connection.OpenAsync();

                var nombre = await connection.QueryFirstOrDefaultAsync<string>(sql, new { Id = idContenedor });
                return nombre;
            }
        }

        public async Task<int> ObtenerIdContenedor(string contenedor)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                const string sql = "SELECT id_contenedor FROM contenedores WHERE nombre = @Contenedor";
                await connection.OpenAsync();

                var idContenedor = await connection.QueryFirstOrDefaultAsync<int>(sql, new { Contenedor = contenedor });
                return idContenedor;
            }
        }

        public async Task ActualizarPosicionContenedorEnInicio(int idContenedor, int nuevaPosicion, string nombreContenedor)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // Actualizar todas las filas en la tabla inicio que tengan este id_contenedor
                    string queryUpdateInicio = @"
                        UPDATE inicio 
                        SET posicion_contenedor = @NuevaPosicion
                        WHERE id_contenedor = @IdContenedor AND contenedor = @nombreContenedor";

                    await connection.ExecuteAsync(queryUpdateInicio, new
                    {
                        IdContenedor = idContenedor,
                        NuevaPosicion = nuevaPosicion,
                        NombreContenedor = nombreContenedor
                    });
                }
            }
            catch (Exception ex)
            {
                Log.Error("Error en ActualizarPosicionContenedorEnInicio:", ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> EliminarInicio([FromBody] EliminarInicioViewModel modelo)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // Verificar que el registro existe antes de eliminarlo
                    var inicioFila = await connection.QueryFirstOrDefaultAsync<dynamic>(
                        @"SELECT id_servicio, tipo_Servicio, id_Campanya, id_destino, id_Idioma, id_Moneda, origen, id_Pais_Origen
                          FROM inicio 
                          WHERE id_servicio = @idServicio",
                        new { idServicio = modelo.idServicio });

                    if (inicioFila == null)
                    {
                        return Json(new { success = false, message = "No se encontró el registro a eliminar." });
                    }

                    // Eliminar el registro
                    var resultado = await connection.ExecuteAsync(
                         @"DELETE FROM inicio 
                              WHERE id_servicio = @idServicio
                              AND tipo_servicio = @tipoServicio
                              AND id_campanya = @idCampanya
                              AND id_destino = @destino
                              AND id_idioma = @idIdioma
                              AND id_moneda = @idMoneda
                              AND origen = @origen
                              AND id_pais_origen = @idPaisOrigen",
                        new
                        {
                            idServicio = modelo.idServicio,
                            tipoServicio = modelo.tipoServicio,
                            idCampanya = modelo.idCampanya,
                            destino = modelo.destino,
                            idIdioma = modelo.idIdioma,
                            idMoneda = modelo.idMoneda,
                            origen = modelo.origen,
                            idPaisOrigen = modelo.idPaisOrigen
                        });

                    if (resultado == 0)
                    {
                        return Json(new { success = false, message = "No se pudo eliminar el registro." });
                    }

                    return Json(new
                    {
                        success = true,
                        message = "Registro eliminado correctamente."
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}
