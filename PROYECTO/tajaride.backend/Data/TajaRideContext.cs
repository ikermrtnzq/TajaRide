
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Models;

namespace TajaRide.Api.Data{
    public class TajaRideContext : DbContext{
        public TajaRideContext(DbContextOptions<TajaRideContext> options) : base(options){
        }

        public DbSet<UsuarioTajamar> Usuarios { get; set; }
        public DbSet<GrupoTajamar> Grupos { get; set; }
        public DbSet<ViajeTajamar> Viajes { get; set; }
        public DbSet<EventoTajamar> Eventos { get; set; }
        public DbSet<CocheTajamar> Coches { get; set; }
        public DbSet<SolicitudTajamar> Solicitudes { get; set; }
        public DbSet<PasajeroTajamar> Pasajeros { get; set; }
        public DbSet<ListaEsperaTajamar> ListasEspera { get; set; }
    }
}
