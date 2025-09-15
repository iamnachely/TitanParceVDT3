using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;

[Table("moneda")]
public class Moneda
{
    [Key]
    [Column("id_moneda")]
    [StringLength(3)]

    public string Id_Moneda { get; set; } = null!;

    [Column("nombre")]
    [StringLength(20)]

    public string Nombre { get; set; } = null!;

    //[InverseProperty("IdMonedaNavigation")]
    //public virtual ICollection<Servicio> Servicios { get; set; } = new List<Servicio>();
}