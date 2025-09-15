using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;

[Table("tipo_servicio")]
public partial class Tipo_Servicio
{
    [Key]
    [Column("id_tipo_servicio")]
    [StringLength(20)]

    public string Id_Tipo_Servicio { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(100)]

    public string Descripcion { get; set; } = null!;

    //[InverseProperty("IdTipoServicioNavigation")]
    //public virtual ICollection<Campanya> Campanyas { get; set; } = new List<Campanya>();

    //[InverseProperty("IdTipoServicioNavigation")]
    //public virtual ICollection<Servicio> Servicios { get; set; } = new List<Servicio>();
}
