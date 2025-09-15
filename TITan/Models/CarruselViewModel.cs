using Microsoft.AspNetCore.Mvc.Rendering;

namespace TITan.Models
{
    public class CarruselViewModel
    {
       
        public int Id_Carrusel { get; set; }

       
        public string Id_Idioma { get; set; }

       
        public int Orden { get; set; }

        
        public string Orientacion { get; set; }


        public string Ruta { get; set; }

        public string Formato { get; set; }

        public bool Activo { get; set; }

        public List<SelectListItem> Idiomas { get; set; } = new List<SelectListItem>();
    }

}
