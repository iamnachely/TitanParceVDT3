using System;

namespace Titan.Models
{
    public class Alojamiento_Destino
    {
        public int Id_Servicio { get; set; }
        public string Id_Idioma { get; set; }
        public string Id_Tipo_Servicio { get; set; }
        public int Id_Campanya { get; set; }
        public string Id_Moneda { get; set; }
        public string Id_Pais_Origen { get; set; }
        public string Id_Origen { get; set; }
        public string Id_Pais_Destino { get; set; }
        public string Id_Destino { get; set; }
        public string Id_Alojamiento { get; set; }
        public string Nombre_Alojamiento { get; set; }
        public string Descripcion_Regimen { get; set; }
        public string Grupo { get; set; }
        public string Categoria { get; set; }
        public string Caratula { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string Desde { get; set; }
        public string Noches { get; set; }
        public int Id_Habitacion { get; set; }
        public decimal Precio_Web { get; set; }
    }
}
