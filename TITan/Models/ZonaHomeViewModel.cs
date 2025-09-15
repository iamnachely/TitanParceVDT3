using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class ZonaHomeViewModel
    {
        public int Id_Zona { get; set; }
        public int Id_Ciudad { get; set; }
        [Required]
        [MaxLength(255)]
        public string Nombre { get; set; }
        public int Id_Contenedor { get; set; }
    }
}
