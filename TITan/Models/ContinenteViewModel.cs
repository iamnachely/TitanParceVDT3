using Common.Data.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class ContinenteViewModel : Continente
    {
        [Required]
        [StringLength(2, ErrorMessage = "El Id de Idioma no debe exceder los 2 caracteres.")]
        public string Id_Idioma { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "El nombre del continente no debe exceder los 50 caracteres.")]
        public string? Nombre_Continente { get; set; }

        public string? Nombre_Continente_Original { get; set; }

        // Para el select dinámico
        public SelectList? Idiomas { get; set; }
        public bool SoloLecturaIdioma { get; set; } = false;

    }
}

