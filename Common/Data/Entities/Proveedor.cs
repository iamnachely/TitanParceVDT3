using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;

[Table("proveedor")]
public partial class Proveedor
{
    [Key]
    [Column("id_proveedor")]
    [StringLength(10)]

    public string Id_Proveedor { get; set; } = null!;

    [Column("id_tipo_proveedor")]
    [StringLength(20)]

    public string Id_Tipo_Proveedor { get; set; } = null!;

    [Column("nombre")]
    [StringLength(50)]

    public string Nombre { get; set; } = null!;


}
