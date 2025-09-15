using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Dapper;
using TITan.Models;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using X.PagedList;
using X.PagedList.Extensions;

namespace TITan.Controllers
{
    public class Servicio_ItinerarioController : Controller
    {
        private readonly IConfiguration _config;

        public Servicio_ItinerarioController(IConfiguration config)
        {
            _config = config;
        }



        public async Task<IActionResult> Index(ServicioItinerarioFiltroViewModel filtro, int? page)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var queryBase = @"
        FROM [ViajeVDT].[dbo].[servicio_itinerario]
        WHERE 1 = 1
    ";

            var parameters = new DynamicParameters();

            // Filtros dinámicos
            if (filtro.Id_Servicio.HasValue)
            {
                queryBase += " AND id_servicio = @Id_Servicio";
                parameters.Add("Id_Servicio", filtro.Id_Servicio);
            }
            if (filtro.Segmento.HasValue)
            {
                queryBase += " AND segmento = @Segmento";
                parameters.Add("Segmento", filtro.Segmento);
            }
            if (!string.IsNullOrWhiteSpace(filtro.Id_Proveedor))
            {
                queryBase += " AND id_proveedor LIKE '%' + @Id_Proveedor + '%'";
                parameters.Add("Id_Proveedor", filtro.Id_Proveedor);
            }
            if (!string.IsNullOrWhiteSpace(filtro.Id_Estacion_Origen))
            {
                queryBase += " AND id_estacion_origen LIKE '%' + @Id_Estacion_Origen + '%'";
                parameters.Add("Id_Estacion_Origen", filtro.Id_Estacion_Origen);
            }
            if (!string.IsNullOrWhiteSpace(filtro.Origen))
            {
                queryBase += " AND origen LIKE '%' + @Origen + '%'";
                parameters.Add("Origen", filtro.Origen);
            }
            if (!string.IsNullOrWhiteSpace(filtro.Id_Idioma))
            {
                queryBase += " AND id_idioma LIKE '%' + @Id_Idioma + '%'";
                parameters.Add("Id_Idioma", filtro.Id_Idioma);
            }
            if (!string.IsNullOrWhiteSpace(filtro.Id_Pais_Origen))
            {
                queryBase += " AND id_pais_origen LIKE '%' + @Id_Pais_Origen + '%'";
                parameters.Add("Id_Pais_Origen", filtro.Id_Pais_Origen);
            }
            if (!string.IsNullOrWhiteSpace(filtro.Id_Estacion_Destino))
            {
                queryBase += " AND id_estacion_destino LIKE '%' + @Id_Estacion_Destino + '%'";
                parameters.Add("Id_Estacion_Destino", filtro.Id_Estacion_Destino);
            }
            if (!string.IsNullOrWhiteSpace(filtro.Destino))
            {
                queryBase += " AND destino LIKE '%' + @Destino + '%'";
                parameters.Add("Destino", filtro.Destino);
            }
            if (!string.IsNullOrWhiteSpace(filtro.Id_Pais_Destino))
            {
                queryBase += " AND id_pais_destino LIKE '%' + @Id_Pais_Destino + '%'";
                parameters.Add("Id_Pais_Destino", filtro.Id_Pais_Destino);
            }
            if (!string.IsNullOrWhiteSpace(filtro.Vuelo))
            {
                queryBase += " AND vuelo LIKE '%' + @Vuelo + '%'";
                parameters.Add("Vuelo", filtro.Vuelo);
            }
            if (filtro.Fecha_Salida.HasValue)
            {
                queryBase += " AND CAST(fecha_salida AS DATE) = @Fecha_Salida";
                parameters.Add("Fecha_Salida", filtro.Fecha_Salida.Value.Date);
            }
            if (!string.IsNullOrWhiteSpace(filtro.Hora_Salida))
            {
                queryBase += " AND hora_salida = @Hora_Salida";
                parameters.Add("Hora_Salida", filtro.Hora_Salida);
            }
            if (filtro.Fecha_Regreso.HasValue)
            {
                queryBase += " AND CAST(fecha_regreso AS DATE) = @Fecha_Regreso";
                parameters.Add("Fecha_Regreso", filtro.Fecha_Regreso.Value.Date);
            }
            if (!string.IsNullOrWhiteSpace(filtro.Hora_Regreso))
            {
                queryBase += " AND hora_regreso = @Hora_Regreso";
                parameters.Add("Hora_Regreso", filtro.Hora_Regreso);
            }
            if (!string.IsNullOrWhiteSpace(filtro.Clase))
            {
                queryBase += " AND clase LIKE '%' + @Clase + '%'";
                parameters.Add("Clase", filtro.Clase);
            }
            if (filtro.Conexion.HasValue)
            {
                queryBase += " AND conexion = @Conexion";
                parameters.Add("Conexion", filtro.Conexion);
            }

            // Paginación SQL
            int pageSize = 20;
            int pageNumber = page ?? 1;
            int offset = (pageNumber - 1) * pageSize;

            parameters.Add("Offset", offset);
            parameters.Add("PageSize", pageSize);

            var queryCount = $"SELECT COUNT(*) {queryBase}";
            var queryFinal = $@"
        SELECT
            id_servicio AS Id_Servicio,
            segmento AS Segmento,
            id_proveedor AS Id_Proveedor,
            id_estacion_origen AS Id_Estacion_Origen,
            origen AS Origen,
            id_idioma AS Id_Idioma,
            id_pais_origen AS Id_Pais_Origen,
            id_estacion_destino AS Id_Estacion_Destino,
            destino AS Destino,
            id_pais_destino AS Id_Pais_Destino,
            vuelo AS Vuelo,
            fecha_salida AS Fecha_Salida,
            hora_salida AS Hora_Salida,
            fecha_regreso AS Fecha_Regreso,
            hora_regreso AS Hora_Regreso,
            clase AS Clase,
            conexion AS Conexion
        {queryBase}
        ORDER BY id_servicio, segmento
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY
    ";

            var totalCount = await connection.ExecuteScalarAsync<int>(queryCount, parameters);
            var data = await connection.QueryAsync<Servicio_Itinerario2ViewModel>(queryFinal, parameters);

            var pagedList = new StaticPagedList<Servicio_Itinerario2ViewModel>(data, pageNumber, pageSize, totalCount);
            return View(pagedList);
        }





        public class ServicioItinerarioFiltroViewModel
        {
            public int? Id_Servicio { get; set; }
            public short? Segmento { get; set; }
            public string Id_Proveedor { get; set; }
            public string Id_Estacion_Origen { get; set; }
            public string Origen { get; set; }
            public string Id_Idioma { get; set; }
            public string Id_Pais_Origen { get; set; }
            public string Id_Estacion_Destino { get; set; }
            public string Destino { get; set; }
            public string Id_Pais_Destino { get; set; }
            public string Vuelo { get; set; }
            public DateTime? Fecha_Salida { get; set; }
            public string Hora_Salida { get; set; }
            public DateTime? Fecha_Regreso { get; set; }
            public string Hora_Regreso { get; set; }
            public string Clase { get; set; }
            public bool? Conexion { get; set; }
        }




        [HttpPost]
        public async Task<IActionResult> GuardarCambios(List<Servicio_Itinerario2ViewModel> itinerarios)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                foreach (var item in itinerarios)
                {
                    // Sanitizar todos los valores obligatorios y evitar nulls
                    item.Id_Proveedor = item.Id_Proveedor?.Trim() ?? "0";
                    item.Id_Estacion_Origen = item.Id_Estacion_Origen?.Trim() ?? "0";
                    item.Origen = item.Origen?.Trim() ?? "0";
                    item.Id_Idioma = item.Id_Idioma?.Trim() ?? "ES";
                    item.Id_Pais_Origen = item.Id_Pais_Origen?.Trim() ?? "0";
                    item.Id_Estacion_Destino = item.Id_Estacion_Destino?.Trim() ?? "0";
                    item.Destino = item.Destino?.Trim() ?? "0";
                    item.Id_Pais_Destino = item.Id_Pais_Destino?.Trim() ?? "0";
                    item.Vuelo = item.Vuelo?.Trim() ?? "0";
                    item.Hora_Salida = item.Hora_Salida?.Trim() ?? "00:00";
                    item.Hora_Regreso = item.Hora_Regreso?.Trim() ?? "00:00";
                    item.Clase = string.IsNullOrWhiteSpace(item.Clase) ? "0" : item.Clase.Trim().Substring(0, 1);

                    var updateQuery = @"
                UPDATE [ViajeVDT].[dbo].[servicio_itinerario]
                SET
                    id_proveedor = @Id_Proveedor,
                    id_estacion_origen = @Id_Estacion_Origen,
                    origen = @Origen,
                    id_idioma = @Id_Idioma,
                    id_pais_origen = @Id_Pais_Origen,
                    id_estacion_destino = @Id_Estacion_Destino,
                    destino = @Destino,
                    id_pais_destino = @Id_Pais_Destino,
                    vuelo = @Vuelo,
                    fecha_salida = @Fecha_Salida,
                    hora_salida = @Hora_Salida,
                    fecha_regreso = @Fecha_Regreso,
                    hora_regreso = @Hora_Regreso,
                    clase = @Clase,
                    conexion = @Conexion
                WHERE id_servicio = @Id_Servicio AND segmento = @Segmento";

                    await connection.ExecuteAsync(updateQuery, item);
                }

                TempData["Success"] = "✅ Cambios guardados correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "❌ Error al guardar: " + ex.Message;
                TempData["StackTrace"] = ex.StackTrace;
            }

            return RedirectToAction("Index");
        }













        // GET: Servicio_Itinerario/Editar/1234
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var query = @"
        SELECT
            id_servicio AS Id_Servicio,
            segmento AS Segmento,
            id_proveedor AS Id_Proveedor,
            id_estacion_origen AS Id_Estacion_Origen,
            origen AS Origen,
            id_idioma AS Id_Idioma,
            id_pais_origen AS Id_Pais_Origen,
            id_estacion_destino AS Id_Estacion_Destino,
            destino AS Destino,
            id_pais_destino AS Id_Pais_Destino,
            vuelo AS Vuelo,
            fecha_salida AS Fecha_Salida,
            hora_salida AS Hora_Salida,
            fecha_regreso AS Fecha_Regreso,
            hora_regreso AS Hora_Regreso,
            clase AS Clase,
            conexion AS Conexion
        FROM [ViajeVDT].[dbo].[servicio_itinerario]
        WHERE id_servicio = @id
        ORDER BY segmento";

            var segmentos = await connection.QueryAsync<Servicio_Itinerario2ViewModel>(query, new { id });

            return View(segmentos.ToList());
        }







        [HttpPost]
        public async Task<IActionResult> Eliminar(int idServicio, short segmento)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                var query = @"DELETE FROM [ViajeVDT].[dbo].[servicio_itinerario]
                      WHERE id_servicio = @idServicio AND segmento = @segmento";

                await connection.ExecuteAsync(query, new { idServicio, segmento });

                TempData["Success"] = "Segmento eliminado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Ocurrió un error al eliminar el segmento.";
            }

            return RedirectToAction("Index");
        }


        [HttpPost]
        public async Task<IActionResult> EliminarDesdeEditar(int idServicio, short segmento)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                var query = @"DELETE FROM [ViajeVDT].[dbo].[servicio_itinerario]
                      WHERE id_servicio = @idServicio AND segmento = @segmento";

                await connection.ExecuteAsync(query, new { idServicio, segmento });

                TempData["Success"] = "Segmento eliminado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "❌ Error al eliminar: " + ex.Message;
            }

            // 🔄 Vuelve a cargar el modelo para que permanezca en la vista Editar
            var selectQuery = @"SELECT * FROM [ViajeVDT].[dbo].[servicio_itinerario] WHERE id_servicio = @idServicio ORDER BY segmento";

            using var connection2 = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var itinerarios = (await connection2.QueryAsync<Servicio_Itinerario2ViewModel>(selectQuery, new { idServicio })).ToList();

            return View("Editar", itinerarios); // 👈 vuelve a la misma vista con el modelo actualizado
        }


















    }
}
