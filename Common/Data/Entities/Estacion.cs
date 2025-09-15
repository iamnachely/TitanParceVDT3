using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;


[Table("estacion")]
public partial class Estacion
{
    [Key]
    [Column("id_estacion")]
    [StringLength(10)]

    public string Id_Estacion { get; set; } = null!;

    [Key]
    [Column("id_destino")]
    [StringLength(30)]

    public string Id_Destino { get; set; } = null!;

    [Key]
    [Column("id_idioma")]
    [StringLength(2)]

    public string Id_Idioma { get; set; } = null!;

    [Key]
    [Column("id_pais")]
    [StringLength(2)]

    public string Id_Pais { get; set; } = null!;

    [Column("id_tipo_estacion")]
    [StringLength(15)]

    public string Id_Tipo_Estacion { get; set; } = null!;

    [Column("nombre")]
    [StringLength(80)]

    public string Nombre { get; set; } = null!;


}
