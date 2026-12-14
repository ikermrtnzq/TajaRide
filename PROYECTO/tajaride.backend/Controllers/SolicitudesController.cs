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

        // Consultar solicitudes de un viaje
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
                consulta = consulta.Where(s => s.IdUsuario == idUsuario);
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
                    Nombre = u.Nombre + " " + u.Apellidos,
                    u.Imagen,
                    s.EstadoSolicitud,
                    s.TipoSolicitud,
                    s.MensajeSolicitud
                }
            ).ToListAsync();

            return Ok(solicitudes);
        }

        // Solicitar una plaza
        [HttpPost("solicitar")]
        public async Task<IActionResult> SolicitarPlaza(
            int idViaje, int idUsuario, string? mensaje)
        {
            return await CrearSolicitud(
                idViaje, idUsuario, idUsuario, false, mensaje);
        }

        // Invitar a un usuario
        [HttpPost("invitar")]
        public async Task<IActionResult> InvitarUsuario(
            int idViaje, int idConductor, int idInvitado)
        {
            return await CrearSolicitud(
                idViaje, idConductor, idInvitado, true, null);
        }

        private async Task<IActionResult> CrearSolicitud(
            int idViaje, int idActor, int idPasajero,
            bool invitacion, string? mensaje)
        {
            using var transaccion =
                await _context.Database.BeginTransactionAsync();

            var viaje = await BloquearViaje(idViaje);

            if (viaje == null)
                return NotFound("El viaje no existe");

            var coche = await _context.Coches.FindAsync(viaje.IdCoche);

            if (coche == null)
                return NotFound("El coche no existe");

            if (invitacion && coche.IdUsuario != idActor)
                return StatusCode(403, "Solo el conductor puede invitar");

            if (coche.IdUsuario == idPasajero)
                return BadRequest("El conductor no puede reservar su propio viaje");

            bool existeUsuario = await _context.Usuarios
                .AnyAsync(u => u.IdUsuario == idPasajero);

            if (!existeUsuario)
                return BadRequest("El usuario no existe");

            if (mensaje != null && mensaje.Length > 255)
                return BadRequest("El mensaje supera los 255 caracteres");

            if (await PlazasLibres(viaje) == 0)
                return Conflict("No quedan plazas disponibles");

            bool esPasajero = await _context.Pasajeros.AnyAsync(p =>
                p.IdViaje == idViaje && p.IdUsuario == idPasajero);

            if (esPasajero)
                return Conflict("El usuario ya tiene una reserva");

            var solicitud = await _context.Solicitudes
                .FirstOrDefaultAsync(s =>
                    s.IdViaje == idViaje &&
                    s.IdUsuario == idPasajero &&
                    s.EstadoSolicitud != "CANCELADA");

            if (solicitud != null)
            {
                if (invitacion &&
                    solicitud.TipoSolicitud == "SOLICITUD" &&
                    solicitud.EstadoSolicitud == "PENDIENTE")
                {
                    solicitud.TipoSolicitud = "INVITACION";
                }
                else
                {
                    return Conflict("Ya existe una solicitud activa");
                }
            }
            else
            {
                solicitud = new SolicitudTajamar
                {
                    IdUsuario = idPasajero,
                    IdViaje = idViaje,
                    EstadoSolicitud = "PENDIENTE",
                    TipoSolicitud = invitacion
                        ? "INVITACION" : "SOLICITUD",
                    MensajeSolicitud = mensaje
                };

                _context.Solicitudes.Add(solicitud);
            }

            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();

            return Ok(solicitud);
        }

        // Aceptar una invitación
        [HttpPut("aceptar/{idViaje}")]
        public async Task<IActionResult> AceptarInvitacion(
            int idViaje, int idUsuario)
        {
            using var transaccion =
                await _context.Database.BeginTransactionAsync();

            var viaje = await BloquearViaje(idViaje);

            if (viaje == null)
                return NotFound("El viaje no existe");

            var solicitud = await _context.Solicitudes
                .FirstOrDefaultAsync(s =>
                    s.IdViaje == idViaje &&
                    s.IdUsuario == idUsuario &&
                    s.TipoSolicitud == "INVITACION" &&
                    s.EstadoSolicitud == "PENDIENTE");

            if (solicitud == null)
                return NotFound("No tienes ninguna invitación pendiente");

            bool existeReserva = await _context.Pasajeros
                .AnyAsync(p =>
                    p.IdViaje == idViaje &&
                    p.IdUsuario == idUsuario);

            if (existeReserva)
                return Conflict("Ya tienes una reserva");

            if (await PlazasLibres(viaje) == 0)
                return Conflict("El viaje está completo");

            PasajeroTajamar pasajero = new PasajeroTajamar
            {
                IdUsuario = idUsuario,
                IdViaje = idViaje
            };

            _context.Pasajeros.Add(pasajero);

            solicitud.EstadoSolicitud = "ACEPTADA";

            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();

            return Ok(new { mensaje = "Reserva confirmada" });
        }

        // Cancelar una solicitud, invitación o reserva
        [HttpPut("cancelar/{idViaje}")]
        public async Task<IActionResult> CancelarReserva(
            int idViaje, int idUsuario, int idPasajero)
        {
            using var transaccion =
                await _context.Database.BeginTransactionAsync();

            var viaje = await BloquearViaje(idViaje);

            if (viaje == null)
                return NotFound("El viaje no existe");

            var coche = await _context.Coches.FindAsync(viaje.IdCoche);

            if (coche == null)
                return NotFound("El coche no existe");

            if (idUsuario != idPasajero &&
                idUsuario != coche.IdUsuario)
            {
                return StatusCode(403, "No puedes cancelar esta reserva");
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
                return NotFound("No existe ninguna reserva o solicitud activa");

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

            return Ok(new { mensaje = "Cancelación realizada" });
        }

        // Calcular las plazas disponibles
        private async Task<int> PlazasLibres(ViajeTajamar viaje)
        {
            var coche = await _context.Coches.FindAsync(viaje.IdCoche);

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

        // Evitar reservas simultáneas de la última plaza
        private async Task<ViajeTajamar?> BloquearViaje(int idViaje)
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