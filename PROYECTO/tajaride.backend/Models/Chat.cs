using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TajaRide.Api.Models;

[Table("CONVERSACIONES")]
public class Conversacion
{
    [Key] public int IdConversacion { get; set; }
    public int? IdViaje { get; set; }
    public int IdConductor { get; set; }
    public int IdPasajero { get; set; }
    public string Viaje { get; set; } = "";
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public int Otro(int actor) => actor == IdConductor ? IdPasajero : IdConductor;
}

[Table("MENSAJES")]
public class Mensaje
{
    [Key] public int IdMensaje { get; set; }
    public int IdConversacion { get; set; }
    public int IdEmisor { get; set; }
    public string Contenido { get; set; } = "";
    public DateTime FechaEnvio { get; set; } = DateTime.UtcNow;
    public DateTime? FechaLectura { get; set; }
}

public record EnviarMensaje([Required, MaxLength(1500)] string Contenido);
public record Pareja(int? IdViaje, int IdConductor, int IdPasajero);
public record Hilo(int IdConversacion, Pareja Pareja, string Viaje, int Otro, string Nombre,
    bool Activa, Mensaje? Ultimo, int Pendientes);
