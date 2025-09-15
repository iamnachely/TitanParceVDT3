namespace TITan.Models
{
    public class Alojamiento_Integracion4
    {
        public int Id_Integracion_Jolidey { get; set; }
        public string Tipo { get; set; }
        public int Id_Alojamiento { get; set; }
        public string Codigo_Newblue { get; set; }
        public int? Id_Hotel { get; set; }     // Acepta NULL
        public int? Id_Hc { get; set; }        // Acepta NULL
    }
}
