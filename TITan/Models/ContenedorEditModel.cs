using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class ContenedorEditModel
    {
        public int Id_Contenedor { get; set; }
        public string Nombre { get; set; }
        public int Posicion { get; set; }
        public bool Estado { get; set; }
        public int Posicion_Anterior { get; set; }
        public bool Intercambiar_Posicion { get; set; }
    }
}
