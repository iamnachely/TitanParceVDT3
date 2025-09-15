using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class EstacionViewModel
    {
        [Required(ErrorMessage = "El campo Id Estacion no puede estar NULO.")]
        [StringLength(10)]
        public string Id_Estacion { get; set; } = null!;

        [Required(ErrorMessage = "El campo Id Destino no puede estar NULO.")]
        [StringLength(30)]
        public string Id_Destino { get; set; } = null!;


        [StringLength(2)]
        public string? Id_Idioma { get; set; } = null!;

        [Required(ErrorMessage = "El campo Pais no puede estar NULO.")]
        [StringLength(2)]
        public string Id_Pais { get; set; } = null!;

        [Required(ErrorMessage = "El campo Tipo Estacion no puede estar NULO.")]
        [StringLength(15)]
        public string Id_Tipo_Estacion { get; set; } = null!;

        [Required(ErrorMessage = "El campo Nombre no puede estar NULO.")]
        [StringLength(80)]
        public string Nombre { get; set; } = null!;


        // Dropdowns para las listas
        public SelectList Aeropuertos { get; set; } = new SelectList(new List<SelectListItem>());

        public SelectList Destinos { get; set; } = new SelectList(new List<SelectListItem>());  // Inicializado
        public SelectList Idiomas { get; set; } = new SelectList(new List<SelectListItem>());     // Inicializado
        public SelectList Paises { get; set; } = new SelectList(new List<SelectListItem>());  // Inicializado
        public SelectList Tipos_Estacion { get; set; } = new SelectList(new List<SelectListItem>());  // Inicializado
        public SelectList AeropuertosDestino { get; set; } = new SelectList(new List<SelectListItem>());
        [Required(ErrorMessage = "Debe seleccionar al menos un idioma.")]
        public List<string> IdiomasSeleccionados { get; set; } = new List<string>();


    }
}
