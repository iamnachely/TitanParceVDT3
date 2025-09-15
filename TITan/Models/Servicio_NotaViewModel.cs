using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class Servicio_NotaViewModel
    {
        [Required(ErrorMessage = "El campo ID de Servicio debe de existir.")]
        public int Id_Servicio { get; set; } // Se toma de la tabla "servicio" columna "id_servicio".

        [Required(ErrorMessage = "El campo Secuencia debe de existir.")]
        public int Secuencia { get; set; } // Se obtiene automáticamente en base al ID de servicio.

        [Required(ErrorMessage = "El campo Nota 1 debe de existir.")]
        [StringLength(int.MaxValue, ErrorMessage = "La Nota 1 permite una descripción extensa.")]
        public string Nota1 { get; set; } = null!; // Permitir una descripción para nota1.

        [Required(ErrorMessage = "El campo Nota 2 debe de existir.")]
        [StringLength(int.MaxValue, ErrorMessage = "La Nota 2 permite una descripción extensa.")]
        public string Nota2 { get; set; } = null!; // Permitir una descripción para nota2.

        // Dropdown para lista de selección de servicios
        public SelectList Servicios { get; set; } = new SelectList(new List<SelectListItem>()); // Lista de servicios
    }
}
