using Common.Data.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class TurismoViewModel
    {
        [Required]
        public string Id_Idioma { get; set; }

        [Required]
        [StringLength(20, ErrorMessage = "El nombre no debe exceder los 20 caracteres.")]
        public string Nombre { get; set; }

    public List<SelectListItem> ListaIdiomas { get; set; } = new();
    }
}