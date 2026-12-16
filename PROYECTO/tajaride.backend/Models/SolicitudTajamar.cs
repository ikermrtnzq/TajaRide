using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TajaRide.Api.Models
{
    [Table("SOLICITUDES")]
    public class SolicitudTajamar
    {
        [Key]
        [Column("idSolicitud")]
        public int IdSolicitud { get; set; }

        [Column("idUsuario")]
        public int IdUsuario { get; set; }

        [Column("idViaje")]
        public int IdViaje { get; set; }

        [Column("estadoSolicitud")]
        [StringLength(20)]
        public string EstadoSolicitud { get; set; } = null!;

        [Column("tipoSolicitud")]
        [StringLength(20)]
        public string TipoSolicitud { get; set; } = null!;

        [Column("mensajeSolicitud")]
        [StringLength(255)]
        public string? MensajeSolicitud { get; set; }

        public PuntoRecogida? Punto { get; set; }
    }
}
