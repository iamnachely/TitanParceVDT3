using Microsoft.AspNetCore.Mvc.Rendering;

namespace TITan.Models
{
    public class ConsultarCircuitosViewModel
    {

        // Parte: Información 
        public string? Id_Origen { get; set; } //✔
        public int? idOferta { get; set; } //✔
        public string? Id_Tipo_Servicio { get; set; } //✔
        public string? Id_Idioma { get; set; } //✔
        public string? CodigoServicio { get; set; } //✔

        public string? Id_Proveedor { get; set; } //✔
        public DateTime? Fecha_Baja { get; set; } //✔
        public string? ofertaEspecial { get; set; } //✔
        public decimal? Descuento { get; set; } //✔


        //Parte: Alojamiento / Hoteles
        public int? Id_Alojamiento { get; set; } //✔
        public string? Id_Destino { get; set; } //✔
        public string? Categoria { get; set; } //✔
        public short? Noches { get; set; } //✔
        public string? Id_Regimen { get; set; } //✔
        public int? Id_Habitacion { get; set; } //✔
        public decimal? Id_PrecioHabitacion { get; set; } //✔


        //Parte: Campañas
        public int? Id_Campanya { get; set; } // ✔
        public decimal? PorcentajeCampanya { get; set; } //✔
                                                         // public string Id_Campanya { get; set; } // Puedes dejarlo como string si solo necesitas los IDs concatenados.
        public List<CampanyaViewModel>? CampanyasList { get; set; } // Lista de campañas seleccionadas.
        //public List<CampanyaViewModel>? Campanyas { get; set; } // Lista de campañas
        //public IEnumerable<SelectListItem>? CampanyasList { get; set; } // Lista para el SelectList

        //Parte: Aerolineas
        public string? Aerolinea { get; set; } //✔
        public string? AeropuertoOrigen { get; set; } //✔
        public string? AeropuertoDestino { get; set; } //✔
        public int? numeroVuelo { get; set; } //✔
        public string? Clase { get; set; } //✔
        public int? Conexion { get; set; } //✔


        //Parte: Fecha y Hora 
        public DateTime? FechaSalida { get; set; } //✔
        public DateTime? FechaLlegada { get; set; } //✔

        public string? HoraSalida { get; set; } //✔
        public string? HoraLlegada { get; set; } //✔


        //Parte: Lista de precios
        public DateTime? Desde { get; set; } //✔
        public DateTime? Hasta { get; set; } //✔
        public string? HoraDesde { get; set; } //✔
        public string? HoraHasta { get; set; } //✔
        public string? Tasas { get; set; } //✔
        public decimal? precioBase { get; set; } //✔
        public decimal? PrecioOriginal { get; set; } //✔
        public string? Divisa { get; set; } //✔


        //Parte: Suplementos
        public string? Id_Tasa { get; set; } //✔
        public decimal? Id_TasaPorcentajes { get; set; } //✔



        //Extra
        // public List<CampanyaViewModel>? CampanyasList { get; set; } = new List<CampanyaViewModel>();
        //  public List<CampanyaViewModel> CampanyasList { get; set; } = new List<CampanyaViewModel>();
        public List<SelectListItem> Idiomas { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Provedores { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Destinos { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Alojamientos { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Habitaciones { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Monedas { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Regimenes { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Campanas { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Aerolineas { get; set; } = new List<SelectListItem>();
    }
}

