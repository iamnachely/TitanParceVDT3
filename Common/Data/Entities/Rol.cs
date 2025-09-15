using System.ComponentModel.DataAnnotations.Schema;

namespace Common.Data.Entities
{
    [Table("rol")]
    public class Rol
    {
        public string codigoRol { get; set; } = null!;
    }
}
