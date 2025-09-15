using Microsoft.AspNetCore.Mvc.Rendering;

namespace TITan.Models
{
    public class CargarOfertaViewModel
    {


        public string? OrigenSeg0 { get; set; }

        public string? OrigenSeg1 { get; set; }
        public string? OrigenSeg2 { get; set; }

        public string? OrigenSeg3 { get; set; }

        public string? DestinoSeg0 { get; set; }
        public string? DestinoSeg1 { get; set; }
        public string? DestinoSeg2 { get; set; }
        public string? DestinoSeg3 { get; set; }


        public List<int>? origenes { get; set; } //---
        public List<int>? aeropuertos { get; set; }
        public string? Id_Origen { get; set; } //✔
        public string? Id_Idioma { get; set; } //✔
        public SelectList? Idiomas { get; set; } //✔

        //public string Id_Tipo_Servicio { get; set; } // 
        public SelectList? Tipos_Servicios { get; set; } // ✔

        public string? Id_Proveedor { get; set; } //✔
        public SelectList? Proveedores { get; set; } // ✔
        public SelectList? Aerolineas { get; set; } // ✔
        public string? Id_Estacion { get; set; } //✔
        public SelectList? Estaciones { get; set; } // ✔
        public int? Id_Alojamiento { get; set; } //✔
        public SelectList? Alojamientos { get; set; } // ✔
                                                      // public SelectList? Habitaciones2 { get; set; }
        public short? Noches { get; set; } //✔
        public short? DiaRegreso { get; set; } //✔
        public string? Id_Destino { get; set; } //✔
        public string? nombre_circuito { get; set; }
        public string? Categoria { get; set; } //✔
                                               // public string? Codigo_Servicio { get; set; }
        public DateTime? Fecha_Baja { get; set; } //✔
                                                  // public string? Oferta_Especial { get; set; }
                                                  // public string? Id_Oferta { get; set; }
        public string? Id_Regimen { get; set; } //✔ 
        public SelectList? Regimenes { get; set; } //✔

        // public SelectList? Habitacionez { get; set; } //

        public int? Id_Habitacion { get; set; } //✔

        public List<Alojamiento_HabitacionViewModel>? Habitaciones { get; set; } //✔
                                                                                 //  public SelectList? Aeropuertos { get; set; }
        public SelectList? Suplementos2 { get; set; } = new SelectList(new List<SelectListItem>()); //✔
        public string Suplementos { get; set; } //✔
        //public string Suplementos2 { get; set; } //✔
        public DateTime? Desde { get; set; } //✔
        public DateTime? Hasta { get; set; } //✔
        public string? Dias { get; set; } //✔
        public string? Tasas { get; set; } //✔
        public SelectList? Origenes { get; set; } //---


        public SelectList? nombre_circuitos { get; set; }



        public SelectList? Aeropuertos { get; set; }
        public string? Aerolinea { get; set; } //✔

        public string? AeropuertoOrigen { get; set; } //✔
        public string? AeropuertoDestino { get; set; } //✔
        public string? id_proveedor { get; set; }
        public string? Clase { get; set; } //✔
        public bool? Conexion { get; set; } //✔
        public DateTime? FechaSalida { get; set; } //✔
        public DateTime? FechaLlegada { get; set; } //✔
        public string? HoraSalida { get; set; } //✔
        public string? HoraLlegada { get; set; } //✔

        // public decimal? Precio { get; set; }
        public decimal? PrecioOriginal { get; set; } //✔
        public decimal? Descuento { get; set; } //✔
        public string? CodigoServicio { get; set; } //✔

        public string? ofertaEspecial { get; set; } //✔

        public string? HoraDesde { get; set; } //✔
        public string? HoraHasta { get; set; } //✔
                                               // public string? Nombre { get; set; }
        public decimal? Divisa { get; set; } //✔

        public decimal? d_Moneda { get; set; }
        public int? idOferta { get; set; } //✔
                                           // public List<CampanyaViewModel>? CampanyasList { get; set; } = new List<CampanyaViewModel>();



        public int? Id_Campanya { get; set; }
        public SelectList? Campanyas { get; set; }// ✔
        public SelectList? Monedas { get; set; }// ✔
        public string? Id_Tipo_Servicio { get; set; } //✔

        public decimal? precioBase { get; set; } //✔

        //  public decimal? Porcentaje { get; set; }
        public string? numeroVuelo { get; set; } //✔
                                                 // public string? DiasSemana { get; set; }
        public decimal? PorcentajeCampanya { get; set; } //✔
        public decimal? SuplementosPorcentajes2 { get; set; } //✔
        public decimal? Id_PrecioHabitacion { get; set; } //✔
                                                          //  public List<CampanyaViewModel> CampanyasList { get; set; } = new List<CampanyaViewModel>();
        public SelectList? CampanyasList { get; set; } //✔
                                                       //  public List<CampanyaViewModel>? Campanyas { get; set; } // Lista de campañas
                                                       //  public IEnumerable<SelectListItem>? CampanyasList { get; set; } // Lista para el SelectList
    }
}