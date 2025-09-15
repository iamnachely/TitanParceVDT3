using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;

[Table("tipo_estacion")]
public partial class Tipo_Estacion
{
    [Key]
    [Column("id_tipo_estacion")]
    [StringLength(15)]

    public string Id_Tipo_Estacion { get; set; } = null!;

    //[InverseProperty("IdTipoEstacionNavigation")]
    //public virtual ICollection<Estacion> Estacions { get; set; } = new List<Estacion>();
}
