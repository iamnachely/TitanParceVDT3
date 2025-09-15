namespace TITan.Models
{
    public class HomeContenidoEditModel
    {
        public int Id_Home_Contenido { get; set; }
        public string Id_Idioma { get; set; }
        public int Id_Contenedor { get; set; }
        public int Id_Campanya { get; set; }
        public string Id_Moneda { get; set; }
        public string Id_Pais_Origen { get; set; }
        public string Origen { get; set; }
        public string Id_Destino { get; set; }
        public int Posicion { get; set; }
        public bool Oferta_Especial { get; set; }
        public int Posicion_Anterior { get; set; }
        public bool Intercambiar_Posicion { get; set; }
    }
}
