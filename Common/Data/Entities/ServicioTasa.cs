using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;

[Table("servicio_tasa")]
public partial class Servicio_Tasa
{
    [Key]
    [Column("id_Servicio")]
    public int Id_Servicio { get; set; }

    [Key]
    [Column("id_tasa")]
    [StringLength(50)]

    public string Id_Tasa { get; set; } = null!;

    [Key]
    [Column("id_idioma")]
    [StringLength(2)]

    public string Id_Idioma { get; set; } = null!;

    [Column("valor", TypeName = "money")]
    public decimal Valor { get; set; }

    //[ForeignKey("IdServicio")]
    //[InverseProperty("ServicioTasas")]
    //public virtual Servicio IdServicioNavigation { get; set; } = null!;

    //[ForeignKey("IdTasa, IdIdioma")]
    //[InverseProperty("ServicioTasas")]
    //public virtual Tasa Tasa { get; set; } = null!;
}
