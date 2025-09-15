using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class Proveedor_KronosViewModel
    {
        [Required(ErrorMessage = "El campo Id Proveedor es obligatorio.")]
        [StringLength(10)]
        public string Id_Proveedor { get; set; }

        [Required(ErrorMessage = "El campo Id Empresa es obligatorio.")]
        [StringLength(10)]
        public string Id_Empresa { get; set; }

        [Required(ErrorMessage = "El campo Id Kronos es obligatorio.")]
        [StringLength(20)]
        public string Id_Kronos { get; set; }

        // Dropdowns para las listas
        public SelectList Proveedores { get; set; } = new SelectList(new List<SelectListItem>()); // Inicializado
        public SelectList Empresas { get; set; } = new SelectList(new List<SelectListItem>()); // Inicializado
        public SelectList Kronos { get; set; } = new SelectList(new List<SelectListItem>()); // Inicializado
    }
}
