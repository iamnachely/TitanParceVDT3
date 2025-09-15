namespace TITan.Models
{
    public class OrdenCombinadoEditModel
    {
        public int Id_Orden_Combinado { get; set; }
        public int Id_Contenedor { get; set; }
        public string Nombre { get; set; }
        public int Posicion { get; set; }
        public int Posicion_Anterior { get; set; }
        public int? Id_Ciudad1 { get; set; }
        public int? Id_Ciudad2 { get; set; }
        public int? Id_Ciudad3 { get; set; }
        public int? Id_Ciudad4 { get; set; }
        public bool Oferta_Especial { get; set; }
        public int? Id_Campanya { get; set; }
        public bool Intercambiar_Posicion { get; set; }
    }
}
