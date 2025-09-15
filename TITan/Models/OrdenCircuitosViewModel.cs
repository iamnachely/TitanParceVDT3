using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class OrdenCircuitosViewModel
    {
        public int? Id_Contenedor { get; set; }
        [Required]
        [MaxLength(255)]
        public string Nombre { get; set; }
        public int Posicion { get; set; }
        public bool Oferta_Especial { get; set; }
        public int? Id_Campanya { get; set; }
        public List<int> Ciudades { get; set; } = new List<int>();
    }
}
