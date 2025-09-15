using Common.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class ZonaViewModel : Zona
    {
        [Required]
        [StringLength(20, ErrorMessage = "El tipo de zona no debe exceder los 20 caracteres.")]
        public string Id_Tipo_Zona { get; set; }

        [Required]
        [StringLength(2, ErrorMessage = "El código del país debe tener máximo 2 caracteres.")]
        public string Id_Pais { get; set; }

        [Required]
        [StringLength(2, ErrorMessage = "El código del idioma debe tener máximo 2 caracteres.")]
        public string Id_Idioma { get; set; }
    }
}


