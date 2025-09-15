using Common.Data.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class DestinoViewModel : Destino
    {
        [Required]
        public new string Id_Destino { get; set; } = null!;

        public new string? Id_Idioma { get; set; } = null!;

        [Required]
        public new string Id_Pais { get; set; } = null!;

        public new string? Caratula { get; set; }

        public string? Informacion { get; set; }

        public string? Latitud { get; set; }

        public string? Longitud { get; set; }

        public int? Id { get; set; } // ID interno si lo deseas usar

       public string? NombrePais { get; set; }



        public string? InformacionEX { get; set; }
        public string? InformacionFR { get; set; }
        public string? InformacionPT { get; set; }
        public string? InformacionUS { get; set; }
        public string? InformacionIT { get; set; }
        public string? InformacionRO { get; set; }


        // Selects para la vista
        public SelectList? Idiomas { get; set; }
        public SelectList? Paises { get; set; }


       
      //  public IFormFile? Imagen { get; set; }
        public List<IFormFile>? Imagen { get; set; }


        public List<string> IdiomasSeleccionados { get; set; } = new();


    }
}

