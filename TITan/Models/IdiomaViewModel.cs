using Common.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class IdiomaViewModel : Idioma
    {
        [Required]
        [StringLength(2, ErrorMessage = "El ID del idioma no debe exceder los 2 caracteres.")]
        public new string Id_Idioma { get; set; } = null!;

        [Required]
        [StringLength(50, ErrorMessage = "El nombre no debe exceder los 50 caracteres.")]
        public new string Nombre { get; set; } = null!;
    }
}

