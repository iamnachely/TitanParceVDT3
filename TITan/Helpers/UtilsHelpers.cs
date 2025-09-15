using Common.Data.Entities;
using Dapper;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Office2010.Excel;
using Serilog;
using System.Data;
using System.Data.SqlClient;

namespace TITan.Helpers
{
    public class UtilsHelpers : IUtilsHelpers
    {
        private readonly IConfiguration _configuration;

        public UtilsHelpers(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public List<DateTime> ListaFechas(DateTime fechaInicio, DateTime fechaFin, string diaCheck)
        {
            if (fechaInicio != null && fechaFin != null)
            {
                var listaFechas = new List<DateTime>();

                if (fechaInicio <= fechaFin)
                {

                    while (fechaInicio <= fechaFin)
                    {
                        var diaFecha = (int)fechaInicio.DayOfWeek;
                        var diaSelecionado = diaCheck.Contains($"{diaFecha}");
                        if (diaSelecionado)
                        {
                            listaFechas.Add(fechaInicio);
                        }

                        fechaInicio = fechaInicio.AddDays(1);
                    }

                    return listaFechas;
                }

            }


            return null;
        }

        public async Task<int> bajaOfertaFechas(List<DateTime> listaFechas, int proveedor, string destino, string origen,string id_idioma,int id_campanya)
        {
            if (listaFechas.Count > 0)
            {
                foreach (var item in listaFechas)
                {
                    //var fecha =  //$"{item}".Split('/');
                    //var fFinal = $"{fecha[2].Split(' ')[0]}-{fecha[1]}-{fecha[0]}";
                    //var fFinal = $"{item.Year}-{item.Month}-{item.Day}";
                    using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                    {
                        try
                        {
                            if (connection.State != ConnectionState.Open)
                            {
                                await connection.OpenAsync();
                            }

                            // 1) Preparamos los parámetros, indicando el OUTPUT
                            var parameters = new DynamicParameters();
                            parameters.Add(
                                name: "@IdDestino",
                                value: destino,
                                dbType: DbType.String,
                                direction: ParameterDirection.Input);
                            parameters.Add(
                                name: "@IdProveedor",
                                value: proveedor,
                                dbType: DbType.Int32,
                                direction: ParameterDirection.Input);
                            parameters.Add(
                                name: "@FechaDesde",
                                value: item,
                                dbType: DbType.Date,
                                direction: ParameterDirection.Input);
                            parameters.Add(
                                name: "@Origen",
                                value: origen,
                                dbType: DbType.String,
                                direction: ParameterDirection.Input);
                            parameters.Add(
                             name: "@IdIdioma",
                             value: id_idioma,
                             dbType: DbType.String,
                             direction: ParameterDirection.Input);
                            parameters.Add(
                               name: "@IdCampanya",
                               value: id_campanya,
                               dbType: DbType.Int32,
                               direction: ParameterDirection.Input);
                           
                            parameters.Add(
                                name: "@FilasAfectadas",
                                dbType: DbType.Int32,
                                direction: ParameterDirection.Output);

                            // 2) Ejecutamos el SP; Execute devuelve el número de filas afectadas por el comando,
                            //    pero nosotros leeremos el OUTPUT desde los parámetros
                            connection.Execute(
                                sql: "sp_DesactivarServicios",
                                param: parameters,
                                commandType: CommandType.StoredProcedure);

                            // 3) Recuperamos el valor del parámetro OUTPUT
                            int filas = parameters.Get<int>("@FilasAfectadas");
                            Log.Information($"Registros Eliminados {filas}");

                           

                        }
                        catch (Exception ex)
                        {
                            Log.Error(ex, "Error al actualizar la base de datos: {Message}", ex.Message);
                            continue;
                        }
                    }
                }

                //eliminamos las ofertas dadas debaja
               // await EliminarOfertas();
            }

            return 0;
        }


        public async Task EliminarOfertas()
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {
                    await connection.ExecuteAsync(
                        sql: "spEliminaServiciosInactivos",
                        param: null,
                        commandType: CommandType.StoredProcedure
                    );
                }
                catch (Exception ex) { }

            }
        }
    
    }
}
