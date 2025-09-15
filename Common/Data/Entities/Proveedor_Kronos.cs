using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.Data.Entities
{
    [Table("proveedor_kronos")]
    public partial class Proveedor_Kronos
    {
        [Key]
        [Column("id_proveedor")]
        [StringLength(10)]
        public string Id_Proveedor { get; set; } = null!;

        [Column("id_empresa")]
        [StringLength(10)]
        public string Id_Empresa { get; set; } = null!;

        [Column("id_kronos")]
        [StringLength(20)]
        public string Id_Kronos { get; set; } = null!;
    }
}
