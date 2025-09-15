using Common.Data.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class Alojamiento_FiltroViewModel : Alojamiento_Filtro
    {
        [Required]
        [StringLength(2, ErrorMessage = "El ID del idioma no debe exceder los 2 caracteres.")]
        public new string Id_Idioma { get; set; } = null!;

        [Required]
        [StringLength(50, ErrorMessage = "El nombre del filtro no debe exceder los 50 caracteres.")]
        public new string Nombre_Filtro { get; set; } = null!;

        [Required]
        public new int Id_Alojamiento { get; set; }


        [Required]
        public new int Grupo { get; set; }




        public List<SelectListItem> Filtros { get; set; } = new List<SelectListItem>();  // Nueva propiedad para el select
        public SelectList Idiomas { get; set; } = new SelectList(new List<SelectListItem>());     // Inicializado



    }
}

