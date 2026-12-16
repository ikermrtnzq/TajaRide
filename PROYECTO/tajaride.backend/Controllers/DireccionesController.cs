using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using TajaRide.Api.Models.DTOs;

namespace TajaRide.Api.Controllers;

[ApiController, Authorize, Route("api/direcciones")]
[ResponseCache(NoStore = true)]
public class DireccionesController(IHttpClientFactory clientes, IConfiguration config) : ControllerBase
{
    private static readonly MemoryCache Cache = new(new MemoryCacheOptions { SizeLimit = 2000 });
    private static readonly SemaphoreSlim Turno = new(1);
    private static long siguiente;

    private record Resultado(Dictionary<string, string>? Address,
        [property: JsonPropertyName("display_name")] string? Nombre);

    [HttpPost("inversa")]
    public async Task<IActionResult> Inversa(PuntoRecogidaDto punto, CancellationToken token)
    {
        var clave = FormattableString.Invariant($"lat={punto.Latitud:F6}&lon={punto.Longitud:F6}");
        if (Cache.TryGetValue(clave, out string? guardada)) return Ok(new { direccion = guardada });
        if (!await Turno.WaitAsync(TimeSpan.FromSeconds(6), token)) return StatusCode(429);
        try
        {
            if (Cache.TryGetValue(clave, out guardada)) return Ok(new { direccion = guardada });
            var espera = siguiente - Environment.TickCount64;
            if (espera > 0) await Task.Delay((int)espera, token);
            var servidor = config["Nominatim:Url"] ?? "https://nominatim.openstreetmap.org";
            using var cliente = clientes.CreateClient();
            cliente.Timeout = TimeSpan.FromSeconds(6);
            cliente.DefaultRequestHeaders.UserAgent.ParseAdd("TajaRide/1.0 (Colegio Tajamar Madrid)");
            siguiente = Environment.TickCount64 + 1100;
            var resultado = await cliente.GetFromJsonAsync<Resultado>(
                $"{servidor.TrimEnd('/')}/reverse?format=jsonv2&addressdetails=1&accept-language=es&{clave}", token);
            var a = resultado?.Address;
            string? Campo(params string[] campos) => campos.Select(c => a?.GetValueOrDefault(c))
                .FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));
            var partes = new[] {
                Campo("road","pedestrian","footway","path","square","amenity","school"),
                Campo("house_number"), Campo("neighbourhood","quarter","suburb","city_district"),
                Campo("city","town","village","municipality")
            };
            var direccion = string.Join(", ", partes.Where(v => !string.IsNullOrWhiteSpace(v)).Distinct());
            if (direccion.Length == 0) direccion = resultado?.Nombre ?? "";
            Cache.Set(clave, direccion, new MemoryCacheEntryOptions().SetSize(1)
                .SetAbsoluteExpiration(TimeSpan.FromHours(6)));
            return Ok(new { direccion });
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            return StatusCode(503);
        }
        finally { Turno.Release(); }
    }
}
