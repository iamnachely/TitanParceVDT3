
using Common.Data.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TITan.Models
{
    [Table("usuario")]
    public class UserViewModel : Usuario
    {

 

        [Column("nombre")]
        [StringLength(50)]

        public string Nombre { get; set; } = null!;

        [Column("apellido")]
        [StringLength(50)]

        public string Apellido { get; set; } = null!;

        [Column("telefono")]
        [StringLength(15)]

        public string? Telefono { get; set; }

        [Column("clave")]
        public string Clave { get; set; } = null!;

        [Column("imagen")]
        [StringLength(100)]

        public string? Imagen { get; set; }

        [Column("activo")]
        public bool Activo { get; set; }

        [Column("rol")]
        [StringLength(30)]

        public string? Rol { get; set; }

        [Column("email")]
        [StringLength(50)]

        public string Email { get; set; } = null!;

        [Column("userName")]
        [StringLength(15)]

        public string? UserName { get; set; } = null!;

        public int Auth2FACode { get; set; }

        public string SecurityStamp { get; set; }
    }
}
