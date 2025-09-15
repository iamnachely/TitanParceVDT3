using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TITan.Models
{
    public class Tipo_EstacionViewModel
    {
     [Required(ErrorMessage = "El campo CodigoTipo Estación debe de existir.")]
        [StringLength(15)]

        public string Id_Tipo_Estacion { get; set; } = null!;


    }
}
