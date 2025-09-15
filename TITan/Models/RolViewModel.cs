using Common.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class RolViewModel : Rol
    {
        [Required]
        [StringLength(50, ErrorMessage = "El código del rol no debe exceder los 50 caracteres.")]
        public new string codigoRol { get; set; } = null!;
    }
}
