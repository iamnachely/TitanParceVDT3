using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;


[Table("alojamientoViaje")]
public partial class AlojamientoViaje
{
    [Column("codigoAlojamiento")]
    public int CodigoAlojamiento { get; set; }

    [Column("nombreTipoAlojamiento")]
    [StringLength(15)]

    public string NombreTipoAlojamiento { get; set; } = null!;

    [Column("nombreDestino")]
    [StringLength(30)]

    public string NombreDestino { get; set; } = null!;

    [Column("codigoIdioma")]
    [StringLength(2)]

    public string CodigoIdioma { get; set; } = null!;

    [Column("codigoPais")]
    [StringLength(2)]

    public string CodigoPais { get; set; } = null!;

    [Column("nombre")]
    [StringLength(100)]

    public string Nombre { get; set; } = null!;

    [Column("referencia1")]
    [StringLength(15)]

    public string? Referencia1 { get; set; }

    [Column("caratula")]
    [StringLength(300)]

    public string? Caratula { get; set; }

    [Column("descripcion")]

    public string? Descripcion { get; set; }

    [Column("referencia2")]
    [StringLength(15)]

    public string? Referencia2 { get; set; }

    [Column("grupo")]
    public int? Grupo { get; set; }

    [Column("categoria")]
    [StringLength(30)]

    public string? Categoria { get; set; }
}
