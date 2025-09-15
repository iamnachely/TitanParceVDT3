using Common.Data.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using Common.Data.Entities;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc.Rendering;



namespace TITan.Models;

public class Circuito2ViewModel
{
    public short? Segmneto1 { get; set; } //✔
    public short? Segmneto2 { get; set; }
    public int idOferta { get; set; }

    public string Id_Origen { get; set; }

    public string? Id_Destino { get; set; }
    public string? nombre_circuito { get; set; }

    public string Id_Tipo_Servicio { get; set; }

    public string Id_Idioma { get; set; }

    public string? CodigoServicio { get; set; }

    public string? Id_Proveedor { get; set; }

    public DateTime? Fecha_Baja { get; set; }

    public string? ofertaEspecial { get; set; }

    public decimal? Descuento { get; set; }

    public DateTime? Desde { get; set; }

    public DateTime? Hasta { get; set; }

    public string? Tasas { get; set; }

    public decimal? precioBase { get; set; }

    public decimal? PrecioOriginal { get; set; }

    public string? Divisa { get; set; }

    public List<Hotel>? Hoteles { get; set; }

    public List<Campañas> Campañas { get; set; }

    public List<Segmento> Segmentos { get; set; }

    public List<Suplemento> Suplementos { get; set; }

    public List<Precios> Precios { get; set; }
   // public List<Idioma>? Idiomas { get; set; }

    public int? PrecioMasOMenos { get; set; }

    public List<Notas> Notas { get; set; }



    public List<int>? origenes { get; set; }
    public List<int>? aeropuertos { get; set; }
    public List<Alojamiento_HabitacionViewModel>? Habitaciones { get; set; }

    public SelectList? Idiomas { get; set; }
    public SelectList? Tipos_Servicios { get; set; }
    public SelectList? Proveedores { get; set; }
    public SelectList? Aerolineas { get; set; }
    public SelectList? Estaciones { get; set; }
    public SelectList? Alojamientos { get; set; }
    public SelectList? Regimenes { get; set; }
    public SelectList? Suplementos2 { get; set; } = new SelectList(new List<SelectListItem>());
    public SelectList? Origenes { get; set; }
    public SelectList? nombre_circuitos { get; set; }
    public SelectList? Aeropuertos { get; set; }
    public SelectList? Campanyas { get; set; }
    public SelectList? Monedas { get; set; }
    public SelectList? CampanyasList { get; set; }











}

//public class Hotel
//{
//    public int? Id_Alojamiento { get; set; }
//    public string? Id_Destino { get; set; }
//    public string? Categoria { get; set; }
//    public short? Noches { get; set; }
//    public string? Id_Regimen { get; set; }
//    public List<Habitacion>? Habitaciones { get; set; }

//}

//public class Habitacion
//{
//    public int? Id_Habitacion { get; set; }
//    public decimal? Id_PrecioHabitacion { get; set; }
//}

//public class Segmento
//{
//    public string? Aerolinea { get; set; }
//    public string? AeropuertoOrigen { get; set; }
//    public string? AeropuertoDestino { get; set; }
//    public string numeroVuelo { get; set; }
//    public string? Clase { get; set; }
//    public int? Conexion { get; set; }
//    public DateTime? FechaSalida { get; set; }
//    public DateTime? FechaLlegada { get; set; }
//    public string? HoraSalida { get; set; }
//    public string? HoraLlegada { get; set; }
//}

//public class Suplemento
//{
//    public string? Id_Tasa { get; set; }
//    public decimal? Id_TasaPorcentajes { get; set; }
//}

//public class Campañas
//{
//    public string? Id_Campanya { get; set; }
//    public decimal? PorcentajeCampanya { get; set; }
//}

//public class Precios
//{
//    public DateTime FechaDesde { get; set; }
//    public DateTime FechaHasta { get; set; }
//    public decimal Tasas { get; set; }
//    public decimal PrecioTotal { get; set; }
//    public decimal PrecioBase { get; set; }
//}

//public class Notas
//{
//    public string? Idioma { get; set; }
//    public string? Texto { get; set; }

//    public string? Tipo { get; set; }
//}