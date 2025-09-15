using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class Servicio_ExtraViewModel
    {
        [Key]
        [Required]
        public int? Id_Servicio { get; set; }  // Identificador del servicio

        [Required(ErrorMessage = "La secuencia de detalle es obligatoria.")]
        public int? Secuencia_Detalle { get; set; }

        [Required(ErrorMessage = "La secuencia es obligatoria.")]
        public int? Secuencia { get; set; }

        [Required(ErrorMessage = "El tipo de servicio es obligatorio.")]
        public string? Id_Tipo_Servicio { get; set; }

        [Required(ErrorMessage = "La fecha 'desde' es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime? Desde { get; set; }

        [Required(ErrorMessage = "La fecha 'hasta' es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime? Hasta { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no debe exceder los 100 caracteres.")]
        public string? Nombre { get; set; }

        [StringLength(500, ErrorMessage = "La descripción no debe exceder los 500 caracteres.")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "Debe indicar si es cancelable.")]
        public bool? Cancelable { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [DataType(DataType.Currency)]
        public decimal? Precio { get; set; }

        // NUEVO: Imagen del servicio extra
        [Display(Name = "Imagen")]
        public IFormFile? Imagen { get; set; }  // Para subir imágenes desde el formulario
    }
}
