using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TITan.Models
{
    public class Tipo_ProveedorViewModel
    {

        [StringLength(20)]

        public string Id_Tipo_Proveedor { get; set; } = null!;

    }
}
