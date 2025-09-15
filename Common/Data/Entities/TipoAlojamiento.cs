using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;

[Table("tipo_alojamiento")]
public partial class Tipo_Alojamiento
{
    [Key]
    [Column("id_tipo_alojamiento")]
    [StringLength(20)]

    public string Id_Tipo_Alojamiento { get; set; } = null!;

    [Column("descripcion")]

    public string Descripcion { get; set; } = null!;



}
