using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TITan.Models
{
    public class ConsultarOfertaViewModel
    {
        // Información básica
        public string Codigo { get; set; }
        public string? Destacado { get; set; }
        public int? Id_Servicio { get; set; }
        public string? Id_Idioma { get; set; } // CHAR(2)

        public string? Id_Campanya { get; set; }
        public string? Id_Tipo_Servicio { get; set; } // VARCHAR(15)
        public string? Id_Moneda { get; set; } // CHAR(3)
       // public short? Id_Campanya { get; set; } // SMALLINT
        public List<short>? Id_Campanyas { get; set; } // ✅ nuevo campo

        public int? Id_Proveedor { get; set; } // VARCHAR(10)

        // Origen y Destino
        public string? Id_PaisOrigen { get; set; } // CHAR(2)
        public string? Nombre_Origen { get; set; } // VARCHAR(30)
        public string? Id_PaisDestino { get; set; } // CHAR(2)
        public string? Id_Destino { get; set; } // VARCHAR(MAX)

        // Fechas
        [DataType(DataType.Date)]
        public DateTime? Inicio_Desde { get; set; } // DATE
        [DataType(DataType.Date)]
        public DateTime? Salida_Desde { get; set; } // DATE
        [DataType(DataType.Date)]
        public DateTime? Apertura_Desde { get; set; } // DATE
        [DataType(DataType.Date)]
        public DateTime? Apertura_Hasta { get; set; } // DATE

        // Usuario
        public string? Usuario { get; set; } // VARCHAR(15)

        // Precios y Descuentos
        public decimal? Precio_BaseDesde { get; set; } // MONEY
        public decimal? Precio_BaseHasta { get; set; } // MONEY
        public decimal? DescuentoDesde { get; set; } // NUMERIC(6,2)
        public decimal? DescuentoHasta { get; set; } // NUMERIC(6,2)

        // Alojamiento y duración
        public int? Id_Alojamiento { get; set; } // INT
        public short? Noches { get; set; } // SMALLINT

        // Estado
        public bool? Activo { get; set; } // BIT




        //Extas
        public string Nombre_Proveedor { get; set; }


        // ViewModel
        public List<DayOfWeek>? DiasSeleccionados { get; set; }

        public DateTime? Inicio_DesdeFiltro { get; set; }
        public DateTime? Inicio_HastaFiltro { get; set; }
        public int? MesInicio { get; set; } // Ej: 7 para julio

        //Select
        public SelectList? Servicios { get; set; }
        public SelectList? Tipos_Servicios { get; set; }
        public SelectList? Monedas { get; set; }
        public SelectList? Campanyas { get; set; }
        public SelectList? Proveedores { get; set; }
        public SelectList? Paises { get; set; }
        public SelectList? Destinos { get; set; }
        public SelectList? Usuarios { get; set; }
        public SelectList? Alojamientos { get; set; }
        public SelectList? Idiomas { get; set; }

    }
}
