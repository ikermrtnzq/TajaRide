using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;
using TajaRide.Api.Models;

namespace TajaRide.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SolicitudesController : ControllerBase
    {
        private readonly TajaRideContext _context;

        public SolicitudesController(TajaRideContext context)
        {
            _context = context;
        }

        [HttpGet("viaje/{idViaje}")]
        public async Task<IActionResult> GetSolicitudes(
            int idViaje, int idUsuario)
        {
            var viaje = await _context.Viajes.FindAsync(idViaje);

            if (viaje == null)
                return NotFound("El viaje no existe");

            var coche = await _context.Coches.FindAsync(viaje.IdCoche);

            if (coche == null)
                return NotFound("El coche no existe");

            var consulta = _context.Solicitudes
                .Where(s => s.IdViaje == idViaje);

            if (coche.IdUsuario != idUsuario)
            {
                consulta = consulta.Where(
                    s => s.IdUsuario == idUsuario);
            }

            var solicitudes = await (
                from s in consulta
                join u in _context.Usuarios
                    on s.IdUsuario equals u.IdUsuario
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
                    s.MensajeSolicitud
                }
            ).ToListAsync();

            return Ok(solicitudes);
        }

        [HttpPost("solicitar")]
        public async Task<IActionResult> SolicitarPlaza(
            int idViaje,
            int idUsuario,
            string? mensaje)
        {
            return await CrearSolicitud(
                idViaje,
                idUsuario,
                idUsuario,
                false,
                mensaje);
        }

        [HttpPost("invitar")]
        public async Task<IActionResult> InvitarUsuario(
            int idViaje,
            int idConductor,
            int idInvitado)
        {
            return await CrearSolicitud(
                idViaje,
                idConductor,
                idInvitado,
                true,
                null);
        }

        private async Task<IActionResult> CrearSolicitud(
            int idViaje,
            int idActor,
            int idPasajero,
            bool invitacion,
            string? mensaje)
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

            if (mensaje != null && mensaje.Length > 255)
            {
                return BadRequest(
                    "El mensaje supera los 255 caracteres");
            }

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
                MensajeSolicitud = mensaje?.Trim()
            };

            _context.Solicitudes.Add(solicitud);

            await _context.SaveChangesAsync();

            await transaccion.CommitAsync();

            return Ok(solicitud);
        }

        [HttpPut("aprobar/{idViaje}")]
        public async Task<IActionResult> AprobarSolicitud(
            int idViaje,
            int idConductor,
            int idPasajero)
        {
            return await ConfirmarReserva(
                idViaje,
                idConductor,
                idPasajero,
                "SOLICITUD");
        }

        [HttpPut("aceptar/{idViaje}")]
        public async Task<IActionResult> AceptarInvitacion(
            int idViaje,
            int idUsuario)
        {
            return await ConfirmarReserva(
                idViaje,
                idUsuario,
                idUsuario,
                "INVITACION");
        }

        private async Task<IActionResult> ConfirmarReserva(
            int idViaje,
            int idActor,
            int idPasajero,
            string tipoSolicitud)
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

            if (tipoSolicitud == "SOLICITUD" &&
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

            var solicitud = await _context.Solicitudes
                .FirstOrDefaultAsync(s =>
                    s.IdViaje == idViaje &&
                    s.IdUsuario == idPasajero &&
                    s.TipoSolicitud == tipoSolicitud &&
                    s.EstadoSolicitud == "PENDIENTE");

            if (solicitud == null)
            {
                return NotFound(
                    "No existe una solicitud o invitación pendiente");
            }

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
            int idUsuario,
            int idPasajero)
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

            foreach (var solicitud in solicitudes)
            {
                solicitud.EstadoSolicitud = "CANCELADA";
            }

            if (pasajero != null)
            {
                _context.Pasajeros.Remove(pasajero);
            }

            await _context.SaveChangesAsync();

            await PromoverListaEspera(viaje, coche.IdUsuario);

            await _context.SaveChangesAsync();

            await transaccion.CommitAsync();

            return Ok(new
            {
                mensaje = "Cancelación realizada correctamente"
            });
        }

        private async Task PromoverListaEspera(
            ViajeTajamar viaje,
            int idConductor)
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
            }
        }

        private bool ViajePasado(ViajeTajamar viaje)
        {
            if (!viaje.FechaViaje.HasValue ||
                !viaje.HoraSalida.HasValue)
            {
                return false;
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