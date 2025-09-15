using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;

[Table("tipo_proveedor")]
public partial class Tipo_Proveedor
{
    [Key]
    [Column("id_tipo_proveedor")]
    [StringLength(20)]

    public string Id_Tipo_Proveedor { get; set; } = null!;


}
