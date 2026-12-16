namespace TajaRide.Api.Models
{
    public class ViajeDetalle
    {
        public int IdViaje { get; set; }
        public int IdCoche { get; set; }
        public int IdConductor { get; set; }

        public string? NombreConductor { get; set; }
        public string? ImagenConductor { get; set; }

        public string? Inicio { get; set; }
        public string? Destino { get; set; }

        public DateTime? FechaViaje { get; set; }
        public TimeSpan? HoraSalida { get; set; }

        public string? TipoViaje { get; set; }
        public string? ObservacionesViaje { get; set; }

        public int Capacidad { get; set; }
        public int PasajerosConfirmados { get; set; }
        [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
        public string? EstadoReserva { get; set; }
        public int PlazasDisponibles { get; set; }
    }
}
