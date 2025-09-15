using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;

[Table("idioma")]
public partial class Idioma
{
    [Key]
    [Column("id_idioma")]
    [StringLength(2)]

    public string Id_Idioma { get; set; } = null!;

    [Column("nombre")]
    [StringLength(20)]

    public string Nombre { get; set; } = null!;

    //[InverseProperty("IdIdiomaNavigation")]
    //public virtual ICollection<Campanya> Campanyas { get; set; } = new List<Campanya>();

    //[InverseProperty("IdIdiomaNavigation")]
    //public virtual ICollection<Filtro> Filtros { get; set; } = new List<Filtro>();

    //[InverseProperty("IdIdiomaNavigation")]
    //public virtual ICollection<Pais> Pais { get; set; } = new List<Pais>();

    //[InverseProperty("IdIdiomaNavigation")]
    //public virtual ICollection<Regimen> Regimen { get; set; } = new List<Regimen>();

    //[InverseProperty("IdIdiomaNavigation")]
    //public virtual ICollection<Servicio> Servicios { get; set; } = new List<Servicio>();

    //[InverseProperty("IdIdiomaNavigation")]
    //public virtual ICollection<Tasa> Tasas { get; set; } = new List<Tasa>();

    //[InverseProperty("IdIdiomaNavigation")]
    //public virtual ICollection<TipoHabitacion> TipoHabitacions { get; set; } = new List<TipoHabitacion>();

    //[InverseProperty("IdIdiomaNavigation")]
    //public virtual ICollection<Turismo> Turismos { get; set; } = new List<Turismo>();
}
