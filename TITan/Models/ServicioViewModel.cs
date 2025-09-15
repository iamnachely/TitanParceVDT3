using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class ServicioViewModel
    {
        [Required(ErrorMessage = "El campo Código servicio debe de existir.")]
        public int Id_Servicio { get; set; }

        [Required(ErrorMessage = "El campo Tipo servicio debe de existir.")]
        [StringLength(20)]
        public string Id_Tipo_Servicio { get; set; } = null!; // Correspondiente a @tipoServicio en el SP

        [Required(ErrorMessage = "El campo Idioma debe de existir.")]
        [StringLength(2)]
        public string Id_Idioma { get; set; } = null!; // Correspondiente a @idioma en el SP

        [Required(ErrorMessage = "El campo Moneda debe de existir.")]
        [StringLength(3)]
        public string Id_Moneda { get; set; } = null!; // Correspondiente a @moneda en el SP

        [Required(ErrorMessage = "El campo Campaña debe de existir.")]
        public short Id_Campanya { get; set; } // Correspondiente a @campanya en el SP

        [Required(ErrorMessage = "El campo Proveedor debe de existir.")]
        [StringLength(10)]
        public string Id_Proveedor { get; set; } = null!; // Correspondiente a @proveedor en el SP

        [Required(ErrorMessage = "El campo Apertura debe de existir.")]
        public DateTime Apertura { get; set; } = DateTime.Now; // Correspondiente a @apertura en el SP

        [Required(ErrorMessage = "El campo Usuario debe de existir.")]
        [StringLength(15)]
        public string Usuario { get; set; } = null!; // Correspondiente a @usuario en el SP

        [Required(ErrorMessage = "El campo Precio Base debe de existir.")]
        public decimal Precio_Base { get; set; } // Correspondiente a @precioBase en el SP

        [Required(ErrorMessage = "El campo Descuento debe de existir.")]
        public decimal Descuento { get; set; } // Correspondiente a @descuento en el SP

        public decimal Precio_Mas_Menos { get; set; } // Correspondiente a @precioMasMenos en el SP

        [Required]
        public string? Nota { get; set; } // Correspondiente a @nota en el SP

        [Required(ErrorMessage = "El campo Noches debe de existir.")]
        public short Noches { get; set; } // Correspondiente a @noches en el SP

        [Required(ErrorMessage = "El campo Código debe de existir.")]
        [StringLength(30)]
        public string Codigo { get; set; } = null!; // Correspondiente a @codigoServicio en el SP

        public DateTime Baja { get; set; } = DateTime.Now; // Correspondiente a @baja en el SP


        public string Nombre { get; set; } // Correspondiente a @nombre en el SP

        [Required(ErrorMessage = "El campo Activo debe de existir.")]
        public bool Activo { get; set; } // Correspondiente a @activo en el SP

        public decimal? Precio { get; set; } // Propiedad adicional

        public string ofertaEspecial { get; set; }

        public string Destacado { get; set; }

        // Dropdowns para las listas
        public SelectList Tipos_Servicio { get; set; } = new SelectList(new List<SelectListItem>()); // Select de tipos de servicio
        public SelectList Idiomas { get; set; } = new SelectList(new List<SelectListItem>()); // Select de idiomas
        public SelectList Monedas { get; set; } = new SelectList(new List<SelectListItem>()); // Select de monedas
        public SelectList Campanyas { get; set; } = new SelectList(new List<SelectListItem>()); // Select de campañas
        public SelectList Proveedores { get; set; } = new SelectList(new List<SelectListItem>()); // Select de proveedores
        
        public string HoraDesde { get; set; } = "12:00"; // Hora de inicio
    }
}

