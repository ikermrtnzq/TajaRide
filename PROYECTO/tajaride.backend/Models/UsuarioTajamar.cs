
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TajaRide.Api.Models{
    [Table("USUARIOSTAJAMAR")]
    public class UsuarioTajamar{
        [Key]
        [Column("IDUSUARIO")]
        public int IdUsuario { get; set; }

        [Column("NOMBRE")]
        [StringLength(70)]
        public string? Nombre { get; set; }

        [Column("APELLIDOS")]
        [StringLength(70)]
        public string? Apellidos { get; set; }

        [Column("EMAIL")]
        [StringLength(70)]
        public string? Email { get; set; }

        [Column("ESTADO")]
        public bool? Estado { get; set; }

        [Column("IMAGEN")]
        [StringLength(600)]
        public string? Imagen { get; set; }

        [Column("PASSWORD")]
        [StringLength(100)]
        public string? Password { get; set; }
        
        [Column("IDROLE")]
        public int? IdRole { get; set; }
    }
}
