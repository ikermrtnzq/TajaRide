
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Models;

namespace TajaRide.Api.Data{
    public class TajaRideContext : DbContext{
        public TajaRideContext(DbContextOptions<TajaRideContext> options) : base(options){
        }

        public DbSet<UsuarioTajamar> Usuarios { get; set; } 
        
    }
}
