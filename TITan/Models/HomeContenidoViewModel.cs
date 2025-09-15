using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class HomeContenidoViewModel
    {
        public string IdIdioma { get; set; }
        public int IdContenedor { get; set; }
        public int IdCampanya { get; set; }
        public string IdMoneda { get; set; }
        public string IdPaisOrigen { get; set; }
        public string Origen { get; set; }
        public string IdDestino { get; set; }
        public int Posicion { get; set; }
        public bool OfertaEspecial { get; set; }
    }
}
