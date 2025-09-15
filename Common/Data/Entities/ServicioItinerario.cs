using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;

[Table("servicio_itinerario")]
public partial class Servicio_Itinerario
{
    [Key]
    [Column("id_servicio")]
    public int Id_Servicio { get; set; }

    [Key]
    [Column("segmento")]
    public short Segmento { get; set; }

    [Column("id_proveedor")]
    [StringLength(10)]

    public string Id_Proveedor { get; set; } = null!;

    [Column("id_estacion_origen")]
    [StringLength(10)]

    public string Id_Estacion_Origen { get; set; } = null!;

    [Column("origen")]
    [StringLength(30)]

    public string Origen { get; set; } = null!;

    [Column("id_idioma")]
    [StringLength(2)]

    public string Id_Idioma { get; set; } = null!;

    [Column("id_pais_origen")]
    [StringLength(2)]

    public string Id_Pais_Origen { get; set; } = null!;

    [Column("id_estacion_destino")]
    [StringLength(10)]

    public string Id_Estacion_Destino { get; set; } = null!;

    [Column("id_destino")]
    [StringLength(30)]

    public string Id_Destino { get; set; } = null!;

    [Column("id_pais_destino")]
    [StringLength(2)]

    public string Id_Pais_Destino { get; set; } = null!;

    [Column("vuelo")]
    [StringLength(15)]

    public string? Vuelo { get; set; }

    [Column("fecha_salida")]
    public DateOnly Fecha_Salida { get; set; }

    [Column("hora_salida")]
    [StringLength(10)]

    public string Hora_Salida { get; set; } = null!;

    [Column("fecha_regreso")]
    public DateOnly Fecha_Regreso { get; set; }

    [Column("hora_regreso")]
    [StringLength(10)]

    public string Hora_Regreso { get; set; } = null!;

    [Column("clase")]
    [StringLength(1)]

    public string Clase { get; set; } = null!;

    [Column("conexion")]
    public bool Conexion { get; set; }

    //[ForeignKey("IdProveedor")]
    //[InverseProperty("ServicioItinerarios")]
    //public virtual Proveedor IdProveedorNavigation { get; set; } = null!;

    //[ForeignKey("IdServicio")]
    //[InverseProperty("ServicioItinerarios")]
    //public virtual Servicio IdServicioNavigation { get; set; } = null!;
}
