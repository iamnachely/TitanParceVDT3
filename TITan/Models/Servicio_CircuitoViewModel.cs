using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    /// <summary>
    /// ViewModel para la tabla servicio_circuito
    /// </summary>
    public class Servicio_CircuitoViewModel
    {
        // ──────────────────── Campos principales ────────────────────
        [Required(ErrorMessage = "El campo ID de Servicio debe de existir.")]
        public int? Id_Servicio { get; set; }

        [Required(ErrorMessage = "El campo Nombre de Circuito debe de existir.")]
        [StringLength(150, ErrorMessage = "El Nombre de Circuito no debe exceder los 150 caracteres.")]
        public string Nombre_Circuito { get; set; } = null!;

        [Required(ErrorMessage = "El campo ID de Idioma debe de existir.")]
        [StringLength(2, ErrorMessage = "El ID de Idioma debe tener 2 caracteres.")]
        public string Id_Idioma { get; set; } = null!;

        [Required(ErrorMessage = "El campo Desde debe de existir.")]
        [DataType(DataType.Date)]
        public DateTime Desde { get; set; }

        [Required(ErrorMessage = "El campo Hasta debe de existir.")]
        [DataType(DataType.Date)]
        public DateTime Hasta { get; set; }

        // ──────────────────── Dropdowns de apoyo ────────────────────
        /// <summary>Lista de servicios disponibles.</summary>
        public SelectList Servicios { get; set; } = new SelectList(Enumerable.Empty<SelectListItem>());

        /// <summary>Lista de circuitos (si se requiere seleccionar uno existente en lugar de texto libre).</summary>
        public SelectList Circuitos { get; set; } = new SelectList(Enumerable.Empty<SelectListItem>());

        /// <summary>Lista de idiomas disponibles.</summary>
        public SelectList Idiomas { get; set; } = new SelectList(Enumerable.Empty<SelectListItem>());
    }
}

