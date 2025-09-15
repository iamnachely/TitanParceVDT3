using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TITan.Models
{
    public class CampanyaPorcentajeViewModel
    {
        [Required] public short Id_Campanya { get; set; }
        [Range(0, 100)] public decimal Porcentaje { get; set; }
    }

    public class CreateCircuitoViewModel
    {
        /* ───── campos de la tabla servicio ───────────────────────────── */
        public int? Id_Servicio { get; set; }          // Se genera
        [Required] public string Id_Tipo_Servicio { get; set; }
        [Required] public string Id_Idioma { get; set; }
        [Required] public string Id_Moneda { get; set; }
        public List<CampanyaPorcentajeViewModel> Campañas { get; set; } = new();
        [Required] public string Id_Proveedor { get; set; }

        public DateTime Apertura { get; set; } = DateTime.Today;
        public string Usuario { get; set; }            // Se rellena en el controller

        public decimal Precio_Base { get; set; }
        public decimal? Descuento { get; set; }
        public decimal? Precio_Mas_Menos { get; set; }
        public decimal? Ajuste { get; set; }
        public string Nota { get; set; }
        public short? Noches { get; set; }
        public string Codigo { get; set; }

        public DateTime Baja { get; set; } = new DateTime(2060, 12, 12);
        public string Nombre { get; set; }
        public bool Activo { get; set; } = true;
        public decimal? Precio { get; set; }

        /* ───── colecciones para selects ─────────────────────────────── */
        public IEnumerable<SelectListItem> Tipos_Servicios { get; set; }
        public IEnumerable<SelectListItem> Idiomas { get; set; }
        public IEnumerable<SelectListItem> Proveedores { get; set; }
        public IEnumerable<SelectListItem> Monedas { get; set; }
        public IEnumerable<SelectListItem> CampanyasSelect { get; set; }
    }
}
