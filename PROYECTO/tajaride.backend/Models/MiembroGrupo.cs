using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TajaRide.Api.Models
{
    [Table("MIEMBROSGRUPO")]
    public class MiembroGrupo
    {
        [Key]
        [Column("idMiembro")]
        public int IdMiembro { get; set; }

        [Column("idGrupo")]
        public int IdGrupo { get; set; }

        [Column("idUsuario")]
        public int IdUsuario { get; set; }

        [Column("estado")]
        [StringLength(20)]
        public string Estado { get; set; } = "ACEPTADO";
    }
}