using System.Net;
using System.Text.Json;
using System.Threading.Channels;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;
using TajaRide.Api.Models;
using WebPush;

namespace TajaRide.Api.Notificaciones;

public sealed class EnviosPush(IServiceScopeFactory scopes, IConfiguration config, IHttpClientFactory clientes,
    ILogger<EnviosPush> log) : BackgroundService
{
    private readonly Channel<Notificacion> cola = Channel.CreateBounded<Notificacion>(1024);

    public void Encolar(Notificacion aviso)
    {
        if (!cola.Writer.TryWrite(aviso)) log.LogWarning("Cola Push llena");
    }

    public static bool Permitido(string endpoint) =>
        Uri.TryCreate(endpoint, UriKind.Absolute, out var u) && u.Scheme == "https"
        && u.IsDefaultPort && u.UserInfo == "" && u.Fragment == ""
        && (u.Host is "fcm.googleapis.com" or "updates.push.services.mozilla.com"
            or "web.push.apple.com" || u.Host.EndsWith(".notify.windows.com", StringComparison.Ordinal));

    protected override async Task ExecuteAsync(CancellationToken token)
    {
        using var http = clientes.CreateClient("Push");
        using var cliente = new WebPushClient(http);
        await foreach (var aviso in cola.Reader.ReadAllAsync(token))
        {
            if (config["Vapid:PrivateKey"] is not string privada) continue;
            try
            {
                var vapid = new VapidDetails(config["Vapid:Subject"], config["Vapid:PublicKey"], privada);
                await using var scope = scopes.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<TajaRideContext>();
                var destinos = await db.Suscripciones.AsNoTracking()
                    .Where(s => s.IdUsuario == aviso.IdUsuario && s.Activa && s.FechaRegistro <= aviso.FechaCreacion)
                    .ToListAsync(token);
                var payload = JsonSerializer.Serialize(new {
                    titulo = aviso.Titulo, url = aviso.UrlDestino, id = aviso.IdNotificacion
                });
                foreach (var s in destinos.Where(s => Permitido(s.Endpoint)))
                {
                    try
                    {
                        await cliente.SendNotificationAsync(new PushSubscription(s.Endpoint, s.P256dh, s.Auth),
                            payload, vapid, token);
                    }
                    catch (WebPushException ex) when (ex.StatusCode is HttpStatusCode.Gone or HttpStatusCode.NotFound)
                    {
                        await db.Suscripciones.Where(x => x.IdSuscripcion == s.IdSuscripcion &&
                            x.IdUsuario == aviso.IdUsuario && x.Auth == s.Auth).ExecuteDeleteAsync(token);
                    }
                    catch (Exception ex) { log.LogWarning("Error Push: {Error}", ex.GetType().Name); }
                }
            }
            catch (Exception ex) { log.LogWarning("Envío pendiente sin entregar: {Error}", ex.GetType().Name); }
        }
    }
}
