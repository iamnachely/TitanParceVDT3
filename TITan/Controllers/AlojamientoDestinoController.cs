using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Dapper;
using Titan.Models;
using X.PagedList;
using System.Linq;

namespace Titan.Controllers
{
    public class AlojamientoDestinoController : Controller
    {
        private readonly IConfiguration _configuration;

        public AlojamientoDestinoController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<IActionResult> Index(
            string idServicio, string idIdioma, string idTipoServicio, string idCampanya,
            string idPaisOrigen, string idOrigen, string idPaisDestino, string idDestino,
            string idAlojamiento, string nombreAlojamiento, string categoria,
            string idHabitacion, string precioWeb, int? page)
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

            string baseQuery = "FROM alojamiento_destino WHERE 1=1";
            var parameters = new DynamicParameters();

            // Filtros
            if (!string.IsNullOrWhiteSpace(idServicio))
            {
                baseQuery += " AND CAST(id_servicio AS VARCHAR) LIKE @idServicio";
                parameters.Add("idServicio", $"%{idServicio}%");
            }
            if (!string.IsNullOrWhiteSpace(idIdioma))
            {
                baseQuery += " AND id_idioma = @idIdioma";
                parameters.Add("idIdioma", idIdioma);
            }
            if (!string.IsNullOrWhiteSpace(idTipoServicio))
            {
                baseQuery += " AND id_tipo_servicio = @idTipoServicio";
                parameters.Add("idTipoServicio", idTipoServicio);
            }
            if (!string.IsNullOrWhiteSpace(idCampanya))
            {
                baseQuery += " AND CAST(id_campanya AS VARCHAR) LIKE @idCampanya";
                parameters.Add("idCampanya", $"%{idCampanya}%");
            }
            if (!string.IsNullOrWhiteSpace(idPaisOrigen))
            {
                baseQuery += " AND id_pais_origen = @idPaisOrigen";
                parameters.Add("idPaisOrigen", idPaisOrigen);
            }
            if (!string.IsNullOrWhiteSpace(idOrigen))
            {
                baseQuery += " AND id_origen = @idOrigen";
                parameters.Add("idOrigen", idOrigen);
            }
            if (!string.IsNullOrWhiteSpace(idPaisDestino))
            {
                baseQuery += " AND id_pais_destino = @idPaisDestino";
                parameters.Add("idPaisDestino", idPaisDestino);
            }
            if (!string.IsNullOrWhiteSpace(idDestino))
            {
                baseQuery += " AND id_destino LIKE @idDestino";
                parameters.Add("idDestino", $"%{idDestino}%");
            }
            if (!string.IsNullOrWhiteSpace(idAlojamiento))
            {
                baseQuery += " AND id_alojamiento LIKE @idAlojamiento";
                parameters.Add("idAlojamiento", $"%{idAlojamiento}%");
            }
            if (!string.IsNullOrWhiteSpace(nombreAlojamiento))
            {
                baseQuery += " AND nombre_alojamiento LIKE @nombreAlojamiento";
                parameters.Add("nombreAlojamiento", $"%{nombreAlojamiento}%");
            }
            if (!string.IsNullOrWhiteSpace(categoria))
            {
                baseQuery += " AND categoria LIKE @categoria";
                parameters.Add("categoria", $"%{categoria}%");
            }
            if (!string.IsNullOrWhiteSpace(idHabitacion))
            {
                baseQuery += " AND CAST(id_habitacion AS VARCHAR) LIKE @idHabitacion";
                parameters.Add("idHabitacion", $"%{idHabitacion}%");
            }
            if (!string.IsNullOrWhiteSpace(precioWeb))
            {
                baseQuery += " AND CAST(precio_web AS VARCHAR) LIKE @precioWeb";
                parameters.Add("precioWeb", $"%{precioWeb}%");
            }

            // Si hay algún filtro => mostrar todo (sin paginación)
            bool hayFiltros = parameters.ParameterNames.Any();

            string queryFinal = $@"
                SELECT *
                {baseQuery}
                ORDER BY id_servicio DESC";

            if (!hayFiltros)
            {
                int pageSize = 10;
                int pageNumber = page ?? 1;
                int offset = (pageNumber - 1) * pageSize;

                queryFinal += " OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
                parameters.Add("Offset", offset);
                parameters.Add("PageSize", pageSize);

                var resultados = await connection.QueryAsync<Alojamiento_Destino>(queryFinal, parameters);
                int totalCount = await connection.ExecuteScalarAsync<int>($"SELECT COUNT(*) {baseQuery}", parameters);

                var pagedList = new StaticPagedList<Alojamiento_Destino>(resultados, pageNumber, pageSize, totalCount);
                await CargarDatosAdicionales(connection);
                CargarFiltrosEnViewBag();

                return View(pagedList);
            }
            else
            {
                var resultados = await connection.QueryAsync<Alojamiento_Destino>(queryFinal, parameters);
                var pagedList = new StaticPagedList<Alojamiento_Destino>(resultados, 1, resultados.Count(), resultados.Count());
                await CargarDatosAdicionales(connection);
                CargarFiltrosEnViewBag();
                return View(pagedList);
            }

            // Local function para cargar filtros
            void CargarFiltrosEnViewBag()
            {
                ViewBag.IdServicio = idServicio;
                ViewBag.IdIdioma = idIdioma;
                ViewBag.IdTipoServicio = idTipoServicio;
                ViewBag.IdCampanya = idCampanya;
                ViewBag.IdPaisOrigen = idPaisOrigen;
                ViewBag.IdOrigen = idOrigen;
                ViewBag.IdPaisDestino = idPaisDestino;
                ViewBag.IdDestino = idDestino;
                ViewBag.IdAlojamiento = idAlojamiento;
                ViewBag.NombreAlojamiento = nombreAlojamiento;
                ViewBag.Categoria = categoria;
                ViewBag.IdHabitacion = idHabitacion;
                ViewBag.PrecioWeb = precioWeb;
            }

            // Local function para datos de tarjetas/modales
            async Task CargarDatosAdicionales(SqlConnection conn)
            {
                ViewBag.SinCoordenadas = await conn.ExecuteScalarAsync<int>(@"
                    SELECT COUNT(*) FROM alojamiento_destino 
                    WHERE (latitude IS NULL OR latitude = '') AND (longitude IS NULL OR longitude = '')");

                ViewBag.CategoriasLetras = await conn.ExecuteScalarAsync<int>(@"
                    SELECT COUNT(DISTINCT categoria) FROM alojamiento_destino 
                    WHERE ISNUMERIC(categoria) = 0 AND categoria IS NOT NULL");

                ViewBag.ListaSinCoordenadas = (await conn.QueryAsync<Alojamiento_Destino>(@"
                    SELECT TOP 200 * FROM alojamiento_destino 
                    WHERE (latitude IS NULL OR latitude = '') AND (longitude IS NULL OR longitude = '') 
                    ORDER BY id_servicio DESC")).ToList();

                ViewBag.ListaCategoriasLetras = (await conn.QueryAsync<Alojamiento_Destino>(@"
                    SELECT TOP 200 * FROM alojamiento_destino 
                    WHERE ISNUMERIC(categoria) = 0 AND categoria IS NOT NULL 
                    ORDER BY id_servicio DESC")).ToList();
            }
        }
    }
}
