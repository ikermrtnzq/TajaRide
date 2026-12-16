using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

internal sealed class ClienteChat : IDisposable
{
    private readonly ClientWebSocket socket = new();
    private readonly Queue<string> eventos = new();

    public async Task Abrir(Uri api, int actor, int id, bool denegado = false)
    {
        socket.Options.SetRequestHeader("Authorization", $"Bearer prueba-{actor}");
        await socket.ConnectAsync(new UriBuilder(api) { Scheme = "ws", Path = "/hubs/notificaciones" }.Uri, default);
        await Mandar(new { protocol = "json", version = 1 });
        await Recibir();
        await Mandar(new { type = 1, invocationId = "1", target = "EntrarChat", arguments = new[] { id } });
        var respuesta = await Recibir();
        if (!respuesta.Contains("invocationId") || respuesta.Contains("error") != denegado)
            throw new Exception(respuesta);
    }

    private Task Mandar(object objeto) => socket.SendAsync(new ArraySegment<byte>(
        Encoding.UTF8.GetBytes(JsonSerializer.Serialize(objeto) + (char)30)), WebSocketMessageType.Text, true, default);

    private async Task<string> Recibir()
    {
        using var espera = new CancellationTokenSource(5000);
        while (eventos.Count == 0)
        {
            var bytes = new byte[16384];
            var r = await socket.ReceiveAsync(new ArraySegment<byte>(bytes), espera.Token);
            if (r.MessageType == WebSocketMessageType.Close) throw new Exception("Socket cerrado");
            foreach (var e in Encoding.UTF8.GetString(bytes, 0, r.Count).Split((char)30, StringSplitOptions.RemoveEmptyEntries))
                eventos.Enqueue(e);
        }
        return eventos.Dequeue();
    }

    public async Task Evento(string nombre, string texto)
    {
        for (int i = 0; i < 20; i++)
        {
            var e = await Recibir();
            if (e.Contains(nombre) && e.Contains(texto)) return;
        }
        throw new Exception(nombre);
    }

    public void Dispose() => socket.Dispose();
}
