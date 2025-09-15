using Common.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class MonedaViewModel : Moneda
    {
        [Required]
        [StringLength(3, ErrorMessage = "El código de la moneda debe tener 3 caracteres.")]
        public new string Id_Moneda { get; set; }

        [Required]
        [StringLength(20, ErrorMessage = "El nombre de la moneda no debe exceder los 20 caracteres.")]
        public new string Nombre { get; set; }
        public string? NombreMoneda { get; set; }


        // Propiedad para manejar el archivo CSV
        public IFormFile? CsvFile { get; set; }




    }
}