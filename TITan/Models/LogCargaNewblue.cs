using System;

namespace Titan.Models
{
    public class LogCargaNewblue
    {
        public int Id_Log { get; set; }
        public string Origen { get; set; }
        public string Destino { get; set; }
        public string Campayas { get; set; }
        public string Regimenes { get; set; }
        public decimal? Descuento_Agencia { get; set; }
        public decimal? Descuento_Travelplan { get; set; }
        public int? Noches { get; set; }
        public DateTime? Fecha_Inicio { get; set; }
        public DateTime? Fecha_Fin { get; set; }
        public string Dias_Habiles { get; set; }
        public string Usuario { get; set; }
        public DateTime? Fecha_Carga { get; set; }
        public string Codigo_Oferta { get; set; }
        public string Mantenimiento { get; set; }


        // 🔵 Nuevos campos
        public int? Status { get; set; }
        public string Mensaje { get; set; }
    }
}
