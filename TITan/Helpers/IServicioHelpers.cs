using Common.Data.Entities;
using TITan.Models;

namespace TITan.Helpers
{
    public interface IServicioHelpers
    {

        Task InsertaAlojamientoIntegracion(Alojamiento_Integracion3 alojamiento);
        Task <int> CrearServicioAsync(ServicioViewModel model);
        Task<Servicio> ObtenerUltimoServicioAsync();
        Task CrearServicioHotelAsync(Servicio_DetalleViewModel model);

        Task CrearSerivioItinerarioAsync(Servicio_ItinerarioViewModel model);
        Task CrearServicioSuplementoAsync(Servicio_TasaViewModel model);
        Task ActualizarInicio(string destino);


        Task ActualizaAlojamientoDestino(AlojamientoDestinoViewModel model);

        Task ActualizaAlojamientoCombinado(AlojamientoCombinadoViewModel model);
        Task ActualizaAlojamientoCircuito(AlojamientoCircuitoViewModel model);

        Task<string> ObtenerDestinoByHotelId(int id_alojamiento);
        
        Task<List<Hotel>> ObtenerListHotelsByDestinoCircuito(string destino, string id_idioma);

        Task<string> ObtenerDestinosUnidos(int id_servicio, int id_campaya);
      
        Task ActualizarAlojamientoDestino(InicioViewModel model);

        Task InsertarServicioExtra(ServicioExtra servicio);

        Task InsertarNotas(List<Notas> Notas, int Id_Servicio);


        Task<List<HotelInfo>> GetHotelInfoAsync();

        Task<int> InsertarOActualizarAlojamientoAsync(Alojamiento alojamiento);

        int InsertarAlojamientoHabitacion(Alojamiento_Habitacion model);

        Task InsertarServicioHabitacionAsync(Servicio_Habitacion servicio);
        Task EliminarOfertasSinHabitacionesAsync();

        string GenerarCodigoServicio(string userName);
        Task CrearServicioCircuitoAsync(Servicio_CircuitoViewModel model);



    }

}