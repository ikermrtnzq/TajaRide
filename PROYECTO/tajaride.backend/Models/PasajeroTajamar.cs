using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TajaRide.Api.Models
{
    [Table("PASAJEROS")]
    public class PasajeroTajamar
    {
        [Key]
        [Column("idPasajero")]
        public int IdPasajero { get; set; }

        [Column("idUsuario")]
        public int IdUsuario { get; set; }

        [Column("idViaje")]
        public int IdViaje { get; set; }
    }
}