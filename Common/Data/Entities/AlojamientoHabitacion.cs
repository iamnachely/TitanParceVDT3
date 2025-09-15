using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Common.Data.Entities;


[Table("alojamiento_habitacion")]
public partial class Alojamiento_Habitacion
{
    [Key]
    [Column("id_alojamiento")]
    public int Id_Alojamiento { get; set; }

    [Key]
    [Column("id_habitacion")]
    public int? Id_Habitacion { get; set; }

    [Column("id_idioma")]
    [StringLength(2)]

    public string? Id_Idioma { get; set; } = null!;

    [Column("id_tipo_habitacion")]
    [StringLength(30)]

    public string? Id_Tipo_Habitacion { get; set; } = null!;

    [Column("codigo")]
    [StringLength(20)]
    public string? Codigo { get; set; } 

    [Column("nombre")]
    [StringLength(10)]
    public string? Nombre { get; set; }

    [Column("grupo")]
    public int? Grupo { get; set; }

    [Column("nota")]

    public string? Nota { get; set; }

    [Column("precio")]
    public double Precio { get; set; }
    public string? Codigo_NewBlue { get; set; }
    public string? Nombre_Newblue { get; set; }
    //public string? Notas { get; set; }


    //Comentado por el momento
    // [ForeignKey("Id_Alojamiento")]
    //  [InverseProperty("AlojamientoHabitacions")]
    /// <summary>
    ///  public virtual Alojamiento IdAlojamientoNavigation { get; set; } = null!;
    /// </summary>

    // [ForeignKey("Id_Idioma, Id_Tipo_Habitacion")]
    // [InverseProperty("Alojamiento_Habitacion")]
    // public virtual Tipo_Habitacion Tipo_Habitacion { get; set; } = null!;

    //[ForeignKey("Id_Alojamiento, Id_Habitacion")]
    //[InverseProperty("Alojamiento_Habitacion")]
    // public virtual ICollection<Filtro> Filtros { get; set; } = new List<Filtro>();
}