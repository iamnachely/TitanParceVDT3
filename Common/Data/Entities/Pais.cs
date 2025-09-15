using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;


[Table("pais")]
public partial class Pais
{
    [Key]
    [Column("id_pais")]
    [StringLength(2)]

    public string Id_Pais { get; set; } = null!;

    [Key]
    [Column("id_idioma")]
    [StringLength(2)]

    public string Id_Idioma { get; set; } = null!;

    [Column("nombre_continente")]
    [StringLength(15)]

    public string? Nombre_Continente { get; set; }

    [Column("nombre")]
    [StringLength(30)]

    public string Nombre { get; set; } = null!;

    //[InverseProperty("Pai")]
    //public virtual ICollection<Destino> Destinos { get; set; } = new List<Destino>();

    //[ForeignKey("IdIdioma")]
    //[InverseProperty("Pais")]
    //public virtual Idioma IdIdiomaNavigation { get; set; } = null!;

    //[ForeignKey("IdZona")]
    //[InverseProperty("Pais")]
    //public virtual Zona? IdZonaNavigation { get; set; }
}
