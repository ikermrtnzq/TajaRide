using System.ComponentModel.DataAnnotations;

namespace TajaRide.Api.Models.DTOs;

public class PuntoRecogidaDto
{
    [Range(typeof(decimal), "-90", "90")]
    public required decimal Latitud { get; init; }

    [Range(typeof(decimal), "-180", "180")]
    public required decimal Longitud { get; init; }

    [StringLength(255)]
    public string? PuntoEncuentro { get; init; }
    public TimeOnly? HoraRecogida { get; init; }

    [StringLength(500)]
    public string? ObservacionesRecogida { get; init; }

    public void Aplicar(PuntoRecogida punto, string autor)
    {
        punto.Latitud = decimal.Round(Latitud, 6);
        punto.Longitud = decimal.Round(Longitud, 6);
        punto.PuntoEncuentro = PuntoEncuentro?.Trim();
        punto.HoraRecogida = HoraRecogida is TimeOnly hora
            ? new TimeOnly(hora.Hour, hora.Minute, hora.Second) : null;
        punto.ObservacionesRecogida = ObservacionesRecogida?.Trim();
        punto.PropuestoPor = autor;
    }
}

public class SolicitarPlazaDto : PuntoRecogidaDto
{
    [StringLength(255)]
    public string? Mensaje { get; init; }
}
