using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Authentication;
using TajaRide.Api.Controllers;
using TajaRide.Api.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.SetMinimumLevel(LogLevel.Warning);
builder.WebHost.UseUrls("http://127.0.0.1:0");
const string db = @"Server=(localdb)\TajaRideMapaTests;Database=tempdb;Integrated Security=true;TrustServerCertificate=true";
builder.Services.AddDbContext<TajaRideContext>(o => o.UseSqlServer(db));
builder.Services.AddControllers().AddApplicationPart(typeof(SolicitudesController).Assembly);
builder.Services.AddHttpClient(TajamarHandler.Nombre, c => c.BaseAddress = new Uri("https://test.invalid/"))
    .ConfigurePrimaryHttpMessageHandler(() => new Perfiles());
builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, TajamarHandler>(TajamarHandler.Nombre, _ => { });
builder.Services.AddAuthorization();

await using var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Solo usa tempdb de una instancia de pruebas recién iniciada.
await using (var sql = new SqlConnection(db))
{
    await sql.OpenAsync();
    var principal = File.ReadAllText("../../../bbddScript/testcharlas3597 1.sql");
    foreach (var tabla in new[] { "USUARIOSTAJAMAR", "COCHEUSUARIO", "VIAJES", "SOLICITUDES", "PASAJEROS" })
    {
        var ddl = Regex.Match(principal, @"CREATE TABLE \[dbo\]\.\[" + tabla + @"\].*?(?=\r?\nGO)", RegexOptions.Singleline);
        if (!ddl.Success) throw new Exception($"No se encontró la tabla {tabla}");
        await new SqlCommand(ddl.Value, sql).ExecuteNonQueryAsync();
    }
    var migracion = File.ReadAllText("../../sql/003_puntos_recogida.sql").Trim()[..^2];
    for (int i = 0; i < 2; i++) await new SqlCommand(migracion, sql).ExecuteNonQueryAsync();
    await new SqlCommand("""
        INSERT dbo.USUARIOSTAJAMAR (IDUSUARIO,NOMBRE) VALUES (1,'Ana'),(2,'Luis'),(3,'Eva');
        INSERT dbo.COCHEUSUARIO VALUES (1,'2');
        INSERT dbo.VIAJES (idCoche,inicio,destino,fechaViaje,horaSalida,tipoViaje)
        VALUES (1,'Madrid','Tajamar',GETDATE()+2,'09:00','IDA'),(1,'Madrid','Tajamar',GETDATE()-2,'09:00','IDA');
        """, sql).ExecuteNonQueryAsync();
}

await app.StartAsync();
using var cliente = new HttpClient { BaseAddress = new Uri(app.Urls.Single() + "/api/") };
var punto = new { latitud = 40.41, longitud = -3.72, horaRecogida = "09:15:00", mensaje = "Hola" };
var otro = new { latitud = 40.42, longitud = -3.70, horaRecogida = "09:30:00" };

async Task<string> Api(int actor, string ruta, int esperado = 200, object? body = null)
{
    var partes = ruta.Split(' ');
    using var req = new HttpRequestMessage(new HttpMethod(partes[0]), partes[1]);
    if (actor > 0) req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", $"prueba-{actor}");
    if (body != null) req.Content = JsonContent.Create(body);
    using var respuesta = await cliente.SendAsync(req);
    var texto = await respuesta.Content.ReadAsStringAsync();
    if (esperado == 0) return ((int)respuesta.StatusCode).ToString();
    if ((int)respuesta.StatusCode != esperado)
        throw new Exception($"{actor} {ruta}: {respuesta.StatusCode} (esperado {esperado}) {texto}");
    return texto;
}

void Verificar(bool ok, string mensaje)
{
    if (!ok) throw new Exception(mensaje);
    Console.WriteLine("OK " + mensaje);
}

const string pedir = "POST solicitudes/solicitar?idViaje=1";
const string todas = "GET solicitudes/viaje/1";
const string confirmadas = todas + "?soloConfirmadas=true";
const string aprobar = "PUT solicitudes/aprobar/1?idPasajero=2&idSolicitud=";
const string cancelar = "PUT solicitudes/cancelar/1?idPasajero=2";
await Api(0, todas, 401);
await Api(4, todas, 401);
await Api(1, pedir, 400, punto);
await Api(2, pedir[..^1] + "2", 400, punto);
await Api(2, pedir, 400, new { latitud = 91, longitud = 0 });
await Api(2, pedir, 400, new { longitud = 0 });
await Api(3, "GET viajes/reservas/2", 403);
var dobles = await Task.WhenAll(Api(2, pedir, 0, punto), Api(2, pedir, 0, punto));
Verificar(dobles.Order().SequenceEqual(["200","409"]), "Solicitudes simultáneas sin duplicados");
Verificar(await Api(3, todas + "?idUsuario=1") == "[]", "Privacidad frente a identidad falsificada");
await Api(3, "GET solicitudes/1/punto", 404);
await Api(3, aprobar + 1, 403);
await Api(3, cancelar, 403);
await Api(3, "PUT solicitudes/1/alternativa", 403, otro);
await Api(1, "PUT solicitudes/1/alternativa", 200, otro);
await Api(1, aprobar + 1, 409);
await Api(3, "PUT solicitudes/aceptar-alternativa/1?idSolicitud=1", 404);
Verificar(await Api(1, confirmadas) == "[]" &&
    (await Api(2, "GET viajes/reservas/2?incluirPendientes=true")).Contains("ALTERNATIVA"),
    "Propuesta pendiente sin reserva");
await Api(2, "PUT solicitudes/aceptar-alternativa/1?idSolicitud=1");
Verificar((await Api(1, confirmadas)).Contains("09:30:00") &&
    !(await Api(0, "GET viajes")).Contains("latitud"), "Confirmación y listado público");
await Api(2, cancelar);
await Api(2, "GET solicitudes/1/punto", 404);
Verificar(await Api(1, confirmadas) == "[]", "Cancelación");
await Api(2, pedir, 200, punto);
await Api(1, "PUT solicitudes/2/alternativa", 200, otro);
await Api(2, cancelar + "&soloPendiente=true&idSolicitud=2");
await Api(2, pedir, 200, punto);
await Api(1, cancelar + "&soloPendiente=true&idSolicitud=3");
Verificar(await Api(1, todas) == "[]", "Rechazos de ambos usuarios");
await Api(2, pedir, 200, punto);
await Api(3, pedir, 200, otro);
var ultima = await Task.WhenAll(Api(1, aprobar + 4, 0),
    Api(1, "PUT solicitudes/aprobar/1?idPasajero=3&idSolicitud=5", 0));
Verificar(ultima.Order().SequenceEqual(["200","409"]) &&
    JsonDocument.Parse(await Api(1, confirmadas)).RootElement.GetArrayLength() == 1,
    "Solo una reserva para la última plaza");
await Api(1, cancelar);
await Api(1, "PUT solicitudes/cancelar/1?idPasajero=3");
await Api(1, "POST solicitudes/invitar?idViaje=1&idInvitado=2");
await Api(2, "PUT solicitudes/aceptar/1");
Verificar(await Api(1, confirmadas) == "[]" && await Api(2, "GET viajes/reservas/2") != "[]",
    "Invitación sin coordenadas");
await Api(2, cancelar);
if (args.Contains("--navegador"))
{
    Console.WriteLine(app.Urls.Single());
    await Task.WhenAny(Console.In.ReadLineAsync(), Task.Delay(TimeSpan.FromMinutes(3)));
}
await app.StopAsync();

sealed class Perfiles : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken token)
    {
        var id = req.Headers.Authorization?.Parameter switch {
            "prueba-1" => 1, "prueba-2" => 2, "prueba-3" => 3, _ => 0
        };
        return Task.FromResult(new HttpResponseMessage(id == 0 ? HttpStatusCode.Unauthorized : HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new { usuario = new { idUsuario = id } })
        });
    }
}
