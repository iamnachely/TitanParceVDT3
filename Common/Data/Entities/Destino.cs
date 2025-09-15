using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.Data.Entities
{
    [Table("destino")]
    public partial class Destino
    {
        [Key]
        [StringLength(30)]
        [Column("id_destino")]
        public string Id_Destino { get; set; }

        [Key]
        [StringLength(2)]
        [Column("id_idioma")]
        public string Id_Idioma { get; set; } = null!;

        [Key]
        [StringLength(2)]
        [Column("id_pais")]
        public string Id_Pais { get; set; } = null!;

        [StringLength(300)]
        [Column("caratula")]
        public string? Caratula { get; set; }

        [Column("id")]
        public int? Id { get; set; }

        [Column("informacion")]
        public string? Informacion { get; set; }

        [StringLength(50)]
        [Column("latitud")]
        public string? Latitud { get; set; }

        [StringLength(50)]
        [Column("longitud")]
        public string? Longitud { get; set; }
    }
}
