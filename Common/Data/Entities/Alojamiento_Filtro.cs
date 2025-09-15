using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;


[Table("alojamiento_filtro")]
public partial class Alojamiento_Filtro
{
    [Key]
    [Column("id_alojamiento")]
    public int Id_Alojamiento { get; set; }

    [Key]
    [Column("id_idioma")]
    [StringLength(2)]

    public string Id_Idioma { get; set; } = null!;

    [Key]
    [Column("nombre_filtro")]
    [StringLength(50)]

    public string Nombre_Filtro { get; set; } = null!;


    [Key]
    [Column("grupo")]
    public int Grupo { get; set; }

    //[ForeignKey("IdIdioma, NombreFiltro")]
    //[InverseProperty("AlojamientoFiltros")]
    //public virtual Filtro Filtro { get; set; } = null!;
}
