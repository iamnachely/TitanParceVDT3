using Common.Data.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class TasaViewModel : Tasa
    {
        [Required]
        [StringLength(50, ErrorMessage = "El ID de la tasa no debe exceder los 50 caracteres.")]
        public new string Id_Tasa { get; set; } = null!;

        // ⚠️ Este formulario NO usa el simple:
        [ValidateNever]
        [StringLength(2, ErrorMessage = "El ID del idioma no debe exceder los 2 caracteres.")]
        public new string? Id_Idioma { get; set; }

        [Required]
        [StringLength(30, ErrorMessage = "El ID del tipo de tasa no debe exceder los 30 caracteres.")]
        public new string Id_Tipo_Tasa { get; set; } = null!;

        [Display(Name = "Idiomas")]
        public List<string> IdiomasSeleccionados { get; set; } = new();

        // ✅ IEnumerable<SelectListItem> para soportar múltiple y marcar seleccionados
        public IEnumerable<SelectListItem>? Idiomas { get; set; }
    }
}

