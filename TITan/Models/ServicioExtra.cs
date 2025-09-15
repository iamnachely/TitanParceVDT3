namespace TITan.Models
{
    public class ServicioExtra
    {
        public int IdServicio { get; set; }
        public short SecuenciaDetalle { get; set; }
        public short Secuencia { get; set; }
        public string IdTipoServicio { get; set; }
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool Cancelable { get; set; }
        public decimal Precio { get; set; }
    }
}
