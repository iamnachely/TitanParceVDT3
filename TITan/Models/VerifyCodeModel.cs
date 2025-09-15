using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class VerifyCodeModel
    {
        [Required]
        [Display(Name = "Código")]
        public string Code { get; set; }
    }
}
