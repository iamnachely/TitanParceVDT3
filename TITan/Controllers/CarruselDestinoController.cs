using System.Data;
using System.Data.SqlClient;
using Common.Data.Entities;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using TITan.Helpers;
using TITan.Models;
using X.PagedList.Extensions;


namespace TITan.Controllers
{
    public class CarruselDestinoController : Controller
    {
       
        private readonly IRepository<Destino> _destinoRepository;
        private readonly IRepository<Campanya> _campanyaRepository;
        private readonly IRepository<Pais> _paisRepository;
        private readonly IConfiguration _config;

        public CarruselDestinoController(

            IRepository<Destino> destinoRepository,
            IRepository<Campanya> campanyaRepository,
            IRepository<Pais> paisRepository,
            IConfiguration config


            )
        {
            _destinoRepository = destinoRepository; ;
            _campanyaRepository = campanyaRepository;
            _paisRepository = paisRepository;
            _config = config;
        }
        public async Task<IActionResult> Index(int? page, string? search, int pageSize = 5)
        {
            if (pageSize == 0)
                pageSize = int.MaxValue;

            ViewBag.pageSize = pageSize;

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var carruselDestino = (await connection.QueryAsync<CarruselDestinoItem>(
                @"SELECT 
            id AS Id,
            id_carrusel AS Id_Carrusel,
            origen AS Origen,
            destino AS Destino,
            precio AS Precio,
            id_campanya AS Id_Campanya
        FROM carrucelDestino")).ToList();

            // Filtro si hay búsqueda
            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                bool isNumeric = int.TryParse(search, out int codigo);

                carruselDestino = carruselDestino
                    .Where(x => x.Origen.ToLower().Contains(search)
                             || x.Destino.ToLower().Contains(search)
                             || x.Id_Campanya.ToString().Contains(search)
                             || x.Id_Carrusel.ToString().Contains(search)
                             || (isNumeric && x.Id == codigo))
                    .ToList();

                ViewBag.search = search;
            }

            int pageNumber = page ?? 1;
            var pagedList = carruselDestino.ToPagedList(pageNumber, pageSize);
            return View(pagedList);
        }



        public async Task<IActionResult> Create()
        {
            var model = new CarruselDestinoViewModel
            {

            };
            return View(model);
        }


        [HttpGet]
        public async Task<IActionResult> GetDestinos()
        {
              using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var destinos = await connection.QueryAsync<dynamic>(
                @"SELECT DISTINCT id_destino 
          FROM destino 
          WHERE id_idioma = 'ES' 
          ORDER BY id_destino"
            );

            return Json(destinos);
        }




        [HttpGet]
        public async Task<IActionResult> GetCampanyas()
        {
              using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var campanyas = await connection.QueryAsync<dynamic>(
                @"SELECT id_campanya, nombre 
          FROM campanya 
          ORDER BY nombre"
            );

            return Json(campanyas);
        }

        // 🔁 Agrega este método POST para editar
        [HttpPost]
        public async Task<IActionResult> EditarDetalle([FromBody] CarruselDestinoItem item)
        {
            try
            {
                  using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                var query = @"
            UPDATE carrucelDestino
            SET id_carrusel = @Id_Carrusel,
                origen = @Origen,
                destino = @Destino,
                precio = @Precio,
                id_campanya = @Id_Campanya
            WHERE id = @Id";

                var result = await connection.ExecuteAsync(query, item);

                if (result > 0)
                    return Json(new { success = true });
                else
                    return Json(new { success = false });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearDetalle([FromBody] CarruselDestinoItem model)
        {
            try
            {
                  using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                // Verificar cuántos registros ya existen con el mismo id_carrusel
                var count = await connection.ExecuteScalarAsync<int>(
                    @"SELECT COUNT(*) 
              FROM carrucelDestino 
              WHERE id_carrusel = @Id_Carrusel",
                    new { model.Id_Carrusel });

                if (count >= 3)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Has excedido el límite de 3 contenedores por slider."
                    });
                }

                // Insertar si no supera el límite
                var sql = @"INSERT INTO carrucelDestino (id_carrusel, origen, destino, precio, id_campanya)
                    VALUES (@Id_Carrusel, @Origen, @Destino, @Precio, @Id_Campanya)";

                var result = await connection.ExecuteAsync(sql, model);

                return Json(new { success = result > 0 });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }



        [HttpGet]
        public async Task<IActionResult> GetCarruseles()
        {
              using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var carruseles = await connection.QueryAsync<dynamic>(
                @"SELECT id_carrusel, ruta 
          FROM carrusel 
          WHERE activo = 1
          ORDER BY id_carrusel");

            return Json(carruseles);
        }
        [HttpDelete]
        public async Task<IActionResult> EliminarDetalle(int id)
        {
            try
            {
                  using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                var sql = "DELETE FROM carrucelDestino WHERE id = @id";
                var result = await connection.ExecuteAsync(sql, new { id });

                if (result > 0)
                    return Json(new { success = true });

                return Json(new { success = false, message = "No se encontró el detalle." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Ejecuta el procedimiento almacenado spActualizaInicio

        public class FiltroInicioViewModel
        {
            public string TipoServicio { get; set; }
            public int IdCampanya { get; set; }
            public string Destino { get; set; }
            public string IdIdioma { get; set; }
            public string IdMoneda { get; set; }
            public string Origen { get; set; }
            public string IdPaisOrigen { get; set; }
        }


        // Ejecuta el procedimiento almacenado spActualizaInicio
        [HttpPost]
        public async Task<IActionResult> EjecutarSpActualizaInicio([FromBody] FiltroInicioViewModel filtro)
        {
            try
            {
                  using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                var parameters = new DynamicParameters();
                parameters.Add("@tipoServicio", filtro.TipoServicio);
                parameters.Add("@idCampanya", filtro.IdCampanya);
                parameters.Add("@destino", filtro.Destino);
                parameters.Add("@idIdioma", filtro.IdIdioma);
                parameters.Add("@idMoneda", filtro.IdMoneda);
                parameters.Add("@origen", filtro.Origen);
                parameters.Add("@idPaisOrigen", filtro.IdPaisOrigen);

                await connection.ExecuteAsync("spActualizaInicio", parameters, commandType: CommandType.StoredProcedure);

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        // Consulta el precio mínimo desde la tabla 'inicio'
        //[HttpGet]
        //public async Task<IActionResult> ObtenerPrecioMinimo(string tipoServicio, int idCampanya, string idIdioma, string idMoneda, string origen, string idPaisOrigen, string destino, string idPaisDestino)
        //{
        //    try
        //    {
        //          using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        //        var query = @"
        //                        SELECT TOP 1 id_servicio, precioWeb 
        //                        FROM inicio 
        //                        WHERE tipo_servicio = @tipoServicio 
        //                            AND id_campanya = @idCampanya 
        //                            AND id_idioma = @idIdioma 
        //                            AND id_moneda = @idMoneda 
        //                            AND origen = @origen 
        //                            AND id_pais_origen = @idPaisOrigen 
        //                            AND id_destino = @destino 
        //                            AND id_paisDestino = @idPaisDestino";

        //        var resultado = await connection.QueryFirstOrDefaultAsync<PrecioMinimoViewModel>(query, new
        //        {
        //            tipoServicio,
        //            idCampanya,
        //            idIdioma,
        //            idMoneda,
        //            origen,
        //            idPaisOrigen,
        //            destino,
        //            idPaisDestino
        //        });

        //        return Ok(resultado);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { success = false, message = ex.Message });
        //    }
        //}






        [HttpGet]
        public async Task<IActionResult> ObtenerPrecioMinimo(string tipoServicio, int idCampanya, string origen, string destino)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                // Obtener idioma desde la campaña
                var idiomaQuery = "SELECT id_idioma FROM campanya WHERE id_campanya = @idCampanya";
                var idIdioma = await connection.QueryFirstOrDefaultAsync<string>(idiomaQuery, new { idCampanya });

                if (string.IsNullOrEmpty(idIdioma))
                    return BadRequest(new { success = false, message = "La campaña no tiene idioma asignado." });

                // Obtener país del destino
                var paisDestinoQuery = "SELECT TOP 1 id_pais FROM destino WHERE id_destino = @destino";
                var idPaisDestino = await connection.QueryFirstOrDefaultAsync<string>(paisDestinoQuery, new { destino });

                if (string.IsNullOrEmpty(idPaisDestino))
                    return BadRequest(new { success = false, message = "El destino no tiene país asignado." });

                // Parámetros por defecto
                string idMoneda = "eur";
                string idPaisOrigen = "es";








                // Consulta del precio mínimo
                var query = @"
            SELECT TOP 1 id_servicio, precioWeb 
            FROM inicio 
            WHERE tipo_servicio = @tipoServicio 
                AND id_campanya = @idCampanya 
                AND id_idioma = @idIdioma 
                AND id_moneda = @idMoneda 
                AND origen = @origen 
                AND id_pais_origen = @idPaisOrigen 
                AND id_destino = @destino 
                AND id_paisDestino = @idPaisDestino";

                var resultado = await connection.QueryFirstOrDefaultAsync<PrecioMinimoViewModel>(query, new
                {
                    tipoServicio,
                    idCampanya,
                    idIdioma,
                    idMoneda,
                    origen,
                    idPaisOrigen,
                    destino,
                    idPaisDestino
                });

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = $"Error interno: {ex.Message}" });
            }
        }














        [HttpPost]
        public async Task<IActionResult> CrearVariosDetalles([FromBody] List<CarruselDestinoViewModel> modelos)
        {
            try
            {
                  using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();
                using var transaction = connection.BeginTransaction();

                foreach (var modelo in modelos)
                {
                    await connection.ExecuteAsync(@"
                INSERT INTO carrucelDestino (id_carrusel, origen, destino, precio, id_campanya)
                VALUES (@id_carrusel, @origen, @destino, @precio, @id_campanya)
            ", modelo, transaction);
                }

                await transaction.CommitAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetInicio()
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                var sql = @"
            SELECT TOP 1000 
                id_servicio,
                id_idioma,
                tipo_servicio,
                id_campanya,
                id_moneda,
                id_pais_origen,
                origen,
                id_paisDestino,
                id_destino,
                precioWeb
            FROM inicio
            ORDER BY id_servicio DESC";

                var datos = await connection.QueryAsync(sql);
                return Json(datos);
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDetallesCarrusel(int idCarrusel)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                var query = @"
                            SELECT id, id_carrusel, origen, destino, precio, id_campanya
                            FROM carrucelDestino
                            WHERE id_carrusel = @idCarrusel
                            ORDER BY id";

                var resultados = await connection.QueryAsync(query, new { idCarrusel });

                return Ok(resultados);
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerCarruselDetallePorId(int idCarrusel)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var sql = "SELECT * FROM carrucelDestino WHERE id_carrusel = @idCarrusel";
            var detalles = await connection.QueryAsync(sql, new { idCarrusel });
            return Json(detalles);
        }


        [HttpPost]
        public async Task<IActionResult> ActualizarPrecioDetalle([FromBody] PrecioDetalleUpdateModel model)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                var query = "UPDATE carrucelDestino SET precio = @Precio WHERE id = @Id";
                var resultado = await connection.ExecuteAsync(query, new { model.Precio, model.Id });

                return Ok(new { success = resultado > 0 });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }


        public class PrecioDetalleUpdateModel
        {
            public int Id { get; set; }
            public int Precio { get; set; }
        }


















    }
}
