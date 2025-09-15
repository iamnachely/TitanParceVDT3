using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class ContenedorViewModel
    {
        public int Id_Contenedor { get; set; }
        [Required]
        [MaxLength(255)]
        public string Nombre { get; set; }
        public int Posicion { get; set; }
        public bool Estado { get; set; }
    }
}
