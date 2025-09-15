using Microsoft.AspNetCore.Mvc.Rendering;
using TITan.Models;

namespace TITan.Models
{
    public class NewblueViewModel
    {
        // Existing properties
        public List<string> Origenes { get; set; }
        public string DestinosSelect { get; set; }
        public List<int> id_campanya { get; set; }
        public int DescuentoNewBlue { get; set; }
        public int DescuentoAgencia { get; set; }
        public int DescuentoJolidey { get; set; }
        public int Noches { get; set; }
        public List<string> id_regimen { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string NombreDestino { get; set; }
        public string CodigoDesino { get; set; }
        public int ProductId { get; set; }
        public int DestinosId { get; set; }
        public List<string> FlightTimes { get; set; }
        public string Dias { get; set; }
        public string productCode { get; set; }


     //   public SelectList? Campanyas { get; set; }
        public List<int> Campanyas { get; set; }
    }
}
