using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;
using TajaRide.Api.Models;

namespace TajaRide.Api.Notificaciones;

public sealed class Conversaciones(TajaRideContext db)
{
    public IQueryable<Conversacion> Propias(int actor) =>
        db.Conversaciones.Where(c => c.IdConductor == actor || c.IdPasajero == actor);

    private IQueryable<Pareja> Activas(int actor, Pareja? filtro = null)
    {
        var plazas = db.Solicitudes.Where(s => s.EstadoSolicitud == "PENDIENTE" && s.TipoSolicitud == "SOLICITUD")
            .Select(s => new { s.IdViaje, s.IdUsuario })
            .Union(db.Pasajeros.Select(p => new { p.IdViaje, p.IdUsuario }));
        var coches = db.Coches.AsQueryable();
        if (filtro != null)
        {
            plazas = plazas.Where(p => p.IdViaje == filtro.IdViaje && p.IdUsuario == filtro.IdPasajero);
            coches = coches.Where(c => c.IdUsuario == filtro.IdConductor);
        }
        return from p in plazas
               join v in db.Viajes on p.IdViaje equals v.IdViaje
               join c in coches on v.IdCoche equals c.IdCoche
               where (actor == p.IdUsuario || actor == c.IdUsuario) && p.IdUsuario != c.IdUsuario
               select new Pareja(v.IdViaje, c.IdUsuario, p.IdUsuario);
    }

    public Task<bool> Habilitada(Pareja p) =>
        Activas(p.IdPasajero, p).AnyAsync();

    public async Task<int?> Abrir(int actor, Pareja p)
    {
        if (actor != p.IdConductor && actor != p.IdPasajero) return null;
        await using var tx = await db.Database.BeginTransactionAsync();
        if (!await Habilitada(p)) return null;
        var hilo = await db.Conversaciones.FromSqlInterpolated($"""
            SELECT * FROM dbo.CONVERSACIONES WITH(UPDLOCK,HOLDLOCK)
            WHERE IdViaje={p.IdViaje} AND IdConductor={p.IdConductor} AND IdPasajero={p.IdPasajero}
            """).SingleOrDefaultAsync();
        if (hilo == null)
        {
            var v = await db.Viajes.SingleAsync(v => v.IdViaje == p.IdViaje);
            hilo = new Conversacion { IdViaje = p.IdViaje, IdPasajero = p.IdPasajero,
                IdConductor = p.IdConductor, Viaje = $"{v.Inicio} → {v.Destino} · #{v.IdViaje}" };
            db.Add(hilo);
            await db.SaveChangesAsync();
        }
        await tx.CommitAsync();
        return hilo.IdConversacion;
    }

    public async Task<IEnumerable<Hilo>> Lista(int actor)
    {
        var activas = (await Activas(actor).ToListAsync()).ToHashSet();
        var guardadas = await Propias(actor).Select(c => new {
            c, Ultimo = db.Mensajes.Where(m => m.IdConversacion == c.IdConversacion)
                .OrderByDescending(m => m.IdMensaje).FirstOrDefault(),
            Pendientes = db.Mensajes.Count(m => m.IdConversacion == c.IdConversacion &&
                m.IdEmisor != actor && m.FechaLectura == null)
        }).ToListAsync();
        var personas = activas.Select(a => a.IdConductor == actor ? a.IdPasajero : a.IdConductor)
            .Concat(guardadas.Select(g => g.c.Otro(actor))).Distinct().ToArray();
        var nombres = await db.Usuarios.Where(u => personas.Contains(u.IdUsuario))
            .ToDictionaryAsync(u => u.IdUsuario, u => u.Nombre ?? "Participante");
        var lista = new List<Hilo>();
        foreach (var g in guardadas)
        {
            var c = g.c;
            var p = new Pareja(c.IdViaje, c.IdConductor, c.IdPasajero);
            lista.Add(new(c.IdConversacion, p, c.Viaje, c.Otro(actor), nombres[c.Otro(actor)],
                activas.Remove(p), g.Ultimo, g.Pendientes));
        }
        // Las solicitudes nuevas aparecen incluso antes de abrir el primer mensaje.
        var ids = activas.Select(a => a.IdViaje).ToArray();
        var viajes = await db.Viajes.Where(v => ids.Contains(v.IdViaje)).ToDictionaryAsync(v => v.IdViaje);
        foreach (var p in activas)
        {
            if (!viajes.TryGetValue(p.IdViaje!.Value, out var v)) continue;
            var otro = actor == p.IdConductor ? p.IdPasajero : p.IdConductor;
            lista.Add(new(0, p, $"{v.Inicio} → {v.Destino} · #{v.IdViaje}", otro, nombres[otro], true, null, 0));
        }
        return lista.OrderByDescending(h => h.Ultimo?.IdMensaje).ThenByDescending(h => h.Pareja.IdViaje);
    }
}
