using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;


[Table("continente")]
public partial class Continente
{
    [Key]
    [Column("id_idioma")]
    [StringLength(2)]

    public string Id_Idioma { get; set; } = null!;

    [Key]
    [Column("nombre_continente")]
    [StringLength(50)]

    public string Nombre_Continente { get; set; } = null!;
   // public IEnumerable<SelectListItem> Idiomas { get; set; }
}
