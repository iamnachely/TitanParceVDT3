using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class Servicio_TasaViewModel
    {
        [Required(ErrorMessage = "El campo ID de Servicio debe de existir.")]
        public int? Id_Servicio { get; set; } // id_Servicio de la tabla "servicio".

        [Required(ErrorMessage = "El campo ID de Tasa debe de existir.")]
        [StringLength(30, ErrorMessage = "El campo ID de Tasa permite un máximo de 30 caracteres.")]
        public string Id_Tasa { get; set; } = null!; // id_tasa de la tabla "id_tasa".

        [Required(ErrorMessage = "El campo Idioma debe de existir.")]
        [StringLength(2, ErrorMessage = "El campo Idioma permite un máximo de 2 caracteres.")]
        public string Id_Idioma { get; set; } = null!; // nombre de la tabla "idioma".

        [Required(ErrorMessage = "El campo Valor debe de existir.")]
        [Range(0, double.MaxValue, ErrorMessage = "El valor debe ser un número positivo.")]
        public decimal Valor { get; set; } // Precio de la tasa.

        // Dropdowns para listas de selección
        public SelectList Servicios { get; set; } = new SelectList(new List<SelectListItem>()); // Lista de servicios
        public SelectList Tasas { get; set; } = new SelectList(new List<SelectListItem>()); // Lista de tasas
        public SelectList Idiomas { get; set; } = new SelectList(new List<SelectListItem>()); // Lista de idiomas
    }
}

