using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class MfaViewModel
    {
        [Required(ErrorMessage = "Error")]
        public string User { get; set; }
        [Required(ErrorMessage = "Debe ingresar su codigo de validacion")]
        public string Code { get; set; }
    }
}
