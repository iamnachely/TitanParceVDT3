using Common.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class FiltroViewModel : Filtro
    {
        [Required]
        [StringLength(2, ErrorMessage = "El ID del idioma no debe exceder los 2 caracteres.")]
        public new string Id_Idioma { get; set; } = null!;

        [Required]
        [StringLength(50, ErrorMessage = "El nombre del filtro no debe exceder los 50 caracteres.")]
        public new string Nombre_Filtro { get; set; } = null!;

        [Required]
        [StringLength(15, ErrorMessage = "El tipo no debe exceder los 15 caracteres.")]
        public new string Tipo { get; set; } = null!;
        public string? Nombre_Filtro_Original { get; set; } // 🔥 Esta faltaba

    }
}
