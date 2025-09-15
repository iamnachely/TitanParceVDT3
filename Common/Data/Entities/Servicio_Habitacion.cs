using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.Data.Entities
{
    [Table("servicio_habitacion")]
    public partial class Servicio_Habitacion
    {
        [Column("id_servicio")]
        public int? Id_Servicio { get; set; }  // Referencia a la tabla "servicio"

        [Column("secuencia")]
        public int Secuencia { get; set; }  // Número en secuencia

        [Column("id_alojamiento")]
        public int Id_Alojamiento { get; set; }  // Referencia a la tabla "alojamiento"

        [Column("id_idioma")]
        [StringLength(50)]
        public string Id_Idioma { get; set; } = null!;  // Referencia a la tabla "Idioma"

        [Column("id_habitacion")]
        public int Id_Habitacion { get; set; }  // Referencia a la tabla "alojamiento_habitacion"

        [Column("precio")]
        [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser un valor positivo.")]
        public decimal Precio { get; set; }  // Precio
    }
}
