


using System.Data;
using System.Data.SqlClient;

namespace TITan.Models
{
    public class  ConexionDbContext : IDbConnection
    {
        private readonly string _connectionString;
        private readonly SqlConnection _connection;

        public ConexionDbContext(string connectionString)
        {
            _connectionString = connectionString;
            _connection = new SqlConnection(connectionString);
        }

        public string ConnectionString 
        {

            get { return _connectionString; }
            set { _connection.ConnectionString = value; }
        }

        public int ConnectionTimeout =>  _connection.ConnectionTimeout; 

        public string Database => _connection.Database;

        public ConnectionState State => _connection.State;

        public IDbTransaction BeginTransaction()
        {
            return _connection.BeginTransaction();
        }

        public IDbTransaction BeginTransaction(IsolationLevel il)
        {
            return _connection.BeginTransaction(il);
        }

        public void ChangeDatabase(string databaseName)
        {
            _connection.ChangeDatabase(databaseName);
        }

        public void Close()
        {
            _connection.Close();
        }

        public IDbCommand CreateCommand()
        {
            return _connection.CreateCommand();
        }

        public void Dispose()
        {
            _connection.Dispose();
        }

        public void Open()
        {
            _connection.Open();
        }

    }
}
