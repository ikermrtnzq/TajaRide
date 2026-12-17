using TajaRide.Api.Notificaciones;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using TajaRide.Api.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;
using TajaRide.Api.Models;

namespace TajaRide.Api.Controllers
{
    [Authorize]
    [ResponseCache(NoStore = true)]
    [ApiController]
    [Route("api/[controller]")]
    public class SolicitudesController(TajaRideContext context, Avisos avisos, TurnosEspera turnos) : ControllerBase
    {
        private readonly TajaRideContext _context = context;

        private int Actor => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet("{idSolicitud:int}/punto")]
        public async Task<IActionResult> GetPunto(int idSolicitud)
        {
            var actor = Actor;
            var punto = await (
                from s in _context.Solicitudes
                join v in _context.Viajes on s.IdViaje equals v.IdViaje
                join c in _context.Coches on v.IdCoche equals c.IdCoche
                where s.IdSolicitud == idSolicitud && s.EstadoSolicitud != "CANCELADA"
                    && (s.IdUsuario == actor || c.IdUsuario == actor)
                select s.Punto
            ).SingleOrDefaultAsync();

            return punto == null ? NotFound() : Ok(punto);
        }

        [HttpGet("viaje/{idViaje}")]
        public async Task<IActionResult> GetSolicitudes(
            int idViaje, bool soloConfirmadas = false)
        {
            var viaje = await _context.Viajes.FindAsync(idViaje);

            if (viaje == null)
                return NotFound("El viaje no existe");

            var coche = await _context.Coches.FindAsync(viaje.IdCoche);

            if (coche == null)
                return NotFound("El coche no existe");

            var consulta = _context.Solicitudes
                .Where(s => s.IdViaje == idViaje && s.EstadoSolicitud != "CANCELADA");

            if (soloConfirmadas)
                consulta = consulta.Where(s => s.EstadoSolicitud == "ACEPTADA" && s.Punto != null);

            var idUsuario = Actor;

            if (coche.IdUsuario != idUsuario)
            {
                consulta = consulta.Where(
                    s => s.IdUsuario == idUsuario);
            }

            var solicitudes = await (
                from s in consulta
                join u in _context.Personas
                    on s.IdUsuario equals u.IdUsuario
                orderby s.Punto == null || s.Punto.HoraRecogida == null, s.Punto!.HoraRecogida, s.IdSolicitud
                select new
                {
                    s.IdSolicitud,
                    s.IdUsuario,
                    s.IdViaje,
                    Nombre = (u.Nombre ?? "") + " "
                        + (u.Apellidos ?? ""),
                    u.Imagen,
                    s.EstadoSolicitud,
                    s.TipoSolicitud,
                    DesdeEspera = s.TipoSolicitud == "SOLICITUD" && _context.ListasEspera.Any(l =>
                        l.IdViaje == s.IdViaje && l.IdUsuario == s.IdUsuario && l.Estado == "ASIGNADA"),
                    s.Punto,
                    s.MensajeSolicitud
                }
            ).ToListAsync();

            var plazos = await turnos.Plazos(idViaje);
            return Ok(solicitudes.Select(s => new {
                s.IdSolicitud, s.IdUsuario, s.IdViaje, s.Nombre, s.Imagen, s.EstadoSolicitud,
                s.TipoSolicitud, s.Punto, s.MensajeSolicitud,
                FaltaRecogida = s.Punto == null && (s.DesdeEspera || plazos.ContainsKey(s.IdSolicitud)),
                VenceUtc = plazos.GetValueOrDefault(s.IdSolicitud)
            }));
        }

        [HttpPost("solicitar")]
        public async Task<IActionResult> SolicitarPlaza(
            int idViaje,
            [FromBody] SolicitarPlazaDto datos)
        {
            return await CrearSolicitud(idViaje, Actor, Actor, false, datos);
        }

        [HttpPost("invitar")]
        public async Task<IActionResult> InvitarUsuario(
            int idViaje,
            int idInvitado)
        {
            return await CrearSolicitud(
                idViaje,
                Actor,
                idInvitado,
                true,
                null);
        }

        private async Task<IActionResult> CrearSolicitud(
            int idViaje,
            int idActor,
            int idPasajero,
            bool invitacion,
            SolicitarPlazaDto? datos)
        {
            using var transaccion =
                await _context.Database.BeginTransactionAsync();

            var viaje = await BloquearViaje(idViaje);

            if (viaje == null)
                return NotFound("El viaje no existe");

            if (ViajePasado(viaje))
                return BadRequest("El viaje ya ha salido");

            var coche = await _context.Coches
                .FindAsync(viaje.IdCoche);

            if (coche == null)
                return NotFound("El coche no existe");

            if (invitacion && coche.IdUsuario != idActor)
            {
                return StatusCode(403,
                    "Solo el conductor puede invitar");
            }

            if (coche.IdUsuario == idPasajero)
            {
                return BadRequest(
                    "El conductor no puede reservar su propio viaje");
            }

            bool existeUsuario = await _context.Usuarios
                .AnyAsync(u => u.IdUsuario == idPasajero);

            if (!existeUsuario)
                return BadRequest("El usuario no existe");

            if (await PlazasLibres(viaje) == 0)
            {
                return Conflict(
                    "No quedan plazas disponibles");
            }

            bool esPasajero = await _context.Pasajeros
                .AnyAsync(p =>
                    p.IdViaje == idViaje &&
                    p.IdUsuario == idPasajero);

            if (esPasajero)
            {
                return Conflict(
                    "El usuario ya tiene una reserva");
            }

            bool existeSolicitud = await _context.Solicitudes
                .AnyAsync(s =>
                    s.IdViaje == idViaje &&
                    s.IdUsuario == idPasajero &&
                    s.EstadoSolicitud != "CANCELADA");

            if (existeSolicitud)
            {
                return Conflict(
                    "Ya existe una solicitud o invitación activa");
            }

            SolicitudTajamar solicitud = new SolicitudTajamar
            {
                IdUsuario = idPasajero,
                IdViaje = idViaje,
                EstadoSolicitud = "PENDIENTE",
                TipoSolicitud = invitacion
                    ? "INVITACION"
                    : "SOLICITUD",
                MensajeSolicitud = datos?.Mensaje?.Trim()
            };

            if (datos != null)
            {
                solicitud.Punto = new PuntoRecogida();
                datos.Aplicar(solicitud.Punto, "PASAJERO");
            }

            _context.Solicitudes.Add(solicitud);

            await _context.SaveChangesAsync();

            await transaccion.CommitAsync();
            await avisos.Crear(invitacion ? idPasajero : coche.IdUsuario, idViaje,
                invitacion ? "INVITACION" : "SOLICITUD", invitacion ? "Te han invitado a un viaje" : "Nueva solicitud de plaza");

            return Ok(solicitud);
        }

        private async Task<bool> DesdeEspera(SolicitudTajamar s) =>
            s.TipoSolicitud == "INVITACION"
                ? (await turnos.Plazos(s.IdViaje)).ContainsKey(s.IdSolicitud)
                : await _context.ListasEspera.AnyAsync(l => l.IdViaje == s.IdViaje &&
                    l.IdUsuario == s.IdUsuario && l.Estado == "ASIGNADA");

        [HttpPut("viaje/{idViaje:int}/recogida/{idSolicitud:int}")]
        public async Task<IActionResult> IndicarRecogida(int idViaje, int idSolicitud, SolicitarPlazaDto datos)
        {
            await using var tx = await _context.Database.BeginTransactionAsync();
            var viaje = await BloquearViaje(idViaje);
            if (viaje == null) return NotFound();
            var actor = Actor;
            var s = await _context.Solicitudes.Include(x => x.Punto).SingleOrDefaultAsync(x =>
                x.IdSolicitud == idSolicitud && x.IdViaje == idViaje && x.IdUsuario == actor);
            if (s == null) return NotFound();
            if (ViajePasado(viaje) || s.EstadoSolicitud != "PENDIENTE" || s.Punto != null ||
                !await DesdeEspera(s) || await turnos.Vencida(idSolicitud))
                return Conflict("La solicitud ya no admite un punto de recogida.");
            var conductor = await _context.Coches.Where(c => c.IdCoche == viaje.IdCoche)
                .Select(c => c.IdUsuario).SingleAsync();
            s.Punto = new PuntoRecogida();
            datos.Aplicar(s.Punto, "PASAJERO");
            s.MensajeSolicitud = datos.Mensaje?.Trim();
            await _context.SaveChangesAsync();
            await tx.CommitAsync();
            if (s.TipoSolicitud == "SOLICITUD")
                await avisos.Crear(conductor, idViaje, "SOLICITUD", "Solicitud de la lista de espera con recogida");
            return NoContent();
        }

        [HttpPut("{idSolicitud:int}/alternativa")]
        public async Task<IActionResult> Proponer(int idSolicitud, PuntoRecogidaDto datos)
        {
            using var transaccion = await _context.Database.BeginTransactionAsync();
            var idViaje = await _context.Solicitudes.Where(s => s.IdSolicitud == idSolicitud)
                .Select(s => s.IdViaje).SingleOrDefaultAsync();
            var viaje = await BloquearViaje(idViaje);
            if (viaje == null) return NotFound();
            var coche = await _context.Coches.FindAsync(viaje.IdCoche);
            if (coche?.IdUsuario != Actor) return Forbid();
            if (ViajePasado(viaje)) return BadRequest("El viaje ya ha salido");
            if (await PlazasLibres(viaje) == 0) return Conflict("El viaje está completo");

            var solicitud = await _context.Solicitudes.Include(s => s.Punto)
                .SingleAsync(s => s.IdSolicitud == idSolicitud);
            if (solicitud.EstadoSolicitud != "PENDIENTE" ||
                solicitud.TipoSolicitud != "SOLICITUD" || solicitud.Punto?.PropuestoPor == "CONDUCTOR")
                return Conflict("La solicitud ya no admite otra propuesta");

            if (solicitud.Punto == null && await DesdeEspera(solicitud))
                return Conflict("El pasajero debe indicar primero su punto de recogida.");
            solicitud.Punto ??= new PuntoRecogida();
            datos.Aplicar(solicitud.Punto, "CONDUCTOR");
            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();
            await avisos.Crear(solicitud.IdUsuario, idViaje, "PUNTO", "Nueva propuesta de recogida");
            return Ok(solicitud.Punto);
        }

        [HttpPut("aprobar/{idViaje}")]
        public async Task<IActionResult> AprobarSolicitud(
            int idViaje,
            int idPasajero, int idSolicitud)
        {
            return await ConfirmarReserva(idViaje, Actor, idPasajero, "SOLICITUD", idSolicitud);
        }

        [HttpPut("aceptar/{idViaje}")]
        public async Task<IActionResult> AceptarInvitacion(int idViaje, int? idSolicitud = null)
        {
            return await ConfirmarReserva(idViaje, Actor, Actor, "INVITACION", idSolicitud);
        }

        [HttpPut("aceptar-alternativa/{idViaje}")]
        public async Task<IActionResult> AceptarAlternativa(int idViaje, int idSolicitud)
        {
            return await ConfirmarReserva(idViaje, Actor, Actor, "SOLICITUD", idSolicitud, true);
        }

        private async Task<IActionResult> ConfirmarReserva(
            int idViaje,
            int idActor,
            int idPasajero,
            string tipoSolicitud, int? idSolicitud = null, bool alternativa = false)
        {
            using var transaccion =
                await _context.Database.BeginTransactionAsync();

            var viaje = await BloquearViaje(idViaje);

            if (viaje == null)
                return NotFound("El viaje no existe");

            if (ViajePasado(viaje))
                return BadRequest("El viaje ya ha salido");

            var coche = await _context.Coches
                .FindAsync(viaje.IdCoche);

            if (coche == null)
                return NotFound("El coche no existe");

            if (!alternativa && tipoSolicitud == "SOLICITUD" &&
                coche.IdUsuario != idActor)
            {
                return StatusCode(403,
                    "Solo el conductor puede aceptar solicitudes");
            }

            if (tipoSolicitud == "INVITACION" &&
                idActor != idPasajero)
            {
                return StatusCode(403,
                    "No puedes aceptar esta invitación");
            }

            if (coche.IdUsuario == idPasajero)
            {
                return BadRequest(
                    "El conductor no puede reservar su propio viaje");
            }

            var solicitud = await _context.Solicitudes.Include(s => s.Punto)
                .FirstOrDefaultAsync(s =>
                    (!idSolicitud.HasValue || s.IdSolicitud == idSolicitud) &&
                    s.IdViaje == idViaje &&
                    s.IdUsuario == idPasajero &&
                    s.TipoSolicitud == tipoSolicitud &&
                    s.EstadoSolicitud == "PENDIENTE");

            if (solicitud == null)
            {
                return NotFound(
                    "No existe una solicitud o invitación pendiente");
            }

            if (solicitud.Punto == null && await DesdeEspera(solicitud))
                return Conflict("El pasajero debe indicar primero su punto de recogida.");
            if ((solicitud.Punto?.PropuestoPor == "CONDUCTOR") != alternativa)
                return Conflict("La propuesta no corresponde a esta acción");

            bool existeReserva = await _context.Pasajeros
                .AnyAsync(p =>
                    p.IdViaje == idViaje &&
                    p.IdUsuario == idPasajero);

            if (existeReserva)
            {
                return Conflict(
                    "El usuario ya tiene una reserva");
            }

            if (await turnos.Vencida(solicitud.IdSolicitud))
                return Conflict("El turno de espera ha caducado");
            if (await PlazasLibres(viaje, solicitud.IdSolicitud) == 0)
            {
                return Conflict(
                    "El viaje está completo o las plazas tienen turno reservado");
            }

            PasajeroTajamar pasajero = new PasajeroTajamar
            {
                IdUsuario = idPasajero,
                IdViaje = idViaje
            };

            _context.Pasajeros.Add(pasajero);

            await turnos.Cerrar(idViaje, idPasajero, false);
            solicitud.EstadoSolicitud = "ACEPTADA";
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE dbo.LISTA_ESPERA SET estado='ASIGNADA' WHERE idViaje={idViaje} AND idUsuario={idPasajero} AND estado='EN_ESPERA'");

            await _context.SaveChangesAsync();

            await transaccion.CommitAsync();
            await avisos.Crear(idActor == idPasajero ? coche.IdUsuario : idPasajero, idViaje,
                "ACEPTADA", alternativa ? "Propuesta aceptada" :
                tipoSolicitud == "INVITACION" ? "Invitación aceptada" : "Solicitud aceptada");

            return Ok(new
            {
                mensaje = "Reserva confirmada correctamente"
            });
        }

        [HttpPut("cancelar/{idViaje}")]
        public async Task<IActionResult> CancelarReserva(
            int idViaje,
            int idPasajero, int? idSolicitud = null, bool soloPendiente = false)
        {
            using var transaccion =
                await _context.Database.BeginTransactionAsync();

            var viaje = await BloquearViaje(idViaje);

            if (viaje == null)
                return NotFound("El viaje no existe");

            var coche = await _context.Coches
                .FindAsync(viaje.IdCoche);

            if (coche == null)
                return NotFound("El coche no existe");

            var idUsuario = Actor;
            if (idUsuario != idPasajero &&
                idUsuario != coche.IdUsuario)
            {
                return StatusCode(403,
                    "No puedes cancelar esta reserva");
            }

            var solicitudes = await _context.Solicitudes
                .Where(s =>
                    s.IdViaje == idViaje &&
                    s.IdUsuario == idPasajero &&
                    s.EstadoSolicitud != "CANCELADA")
                .ToListAsync();

            var pasajero = await _context.Pasajeros
                .FirstOrDefaultAsync(p =>
                    p.IdViaje == idViaje &&
                    p.IdUsuario == idPasajero);

            if (solicitudes.Count == 0 && pasajero == null)
            {
                return NotFound(
                    "No existe ninguna reserva o solicitud activa");
            }

            if (idSolicitud.HasValue && !solicitudes.Any(s => s.IdSolicitud == idSolicitud))
                return Conflict("La solicitud ha cambiado");

            if (soloPendiente && (pasajero != null || solicitudes.Any(s => s.EstadoSolicitud != "PENDIENTE")))
                return Conflict("La solicitud ya no está pendiente");

            var pendiente = solicitudes.FirstOrDefault();
            var invitacion = pendiente?.TipoSolicitud == "INVITACION";
            var alternativa = pasajero == null && pendiente != null &&
                await _context.PuntosRecogida.AnyAsync(p => p.IdSolicitud == pendiente.IdSolicitud &&
                    p.PropuestoPor == "CONDUCTOR");
            var conductor = idUsuario == coche.IdUsuario;
            var (tipo, titulo) = (pasajero != null, invitacion, alternativa, conductor) switch
            {
                (true, _, _, _) => ("CANCELADA", "Reserva cancelada"),
                (_, true, _, true) => ("RETIRADA", "Invitación retirada"),
                (_, true, _, false) => ("RECHAZADA", "Invitación rechazada"),
                (_, _, true, true) => ("RETIRADA", "Propuesta de recogida retirada"),
                (_, _, true, false) => ("RECHAZADA", "Propuesta de recogida rechazada"),
                (_, _, _, true) => ("RECHAZADA", "Solicitud rechazada"),
                _ => ("RETIRADA", "Solicitud retirada")
            };
            foreach (var solicitud in solicitudes)
            {
                solicitud.EstadoSolicitud = "CANCELADA";
            }

            var turno = await turnos.Cerrar(idViaje, idPasajero, true);
            if (pasajero != null) _context.Pasajeros.Remove(pasajero);
            await _context.SaveChangesAsync();

            var promovidos = new List<int>();
            if (await turnos.Disponible())
            {
                if ((turno || pasajero != null) && !ViajePasado(viaje) && await PlazasLibres(viaje) > 0)
                {
                    var primero = await turnos.Ofrecer(idViaje, coche.IdUsuario, idPasajero);
                    if (primero > 0) promovidos.Add(primero);
                }
            }
            else
            {
                await PromoverListaEspera(viaje, coche.IdUsuario, promovidos);
                await _context.SaveChangesAsync();
            }
            await transaccion.CommitAsync();
            await avisos.Crear(conductor ? idPasajero : coche.IdUsuario, idViaje, tipo, titulo);
            foreach (var promovido in promovidos)
            {
                await avisos.Crear(promovido, idViaje, "PLAZA", "Hay una plaza disponible",
                    "Abre el viaje e indica tu punto de recogida para continuar.");
            }

            return Ok(new
            {
                mensaje = "Cancelación realizada correctamente"
            });
        }

        [HttpPost("viaje/{idViaje:int}/espera")]
        public async Task<IActionResult> Esperar(int idViaje)
        {
            using var tx = await _context.Database.BeginTransactionAsync();
            var viaje = await BloquearViaje(idViaje);
            if (viaje == null) return NotFound();
            var coche = await _context.Coches.FindAsync(viaje.IdCoche);
            if (coche == null || coche.IdUsuario == Actor) return Forbid();
            var id = Actor;
            if (ViajePasado(viaje) || await PlazasLibres(viaje) > 0 ||
                await _context.Solicitudes.AnyAsync(s => s.IdViaje == idViaje && s.IdUsuario == id && s.EstadoSolicitud != "CANCELADA") ||
                await _context.Pasajeros.AnyAsync(p => p.IdViaje == idViaje && p.IdUsuario == id))
                return Conflict("El viaje ya no admite lista de espera");
            await _context.Database.ExecuteSqlInterpolatedAsync($"""
                IF NOT EXISTS (SELECT 1 FROM dbo.LISTA_ESPERA WHERE idViaje={idViaje} AND idUsuario={id})
                    INSERT dbo.LISTA_ESPERA (idViaje,idUsuario) VALUES ({idViaje},{id})
                ELSE
                    UPDATE dbo.LISTA_ESPERA SET estado='EN_ESPERA',fechaAlta=GETDATE()
                    WHERE idViaje={idViaje} AND idUsuario={id} AND estado<>'EN_ESPERA'
                """);
            await tx.CommitAsync();
            return NoContent();
        }

        [HttpPut("viaje/{idViaje:int}/cancelar")]
        public async Task<IActionResult> CancelarViaje(int idViaje)
        {
            using var tx = await _context.Database.BeginTransactionAsync();
            var viaje = await BloquearViaje(idViaje);
            if (viaje == null) return NotFound();
            var coche = await _context.Coches.FindAsync(viaje.IdCoche);
            if (coche?.IdUsuario != Actor) return Forbid();
            if (ViajePasado(viaje)) return Conflict("El viaje ya está cerrado");
            var ids = await _context.Pasajeros.Where(p => p.IdViaje == idViaje)
                .Select(p => p.IdUsuario)
                .Union(_context.Solicitudes.Where(s => s.IdViaje == idViaje && s.EstadoSolicitud == "PENDIENTE")
                    .Select(s => s.IdUsuario)).Where(id => id != coche.IdUsuario).ToListAsync();
            await turnos.Cerrar(idViaje, 0, false);
            viaje.TipoViaje = "CANCELADO";
            await _context.Solicitudes.Where(s => s.IdViaje == idViaje)
                .ExecuteUpdateAsync(set => set.SetProperty(s => s.EstadoSolicitud, "CANCELADA"));
            await _context.Pasajeros.Where(p => p.IdViaje == idViaje).ExecuteDeleteAsync();
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE dbo.LISTA_ESPERA SET estado='CANCELADA' WHERE idViaje={idViaje} AND estado='EN_ESPERA'");
            await _context.SaveChangesAsync();
            await tx.CommitAsync();
            foreach (var id in ids)
                await avisos.Crear(id, idViaje, "VIAJE", "Viaje cancelado");
            return NoContent();
        }

        [HttpPost("viaje/{idViaje:int}/mensaje/{destino:int}")]
        public async Task<IActionResult> Mensaje(int idViaje, int destino, [FromBody] string texto)
        {
            if (string.IsNullOrWhiteSpace(texto) || texto.Length > 450 || destino == Actor)
                return BadRequest();
            var viaje = await _context.Viajes.FindAsync(idViaje);
            if (viaje == null || ViajePasado(viaje)) return NotFound();
            var conductor = (await _context.Coches.FindAsync(viaje.IdCoche))!.IdUsuario;
            if (Actor != conductor && destino != conductor) return Forbid();
            var pasajero = Actor == conductor ? destino : Actor;
            if (!await _context.Pasajeros.AnyAsync(p => p.IdViaje == idViaje && p.IdUsuario == pasajero))
                return Forbid();
            return await avisos.Crear(destino, idViaje, "MENSAJE", "Nuevo mensaje del viaje", texto.Trim())
                ? NoContent() : StatusCode(503);
        }

        private async Task PromoverListaEspera(
            ViajeTajamar viaje,
            int idConductor, List<int> promovidos)
        {
            if (ViajePasado(viaje))
            {
                return;
            }

            int solicitudesPendientes = await _context.Solicitudes
                .CountAsync(s =>
                    s.IdViaje == viaje.IdViaje &&
                    s.EstadoSolicitud == "PENDIENTE");

            int plazasDisponibles = Math.Max(
                0,
                await PlazasLibres(viaje) - solicitudesPendientes);

            if (plazasDisponibles == 0)
            {
                return;
            }

            var entradas = await _context.ListasEspera
                .Where(l =>
                    l.IdViaje == viaje.IdViaje &&
                    l.Estado == "EN_ESPERA" &&
                    l.IdUsuario != idConductor &&
                    !_context.Pasajeros.Any(p =>
                        p.IdViaje == viaje.IdViaje &&
                        p.IdUsuario == l.IdUsuario) &&
                    !_context.Solicitudes.Any(s =>
                        s.IdViaje == viaje.IdViaje &&
                        s.IdUsuario == l.IdUsuario &&
                        s.EstadoSolicitud != "CANCELADA"))
                .OrderBy(l => l.FechaAlta)
                .ThenBy(l => l.IdListaEspera)
                .Take(plazasDisponibles)
                .ToListAsync();

            foreach (var entrada in entradas)
            {
                _context.Solicitudes.Add(new SolicitudTajamar
                {
                    IdUsuario = entrada.IdUsuario,
                    IdViaje = viaje.IdViaje,
                    EstadoSolicitud = "PENDIENTE",
                    TipoSolicitud = "SOLICITUD"
                });

                entrada.Estado = "ASIGNADA";
                promovidos.Add(entrada.IdUsuario);
            }
        }

        private bool ViajePasado(ViajeTajamar viaje)
        {
            if (viaje.TipoViaje == "CANCELADO") return true;
            if (!viaje.FechaViaje.HasValue ||
                !viaje.HoraSalida.HasValue)
            {
                return true;
            }

            DateTime salida = viaje.FechaViaje.Value.Date
                .Add(viaje.HoraSalida.Value);

            return salida <= DateTime.Now;
        }

        private async Task<int> PlazasLibres(
            ViajeTajamar viaje, int excepto = 0)
        {
            var coche = await _context.Coches
                .FindAsync(viaje.IdCoche);

            if (coche == null ||
                !int.TryParse(coche.Capacidad, out int capacidad) ||
                capacidad < 2 || capacidad > 5)
            {
                return 0;
            }

            int pasajeros = await _context.Pasajeros
                .CountAsync(p => p.IdViaje == viaje.IdViaje);

            return Math.Max(0, capacidad - 1 - pasajeros - await turnos.Reservadas(viaje.IdViaje, excepto));
        }

        private async Task<ViajeTajamar?> BloquearViaje(
            int idViaje)
        {
            return await _context.Viajes
                .FromSqlInterpolated($@"
                    SELECT *
                    FROM dbo.VIAJES WITH (UPDLOCK, HOLDLOCK)
                    WHERE idViaje = {idViaje}")
                .SingleOrDefaultAsync();
        }
    }
}
