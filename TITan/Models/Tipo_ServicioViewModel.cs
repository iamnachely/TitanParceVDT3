using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TITan.Models
{
    public class Tipo_ServicioViewModel
    {
        [Required(ErrorMessage = "El campo Codigo Id Tipo Servicio debe de existir.")]
        [StringLength(20)]
        public string Id_Tipo_Servicio { get; set; } = null!;

        [Column("descripcion")]
        [StringLength(100)]

        public string Descripcion { get; set; } = null!;

    }
}
