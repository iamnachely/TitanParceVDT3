using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class Alojamiento_HabitacionViewModel
    {
        [Required(ErrorMessage = "El campo Id Alojamiento es obligatorio.")]
        public int? Id_Alojamiento { get; set; }      // ID del alojamiento, asignado en el bucle
        
        public int? Id_Habitacion { get; set; }       // ID único por habitación

        public string? Id_Idioma { get; set; }        // Idioma del proyecto ("ES", "FR", "PT", "US")
            public string? Id_Tipo_Habitacion { get; set; } // Tipo de habitación (nombre)
            public string? Codigo { get; set; }           // Código del tipo de habitación
            public string? Nombre { get; set; }           // Nombre del tipo de habitación
            public int? Grupo { get; set; }               // Grupo del alojamiento (id_alojamiento)
            public string? Nota { get; set; }             // Descripción de la habitación
            public string? DestinationCode { get; set; }
            public DateTime? FromDate { get; set; }
            public decimal? Precio { get; set; }            
            public string? Codigo_Newblue { get; set; }  // Nueva propiedad
            public string? Nombre_Newblue { get; set; }  // Nueva propiedad

        public SelectList Tipos_Habitacion { get; set; } = new SelectList(new List<SelectListItem>());

        public SelectList Alojamientos { get; set; } = new SelectList(new List<SelectListItem>()); // Inicializado
       public SelectList Idiomas { get; set; } = new SelectList(new List<SelectListItem>());     // Inicializado
                                                                                                 // public SelectList Tipo_Habitacion1 { get; set; } = new SelectList(new List<SelectListItem>());  // Inicializado




        public string? Nota_ES { get; set; }
        public string? Nota_EX { get; set; }
        public string? Nota_FR { get; set; }
        public string? Nota_US { get; set; }
        public string? Nota_IT { get; set; }
        public string? Nota_PT { get; set; }
        public string? Nota_RO { get; set; }




        public List<IFormFile>? ImagenesRoom { get; set; }
    }

}
