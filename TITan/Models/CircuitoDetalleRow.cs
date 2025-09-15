namespace TITan.Models
{
    public class CircuitoDetalleRow
    {
        // Clave lógica por idioma
        public string Id { get; set; }              // circuito.id (grupo de 7)
        public string Id_Idioma { get; set; }       // ES/EX/FR/...
        public string Nombre_Circuito { get; set; }
        public string Id_Proveedor { get; set; }
        public int? Noches { get; set; }
        public string Caratula { get; set; }
        public string Itinerario { get; set; }

        // Agregados desde circuito_destino
        public string Destinos { get; set; }        // ej. "101, 205"
        public string Paises { get; set; }          // ej. "ES, FR"
    }

}
