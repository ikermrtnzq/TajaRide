using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;
using TajaRide.Api.Models;

namespace TajaRide.Api.Notificaciones;

public sealed class TurnosEspera(TajaRideContext db, IConfiguration config, Avisos avisos)
{
    private bool? instalada;
    public async Task<bool> Disponible() => instalada ??= await db.Database.SqlQueryRaw<int>(
        "SELECT CASE WHEN OBJECT_ID('dbo.OFERTASESPERA','U') IS NULL THEN 0 ELSE 1 END AS [Value]")
        .SingleAsync() == 1;

    private record Cupo(int IdViaje, int Cantidad);
    private record Plazo(int IdSolicitud, DateTime VenceUtc);

    public async Task<Dictionary<int, int>> Cupos()
    {
        if (!await Disponible()) return [];
        return await db.Database.SqlQueryRaw<Cupo>(
            "SELECT IdViaje, COUNT(*) AS Cantidad FROM dbo.OFERTASESPERA WHERE Activa=1 GROUP BY IdViaje")
            .ToDictionaryAsync(c => c.IdViaje, c => c.Cantidad);
    }

    public async Task<Dictionary<int, DateTime?>> Plazos(int viaje)
    {
        if (!await Disponible()) return [];
        return await db.Database.SqlQuery<Plazo>(
            $"SELECT IdSolicitud,VenceUtc FROM dbo.OFERTASESPERA WHERE IdViaje={viaje} AND Activa=1")
            .ToDictionaryAsync(p => p.IdSolicitud, p => (DateTime?)DateTime.SpecifyKind(p.VenceUtc, DateTimeKind.Utc));
    }

    public async Task<int> Reservadas(int viaje, int excepto = 0) => !await Disponible() ? 0 :
        await db.Database.SqlQuery<int>($"""
            SELECT COUNT(*) AS [Value] FROM dbo.OFERTASESPERA
            WHERE IdViaje={viaje} AND Activa=1 AND IdSolicitud<>{excepto}
            """).SingleAsync();

    public async Task<bool> Vencida(int solicitud) => await Disponible() &&
        await db.Database.SqlQuery<int>($"""
            SELECT COUNT(*) AS [Value] FROM dbo.OFERTASESPERA
            WHERE IdSolicitud={solicitud} AND Activa=1 AND VenceUtc<=SYSUTCDATETIME()
            """).SingleAsync() > 0;

    public async Task<bool> Cerrar(int viaje, int usuario, bool rechazo)
    {
        if (!await Disponible()) return false;
        var filas = await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE dbo.OFERTASESPERA SET Activa=0 WHERE IdViaje={viaje} AND Activa=1
            AND (IdUsuario={usuario} OR {usuario}=0)
            """);
        if (rechazo && filas > 0)
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE dbo.LISTA_ESPERA SET estado='CANCELADA'
                WHERE idViaje={viaje} AND idUsuario={usuario} AND estado='EN_ESPERA'
                """);
        return filas > 0;
    }

    // El llamador mantiene UPDLOCK sobre VIAJES hasta confirmar la invitación.
    public async Task<int> Ofrecer(int viaje, int conductor, int excluido)
    {
        var id = await db.Database.SqlQuery<int>($"""
            SELECT TOP(1) e.idUsuario AS [Value] FROM dbo.LISTA_ESPERA e
            WHERE e.idViaje={viaje} AND e.estado='EN_ESPERA'
            AND e.idUsuario NOT IN ({excluido},{conductor})
            AND NOT EXISTS (SELECT 1 FROM dbo.PASAJEROS p WHERE p.idViaje=e.idViaje AND p.idUsuario=e.idUsuario)
            AND NOT EXISTS (SELECT 1 FROM dbo.SOLICITUDES s WHERE s.idViaje=e.idViaje AND s.idUsuario=e.idUsuario AND s.estadoSolicitud<>'CANCELADA')
            ORDER BY e.fechaAlta,e.idListaEspera
            """).SingleOrDefaultAsync();
        if (id == 0 || !await Disponible()) return id;
        var minutos = Math.Clamp(config.GetValue("Espera:Minutos", 15), 1, 1440);
        var solicitud = new SolicitudTajamar { IdUsuario = id, IdViaje = viaje,
            TipoSolicitud = "INVITACION", EstadoSolicitud = "PENDIENTE",
            MensajeSolicitud = $"Turno de espera válido durante {minutos} minutos desde el aviso." };
        db.Solicitudes.Add(solicitud);
        await db.SaveChangesAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT dbo.OFERTASESPERA (IdSolicitud,IdViaje,IdUsuario,VenceUtc)
            VALUES ({solicitud.IdSolicitud},{viaje},{id},DATEADD(minute,{minutos},SYSUTCDATETIME()))
            """);
        return id;
    }

    public async Task Revisar()
    {
        if (!await Disponible()) return;
        var vencidas = await db.Database.SqlQueryRaw<int>(
            "SELECT IdSolicitud AS [Value] FROM dbo.OFERTASESPERA WHERE Activa=1 AND VenceUtc<=SYSUTCDATETIME()").ToListAsync();
        foreach (var id in vencidas)
        {
            var viaje = await db.Solicitudes.Where(s => s.IdSolicitud == id).Select(s => s.IdViaje).SingleAsync();
            await using var tx = await db.Database.BeginTransactionAsync();
            var v = await db.Viajes.FromSqlInterpolated(
                $"SELECT * FROM dbo.VIAJES WITH (UPDLOCK,HOLDLOCK) WHERE idViaje={viaje}").AsNoTracking().SingleAsync();
            if (!await Vencida(id)) continue;
            var s = await db.Solicitudes.AsNoTracking().SingleAsync(x => x.IdSolicitud == id);
            await Cerrar(viaje, s.IdUsuario, true);
            var cambiado = await db.Solicitudes.Where(x => x.IdSolicitud == id && x.EstadoSolicitud == "PENDIENTE")
                .ExecuteUpdateAsync(set => set.SetProperty(x => x.EstadoSolicitud, "CANCELADA"));
            int siguiente = 0;
            if (cambiado == 1 && v.TipoViaje != "CANCELADO" && v.FechaViaje?.Date + v.HoraSalida > DateTime.Now)
            {
                var conductor = await db.Coches.Where(c => c.IdCoche == v.IdCoche).Select(c => c.IdUsuario).SingleAsync();
                siguiente = await Ofrecer(viaje, conductor, s.IdUsuario);
            }
            await tx.CommitAsync();
            if (siguiente > 0) await avisos.Crear(siguiente, viaje, "PLAZA", "Hay una plaza disponible");
        }
    }
}

public sealed class CaducidadOfertas(IServiceScopeFactory scopes, ILogger<CaducidadOfertas> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken token)
    {
        using var reloj = new PeriodicTimer(TimeSpan.FromSeconds(15));
        while (await reloj.WaitForNextTickAsync(token))
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<TurnosEspera>().Revisar();
            }
            catch (Exception ex) { log.LogWarning("No se pudieron revisar los turnos: {Error}", ex.GetType().Name); }
        }
    }
}
