using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TITan.Models
{
    public class Tipo_AlojamientoViewModel
    {

        [Required(ErrorMessage = "El campo Id Tipo Alojamiento es obligatorio.")]
        [StringLength(20)]

        public string Id_Tipo_Alojamiento { get; set; } = null!;

        
        [Required(ErrorMessage = "El campo Descripcion es obligatorio.")]
        public string Descripcion { get; set; } = null!;




    }
}
