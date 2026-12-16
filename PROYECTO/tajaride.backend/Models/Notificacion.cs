using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TajaRide.Api.Models;

[Table("NOTIFICACIONES")]
public class Notificacion
{
    [Key] public int IdNotificacion { get; set; }
    public int IdUsuario { get; set; }
    public required string Titulo { get; set; }
    public required string Mensaje { get; set; }
    public required string Tipo { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public bool Leida { get; set; }
    public required string UrlDestino { get; set; }
}

[Table("SUSCRIPCIONESPUSH")]
public class SuscripcionPush
{
    [Key] public int IdSuscripcion { get; set; }
    public int IdUsuario { get; set; }
    public required string Endpoint { get; set; }
    public required string P256dh { get; set; }
    public required string Auth { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    public bool Activa { get; set; } = true;
}
