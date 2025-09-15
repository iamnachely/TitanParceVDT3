using Common.Data.Entities;

namespace TITan.Helpers
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> ObtenerPorIdAsync(dynamic id, string columnaId);
        Task AgregarAsync(T entidad);
        Task AgregarAsync(T entidad, string nombreTabla);
       
        Task ActualizarAsync(T entidad, string id);
        Task EliminarAsync(int id);
        Task<IEnumerable<T>> BuscarAsync(string sentencia);
        Task<T> GetUserByEmailAsync(string email);
        Task<IEnumerable<T>> GetIdAllAsync(dynamic idParam, string columnaId);
        Task<IEnumerable<TResult>> InnerJoinAsync<TLeft, TRight, TResult>(string leftTable, string rightTable, string onClause, Func<TLeft, TRight, TResult> resultSelector, string idComparar);
        Task<int> ObtenerUltimoIdAsync(string nombreParametro);
        Task AgregarAutoIncrementableAsync(T entidad);
        Task ActualizarAsync(T entidad);
    }
}
