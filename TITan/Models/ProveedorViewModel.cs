using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class ProveedorViewModel
    {
        [Required(ErrorMessage = "El campo Id Proveedor es obligatorio.")]
        [StringLength(10)]
        public string Id_Proveedor { get; set; }


        [Required(ErrorMessage = "El campo Tipo Proveedor es obligatorio.")]
        [StringLength(20)]
        public string Id_Tipo_Proveedor { get; set; } = null!;

        [Required(ErrorMessage = "El campo Nombre  es obligatorio.")]
        [StringLength(50)]
        public string Nombre { get; set; } = null!;

        

        // Dropdowns para las listas
        public SelectList Tipos_Proveedor { get; set; } = new SelectList(new List<SelectListItem>()); // Inicializado
        public SelectList Aerolineas { get; set; } = new SelectList(new List<SelectListItem>());


    }
}
