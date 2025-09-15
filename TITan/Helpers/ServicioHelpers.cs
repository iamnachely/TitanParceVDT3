using Dapper;
using System.Data.SqlClient;
using System.Data;
using TITan.Models;
using Common.Data.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using DocumentFormat.OpenXml.EMMA;
using System.Globalization;
using Serilog;
using System.Text.Json;

namespace TITan.Helpers
{
    public class ServicioHelpers : IServicioHelpers
    {
        private readonly IConfiguration _configuration;

        public ServicioHelpers(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<int> CrearServicioAsync(ServicioViewModel model)
        {
            int id_servicio = 0;

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {
                    var parameters = new DynamicParameters();

                    // Asignación de parámetros
                    parameters.Add("@tipoServicio", model.Id_Tipo_Servicio);
                    parameters.Add("@idioma", model.Id_Idioma);
                    parameters.Add("@moneda", model.Id_Moneda);
                    parameters.Add("@campanya", model.Id_Campanya);
                    parameters.Add("@proveedor", model.Id_Proveedor);
                    parameters.Add("@apertura", model.Apertura);
                    parameters.Add("@usuario", model.Usuario);
                    parameters.Add("@precioBase", model.Precio_Base);
                    parameters.Add("@descuento", model.Descuento);
                    parameters.Add("@nota", model.Nota);
                    parameters.Add("@activo", model.Activo ? 1 : 0);
                    parameters.Add("@noches", model.Noches);
                    parameters.Add("@precioMasMenos", model.Precio_Mas_Menos);
                    parameters.Add("@codigoServicio", model.Codigo);
                    parameters.Add("@nombre", model.Nombre);
                    parameters.Add("@baja", model.Baja);

                    // Valor de retorno
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                    // Ejecutar el procedimiento almacenado
                    await connection.ExecuteAsync("dbo.spInsertaServicio", parameters, commandType: CommandType.StoredProcedure);

                    // Obtener el valor retornado (id del nuevo servicio)
                    id_servicio = parameters.Get<int>("RETURN_VALUE");
                }
                catch (SqlException ex)
                {
                    // Manejo de errores opcional
                    // Log.Error(ex); o lanzar excepción si es necesario
                }
            }

            return id_servicio;
        }


        public async Task<Servicio> ObtenerUltimoServicioAsync()
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                string query = @"
                                SELECT TOP 1 [id_servicio] 
                                FROM [ViajeVDT].[dbo].[servicio]
                                ORDER BY [id_servicio] DESC";

                return await connection.QueryFirstOrDefaultAsync<Servicio>(query);
            }
        }

        public async Task CrearServicioHotelAsync(Servicio_DetalleViewModel model)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {

                    // Crear los parámetros para el procedimiento almacenado
                    var parameters = new DynamicParameters();
                    parameters.Add("@numero", model.Id_Servicio); // id_servicio válido
                    parameters.Add("@alojamiento", model.Id_Alojamiento);
                    parameters.Add("@idioma", model.Id_Idioma);
                    parameters.Add("@regimen", model.Id_Regimen);
                    parameters.Add("@desde", model.Desde);
                    parameters.Add("@horaDesde", model.Hora_Desde);
                    parameters.Add("@hasta", model.Hasta);
                    parameters.Add("@horaHasta", model.Hora_Hasta);
                    parameters.Add("@noches", model.Noches);

                    // Ejecutar el procedimiento almacenado
                    await connection.ExecuteAsync("dbo.spInsertaServicioDetalle", parameters,
                        commandType: CommandType.StoredProcedure);


                }
                catch (SqlException ex)
                {
                    string errorMessage = $"Error al insertar el detalle del servicio: {ex.Message}";

                }

            }

        }

        public async Task CrearSerivioItinerarioAsync(Servicio_ItinerarioViewModel model)
        {

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {
                    //var desde = Convert.ToDateTime(model.Fecha_Salida.ToString("dd/MM/yyyy"));
                    //var hasta = Convert.ToDateTime(model.Fecha_Regreso.ToString("dd/MM/yyyy"));
                    //Log.Error($"Fecha desde {desde}");
                    //Log.Error($"Fecha hasta {hasta}")

                    var parameters = new DynamicParameters();
                    parameters.Add("@numero", model.Id_Servicio);
                    parameters.Add("@proveedor", model.Id_Proveedor);
                    parameters.Add("@estacionOrigen", model.Id_Estacion_Origen);
                    parameters.Add("@origen", model.Origen);
                    parameters.Add("@idioma", model.Id_Idioma);
                    parameters.Add("@PaisOrigen", model.Id_Pais_Origen);
                    parameters.Add("@estacionDestino", model.Id_Estacion_Destino);
                    parameters.Add("@destino", model.Id_Destino);
                    parameters.Add("@paisDestino", model.Id_Pais_Destino);
                    parameters.Add("@vuelo", model.Vuelo);
                    parameters.Add("@fechaSalida", model.Fecha_Salida);
                    parameters.Add("@horaSalida", model.Hora_Salida);
                    parameters.Add("@fechaRegreso", model.Fecha_Regreso);
                    parameters.Add("@horaRegreso", model.Hora_Regreso);
                    parameters.Add("@clase", model.Clase);
                    parameters.Add("@conexion", model.Conexion ? 1 : 0);

                    await connection.ExecuteAsync("dbo.spInsertaServicioItinerario", parameters,
                        commandType: CommandType.StoredProcedure);


                }
                catch (SqlException ex)
                {
                    string errorMessage = $"Error al insertar el itinerario del servicio: {ex.Message}";

                }

            }

        }


        public async Task CrearServicioSuplementoAsync(Servicio_TasaViewModel model)
        {

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {

                    // Crear los parámetros para el procedimiento almacenado
                    var parameters = new DynamicParameters();
                    parameters.Add("@numeroServicio", model.Id_Servicio);
                    parameters.Add("@nombreSuplemento", model.Id_Tasa);
                    parameters.Add("@codigoIdioma", model.Id_Idioma);
                    parameters.Add("@valor", model.Valor);

                    // Ejecutar el procedimiento almacenado
                    await connection.ExecuteAsync("dbo.spInsertaServicioSuplemento", parameters,
                        commandType: CommandType.StoredProcedure);


                }
                catch (SqlException ex)
                {

                }

            }


        }


        public async Task ActualizarInicio(string destino)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@destino", destino);

                    await connection.ExecuteAsync("dbo.spActualizaInicio", parameters, commandType: CommandType.StoredProcedure);
                }
                catch (SqlException ex)
                {
                    // Manejo de errores si lo deseas
                    // throw;
                }
            }
        }


        public async Task ActualizaAlojamientoDestino(AlojamientoDestinoViewModel model)
        {

            
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {

                    // Crear los parámetros para el procedimiento almacenado
                    var parameters = new DynamicParameters();
                    parameters.Add("@idIdioma", model.idIdioma);
                    parameters.Add("@idTipoServicio", model.idTipoServicio);
                    parameters.Add("@idCampanya", model.idCampanya);
                    parameters.Add("@idMoneda", model.idMoneda);
                    parameters.Add("@idPaisOrigen", model.idPaisOrigen);
                    parameters.Add("@idOrigen", model.idOrigen);
                    parameters.Add("@idDestino", model.idDestino);
                    parameters.Add("@idPaisDestino", model.idPaisDestino);

                    // Ejecutar el procedimiento almacenado
                    await connection.ExecuteAsync("dbo.spActualizaAlojamientoDestino", parameters,
                        commandType: CommandType.StoredProcedure);
                }
                catch (SqlException ex)
                {

                }

            }
        }

        public async Task ActualizaAlojamientoCombinado(AlojamientoCombinadoViewModel model)
        {


            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {

                    // Crear los parámetros para el procedimiento almacenado
                    var parameters = new DynamicParameters();
                    parameters.Add("@idIdioma", model.IdIdioma);
                    parameters.Add("@idTipoServicio", model.IdTipoServicio);
                    parameters.Add("@idCampanya", model.IdCampanya);
                    parameters.Add("@idMoneda", model.IdMoneda);
                    parameters.Add("@idPaisOrigen", model.IdPaisOrigen);
                    parameters.Add("@idOrigen", model.IdOrigen);
                    parameters.Add("@idPaisDestino", model.IdPaisDestino);
                    parameters.Add("@idDestino", model.IdDestino);

                    // Ejecutar el procedimiento almacenado
                    await connection.ExecuteAsync("dbo.spActualizaAlojamientoCombinado", parameters,
                        commandType: CommandType.StoredProcedure);
                }
                catch (SqlException ex)
                {
                    Log.Error("Error al actualizar el alojamiento combinado: {0}", ex.Message);
                }

            }
        }

        public async Task<string> ObtenerDestinoByHotelId(int id_alojamiento)
        {


            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                string result = "";
                try
                {
                    string query = @"
                                select id_destino 
                                from alojamiento 
                                where id_alojamiento = @id_alojamiento";

                    result = await connection.QueryFirstOrDefaultAsync<string>(query, new { id_alojamiento });
                }
                catch (SqlException ex)
                {
                    Log.Error("Error al obtener el destino del alojamiento indicado: {0}", ex.Message);
                }

                return result;

            }
        }

        public async Task<List<Hotel>> ObtenerListHotelsByDestinoCircuito(string destino, string id_idioma)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {
                    string query = @"
                                select * 
                                from alojamiento 
                                where id_destino = @destino and circuito = 1 and id_idioma = @id_idioma";

                    var result = await connection.QueryAsync<Hotel>(query, new { destino, id_idioma });
                    return result.ToList();
                }
                catch (SqlException ex)
                {
                    Log.Error("Error al obtener los hoteles del destino indicado: {0}", ex.Message);
                }

                return new List<Hotel>();

            }
        }
            public async Task<string> ObtenerDestinosUnidos(int id_servicio, int id_campaya)
            {
                using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    try
                    {
                        string query = @"
                                        SELECT DISTINCT DBO.fnUneDestino(@id_servicio) as destino";

                        var result =
                            await connection.QueryFirstOrDefaultAsync<string>(query, new { id_servicio });
                        return result;
                    }
                    catch (SqlException ex)
                    {
                        Log.Error("Error al obtener el destino unido: {0}", ex.Message);
                    }

                    return "";

                }
                
            }

        public async Task ActualizarAlojamientoDestino(InicioViewModel model)
        {


            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {

                    // Crear los parámetros para el procedimiento almacenado

                    var parameters = new DynamicParameters();
                    parameters.Add("@idIdioma", model.idIdioma);
                    parameters.Add("@idTipoServicio", model.tipoServicio);
                    parameters.Add("@idCampanya", model.idCampanya);
                    parameters.Add("@idMoneda", model.idMoneda);
                    parameters.Add("@idPaisOrigen", model.idPaisOrigen);
                    parameters.Add("@idOrigen", model.origen);
                    parameters.Add("@idPaisDestino", model.idPaisDestino);
                    parameters.Add("@idDestino", model.destino);


                    // Ejecutar el procedimiento almacenado
                    await connection.ExecuteAsync("spActualizaAlojamientoDestino", parameters, commandType: CommandType.StoredProcedure);
                }
                catch (SqlException ex)
                {

                }
            }
        }

        public async Task InsertarServicioExtra(ServicioExtra servicio)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {

                    var parameters = new
                    {
                        id_servicio = servicio.IdServicio,
                        secuencia_detalle = servicio.SecuenciaDetalle,
                        secuencia = servicio.Secuencia,
                        id_tipo_servicio = servicio.IdTipoServicio,
                        desde = servicio.Desde,
                        hasta = servicio.Hasta,
                        nombre = servicio.Nombre,
                        descripcion = servicio.Descripcion == null ? "Sin Descripcion" : servicio.Descripcion,
                        cancelable = servicio.Cancelable,
                        precio = servicio.Precio
                    };

                    await connection.ExecuteAsync("spInsertaServicioExtra", parameters, commandType: CommandType.StoredProcedure);
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }


        public async Task InsertarNotas(List<Notas> Notas, int Id_Servicio)
        {
            var notas = Notas.Where(x => x.Idioma != "").ToList();
            var informaciones = Notas.Where(x => x.Idioma == "").ToList();

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {

                try
                {
                    foreach (var nota in notas)
                    {

                        await connection.ExecuteAsync("spInsertaServicioNota", new { numero = Id_Servicio, idIdioma = nota.Idioma, nota1 = nota.Texto, nota2 = "" , tipo = nota.Tipo },
                            commandType: CommandType.StoredProcedure);
                    }

                    foreach (var nota in informaciones)
                    {

                        await connection.ExecuteAsync("spInsertaServicioNota", new { numero = Id_Servicio, idIdioma = "", nota1 = nota.Texto, nota2 = "", tipo = nota.Tipo },
                            commandType: CommandType.StoredProcedure);
                    }
                }
                catch (SqlException ex)
                {
                    Log.Error("Error al insertar las notas: {0}", ex.Message);
                }

            }

        }

        private readonly IWebHostEnvironment _env;

        public ServicioHelpers(IConfiguration configuration, IWebHostEnvironment env)
        {
            _configuration = configuration;
            _env = env;
        }

        public async Task<List<HotelInfo>> GetHotelInfoAsync()
        {
            var filePath = Path.Combine(_env.ContentRootPath, "Data", "hotelesTravelPlan.json");

            if (!File.Exists(filePath))
                return new List<HotelInfo>();

            var jsonContent = await File.ReadAllTextAsync(filePath);

            var result = JsonSerializer.Deserialize<HotelInfoContainer>(jsonContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return result?.HotelInfoList ?? new List<HotelInfo>();
        }

        public async Task<int> InsertarOActualizarAlojamientoAsync(Alojamiento alojamiento)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {
                    var parameters = new DynamicParameters();

                    parameters.Add("@in_id_alojamiento", alojamiento.Id_Alojamiento, DbType.Int32, ParameterDirection.Input);
                    parameters.Add("@id_idioma", alojamiento.Id_Idioma);
                    parameters.Add("@id_tipo_alojamiento", alojamiento.Id_Tipo_Alojamiento);
                    parameters.Add("@id_destino", alojamiento.Id_Destino);
                    parameters.Add("@id_pais", alojamiento.Id_Pais);
                    parameters.Add("@nombre", alojamiento.Nombre);
                    parameters.Add("@caratula", alojamiento.Caratula);
                    parameters.Add("@descripcion", alojamiento.Descripcion);
                    parameters.Add("@grupo", alojamiento.Grupo);
                    parameters.Add("@categoria", alojamiento.Categoria);
                    parameters.Add("@latitude", alojamiento.Latitude);
                    parameters.Add("@longitude", alojamiento.Longitude);
                    parameters.Add("@categoria_circuito", alojamiento.Categoria_Circuito);
                    parameters.Add("@circuito", '0'); // Conversión string->bool si necesario

                    // Parámetro de salida
                    parameters.Add("@id_alojamiento", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    await connection.ExecuteAsync(
                        "InsertarOActualizarAlojamiento",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    // Obtener el ID resultante
                    int id = parameters.Get<int>("@id_alojamiento");
                    return id;
                }
                catch (Exception ex)
                {

                }

                return 0;
            }
        }


        public int InsertarAlojamientoHabitacion(Alojamiento_Habitacion model)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@id_alojamiento", model.Id_Alojamiento);
                    parameters.Add("@id_idioma", model.Id_Idioma);
                    parameters.Add("@id_tipo_habitacion", model.Id_Tipo_Habitacion);
                    parameters.Add("@codigo", model.Codigo);
                    parameters.Add("@nombre", model.Nombre);
                    parameters.Add("@grupo", model.Grupo);
                    parameters.Add("@nota", model.Nota);
                    parameters.Add("@precio", model.Precio);
                    parameters.Add("@codigo_newblue", model.Codigo_NewBlue);
                    parameters.Add("@nombre_newblue", model.Nombre_Newblue);

                    // Ejecutar el procedimiento y devolver el nuevo id_habitacion
                    return connection.QuerySingle<int>(
                        "InsertarAlojamientoHabitacion",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );
                }
                catch (Exception ex)
                {

                    Log.Error(ex.Message);
                    return 0;

                }


            }

        }



        public async Task InsertarServicioHabitacionAsync(Servicio_Habitacion servicio)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {

                    await connection.ExecuteAsync(
                                "InsertarServicioHabitacion",
                                param: servicio,  // Aquí pasamos la clase directamente
                                commandType: CommandType.StoredProcedure
                                    );
                }
                catch (Exception ex)
                {
                    Log.Error("Error al insertar el servicio de habitación: {0}", ex.Message);
                }
            }
        }
        public async Task EliminarOfertasSinHabitacionesAsync()
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {
                    await connection.ExecuteAsync("dbo.spElminaOfertaHabitacion", commandType: CommandType.StoredProcedure);
                }
                catch (SqlException ex)
                {
                    // Puedes registrar el error o manejarlo como desees
                    Console.WriteLine("❌ Error al eliminar ofertas: " + ex.Message);
                }
            }
        }

        public string GenerarCodigoServicio(string userName)
        {
            string fecha = DateTime.Now.ToString("yyyyMMddHHmmss");
            return $"{userName}{fecha}";
        }

        public async Task InsertaAlojamientoIntegracion(Alojamiento_Integracion3 alojamiento)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {
                   
                        await connection.ExecuteAsync(
                            "InsertarAlojamientoIntegracionSiNoExiste",
                            alojamiento,
                            commandType: CommandType.StoredProcedure
                        );
                    
                }
                catch (Exception)
                {

                    throw;
                }
            }
        }



        public async Task CrearServicioCircuitoAsync(Servicio_CircuitoViewModel model)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {
                    string sql = @"
                INSERT INTO servicio_circuito
                (
                    id_servicio,
                    nombre_circuito,
                    id_idoma,
                    desde,
                    hasta
                )
                VALUES
                (
                    @Id_Servicio,
                    @Nombre_Circuito,
                    @Id_Idioma,
                    @Desde,
                    @Hasta
                )";

                    var parametros = new
                    {
                        Id_Servicio = model.Id_Servicio,
                        Nombre_Circuito = model.Nombre_Circuito,
                        Id_Idioma = model.Id_Idioma,
                        Desde = model.Desde,
                        Hasta = model.Hasta
                    };

                    await connection.ExecuteAsync(sql, parametros);
                }
                catch (SqlException ex)
                {
                    string errorMessage = $"❌ Error al insertar el servicio circuito: {ex.Message}";
                    // Puedes lanzar la excepción si necesitas propagar el error
                    throw new Exception(errorMessage);
                }
            }
        }








        public async Task ActualizaAlojamientoCircuito(AlojamientoCircuitoViewModel model)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {
                    // Crear los parámetros para el procedimiento almacenado
                    var parameters = new DynamicParameters();
                    parameters.Add("@idIdioma", model.IdIdioma);
                    parameters.Add("@idTipoServicio", model.IdTipoServicio);
                    parameters.Add("@idCampanya", model.IdCampanya);
                    parameters.Add("@idMoneda", model.IdMoneda);
                    parameters.Add("@idPaisOrigen", model.IdPaisOrigen);
                    parameters.Add("@idOrigen", model.IdOrigen);
                    parameters.Add("@idPaisDestino", model.IdPaisDestino);
                    parameters.Add("@idDestino", model.IdDestino);

                    // Ejecutar el procedimiento almacenado
                    await connection.ExecuteAsync("dbo.spActualizaAlojamientoCircuito", parameters, commandType: CommandType.StoredProcedure);
                }
                catch (SqlException ex)
                {
                    Log.Error("Error al actualizar el alojamiento circuito: {0}", ex.Message);
                }
            }
        }






    }
}

