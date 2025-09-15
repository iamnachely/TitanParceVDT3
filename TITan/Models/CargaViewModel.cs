using Common.Data.Entities;
using DocumentFormat.OpenXml.Spreadsheet;

namespace TITan.Models;

public class CargaViewModel
{
  
    public List<ServicioDescripcionVM>? ServicioDescripciones { get; set; }
    public string? Destacado { get; set; }
    public short? Segmneto1 { get; set; } //✔
    public short? Segmneto2 { get; set; }
    public short? Segmneto3 { get; set; }
    public short? Segmneto4 { get; set; }

    public string? OrigenSeg0 { get; set; }

    public string? OrigenSeg1 { get; set; }
    public string? OrigenSeg2 { get; set; }

    public string? OrigenSeg3 { get; set; }

    public string? DestinoSeg0 { get; set; }
    public string? DestinoSeg1 { get; set; }
    public string? DestinoSeg2 { get; set; }
    public string? DestinoSeg3 { get; set; }



    public int idOferta { get; set; }

    public string Id_Origen { get; set; }

    public string? Id_Destino { get; set; }
    //  public string? nombre_circuito { get; set; }
    public List<string>? nombre_circuito { get; set; }

    public string? nombre_combinado { get; set; }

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

    public List<Segmento>? Segmentos { get; set; }

    public List<Suplemento> Suplementos { get; set; }

    public List<Precios> Precios { get; set; }
    public List<Idioma>? Idiomas { get; set; }

    public int? PrecioMasOMenos { get; set; }

    public List<Notas> Notas { get; set; }
}

public class Hotel
{
    public int? Id_Alojamiento { get; set; }
    public string? Id_Destino { get; set; }
    public string? Categoria { get; set; }
    public short? Noches { get; set; }
    public string? Id_Regimen { get; set; }
    public List<Habitacion>? Habitaciones { get; set; }

}

public class Habitacion
{
    public int? Id_Habitacion { get; set; }
    public decimal? Id_PrecioHabitacion { get; set; }
}

public class Segmento
{
    public string? Aerolinea { get; set; }
    public string? AeropuertoOrigen { get; set; }
    public string? AeropuertoDestino { get; set; }
    public string numeroVuelo { get; set; }
    public string? Clase { get; set; }
    public int? Conexion { get; set; }
    public DateTime? FechaSalida { get; set; }
    public DateTime? FechaLlegada { get; set; }
    public string? HoraSalida { get; set; }
    public string? HoraLlegada { get; set; }
}

public class Suplemento
{
    public string? Id_Tasa { get; set; }
    public decimal? Id_TasaPorcentajes { get; set; }
}

public class Campañas
{
    public string? Id_Campanya { get; set; }
    public decimal? PorcentajeCampanya { get; set; }
}

public class Precios
{
    public DateTime FechaDesde { get; set; }
    public DateTime FechaHasta { get; set; }
    public decimal Tasas { get; set; }
    public decimal PrecioTotal { get; set; }
    public decimal PrecioBase { get; set; }
}

public class Notas
{
    public string? Idioma { get; set; }
    public string? Texto { get; set; }

    public string? Tipo { get; set; }
}

public class ServicioDescripcionVM
{
    public string? Codigo { get; set; }           // Se llena con model.CodigoServicio
    public string Id_Idioma { get; set; }         // ES/US/FR/IT/RO/PT
    public string? Nota { get; set; }
    public string? Incluye { get; set; }
    public string? No_Incluye { get; set; }
    public string? Itinerario { get; set; }
    public string? Imagen { get; set; }           // ruta/URL
    public string? Oferta_Especial { get; set; }
    public string? Documentacion { get; set; }
}


