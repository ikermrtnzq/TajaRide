using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Models;

namespace TajaRide.Api.Data{
    public class TajaRideContext : DbContext{
        public TajaRideContext(DbContextOptions<TajaRideContext> options) : base(options){
        }

        public DbSet<Perfil> Perfiles => Set<Perfil>();
        public IQueryable<Persona> Personas =>
            from u in Usuarios
            join p in Perfiles on u.IdUsuario equals p.IdUsuario into perfiles
            from p in perfiles.DefaultIfEmpty()
            select new Persona
            {
                IdUsuario = u.IdUsuario, Nombre = u.Nombre, Apellidos = u.Apellidos,
                Imagen = p == null ? u.Imagen :
                    (p.Visibilidad & Visible.Foto) != 0 ? p.Foto ?? u.Imagen : null
            };

        public DbSet<Conversacion> Conversaciones => Set<Conversacion>();
        public DbSet<Mensaje> Mensajes => Set<Mensaje>();
        public DbSet<UsuarioTajamar> Usuarios { get; set; }
        public DbSet<GrupoTajamar> Grupos { get; set; }
        public DbSet<MiembroGrupo> MiembrosGrupo { get; set; }
        public DbSet<ViajeTajamar> Viajes { get; set; }
        public DbSet<EventoTajamar> Eventos { get; set; }

        /// <summary>
        /// Configura las relaciones (FK) explícitamente para que EF Core
        /// conozca la dependencia entre tablas y emita los borrados en el
        /// orden correcto: primero MIEMBROSGRUPO y después GRUPOS.
        /// Sin estas relaciones, EF no sabe quién depende de quién y el
        /// DELETE contra GRUPOS viola FK_MIEMBROSGRUPO_GRUPOS.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SolicitudTajamar>()
                .HasOne(s => s.Punto)
                .WithOne()
                .HasForeignKey<PuntoRecogida>(p => p.IdSolicitud)
                .OnDelete(DeleteBehavior.Cascade);

            // MIEMBROSGRUPO.idGrupo -> GRUPOS.idGrupo
            modelBuilder.Entity<MiembroGrupo>()
                .HasOne<GrupoTajamar>()
                .WithMany()
                .HasForeignKey(m => m.IdGrupo);

            // MIEMBROSGRUPO.idUsuario -> USUARIOSTAJAMAR.IDUSUARIO
            modelBuilder.Entity<MiembroGrupo>()
                .HasOne<UsuarioTajamar>()
                .WithMany()
                .HasForeignKey(m => m.IdUsuario);

            // GRUPOS.idUsuario -> USUARIOSTAJAMAR.IDUSUARIO
            modelBuilder.Entity<GrupoTajamar>()
                .HasOne<UsuarioTajamar>()
                .WithMany()
                .HasForeignKey(g => g.IdUsuario);
        }
        public DbSet<CocheTajamar> Coches { get; set; }
        public DbSet<SolicitudTajamar> Solicitudes { get; set; }
        public DbSet<Notificacion> Notificaciones => Set<Notificacion>();
        public DbSet<SuscripcionPush> Suscripciones => Set<SuscripcionPush>();
        public DbSet<PuntoRecogida> PuntosRecogida { get; set; }
        public DbSet<PasajeroTajamar> Pasajeros { get; set; }
        public DbSet<ListaEsperaTajamar> ListasEspera { get; set; }
    }
}
