using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;


[Table("regimen")]
public partial class Regimen
{
    [Key]
    [Column("id_regimen")]
    [StringLength(2)]

    public string Id_Regimen { get; set; } = null!;

    [Key]
    [Column("id_idioma")]
    [StringLength(2)]

    public string Id_Idioma { get; set; } = null!;

    [Column("descripcion")]

    public string Descripcion { get; set; } = null!;

    //[ForeignKey("IdIdioma")]
    //[InverseProperty("Regimen")]
    //public virtual Idioma IdIdiomaNavigation { get; set; } = null!;

    //[InverseProperty("Regiman")]
    //public virtual ICollection<ServicioDetalle> ServicioDetalles { get; set; } = new List<ServicioDetalle>();
}
