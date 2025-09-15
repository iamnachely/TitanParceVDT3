using Common.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class JolideyViewModel
    {

        public int? Meses { get; set; }
        public int Noches { get; set; }
        public int DescuentoJoliday { get; set; }
        public int DescuentoQuelonia { get; set; }
        public int DescuentoTravelPlanEUR { get; set; }
        public int DescuentoTravelPlanRestoMundo { get; set; }
        public int DescuentoEX { get; set; }
        public List<int> id_campanya { get; set; }

        public List<string> Destinos { get; set; }
        public List<string> Idiomas { get; set; }


        public List<Campanya> Campanya { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaFin { get; set; }

        public List<String> id_regimen { get; set; }

        public List<string> origenes { get; set; }

        public string Aerolinea { get; set; }

        public int TasaAerolina { get; set; } = 0;

        public string dias { get; set; }

        public int? cantidadHabitaciones { get; set; }
    }
}
