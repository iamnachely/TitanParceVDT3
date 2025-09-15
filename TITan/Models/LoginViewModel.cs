using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El campo usuario es requerido.")]
        public string user { get; set; }

        [Required(ErrorMessage = "El campo password es requerido")]
        [PasswordPropertyText]
        [DataType(DataType.Password)]
        public string password { get; set; }

        public bool remember { get; set; }
    }
}
