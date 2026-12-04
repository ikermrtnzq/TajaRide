using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TajaRide.Api.Models
{
    [Table("VIAJES")]
    public class ViajeTajamar
    {
        [Key]
        [Column("idViaje")]
        public int IdViaje { get; set; }

        [Column("idCoche")]
        public int IdCoche { get; set; }

        [Column("inicio")]
        [StringLength(255)]
        public string? Inicio { get; set; }

        [Column("destino")]
        [StringLength(255)]
        public string? Destino { get; set; }

        [Column("fechaViaje")]
        public DateTime? FechaViaje { get; set; }

        [Column("horaSalida")]
        public TimeSpan? HoraSalida { get; set; }

        [Column("tipoViaje")]
        [StringLength(10)]
        public string TipoViaje { get; set; } = null!;

        [Column("observacionesViaje")]
        [StringLength(255)]
        public string? ObservacionesViaje { get; set; }
    }
}