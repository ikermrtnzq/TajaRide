using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TajaRide.Api.Models
{
    [Table("COCHEUSUARIO")]
    public class CocheTajamar
    {
        [Key]
        [Column("idCoche")]
        public int IdCoche { get; set; }

        [Column("idUsuario")]
        public int IdUsuario { get; set; }

        [Column("capacidad")]
        [StringLength(255)]
        public string? Capacidad { get; set; }
    }
}