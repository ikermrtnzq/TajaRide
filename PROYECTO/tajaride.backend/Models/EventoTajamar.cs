using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TajaRide.Api.Models{
    [Table("EVENTOS")]
    public class EventoTajamar{
        [Key]
        [Column("idEvento")]
        [StringLength(255)]
        public string IdEvento { get; set; } = null!;

        [Column("NombreEvento")]
        [StringLength(255)]
        public string? NombreEvento { get; set; }

        [Column("CapacidadEvento")]
        [StringLength(255)]
        public string? CapacidadEvento { get; set; }

        [Column("LocalizacionEvento")]
        [StringLength(255)]
        public string? LocalizacionEvento { get; set; }

        [Column("FechaEvento")]
        public DateTime? FechaEvento { get; set; }

        [Column("OrganizadorEvento")]
        [StringLength(255)]
        public string? OrganizadorEvento { get; set; }

        [Column("CosteEvento")]
        [StringLength(255)]
        public string? CosteEvento { get; set; }

        [Column("GrupoEvento")]
        public bool? GrupoEvento { get; set; }
    }
}