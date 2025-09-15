using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class Alojamiento_HabitacionMultiViewModel
    {
        [Required]
        public int? Id_Alojamiento { get; set; }

        [Required]
        public int? Id_Habitacion { get; set; }

        [Required]
        [StringLength(100)]
        public string? Id_Tipo_Habitacion { get; set; }

        [StringLength(50)]
        public string? Codigo { get; set; }

        [StringLength(255)]
        public string? Nombre { get; set; }
        [Required]
        public int? Grupo { get; set; }

        public decimal? Precio { get; set; }

        [StringLength(255)]
        public string? Codigo_Newblue { get; set; }

        public string? Nombre_Newblue { get; set; }

        // Notas por idioma
        public string? Nota_ES { get; set; }
        public string? Nota_EX { get; set; }
        public string? Nota_FR { get; set; }
        public string? Nota_IT { get; set; }
        public string? Nota_PT { get; set; }
        public string? Nota_RO { get; set; }
        public string? Nota_US { get; set; }

        // Para selects
        public SelectList Alojamientos { get; set; }
      //  public SelectList Alojamientos { get; set; }
        public SelectList Tipos_Habitacion { get; set; }

        public List<IFormFile>? ImagenesRoom { get; set; }


    }
}
