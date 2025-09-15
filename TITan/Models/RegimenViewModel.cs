using Common.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class RegimenViewModel : Regimen
    {
        [Required]
        [StringLength(2, ErrorMessage = "El ID del régimen no debe exceder los 2 caracteres.")]
        public new string Id_Regimen { get; set; } = null!;

        [Required]
        [StringLength(2, ErrorMessage = "El ID del idioma no debe exceder los 2 caracteres.")]
        public new string Id_Idioma { get; set; } = null!;

        [Required]
        [StringLength(255, ErrorMessage = "La descripción no debe exceder los 255 caracteres.")]
        public new string Descripcion { get; set; } = null!;
    }
}
