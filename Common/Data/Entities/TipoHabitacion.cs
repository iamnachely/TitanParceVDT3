using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;

[Table("tipo_habitacion")]
public partial class Tipo_Habitacion
{
    [Key]
    [Column("id_idioma")]
    [StringLength(2)]

    public string Id_Idioma { get; set; } = null!;

    [Key]
    [Column("id_tipo_habitacion")]
    [StringLength(30)]

    public string Id_Tipo_Habitacion { get; set; } = null!;

    //[InverseProperty("TipoHabitacion")]
    //public virtual ICollection<AlojamientoHabitacion> AlojamientoHabitacions { get; set; } = new List<AlojamientoHabitacion>();

    //[ForeignKey("IdIdioma")]
    //[InverseProperty("TipoHabitacions")]
    //public virtual Idioma IdIdiomaNavigation { get; set; } = null!;
}
