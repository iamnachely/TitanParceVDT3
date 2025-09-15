using System.ComponentModel.DataAnnotations;

namespace Common.Data.Entities
{
   
    public class servicio_excursion
    {
        [Key]
        public int id_Excursion { get; set; }
        public string id_destino { get; set; }
        public string id_tipo_servicio { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public bool cancelable { get; set; }
        public decimal precio { get; set; }
    }
}
