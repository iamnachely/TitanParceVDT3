using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Dapper;
using Titan.Models;
using X.PagedList;
using System.Linq;



//  ALTER TABLE [ViajeVDT].[dbo].[log_carga_newblue]
//ADD [Status] INT NULL,
//    [Mensaje] VARCHAR(MAX) NULL;  ALTER TABLE [ViajeVDT].[dbo].[log_carga_newblue]
//ADD [Status] INT NULL,
//    [Mensaje] VARCHAR(MAX) NULL;

namespace Titan.Controllers
{
    public class LogCargaNewblueController : Controller
    {
        private readonly IConfiguration _configuration;

        public LogCargaNewblueController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<IActionResult> Index(
            string codigoOferta,
            string origen,
            string destino,
            string usuario,
            DateTime? fechaCarga,
            int? page)
        {
            int pageSize = 10;
            int pageNumber = page ?? 1;
            int offset = (pageNumber - 1) * pageSize;

            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

            // Base query
            string baseQuery = "FROM log_carga_newblue WHERE 1=1";
            var parameters = new DynamicParameters();

            if (!string.IsNullOrWhiteSpace(codigoOferta))
            {
                baseQuery += " AND codigo_oferta LIKE @CodigoOferta";
                parameters.Add("CodigoOferta", $"%{codigoOferta}%");
            }

            if (!string.IsNullOrWhiteSpace(origen))
            {
                baseQuery += " AND origen LIKE @Origen";
                parameters.Add("Origen", $"%{origen}%");
            }

            if (!string.IsNullOrWhiteSpace(destino))
            {
                baseQuery += " AND destino LIKE @Destino";
                parameters.Add("Destino", $"%{destino}%");
            }

            if (!string.IsNullOrWhiteSpace(usuario))
            {
                baseQuery += " AND usuario LIKE @Usuario";
                parameters.Add("Usuario", $"%{usuario}%");
            }

            if (fechaCarga.HasValue)
            {
                baseQuery += " AND CAST(fecha_carga AS DATE) = @FechaCarga";
                parameters.Add("FechaCarga", fechaCarga.Value.Date);
            }

            // Total count
            string countQuery = $"SELECT COUNT(*) {baseQuery}";
            int totalCount = await connection.ExecuteScalarAsync<int>(countQuery, parameters);

            // Paged result
            string pagedQuery = $@"
        SELECT *
        {baseQuery}
        ORDER BY fecha_carga DESC
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            parameters.Add("Offset", offset);
            parameters.Add("PageSize", pageSize);

            var logs = await connection.QueryAsync<LogCargaNewblue>(pagedQuery, parameters);

            var pagedList = new StaticPagedList<LogCargaNewblue>(logs, pageNumber, pageSize, totalCount);

            // Mantener filtros en la vista
            ViewBag.CodigoOferta = codigoOferta;
            ViewBag.Origen = origen;
            ViewBag.Destino = destino;
            ViewBag.Usuario = usuario;
            ViewBag.FechaCarga = fechaCarga?.ToString("yyyy-MM-dd");

            return View(pagedList);
        }


    }
}
