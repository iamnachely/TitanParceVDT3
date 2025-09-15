using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.Data.Entities
{
    [Table("zona")]
    public partial class Zona
    {
        [Key]
        [Column("id_zona")]
        [StringLength(20)]
        public string Id_Zona { get; set; } = null!;

        [Column("id_tipo_zona")]
        [StringLength(20)]
        public string Id_Tipo_Zona { get; set; } = null!;

        [Column("id_pais")]
        [StringLength(2)]
        public string Id_Pais { get; set; } = null!;

        [Column("id_idioma")]
        [StringLength(2)]
        public string Id_Idioma { get; set; } = null!;
    }
}

