
namespace TITan.Helpers
{
    public interface IUtilsHelpers
    {
        List<DateTime> ListaFechas(DateTime fechaInicio, DateTime fechaFin, string diaCheck);
        Task<int>  bajaOfertaFechas(List<DateTime> listaFechas, int proveedor, string destino, string origen, string id_idioma, int id_campanya);
    }
}