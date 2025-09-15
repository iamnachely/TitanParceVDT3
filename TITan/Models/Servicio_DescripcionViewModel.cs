using Common.Data.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;


namespace TITan.Models
{
    public class Servicio_DescripcionViewModel
{
    [Required]
    [StringLength(50)]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    [StringLength(2)]
    [Display(Name = "Idioma")]
    public string Id_Idioma { get; set; } = string.Empty;

    [Display(Name = "Nota")]
    public string? Nota { get; set; }

    [Display(Name = "Incluye")]
    public string? Incluye { get; set; }

    [Display(Name = "No Incluye")]
    public string? No_Incluye { get; set; }

    [Display(Name = "Itinerario")]
    public string? Itinerario { get; set; }

    [Display(Name = "Imagen")]
    public string? Imagen { get; set; }         // 🆕 campo agregado

    [Display(Name = "Oferta Especial")]
    public string? Oferta_Especial { get; set; } // 🆕 campo agregado

    [BindNever]
    public SelectList? Idiomas { get; set; }
    public SelectList? Codigos { get; set; }



        // Add the Codigos property to fix the error
     //   public IEnumerable<KeyValuePair<string, string>> Codigos { get; set; }
        public List<Servicio_DescripcionViewModel> DescripcionesPorIdioma { get; set; } = new();
}
}