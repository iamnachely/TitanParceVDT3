using Common.Data.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;


namespace TITan.Models
{
    public class AlojamientoViewModel : Alojamiento
    {
        [Key]
        [Required]
        public new int? Id_Alojamiento { get; set; }

        [Required]
        [StringLength(20)]
        public new string? Id_Tipo_Alojamiento { get; set; }

        [Required]
        [StringLength(80)]
        public new string? Id_Destino { get; set; }

        [Required]
        [StringLength(2)]
        public new string? Id_Idioma { get; set; }

        [Required]
        [StringLength(2)]
        public new string? Id_Pais { get; set; }

        [Required]
        [StringLength(100)]
        public new string? Nombre { get; set; }

        [StringLength(300)]
        public new string? Caratula { get; set; }

        public new string? Descripcion { get; set; }

        public new string? Categoria_Circuito { get; set; }

        public bool? Circuito { get; set; } // o public bool Circuito { get; set; }


        [Required]
        public new int? Grupo { get; set; }

        [Required]
        [StringLength(15)]
        public new string? Categoria { get; set; }

        // 🔥 LOS CAMPOS FALTANTES QUE NECESITAS
        [Display(Name = "Latitude")]
        public new string? Latitude { get; set; }

        [Display(Name = "Longitude")]
        public new string? Longitude { get; set; }

        // Extras para selects
        public string? DestinationCode { get; set; }
        public DateTime FromDate { get; set; }
        [BindNever]
        public SelectList? Paises { get; set; }

        [BindNever]
        public SelectList? Tipos_Alojamiento { get; set; }

        [BindNever]
        public SelectList? Idiomas { get; set; }

        [BindNever]
        public List<SelectListItem>? Destinos { get; set; }

        [Display(Name = "Imágenes del hotel")]
        public List<IFormFile>? Imagenes { get; set; }

        public List<IFormFile>? ImagenesRoom { get; set; }

        public List<Alojamiento> AlojamientosPorIdioma { get; set; } = new();

        public string? DescripcionEX { get; set; }
        public string? DescripcionFR { get; set; }
        public string? DescripcionUS { get; set; }
        public string? DescripcionIT { get; set; }
        public string? DescripcionPT { get; set; }
        public string? DescripcionRO { get; set; }

      //  public List<AlojamientoViewModel> AlojamientoIdiomas { get; set; }
        public List<AlojamientoViewModel> AlojamientoIdiomas { get; set; } = new List<AlojamientoViewModel>();

        public int CantidadImagenes { get; set; }
        public bool? Activo { get; set; }


    }
}
