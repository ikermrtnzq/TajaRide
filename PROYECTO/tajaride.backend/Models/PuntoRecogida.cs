using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TajaRide.Api.Models;

[Table("PUNTOSRECOGIDA")]
public class PuntoRecogida
{
    [Key, Column("idSolicitud")]
    public int IdSolicitud { get; set; }

    [Column("latitud", TypeName = "decimal(9,6)")]
    public decimal Latitud { get; set; }

    [Column("longitud", TypeName = "decimal(9,6)")]
    public decimal Longitud { get; set; }

    [Column("puntoEncuentro"), StringLength(255)]
    public string? PuntoEncuentro { get; set; }

    [Column("horaRecogida", TypeName = "time(0)")]
    public TimeOnly? HoraRecogida { get; set; }

    [Column("observacionesRecogida"), StringLength(500)]
    public string? ObservacionesRecogida { get; set; }

    [Column("propuestoPor", TypeName = "varchar(10)")]
    public string PropuestoPor { get; set; } = "PASAJERO";
}
