using Common.Data.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class CampanyaViewModel:Campanya
    {
        [Required]
        public short Id_Campanya { get; set; }

        [Required]
        public string Id_Idioma { get; set; }

        [Required]
        public string Id_Tipo_Servicio { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "El nombre no debe exceder los 100 caracteres.")]
        public new string Nombre { get; set; }

        [StringLength(500, ErrorMessage = "La descripción no debe exceder los 500 caracteres.")]
        public string Descripcion { get; set; }
        public string? NombreCampanya { get; set; }
        public decimal Porcentaje { get; set; }




        public List<SelectListItem> ListaIdiomas { get; set; } = new();
        public List<SelectListItem> ListaTiposServicio { get; set; } = new();




    }
}
