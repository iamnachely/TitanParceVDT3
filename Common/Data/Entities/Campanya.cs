using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;


[Table("campanya")]
public partial class Campanya
{
    [Key]
    [Column("id_campanya")]
    public short Id_Campanya { get; set; }

    [Key]
    [Column("id_idioma")]
    [StringLength(2)]

    public string Id_Idioma { get; set; } = null!;

    [Column("id_tipo_servicio")]
    [StringLength(20)]

    public string Id_Tipo_Servicio { get; set; } = null!;

    [Column("nombre")]
    [StringLength(30)]

    public string Nombre { get; set; } = null!;

    [Column("descripcion")]

    public string? Descripcion { get; set; }

    //[ForeignKey("IdIdioma")]
    //[InverseProperty("Campanyas")]
    //public virtual Idioma IdIdiomaNavigation { get; set; } = null!;

    //[ForeignKey("IdTipoServicio")]
    //[InverseProperty("Campanyas")]
    //public virtual TipoServicio IdTipoServicioNavigation { get; set; } = null!;

    //[InverseProperty("Campanya")]
    //public virtual ICollection<Servicio> Servicios { get; set; } = new List<Servicio>();
}
