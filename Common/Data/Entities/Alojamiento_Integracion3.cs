using Dapper.Contrib.Extensions;

namespace Common.Data.Entities
{
    [Table("alojamiento_integracion3")]
    public class Alojamiento_Integracion3
    {
        public int id_integracion { get; set; }
        public string tipo { get; set; }
        public int id_alojamiento { get; set; }
        public string codigo_newblue { get; set; }
    }
}
