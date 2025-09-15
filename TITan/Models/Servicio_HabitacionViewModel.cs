using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class Servicio_HabitacionViewModel
    {
        [Required(ErrorMessage = "El campo ID Servicio es obligatorio.")]
        public int? Id_Servicio { get; set; }  // Campo para seleccionar de la tabla servicio, columna id_servicio

        [Required(ErrorMessage = "El campo Secuencia es obligatorio.")]
        public int Secuencia { get; set; }  // Se coloca un número en secuencia

        [Required(ErrorMessage = "El campo ID Alojamiento es obligatorio.")]
        public int Id_Alojamiento { get; set; }  // Campo para seleccionar de la tabla alojamiento, columna id_alojamiento

        [Required(ErrorMessage = "El campo ID Idioma es obligatorio.")]
        [StringLength(50)]
        public string Id_Idioma { get; set; } = null!;  // Campo para seleccionar de la tabla Idioma, columna nombre

        [Required(ErrorMessage = "El campo ID Habitación es obligatorio.")]
        public int Id_Habitacion { get; set; }  // Campo para seleccionar de la tabla alojamiento_habitacion, columna id_habitacion

        [Required(ErrorMessage = "El campo Precio es obligatorio.")]
        [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser un número positivo.")]
        public decimal Precio { get; set; }  // Se coloca un precio

        // Dropdowns para las listas de selección
        public SelectList Servicios { get; set; } = new SelectList(new List<SelectListItem>());  // Para seleccionar id_servicio
        public SelectList Alojamientos { get; set; } = new SelectList(new List<SelectListItem>());  // Para seleccionar id_alojamiento
        public SelectList Idiomas { get; set; } = new SelectList(new List<SelectListItem>());  // Para seleccionar id_idioma
        public SelectList Habitaciones { get; set; } = new SelectList(new List<SelectListItem>());  // Para seleccionar id_habitacion
    }
}
