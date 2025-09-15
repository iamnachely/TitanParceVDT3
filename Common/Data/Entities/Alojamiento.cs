using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.Data.Entities
{
    [Table("alojamiento")]
    public partial class Alojamiento
    {
        [Key]
        [Column("id_alojamiento")]
        public int? Id_Alojamiento { get; set; } //✅

        [Column("id_tipo_alojamiento")]
        [StringLength(20)]
        public string? Id_Tipo_Alojamiento { get; set; } //= null!; //✅

        [Column("id_destino")]
        [StringLength(30)]
        public string? Id_Destino { get; set; } //= null!; //✅

        [Column("id_idioma")]
        [StringLength(2)]
        public string? Id_Idioma { get; set; } //= null!; //✅

        [Column("id_pais")]
        [StringLength(2)]
        public string? Id_Pais { get; set; } //= null!; //✅

        [Column("nombre")]
        [StringLength(100)]
        public string? Nombre { get; set; } //= null!; //✅

        [Column("caratula")]
        [StringLength(300)]
        public string? Caratula { get; set; } //✅

        [Column("descripcion")]
        public string? Descripcion { get; set; } //✅

        [Column("grupo")]
        public int? Grupo { get; set; } //✅

        [Column("categoria")]
        [StringLength(15)]
        public string? Categoria { get; set; } //✅

        [Column("latitude")]
        public string? Latitude { get; set; }  // Cambiado a string //✅

        [Column("longitude")]
        public string? Longitude { get; set; } // Cambiado a string //✅

        [Column("categoria_circuito")]
        public new string? Categoria_Circuito { get; set; } //✅

        [Column("circuito")]
        public bool? Circuito { get; set; } // o public bool Circuito { get; set; }

        [Column("Activo")]
        public bool? Activo { get; set; }


    }
}
