using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace TajaRide.Api.Notificaciones;

[Authorize]
public sealed class NotificationHub(Conversaciones chats) : Hub
{
    public async Task EntrarChat(int id)
    {
        var actor = int.Parse(Context.UserIdentifier!);
        if (!await chats.Propias(actor).AnyAsync(c => c.IdConversacion == id))
            throw new HubException("Acceso denegado");
        await Groups.AddToGroupAsync(Context.ConnectionId, "chat:" + id);
        await Clients.OthersInGroup("chat:" + id).SendAsync("UsuarioConectado", id, actor);
    }

    public Task SalirChat(int id) => Groups.RemoveFromGroupAsync(Context.ConnectionId, "chat:" + id);

    public override Task OnConnectedAsync() =>
        Groups.AddToGroupAsync(Context.ConnectionId, "usuario:" + Context.UserIdentifier);
}

public static class RegistroAvisos
{
    public static void AddAvisos(this IServiceCollection services)
    {
        services.AddSignalR();
        services.AddHttpClient("Push", c => c.Timeout = TimeSpan.FromSeconds(8))
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false })
            .RemoveAllLoggers();
        services.AddSingleton<EnviosPush>();
        services.AddHostedService(sp => sp.GetRequiredService<EnviosPush>());
        services.AddScoped<TurnosEspera>();
        services.AddHostedService<CaducidadOfertas>();
        services.AddScoped<Avisos>();
        services.AddScoped<Conversaciones>();
        services.AddScoped<Mensajes>();
    }
}
