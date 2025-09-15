using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TITan.Models
{
    public class Tipo_HabitacionViewModel
    {
        // [Required(ErrorMessage = "El campo Tipo Habitación debe de existir.")]

        [StringLength(2)]

        public string? Id_Idioma { get; set; } = null!;

        [Required(ErrorMessage = "El campo Tipo Habitación debe de existir.")]
        [StringLength(30)]

        public string Id_Tipo_Habitacion { get; set; } = null!;

        public SelectList Idiomas { get; set; } = new SelectList(new List<SelectListItem>());     // Inicializado
    }
}
