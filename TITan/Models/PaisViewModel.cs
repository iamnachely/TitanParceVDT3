using Common.Data.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class PaisViewModel : Pais
    {
        [Required]
        [StringLength(2, ErrorMessage = "El ID del país no debe exceder los 2 caracteres.")]
        public new string Id_Pais { get; set; } = null!;

        // Este formulario NO usa el idioma simple:
        [ValidateNever] // <-- evita validación aquí aunque la base lo tenga requerido
        [StringLength(2, ErrorMessage = "El ID del idioma no debe exceder los 2 caracteres.")]
        public new string? Id_Idioma { get; set; }

        [StringLength(20, ErrorMessage = "El ID de la zona no debe exceder los 20 caracteres.")]
        public new string? Id_Zona { get; set; }

        [StringLength(15, ErrorMessage = "El nombre del continente no debe exceder los 15 caracteres.")]
        public new string? Nombre_Continente { get; set; }

        [Required]
        [StringLength(30, ErrorMessage = "El nombre no debe exceder los 30 caracteres.")]
        public new string Nombre { get; set; } = null!;

        // Multi-idioma
        [Display(Name = "Idiomas")]
        public List<string> IdiomasSeleccionados { get; set; } = new();

        // Para poblar el <select>
        public SelectList? Idiomas { get; set; }
    }
}
