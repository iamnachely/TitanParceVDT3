using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class CaratulasModel
    {
        public int IdAlojamiento { get; set; }
        public int IdHabitacion { get; set; }
        public string NombreHabitacion { get; set; }
        public List<HabitacionModel> Habitaciones { get; set; }
    }

    public class HabitacionModel
    {
        public int IdHabitacion { get; set; }
        public string Nombre { get; set; }
    }
}