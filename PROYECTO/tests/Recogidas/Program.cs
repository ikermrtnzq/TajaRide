using WebPush;
using TajaRide.Api.Notificaciones;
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
var db = @"Server=(localdb)\TajaRideMapaTests;Database=tempdb;Integrated Security=true;TrustServerCertificate=true";
if (args.Contains("--chat")) db = db.Replace("TajaRideMapaTests", "TajaRideChatTests");
builder.Services.AddDbContext<TajaRideContext>(o => o.UseSqlServer(db));
builder.Services.AddControllers().AddApplicationPart(typeof(SolicitudesController).Assembly);
builder.Services.AddHttpClient(TajamarHandler.Nombre, c => c.BaseAddress = new Uri("https://test.invalid/"))
    .ConfigurePrimaryHttpMessageHandler(() => new Perfiles());
builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, TajamarHandler>(TajamarHandler.Nombre, _ => { });
builder.Services.AddAuthorization();
builder.Services.AddAvisos();
var vapid = VapidHelper.GenerateVapidKeys();
builder.Configuration["Vapid:Subject"] = "https://test.invalid/";
builder.Configuration["Vapid:PublicKey"] = vapid.PublicKey;
builder.Configuration["Vapid:PrivateKey"] = vapid.PrivateKey;
builder.Services.AddHttpClient("Push").ConfigurePrimaryHttpMessageHandler(() => new TransportePrueba());

await using var app = builder.Build();
app.UseWebSockets();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<NotificationHub>("/hubs/notificaciones");
if (args.Contains("--navegador"))
{
    app.MapGet("/viajes", () => Results.File(Path.GetFullPath("../../tajaride.frontend/dist/tajaride-web/browser/index.html"), "text/html"));
    app.MapGet("/push-sw.js", () => Results.File(Path.GetFullPath("../../tajaride.frontend/public/push-sw.js"), "text/javascript"));
}

// Solo usa tempdb de una instancia de pruebas recién iniciada.
await using (var sql = new SqlConnection(db))
{
    await sql.OpenAsync();
    var principal = File.ReadAllText("../../../bbddScript/testcharlas3597 1.sql");
    foreach (var tabla in new[] { "USUARIOSTAJAMAR", "COCHEUSUARIO", "VIAJES", "SOLICITUDES", "PASAJEROS", "LISTA_ESPERA" })
    {
        var ddl = Regex.Match(principal, @"CREATE TABLE \[dbo\]\.\[" + tabla + @"\].*?(?=\r?\nGO)", RegexOptions.Singleline);
        if (!ddl.Success) throw new Exception($"No se encontró la tabla {tabla}");
        await new SqlCommand(ddl.Value, sql).ExecuteNonQueryAsync();
    }
    var migracion = File.ReadAllText("../../sql/003_puntos_recogida.sql").Trim()[..^2];
    var avisos = File.ReadAllText("../../sql/004_notificaciones.sql").Trim()[..^2];
    for (int i = 0; i < 2; i++) await new SqlCommand(avisos, sql).ExecuteNonQueryAsync();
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
await Api(0, "GET notificaciones", 401);
await Api(0, "POST ../hubs/notificaciones/negotiate?negotiateVersion=1", 401);
Verificar(JsonDocument.Parse(await Api(1, "GET notificaciones")).RootElement.GetProperty("pendientes").GetInt32() == 1,
    "Un único aviso al conductor");
await Api(3, "DELETE notificaciones/1", 204);
Verificar(!(await Api(3, "GET notificaciones?idUsuario=1")).Contains("SOLICITUD") &&
    (await Api(1, "GET notificaciones")).Contains("SOLICITUD"), "Bandejas privadas");
await Api(1, "PUT notificaciones/leidas/1", 204);
await Api(1, "POST notificaciones/push", 400, new { endpoint = "http://localhost", auth = "a", p256dh = "b" });
var dispositivo = new { endpoint = "https://web.push.apple.com/prueba-local",
    auth = Microsoft.AspNetCore.WebUtilities.WebEncoders.Base64UrlEncode(System.Security.Cryptography.RandomNumberGenerator.GetBytes(16)),
    p256dh = VapidHelper.GenerateVapidKeys().PublicKey };
var claves = VapidHelper.GenerateVapidKeys();
var transporte = new TransportePrueba();
using (var http = new HttpClient(transporte))
using (var push = new WebPushClient(http))
{
    await push.SendNotificationAsync(new PushSubscription(dispositivo.endpoint, dispositivo.p256dh, dispositivo.auth),
        "Aviso de prueba", new VapidDetails("https://test.invalid/", claves.PublicKey, claves.PrivateKey));
    Verificar(transporte.Firmado, "Petición Web Push cifrada y firmada sin salida a Internet");
}
await Api(2, "POST notificaciones/push", 204, dispositivo);
await Api(3, "POST notificaciones/push", 409, dispositivo);
await Api(2, "POST notificaciones/push", 204, dispositivo);
await Api(2, "POST notificaciones/push/baja", 204, dispositivo);
Verificar(!(await Api(2, "GET notificaciones")).Contains("endpoint"), "Alta, renovación y baja Push sin exponer claves");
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
await Api(3, "POST solicitudes/viaje/1/espera", 204);
await Api(3, "POST solicitudes/viaje/1/mensaje/1", 403, "Prueba");
await Api(2, "POST solicitudes/viaje/1/mensaje/1", 204, "Prueba");
Verificar((await Api(1, "GET notificaciones")).Contains("MENSAJE"), "Mensaje entre participantes");
Verificar((await Api(1, confirmadas)).Contains("09:30:00") &&
    !(await Api(0, "GET viajes")).Contains("latitud"), "Confirmación y listado público");
await Api(2, cancelar);
await Api(2, "GET solicitudes/1/punto", 404);
Verificar((await Api(3, "GET notificaciones")).Contains("PLAZA"), "Aviso a lista de espera");
Verificar((await Api(3, todas)).Contains("\"tipoSolicitud\":\"SOLICITUD\""), "Sin 005 se pide aprobación al conductor");
await Api(3, "PUT solicitudes/aceptar/1", 404);
await Api(1, "PUT solicitudes/aprobar/1?idPasajero=3&idSolicitud=2", 409);
await Api(2, "PUT solicitudes/viaje/1/recogida/2", 404, punto);
await Api(3, "PUT solicitudes/viaje/1/recogida/2", 204, punto);
await Api(3, "PUT solicitudes/viaje/1/recogida/2", 409, punto);
await Api(1, "PUT solicitudes/aprobar/1?idPasajero=3&idSolicitud=2");
await Api(3, "PUT solicitudes/cancelar/1?idPasajero=3");
Verificar(await Api(1, confirmadas) == "[]", "Cancelación");
await Api(2, pedir, 200, punto);
await Api(1, "PUT solicitudes/3/alternativa", 200, otro);
await Api(2, cancelar + "&soloPendiente=true&idSolicitud=3");
await Api(2, pedir, 200, punto);
await Api(1, cancelar + "&soloPendiente=true&idSolicitud=4");
Verificar(await Api(1, todas) == "[]", "Rechazos de ambos usuarios");
await Api(2, pedir, 200, punto);
await Api(3, pedir, 200, otro);
var ultima = await Task.WhenAll(Api(1, aprobar + 5, 0),
    Api(1, "PUT solicitudes/aprobar/1?idPasajero=3&idSolicitud=6", 0));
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
await using (var sql = new SqlConnection(db))
{
    await sql.OpenAsync();
    var ddl = File.ReadAllText("../../sql/005_ofertas_espera.sql").Trim()[..^2];
    for (var i = 0; i < 2; i++) await new SqlCommand(ddl, sql).ExecuteNonQueryAsync();
    await new SqlCommand("""
        INSERT dbo.USUARIOSTAJAMAR (IDUSUARIO,NOMBRE) VALUES (207,'Iker'),(218,'Zaryab'),(209,'Alejandro');
        INSERT dbo.COCHEUSUARIO VALUES (207,'2'),(207,'4');
        INSERT dbo.VIAJES (idCoche,inicio,destino,fechaViaje,horaSalida,tipoViaje)
        VALUES (2,'Madrid','Tajamar',GETDATE()+3,'09:00','IDA'),(3,'Madrid','Tajamar',GETDATE()+4,'09:00','IDA');
        """, sql).ExecuteNonQueryAsync();
    if (args.Contains("--chat"))
    {
        var chatSql = File.ReadAllText("../../sql/006_chat.sql").Trim()[..^2];
        for (int i = 0; i < 2; i++) await new SqlCommand(chatSql, sql).ExecuteNonQueryAsync();
        await Api(0, "GET chat", 401);
        var pareja = new { idViaje = 4, idPasajero = 218, idConductor = 207 };
        var texto = new { contenido = "Hola Iker", idEmisor = 209 };
        await Api(218, "POST chat/abrir", 403, pareja);
        await Api(218, "POST solicitudes/solicitar?idViaje=4", 200, punto);
        Verificar((await Api(207, "GET chat")).Contains("Zaryab"), "Chat habilitado al solicitar");
        var id = int.Parse(await Api(218, "POST chat/abrir", 200, pareja));
        Verificar(await Api(207, "POST chat/abrir", 200, pareja) == id.ToString(), "Hilo único");
        var ruta = $"chat/{id}/mensajes";
        await Api(209, "GET " + ruta, 403);
        await Api(209, "POST " + ruta, 403, texto);
        await Api(209, $"GET chat/{id}/participantes", 403);
        await Api(218, "POST " + ruta, 400, new { contenido = " " });
        using var iker = new ClienteChat();
        using var zaryab = new ClienteChat();
        using var alejandro = new ClienteChat();
        await iker.Abrir(cliente.BaseAddress!, 207, id);
        await zaryab.Abrir(cliente.BaseAddress!, 218, id);
        await alejandro.Abrir(cliente.BaseAddress!, 209, id, true);
        var enviado = JsonDocument.Parse(await Api(218, "POST " + ruta, 200, texto)).RootElement;
        await iker.Evento("NuevoMensaje", "Hola Iker");
        Verificar(enviado.GetProperty("idEmisor").GetInt32() == 218 && await Api(207, "GET chat/pendientes") == "1", "Identidad y contador");
        await Api(207, $"PUT chat/{id}/leidos/" + enviado.GetProperty("idMensaje"), 204);
        await zaryab.Evento("MensajeLeido", "207");
        await Api(207, "POST " + ruta, 200, new { contenido = "Hola Zaryab" });
        await zaryab.Evento("NuevoMensaje", "Hola Zaryab");
        Verificar(await Api(207, "GET chat/pendientes") == "0", "SignalR bidireccional, lectura y privacidad");
        await Api(207, "PUT solicitudes/cancelar/4?idPasajero=218");
        await Api(218, "POST " + ruta, 409, texto);
        await Api(218, "POST solicitudes/solicitar?idViaje=4", 200, punto);
        var solicitudChat = JsonDocument.Parse(await Api(207, "GET solicitudes/viaje/4")).RootElement[0].GetProperty("idSolicitud");
        await Api(207, "PUT solicitudes/aprobar/4?idPasajero=218&idSolicitud=" + solicitudChat);
        await Api(207, "POST " + ruta, 200, texto);
        await Api(218, "PUT solicitudes/cancelar/4?idPasajero=218");
        await Api(207, "POST " + ruta, 409, texto);
        Verificar((await Api(218, "GET " + ruta)).Contains("Hola Zaryab"), "Historial tras rechazo, confirmación y cancelación");
    }
    await Api(207, "POST solicitudes/invitar?idViaje=3&idInvitado=1");
    await Api(1, "PUT solicitudes/aceptar/3");
    await Api(0, "GET ListaEspera/viaje/3", 401);
    await Api(209, "POST ListaEspera/alta?idViaje=3&idUsuario=218", 403);
    await Api(218, "POST ListaEspera/alta?idViaje=3&idUsuario=218");
    Verificar(await Api(209, "GET ListaEspera/viaje/3") == "[]" &&
        (await Api(207, "GET ListaEspera/viaje/3")).Contains("\"idUsuario\":218"), "Privacidad de lista de espera");
    await Api(209, "DELETE ListaEspera/viaje/3/usuario/218?idConductor=207", 403);
    await Api(207, "DELETE ListaEspera/viaje/3/usuario/218?idConductor=207");
    await Api(218, "POST solicitudes/viaje/3/espera", 204);
    await Api(209, "POST solicitudes/viaje/3/espera", 204);
    await Api(1, "PUT solicitudes/cancelar/3?idPasajero=1");
    await Api(209, "POST solicitudes/solicitar?idViaje=3", 409, punto);
    Verificar(JsonDocument.Parse(await Api(0, "GET viajes/3")).RootElement.GetProperty("plazasDisponibles").GetInt32() == 0 &&
        JsonDocument.Parse(await Api(218, "GET solicitudes/viaje/3")).RootElement[0].GetProperty("venceUtc").GetDateTime() > DateTime.UtcNow,
        "Cupo público descontado y plazo recuperado");
    await Api(209, "PUT solicitudes/aceptar/3", 404);
    Verificar((await Api(218, "GET notificaciones")).Contains("PLAZA") &&
        !(await Api(209, "GET notificaciones")).Contains("PLAZA"), "Primer turno exclusivo para 218");
    await new SqlCommand("UPDATE dbo.OFERTASESPERA SET VenceUtc=DATEADD(second,-1,SYSUTCDATETIME()) WHERE IdViaje=3", sql).ExecuteNonQueryAsync();
    await using var scope = app.Services.CreateAsyncScope();
    var turnos = scope.ServiceProvider.GetRequiredService<TurnosEspera>();
    await turnos.Revisar();
    await turnos.Revisar();
    Verificar(JsonDocument.Parse(await Api(209, "GET notificaciones")).RootElement.GetProperty("pendientes").GetInt32() == 1,
        "Una sola oferta al siguiente tras caducidad forzada");
    async Task Recogida(int usuario)
    {
        var s = JsonDocument.Parse(await Api(usuario, "GET solicitudes/viaje/3")).RootElement[0];
        Verificar(s.GetProperty("faltaRecogida").GetBoolean(), "Recogida requerida en turno");
        await Api(usuario, "PUT solicitudes/aceptar/3", 409);
        await Api(usuario, "PUT solicitudes/viaje/3/recogida/" + s.GetProperty("idSolicitud").GetInt32(), 204, punto);
    }
    await Recogida(209);
    await Api(209, "PUT solicitudes/aceptar/3");
    await Api(218, "POST solicitudes/viaje/3/espera", 204);
    await Api(1, "POST solicitudes/viaje/3/espera", 204);
    await Api(209, "PUT solicitudes/cancelar/3?idPasajero=209");
    await Api(218, "PUT solicitudes/cancelar/3?idPasajero=218");
    await Recogida(1);
    await Api(1, "PUT solicitudes/aceptar/3");
    await Api(1, "PUT solicitudes/cancelar/3?idPasajero=1");
    Verificar(true, "Rechazo del turno y aceptación del siguiente");
    await Api(207, "POST notificaciones/push", 204, dispositivo with { endpoint = "https://web.push.apple.com/caducado" });
    await Api(218, "POST solicitudes/solicitar?idViaje=3", 200, punto);
    var cuenta = new SqlCommand("SELECT COUNT(*) FROM dbo.SUSCRIPCIONESPUSH WHERE IdUsuario=207", sql);
    for (int i=0; i<40 && (int)(await cuenta.ExecuteScalarAsync())! > 0; i++) await Task.Delay(100);
    Verificar((int)(await cuenta.ExecuteScalarAsync())! == 0, "Eliminación tras HTTP 410");
    await Api(218, "PUT solicitudes/cancelar/3?idPasajero=218");
    await Api(207, "POST solicitudes/invitar?idViaje=3&idInvitado=1");
    await new SqlCommand("ALTER TABLE dbo.NOTIFICACIONES WITH NOCHECK ADD CONSTRAINT CK_PruebaAvisos CHECK (IdUsuario<>207)", sql).ExecuteNonQueryAsync();
    await Api(1, "PUT solicitudes/aceptar/3");
    await Api(1, "PUT solicitudes/cancelar/3?idPasajero=1");
    await new SqlCommand("ALTER TABLE dbo.NOTIFICACIONES DROP CONSTRAINT CK_PruebaAvisos", sql).ExecuteNonQueryAsync();
    Verificar(await Api(1, "GET viajes/reservas/1") == "[]", "Fallo SQL de avisos aislado de aceptación y cancelación");
}
if (args.Contains("--navegador"))
{
    if (args.Contains("--chat")) await Api(218, "POST solicitudes/solicitar?idViaje=4", 200, punto);
    foreach (var actor in new[] {207,218,209})
    {
        await Api(actor, "PUT notificaciones/leidas", 204);
        await Api(actor, "POST notificaciones/push", 204, dispositivo with { endpoint = $"https://web.push.apple.com/{actor}" });
    }
    foreach (var actor in new[] { 1, 2, 3 }) await Api(actor, "PUT notificaciones/leidas", 204);
    Console.WriteLine(app.Urls.Single());
    await Task.WhenAny(Console.In.ReadLineAsync(), Task.Delay(TimeSpan.FromMinutes(3)));
}
await app.StopAsync();

sealed class TransportePrueba : HttpMessageHandler
{
    public bool Firmado { get; private set; }
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken token)
    {
        var cuerpo = await req.Content!.ReadAsByteArrayAsync(token);
        Firmado = req.Headers.Contains("Authorization") && cuerpo.Length > 16 &&
            !System.Text.Encoding.UTF8.GetString(cuerpo).Contains("Aviso de prueba");
        if (!Firmado) throw new Exception("Push sin firma");
        Console.WriteLine("Push firmado " + req.RequestUri!.AbsolutePath);
        return new HttpResponseMessage(req.RequestUri.AbsolutePath == "/caducado" ? HttpStatusCode.Gone : HttpStatusCode.Created);
    }
}

sealed class Perfiles : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken token)
    {
        var id = req.Headers.Authorization?.Parameter switch {
            "prueba-207" => 207, "prueba-218" => 218, "prueba-209" => 209,
            "prueba-1" => 1, "prueba-2" => 2, "prueba-3" => 3, _ => 0
        };
        return Task.FromResult(new HttpResponseMessage(id == 0 ? HttpStatusCode.Unauthorized : HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new { usuario = new { idUsuario = id } })
        });
    }
}
