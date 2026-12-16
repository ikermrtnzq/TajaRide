using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;
using TajaRide.Api.Models;

namespace TajaRide.Api.Notificaciones;

public sealed class Avisos(IServiceScopeFactory scopes, IHubContext<NotificationHub> hub,
    EnviosPush push, ILogger<Avisos> log)
{
    public async Task Actualizar(int usuario)
    {
        try { await hub.Clients.Group("usuario:" + usuario).SendAsync("Actualizar"); }
        catch (Exception) { log.LogWarning("No se pudo actualizar la campana por SignalR"); }
    }

    public async Task<bool> Crear(int usuario, int viaje, string tipo, string titulo, string? texto = null, int? chat = null)
    {
        var aviso = new Notificacion
        {
            IdUsuario = usuario, Titulo = titulo, Tipo = tipo,
            Mensaje = texto ?? $"Consulta los detalles del viaje #{viaje}.",
            UrlDestino = chat.HasValue ? $"/chat?id={chat}" : $"/viajes?viaje={viaje}"
        };
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<TajaRideContext>();
            db.Notificaciones.Add(aviso);
            await db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            log.LogWarning("No se pudo guardar el aviso {Tipo}: {Error}", tipo, ex.GetType().Name);
            return false;
        }
        push.Encolar(aviso);
        await Actualizar(usuario);
        return true;
    }
}
