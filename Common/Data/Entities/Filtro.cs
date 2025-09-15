using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;


[Table("filtro")]
public partial class Filtro
{
    [Key]
    [Column("id_idioma")]
    [StringLength(2)]

    public string Id_Idioma { get; set; } = null!;

    [Key]
    [Column("nombre_filtro")]
    [StringLength(50)]

    public string Nombre_Filtro { get; set; } = null!;

    [Column("tipo")]
    [StringLength(15)]

    public string Tipo { get; set; } = null!;

    //[InverseProperty("Filtro")]
    //public virtual ICollection<AlojamientoFiltro> AlojamientoFiltros { get; set; } = new List<AlojamientoFiltro>();

    //[ForeignKey("IdIdioma")]
    //[InverseProperty("Filtros")]
    //public virtual Idioma IdIdiomaNavigation { get; set; } = null!;

    //[ForeignKey("IdIdioma, NombreFiltro")]
    //[InverseProperty("Filtros")]
    //public virtual ICollection<AlojamientoHabitacion> AlojamientoHabitacions { get; set; } = new List<AlojamientoHabitacion>();
}
