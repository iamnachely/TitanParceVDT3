using Dapper;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using TITan.Models;

namespace TITan.Controllers
{
    public class HotelComparisonController : Controller
    {
        private readonly string _connectionString;

        public async Task<IActionResult> Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CompararHoteles()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                // Realizar la consulta para obtener los resultados de la comparación
                var query = @"
                    SELECT hb.id_hc, hb.id_hotel_barcelo AS Id_Hotel_Barcelo, hn.codigo AS Codigo
                    FROM [VDTVIAJE01].[dbo].[hotel_barcelo] hb
                    INNER JOIN [VDTVIAJE01].[dbo].[hotel_newblue] hn ON hb.id_hc = hn.id_hc";

                var results = (await connection.QueryAsync<HotelComparisonViewModel>(query)).ToList();

                // Insertar el Código (Newblue) en la tabla alojamiento_integracion3
                foreach (var result in results)
                {
                    var updateQuery = @"
                        UPDATE [ViajeVDT].[dbo].[alojamiento_integracion3]
                        SET codigo_newblue = @Codigo
                        WHERE id_integracion = @Id_Hotel_Barcelo";

                    await connection.ExecuteAsync(updateQuery, new { Codigo = result.Codigo, Id_Hotel_Barcelo = result.Id_Hotel_Barcelo });
                }

                // Retornar los resultados a la vista
                return View("Results", results);
            }
        }
    }
}
