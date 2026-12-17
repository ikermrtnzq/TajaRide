using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;
using TajaRide.Api.Models;

namespace TajaRide.Api.Notificaciones;

public sealed class Avisos(IServiceScopeFactory scopes, IHubContext<NotificationHub> hub,
    EnviosPush push, ILogger<Avisos> log)
{
    private static async Task<bool> Permitido(TajaRideContext db, int usuario, string tipo)
    {
        var categoria = tipo switch
        {
            "SOLICITUD" or "INVITACION" => Categoria.Solicitudes,
            "ACEPTADA" or "RECHAZADA" => Categoria.Respuestas,
            "CANCELADA" or "RETIRADA" or "VIAJE" => Categoria.Cancelaciones,
            "PUNTO" => Categoria.Recogidas,
            "PLAZA" => Categoria.Espera,
            _ => Categoria.Todas
        };
        return !await db.Perfiles.AnyAsync(p => p.IdUsuario == usuario && (p.Avisos & categoria) == 0);
    }

    public async Task Actualizar(int usuario)
    {
        try { await hub.Clients.Group("usuario:" + usuario).SendAsync("Actualizar"); }
        catch (Exception) { log.LogWarning("No se pudo actualizar la campana por SignalR"); }
    }

    public async Task Crear(int usuario, int viaje, string tipo, string titulo, string? texto = null)
    {
        var aviso = new Notificacion
        {
            IdUsuario = usuario, Titulo = titulo, Tipo = tipo,
            Mensaje = texto ?? $"Consulta los detalles del viaje #{viaje}.",
            UrlDestino = $"/viajes?viaje={viaje}"
        };
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<TajaRideContext>();
            if (!await Permitido(db, usuario, tipo)) return;
            db.Notificaciones.Add(aviso);
            await db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            log.LogWarning("No se pudo guardar el aviso {Tipo}: {Error}", tipo, ex.GetType().Name);
            return;
        }
        push.Encolar(aviso);
        await Actualizar(usuario);
    }
}
