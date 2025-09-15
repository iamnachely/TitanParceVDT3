using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;

[Table("servicio_detalle")]
public partial class Servicio_Detalle
{
    [Key]
    [Column("id_servicio")]
    public int Id_Servicio { get; set; }

    [Key]
    [Column("secuencia")]
    public short Secuencia { get; set; }

    [Column("id_alojamiento")]
    public int Id_Alojamiento { get; set; }

    [Column("id_regimen")]
    [StringLength(2)]

    public string Id_Regimen { get; set; } = null!;

    [Column("id_idioma")]
    [StringLength(2)]

    public string Id_Idioma { get; set; } = null!;

    [Column("desde")]
    public DateTime Desde { get; set; }

    [Column("hora_desde")]
    [StringLength(10)]

    public string Hora_Desde { get; set; } = null!;

    [Column("hasta")]
    public DateTime Hasta { get; set; }

    [Column("hora_hasta")]
    [StringLength(10)]

    public string Hora_Hasta { get; set; } = null!;

    [Column("noches")]
    public short Noches { get; set; }

    //[Column("nombre")]
    //[StringLength(255)]
    //public string Nombre { get; set; }
}
