using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TajaRide.Api.Models{
    [Table("GRUPOS")]
    public class GrupoTajamar{
        [Key]
        [Column("idGrupo")]
        public int IdGrupo { get; set; }

        [Column("idEvento")]
        [StringLength(255)]
        public string? IdEvento { get; set; }

        [Column("nombreGrupo")]
        [StringLength(255)]
        public string? NombreGrupo { get; set; }

        [Column("tamanoGrupo")]
        public int TamanoGrupo { get; set; }

        [Column("idUsuario")]
        public int IdUsuario { get; set; }
    }
}