using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class Servicio_DetalleViewModel
    {
        [Required(ErrorMessage = "El campo ID de Servicio debe de existir.")]
        public int? Id_Servicio { get; set; } 

        [Required(ErrorMessage = "El campo Secuencia debe de existir.")]
        public int Secuencia { get; set; } 

        [Required(ErrorMessage = "El campo ID de Alojamiento debe de existir.")]
        public int Id_Alojamiento { get; set; } 

        [Required(ErrorMessage = "El campo ID de Régimen debe de existir.")]
        [StringLength(2)]
        public string Id_Regimen { get; set; } = null!; 

        [Required(ErrorMessage = "El campo ID de Idioma debe de existir.")]
        [StringLength(2)]
        public string Id_Idioma { get; set; } = null!; 

        [Required(ErrorMessage = "El campo Desde debe de existir.")]
        public DateTime Desde { get; set; } 

        [Required(ErrorMessage = "El campo Hora Desde debe de existir.")]
        [StringLength(5, ErrorMessage = "El campo Hora Desde debe tener el formato HH:mm")]
        public string Hora_Desde { get; set; } = null!; 

        [Required(ErrorMessage = "El campo Hasta debe de existir.")]
        public DateTime Hasta { get; set; } 

        [Required(ErrorMessage = "El campo Hora Hasta debe de existir.")]
        [StringLength(5, ErrorMessage = "El campo Hora Hasta debe tener el formato HH:mm")]
        public string Hora_Hasta { get; set; } = null!; 

        [Required(ErrorMessage = "El campo Noches debe de existir.")]
        public int Noches { get; set; }

      
        //public string Nombre { get; set; }

        // Dropdowns para listas de selección
        public SelectList Servicios { get; set; } = new SelectList(new List<SelectListItem>()); // Lista de servicios
        public SelectList Alojamientos { get; set; } = new SelectList(new List<SelectListItem>()); // Lista de alojamientos
        public SelectList Regimenes { get; set; } = new SelectList(new List<SelectListItem>()); // Lista de regímenes
        public SelectList Idiomas { get; set; } = new SelectList(new List<SelectListItem>()); // Lista de idiomas
    }
}
