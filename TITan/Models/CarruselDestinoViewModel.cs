using Microsoft.AspNetCore.Mvc.Rendering;

namespace TITan.Models
{
    public class CarruselDestinoViewModel
    {
        public int Id { get; set; }
        public int Id_Carrusel { get; set; }
        public string Origen { get; set; }
        public string Destino { get; set; }
        public decimal Precio { get; set; }
        public int Id_Campanya { get; set; }

        // Para los selects (ya estaban en tu modelo)
        public List<SelectListItem> Destinos { get; set; }
        public List<SelectListItem> Campanas { get; set; }

    }
}
