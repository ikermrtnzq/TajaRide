using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace TajaRide.Api.Authentication;

public class TajamarHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger, UrlEncoder encoder, IHttpClientFactory clients)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string Nombre = "Tajamar";
    private record Perfil(Usuario? Usuario);
    private record Usuario(int IdUsuario);

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var authorization = Request.Headers.Authorization.ToString();
        if (Request.Path == "/hubs/notificaciones" && Request.HttpContext.WebSockets.IsWebSocketRequest
            && Request.Query.TryGetValue("access_token", out var jwt))
            authorization = "Bearer " + jwt;
        if (!AuthenticationHeaderValue.TryParse(authorization, out var header)
            || !header.Scheme.Equals("Bearer", StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrWhiteSpace(header.Parameter))
            return AuthenticateResult.NoResult();

        using var request = new HttpRequestMessage(HttpMethod.Get, "api/Usuarios/Perfil");
        request.Headers.Authorization = header;
        try
        {
            using var response = await clients.CreateClient(Nombre)
                .SendAsync(request, Context.RequestAborted);
            if (!response.IsSuccessStatusCode)
                return AuthenticateResult.Fail("Perfil no disponible");

            var perfil = await response.Content.ReadFromJsonAsync<Perfil>(Context.RequestAborted);
            if (perfil?.Usuario is not { IdUsuario: > 0 } usuario)
                return AuthenticateResult.Fail("Perfil no válido");

            var identity = new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString())], Nombre);
            return AuthenticateResult.Success(
                new AuthenticationTicket(new ClaimsPrincipal(identity), Nombre));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException
            or System.Text.Json.JsonException)
        {
            return AuthenticateResult.Fail("No se pudo verificar la sesión de Tajamar");
        }
    }
}
