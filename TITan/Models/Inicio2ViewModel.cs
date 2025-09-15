using System.Text.Json.Serialization;
namespace TITan.Models
{
    public class Inicio2ViewModel
    {
        [JsonPropertyName("id_Servicio")]
        public int Id_Servicio { get; set; }

        [JsonPropertyName("id_Idioma")]
        public string Id_Idioma { get; set; }

        [JsonPropertyName("tipo_Servicio")]
        public string Tipo_Servicio { get; set; }

        [JsonPropertyName("id_Campanya")]
        public int? Id_Campanya { get; set; }

        [JsonPropertyName("id_Moneda")]
        public string Id_Moneda { get; set; }

        [JsonPropertyName("id_Pais_Origen")]
        public string Id_Pais_Origen { get; set; }

        [JsonPropertyName("origen")]
        public string Origen { get; set; }

        [JsonPropertyName("id_PaisDestino")]
        public string Id_PaisDestino { get; set; }

        [JsonPropertyName("id_Destino")]
        public string Id_Destino { get; set; }

        [JsonPropertyName("caratulaDestino")]
        public string CaratulaDestino { get; set; }

        [JsonPropertyName("descripcion")]
        public string Descripcion { get; set; }

        [JsonPropertyName("latitud")]
        public decimal? Latitud { get; set; }

        [JsonPropertyName("longitud")]
        public decimal? Longitud { get; set; }

        [JsonPropertyName("precioWeb")]
        public decimal? PrecioWeb { get; set; }

        [JsonPropertyName("id_Contenedor")]
        public int? Id_Contenedor { get; set; }

        [JsonPropertyName("contenedor")]
        public string Contenedor { get; set; }

        [JsonPropertyName("posicion_Contenedor")]
        public int? Posicion_Contenedor { get; set; }

        [JsonPropertyName("posicion_Destino")]
        public int? Posicion_Destino { get; set; }


        public string? Nombre_Campanya { get; set; }

    }
}