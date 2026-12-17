using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;
using TajaRide.Api.Models;

namespace TajaRide.Api.Notificaciones;

public sealed class Mensajes(TajaRideContext db, Conversaciones chats,
    IHubContext<NotificationHub> hub, Avisos avisos, ILogger<Mensajes> log)
{
    public async Task<int> Pendientes(int actor)
    {
        if (!await Avisos.Permitido(db, actor, "MENSAJE")) return 0;
        return await ContarPendientes(actor);
    }

    private Task<int> ContarPendientes(int actor)
    {
        var propias = chats.Propias(actor);
        return db.Mensajes.CountAsync(m => m.IdEmisor != actor && m.FechaLectura == null &&
            propias.Any(c => c.IdConversacion == m.IdConversacion));
    }

    public async Task<(int Estado, Mensaje? Mensaje)> Enviar(int actor, int id, string texto)
    {
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var c = await chats.Propias(actor).SingleOrDefaultAsync(x => x.IdConversacion == id);
        if (c == null) return (403, null);
        if (!await chats.Habilitada(new(c.IdViaje, c.IdConductor, c.IdPasajero))) return (409, null);
        var desde = DateTime.UtcNow.AddSeconds(-30);
        var recientes = await db.Mensajes.FromSqlInterpolated($"""
            SELECT * FROM dbo.MENSAJES WITH(UPDLOCK) WHERE IdEmisor={actor} AND FechaEnvio>{desde}
            """).CountAsync();
        if (recientes >= 20) return (429, null);
        var m = new Mensaje { IdConversacion = id, IdEmisor = actor, Contenido = texto.Trim() };
        db.Add(m);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        var otro = c.Otro(actor);
        await avisos.Crear(otro, c.IdViaje!.Value, "MENSAJE", "Nuevo mensaje privado",
            "Abre el chat de tu viaje.", id);
        await Emitir(id, otro, "NuevoMensaje", m);
        return (200, m);
    }

    public async Task Leer(int actor, Conversacion c, int hasta)
    {
        var id = c.IdConversacion;
        var ahora = DateTime.UtcNow;
        var cambios = await db.Mensajes.Where(m => m.IdConversacion == id && m.IdMensaje <= hasta &&
            m.IdEmisor != actor && m.FechaLectura == null)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.FechaLectura, ahora));
        if (cambios > 0) await Emitir(id, actor, "MensajeLeido", new { id, actor, hasta, ahora });
    }

    private async Task Emitir(int id, int usuario, string evento, object datos)
    {
        try
        {
            await hub.Clients.Group("chat:" + id).SendAsync(evento, datos);
            if (await Avisos.Permitido(db, usuario, "MENSAJE"))
                await hub.Clients.Group("usuario:" + usuario).SendAsync("ContadorChat", await ContarPendientes(usuario));
        }
        catch (Exception ex) { log.LogWarning(ex, "No se pudo actualizar el chat {Id}", id); }
    }
}
