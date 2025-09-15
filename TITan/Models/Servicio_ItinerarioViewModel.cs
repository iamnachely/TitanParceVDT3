using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class Servicio_ItinerarioViewModel
    {
        [Required(ErrorMessage = "El campo ID de Servicio debe de existir.")]
        public int? Id_Servicio { get; set; } // int

        [Required(ErrorMessage = "El campo Segmento debe de existir.")]
        public short? Segmento { get; set; } // smallint

        [Required(ErrorMessage = "El campo ID de Proveedor debe de existir.")]
        [StringLength(10, ErrorMessage = "El campo ID de Proveedor debe tener un máximo de 10 caracteres.")]
        public string Id_Proveedor { get; set; } = null!; // varchar(10)

        [Required(ErrorMessage = "El campo ID de Estación de Origen debe de existir.")]
        [StringLength(10, ErrorMessage = "El campo ID de Estación de Origen debe tener un máximo de 10 caracteres.")]
        public string Id_Estacion_Origen { get; set; } = null!; // varchar(10)

        [Required(ErrorMessage = "El campo Origen debe de existir.")]
        [StringLength(30, ErrorMessage = "El campo Origen debe tener un máximo de 30 caracteres.")]
        public string Origen { get; set; } = null!; // varchar(30)

        [Required(ErrorMessage = "El campo ID de Idioma debe de existir.")]
        [StringLength(2, ErrorMessage = "El campo ID de Idioma debe tener un máximo de 2 caracteres.")]
        public string Id_Idioma { get; set; } = null!; // char(2)

        [Required(ErrorMessage = "El campo ID de País de Origen debe de existir.")]
        [StringLength(2, ErrorMessage = "El campo ID de País de Origen debe tener un máximo de 2 caracteres.")]
        public string Id_Pais_Origen { get; set; } = null!; // char(2)

        [Required(ErrorMessage = "El campo ID de Estación de Destino debe de existir.")]
        [StringLength(10, ErrorMessage = "El campo ID de Estación de Destino debe tener un máximo de 10 caracteres.")]
        public string Id_Estacion_Destino { get; set; } = null!; // varchar(10)

        [Required(ErrorMessage = "El campo Destino debe de existir.")]
        [StringLength(30, ErrorMessage = "El campo Destino debe tener un máximo de 30 caracteres.")]
        public string Id_Destino { get; set; } = null!; // varchar(30)

        [Required(ErrorMessage = "El campo ID de País de Destino debe de existir.")]
        [StringLength(2, ErrorMessage = "El campo ID de País de Destino debe tener un máximo de 2 caracteres.")]
        public string Id_Pais_Destino { get; set; } = null!; // char(2)

        [Required(ErrorMessage = "El campo Vuelo debe de existir.")]
        [StringLength(15, ErrorMessage = "El campo Vuelo debe tener un máximo de 15 caracteres.")]
        public string Vuelo { get; set; } = null!; // varchar(15)

        [Required(ErrorMessage = "El campo Fecha de Salida debe de existir.")]
        public string Fecha_Salida { get; set; } // date

        [Required(ErrorMessage = "El campo Hora de Salida debe de existir.")]
        [StringLength(10, ErrorMessage = "El campo Hora de Salida debe tener un máximo de 10 caracteres.")]
        public string Hora_Salida { get; set; } = null!; // varchar(10)

        [Required(ErrorMessage = "El campo Fecha de Regreso debe de existir.")]
        public string Fecha_Regreso { get; set; } // date

        [Required(ErrorMessage = "El campo Hora de Regreso debe de existir.")]
        [StringLength(10, ErrorMessage = "El campo Hora de Regreso debe tener un máximo de 10 caracteres.")]
        public string Hora_Regreso { get; set; } = null!; // varchar(10)

        [Required(ErrorMessage = "El campo Clase debe de existir.")]
        [StringLength(1, ErrorMessage = "El campo Clase debe tener un solo carácter.")]
        public string Clase { get; set; } = null!; // char(1)

        [Required(ErrorMessage = "El campo Conexión debe de existir.")]
        public bool Conexion { get; set; } // bit

        // Dropdowns para listas de selección
        public SelectList Servicios { get; set; } = new SelectList(new List<SelectListItem>()); // Lista de servicios
        public SelectList Proveedores { get; set; } = new SelectList(new List<SelectListItem>()); // Lista de proveedores
        public SelectList Estaciones { get; set; } = new SelectList(new List<SelectListItem>()); // Lista de estaciones
        public SelectList Idiomas { get; set; } = new SelectList(new List<SelectListItem>()); // Lista de idiomas
        public SelectList Paises { get; set; } = new SelectList(new List<SelectListItem>()); // Lista de países
        public SelectList Destinos { get; set; } = new SelectList(new List<SelectListItem>());

    }
}
