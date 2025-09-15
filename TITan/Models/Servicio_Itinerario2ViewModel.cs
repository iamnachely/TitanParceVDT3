namespace TITan.Models
{
    public class Servicio_Itinerario2ViewModel
    {
        public int Id_Servicio { get; set; }
        public short Segmento { get; set; }
        public string Id_Proveedor { get; set; }
        public string Id_Estacion_Origen { get; set; }
        public string Origen { get; set; }
        public string Id_Idioma { get; set; }
        public string Id_Pais_Origen { get; set; }
        public string Id_Estacion_Destino { get; set; }
        public string Destino { get; set; }
        public string Id_Pais_Destino { get; set; }
        public string Vuelo { get; set; }
        public DateTime? Fecha_Salida { get; set; }
        public string Hora_Salida { get; set; }
        public DateTime? Fecha_Regreso { get; set; }
        public string Hora_Regreso { get; set; }
        public string Clase { get; set; }
        public bool Conexion { get; set; }
    }
}
