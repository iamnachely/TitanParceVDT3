using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;

[Table("servicio_nota")]
public partial class Servicio_Nota
{
    [Key]
    [Column("id_servicio")]
    public int Id_Servicio { get; set; }

    [Key]
    [Column("secuencia")]
    public short Secuencia { get; set; }

    [Column("nota1")]

    public string Nota1 { get; set; } = null!;

    [Column("nota2")]

    public string Nota2 { get; set; } = null!;

    //[ForeignKey("IdServicio")]
    //[InverseProperty("ServicioNota")]
    //public virtual Servicio IdServicioNavigation { get; set; } = null!;
}
