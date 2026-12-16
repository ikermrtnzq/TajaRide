using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace TajaRide.Api.Notificaciones;

[Authorize]
public sealed class NotificationHub : Hub
{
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
    }
}
