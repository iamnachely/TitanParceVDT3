using Common.Data.Entities;
using Dapper;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;

namespace TITan.Helpers
{
    public class Repository<T> : IRepository<T> where T : class
    {


        //private readonly string _configuration.GetConnectionString("DefaultConnection");
        private readonly IConfiguration _configuration;
        public Repository(IConfiguration configuration)
        {

            _configuration = configuration;
            //_configuration.GetConnectionString("DefaultConnection") = _configuration.GetConnectionString("DefaultConnection");
        }

        public async Task ActualizarAsync(T entidad, string id)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {
                    if (connection.State != ConnectionState.Open)
                    {
                        await connection.OpenAsync();
                    }

                    var sql = $"UPDATE {typeof(T).Name} SET {string.Join(", ", typeof(T).GetProperties().Select(p => $"{p.Name} = @{p.Name}"))} WHERE {typeof(T).GetProperties().First(p => p.Name == id).Name} = @{typeof(T).GetProperties().First(p => p.Name == id).Name}";
                    await connection.ExecuteAsync(sql, entidad);

                }
                catch (Exception)
                {

                    throw;
                }

            }
        }

   

        public async Task ActualizarAsync(T entidad)
    {
        using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
        {
            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            // 🔍 Detectar propiedad marcada con [Key]
            var propiedadClave = typeof(T).GetProperties()
                .FirstOrDefault(p => Attribute.IsDefined(p, typeof(KeyAttribute)));

            if (propiedadClave == null)
                throw new Exception("No se encontró ninguna propiedad marcada con [Key]");

            var nombreClave = propiedadClave.Name;
            var valorClave = propiedadClave.GetValue(entidad);

            // 🧼 Excluir la clave del SET
            var propiedadesUpdate = typeof(T).GetProperties()
                .Where(p => p.Name != nombreClave);

            var setClause = string.Join(", ", propiedadesUpdate.Select(p => $"{p.Name} = @{p.Name}"));

            var sql = $"UPDATE {typeof(T).Name} SET {setClause} WHERE {nombreClave} = @ClaveValor";

            var parametros = new DynamicParameters(entidad);
            parametros.Add("@ClaveValor", valorClave);

            await connection.ExecuteAsync(sql, parametros);
        }
    }



        public async Task AgregarAsync(T entidad)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {

                    if (connection.State != ConnectionState.Open)
                    {
                        await connection.OpenAsync();
                    }

                    var sql = $"INSERT INTO {typeof(T).Name} ({string.Join(", ", typeof(T).GetProperties().Select(p => p.Name))}) VALUES ({string.Join(", ", typeof(T).GetProperties().Select(p => $"@{p.Name}"))})";

                    await connection.ExecuteAsync(sql, entidad);



                }
                catch (Exception)
                {

                    throw;
                }

            }
        }


        public async Task AgregarAutoIncrementableAsync(T entidad)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {
                    if (connection.State != ConnectionState.Open)
                        await connection.OpenAsync();

                    // Excluir propiedades marcadas con [Key] y que sean int (asumiendo que es Identity)
                    var propiedades = typeof(T).GetProperties()
                        .Where(p => !(Attribute.IsDefined(p, typeof(KeyAttribute)) && p.PropertyType == typeof(int)));

                    var columnas = string.Join(", ", propiedades.Select(p => p.Name));
                    var valores = string.Join(", ", propiedades.Select(p => $"@{p.Name}"));

                    var sql = $"INSERT INTO {typeof(T).Name} ({columnas}) VALUES ({valores})";

                    await connection.ExecuteAsync(sql, entidad);
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }


        public async Task AgregarAsync(T entidad, string nombreTabla)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {

                    if (connection.State != ConnectionState.Open)
                    {
                        await connection.OpenAsync();
                    }

                    var sql = $"INSERT INTO {nombreTabla} ({string.Join(", ", typeof(T).GetProperties().Select(p => p.Name))}) VALUES ({string.Join(", ", typeof(T).GetProperties().Select(p => $"@{p.Name}"))})";

                    await connection.ExecuteAsync(sql, entidad);
                }
                catch (Exception)
                {

                    throw;
                }
            }
        }

        public Task EliminarAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<T> ObtenerPorIdAsync(dynamic idParam, string columnaId)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {

                try
                {

                    if (connection.State != ConnectionState.Open)
                    {
                        await connection.OpenAsync();
                    }

                    var sql = $"SELECT  Top(1) * FROM {typeof(T).Name} WHERE {columnaId} = @Id";

                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", idParam);

                    var result = await connection.QuerySingleOrDefaultAsync<T>(sql, parameters);

                    return result;
                }
                catch (Exception)
                {
                    throw;
                }

            }
        }

        public async Task<IEnumerable<T>> GetIdAllAsync(dynamic idParam, string columnaId)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {

                try
                {

                    if (connection.State != ConnectionState.Open)
                    {
                        await connection.OpenAsync();
                    }

                    var sql = $"SELECT * FROM {typeof(T).Name} WHERE {columnaId} = @Id";

                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", idParam);

                    var result = await connection.QueryAsync<T>(sql, parameters);

                    return result;
                }
                catch (Exception)
                {
                    throw;
                }

            }
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {

                    if (connection.State != ConnectionState.Open)
                    {
                        await connection.OpenAsync();
                    }

                    var result = await connection.QueryAsync<T>($"SELECT * FROM {typeof(T).Name}");
                    return result;
                }
                catch (Exception)
                {

                    throw;
                }

            }
        }

        public async Task<IEnumerable<T>> BuscarAsync(string sentencia)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {

                try
                {
                    if (connection.State != ConnectionState.Open)
                    {
                        await connection.OpenAsync();
                    }
                    var sql = $"SELECT * FROM {typeof(T).Name} WHERE {sentencia}";

                    var result = await connection.QueryAsync<T>(sql);
                    return result;
                }
                catch (Exception)
                {
                    throw;
                }

            }
        }


        public async Task<IEnumerable<TResult>> InnerJoinAsync<TLeft, TRight, TResult>(string leftTable, string rightTable, string onClause, Func<TLeft, TRight, TResult> resultSelector, string idComparar)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {

                try
                {
                    if (connection.State != ConnectionState.Open)
                    {
                        await connection.OpenAsync();
                    }

                    var query = $"SELECT * FROM {leftTable} INNER JOIN {rightTable} ON {onClause}";


                    var result = await connection.QueryAsync<TLeft, TRight, TResult>(
                                    query,
                                    (left, right) => resultSelector(left, right),
                                    splitOn: idComparar // ajustar según sea necesario
                                );

                    return result;
                }
                catch (Exception)
                {

                    throw;
                }
            }

        }


        public async Task<T> GetUserByEmailAsync(string email)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                try
                {

                    if (connection.State != ConnectionState.Open)
                    {
                        connection.Open();
                    }

                    var sql = $"SELECT * FROM {typeof(T).Name} WHERE email = @email";

                    var parameters = new DynamicParameters();
                    parameters.Add("@email", email);

                    return await connection.QueryFirstOrDefaultAsync<T>(sql, parameters);

                }
                catch (Exception)
                {
                    throw;
                }

            }
        }

        public async Task<int> ObtenerUltimoIdAsync(string nombreParametro)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                string query = @$"
                                SELECT TOP 1 {nombreParametro}+1 as {nombreParametro}
                                    FROM {typeof(T).Name}  ORDER BY {nombreParametro} DESC";

                return await connection.QueryFirstOrDefaultAsync<int>(query);
            }
        }





    }



}


