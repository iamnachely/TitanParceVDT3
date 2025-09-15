using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;

[Table("turismo")]
public partial class Turismo
{
    [Key]
    [Column("id_idioma")]
    [StringLength(2)]

    public string Id_Idioma { get; set; } = null!;

    [Key]
    [Column("nombre")]
    [StringLength(20)]

    public string Nombre { get; set; } = null!;

    //[ForeignKey("IdIdioma")]
    //[InverseProperty("Turismos")]
    //public virtual Idioma IdIdiomaNavigation { get; set; } = null!;
}
