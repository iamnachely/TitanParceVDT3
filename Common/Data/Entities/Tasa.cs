using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.Data.Entities
{
    [Table("tasa")]
    public partial class Tasa
    {
        [Key]
        [Column("id_tasa")]
        [StringLength(50)]
        public string Id_Tasa { get; set; } = null!;

        [Key]
        [Column("id_idioma")]
        [StringLength(2)]
        public string Id_Idioma { get; set; } = null!;

        [Column("id_tipo_tasa")]
        [StringLength(50)]
        public string? Id_Tipo_Tasa { get; set; }  // Campo nuevo opcional (o colócalo como requerido si lo necesitas)

        // Relaciones comentadas si no se están utilizando
        // [ForeignKey("IdIdioma")]
        // [InverseProperty("Tasas")]
        // public virtual Idioma IdIdiomaNavigation { get; set; } = null!;

        // [InverseProperty("Tasa")]
        // public virtual ICollection<ServicioTasa> ServicioTasas { get; set; } = new List<ServicioTasa>();
    }
}

