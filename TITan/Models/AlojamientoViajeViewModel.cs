using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class AlojamientoViajeViewModel
    {
        [Required(ErrorMessage = "El campo Codigo Alojamiento debe de existir.")]
        public int CodigoAlojamiento { get; set; }

        [Required(ErrorMessage = "El campo Tipo Alojamiento es obligatorio.")]
        [StringLength(15)]
        public string NombreTipoAlojamiento { get; set; } = null!;

        [Required(ErrorMessage = "El campo Nombre Destino es obligatorio.")]
        [StringLength(30)]
        public string NombreDestino { get; set; } = null!;

        [Required(ErrorMessage = "El campo Codigo Idioma es obligatorio.")]
        [StringLength(2)]
        public string CodigoIdioma { get; set; } = null!;

        [Required(ErrorMessage = "El campo Codigo Pais es obligatorio.")]
        [StringLength(2)]
        public string CodigoPais { get; set; } = null!;


        [Required(ErrorMessage = "El campo Nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = null!;


        
        [StringLength(15)]
        public string? Referencia1 { get; set; }


        [StringLength(300)]
        public string? Caratula { get; set; }



        public string?Descripcion { get; set; }


        [StringLength(15)]
        public string? Referencia2 { get; set; }



       
        public int? Grupo { get; set; }

        [StringLength(30)]
        public string? Categoria { get; set; }

        // Dropdowns para las listas
        public SelectList Alojamientos { get; set; } = new SelectList(new List<SelectListItem>()); // Inicializado
        public SelectList Tipos_Alojamiento { get; set; } = new SelectList(new List<SelectListItem>());  // Inicializado
        public SelectList Destinos { get; set; } = new SelectList(new List<SelectListItem>());  // Inicializado
        public SelectList Idiomas { get; set; } = new SelectList(new List<SelectListItem>());     // Inicializado
        public SelectList Paises { get; set; } = new SelectList(new List<SelectListItem>());  // Inicializado

    }
}
