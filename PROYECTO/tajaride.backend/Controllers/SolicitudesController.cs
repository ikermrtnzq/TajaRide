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
    public class SolicitudesController : ControllerBase
    {
        private readonly TajaRideContext _context;

        public SolicitudesController(TajaRideContext context)
        {
            _context = context;
        }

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
                join u in _context.Usuarios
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
                    s.Punto,
                    s.MensajeSolicitud
                }
            ).ToListAsync();

            return Ok(solicitudes);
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

            return Ok(solicitud);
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

            solicitud.Punto ??= new PuntoRecogida();
            datos.Aplicar(solicitud.Punto, "CONDUCTOR");
            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();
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
        public async Task<IActionResult> AceptarInvitacion(int idViaje)
        {
            return await ConfirmarReserva(idViaje, Actor, Actor, "INVITACION");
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

            if (await PlazasLibres(viaje) == 0)
            {
                return Conflict(
                    "El viaje está completo");
            }

            PasajeroTajamar pasajero = new PasajeroTajamar
            {
                IdUsuario = idPasajero,
                IdViaje = idViaje
            };

            _context.Pasajeros.Add(pasajero);

            solicitud.EstadoSolicitud = "ACEPTADA";

            await _context.SaveChangesAsync();

            await transaccion.CommitAsync();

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

            foreach (var solicitud in solicitudes)
            {
                solicitud.EstadoSolicitud = "CANCELADA";
            }

            if (pasajero != null)
            {
                _context.Pasajeros.Remove(pasajero);
            }

            await _context.SaveChangesAsync();

            await transaccion.CommitAsync();

            return Ok(new
            {
                mensaje = "Cancelación realizada correctamente"
            });
        }

        private bool ViajePasado(ViajeTajamar viaje)
        {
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
            ViajeTajamar viaje)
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

            return Math.Max(0, capacidad - 1 - pasajeros);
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
