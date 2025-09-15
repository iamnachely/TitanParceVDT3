using Common.Data.Entities;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data.SqlClient;
using TITan.Helpers;
using TITan.Models;
using X.PagedList;
using X.PagedList.Extensions;

namespace TITan.Controllers
{
    public class AlojamientoIntegracionController : Controller
    {
        private readonly string _connectionString;
        private readonly IRepository<Alojamiento_IntegracionViewModel> _repo;

        public AlojamientoIntegracionController(IConfiguration config,
                                                IRepository<Alojamiento_IntegracionViewModel> repo)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
            _repo = repo;
        }

        // GET: /AlojamientoIntegracion
        public async Task<IActionResult> Index(int? page, string? busqueda)
        {
            const int pageSize = 15;
            int pageNumber = page ?? 1;

            // Filtrado (id_integracion o codigo_newblue contiene la búsqueda)
            var parametros = new
            {
                Busqueda = $"%{busqueda?.Trim()}%"
            };

            string sql = @"
                SELECT id_integracion     AS Id_Integracion,
                       tipo               AS Tipo,
                       id_alojamiento     AS Id_Alojamiento,
                       codigo_newblue     AS Codigo_Newblue
                FROM   ViajeVDT.dbo.alojamiento_integracion3
                WHERE  (@Busqueda IS NULL OR @Busqueda = '%%' )
                       OR CAST(id_integracion AS VARCHAR) LIKE @Busqueda
                       OR codigo_newblue     LIKE @Busqueda
                ORDER BY id_integracion DESC";

            IEnumerable<Alojamiento_IntegracionViewModel> datos;
            await using (var cn = new SqlConnection(_connectionString))
            {
                datos = await cn.QueryAsync<Alojamiento_IntegracionViewModel>(sql, parametros);
            }

            ViewBag.Busqueda = busqueda;
            var pagedList = datos.ToPagedList(pageNumber, pageSize);
            return View(pagedList);
        }
    }
}

