using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;

[Table("servicio")]
public partial class Servicio
{
    [Key]
    [Column("id_servicio")]
    public int Id_Servicio { get; set; }

    [Column("id_tipo_servicio")]
    [StringLength(20)]

    public string Id_Tipo_Servicio { get; set; } = null!;

    [Column("id_idioma")]
    [StringLength(2)]

    public string Id_Idioma { get; set; } = null!;

    [Column("id_moneda")]
    [StringLength(3)]

    public string Id_Moneda { get; set; } = null!;

    [Column("id_campanya")]
    public short Id_Campanya { get; set; }

    [Column("id_Proveedor")]
    [StringLength(10)]

    public string Id_Proveedor { get; set; } = null!;

    [Column("apertura")]
    public DateTime Apertura { get; set; }

    [Column("usuario")]
    [StringLength(15)]

    public string Usuario { get; set; } = null!;

    [Column("precio_base", TypeName = "money")]
    public decimal Precio_Base { get; set; }

    [Column("descuento", TypeName = "numeric(6, 2)")]
    public decimal Descuento { get; set; }

    [Column("precio_mas_menos", TypeName = "money")]
    public decimal Precio_Mas_Menos { get; set; }

    [Column("ajuste", TypeName = "money")]
    public decimal? Ajuste { get; set; }

    [Column("nota")]
    public string? Nota { get; set; }

    [Column("noches")]
    public short Noches { get; set; }

    [Column("codigo")]
    [StringLength(30)]
    public string? Codigo { get; set; }

    [Column("baja")]
    public DateTime Baja { get; set; }

    [Column("nombre")]
    [StringLength(50)]

    public string Nombre { get; set; }

    [Column("activo")]
    public bool Activo { get; set; }

    [Column("precio", TypeName = "numeric(31, 10)")]
    public decimal? Precio { get; set; }


}
