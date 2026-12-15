using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;
using TajaRide.Api.Models;

namespace TajaRide.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ListaEsperaController : ControllerBase
    {
        private readonly TajaRideContext _context;

        public ListaEsperaController(TajaRideContext context)
        {
            _context = context;
        }

        [HttpPost("alta")]
        public async Task<IActionResult> Alta(
            int idViaje,
            int idUsuario,
            CancellationToken cancellationToken)
        {
            await using var transaccion =
                await _context.Database.BeginTransactionAsync(cancellationToken);

            var viaje = await BloquearViaje(idViaje, cancellationToken);

            if (viaje == null)
                return NotFound("El viaje no existe");

            if (ViajePasado(viaje))
                return BadRequest("El viaje ya ha salido");

            var coche = await _context.Coches
                .FirstOrDefaultAsync(
                    c => c.IdCoche == viaje.IdCoche,
                    cancellationToken);

            if (coche == null)
                return NotFound("El coche no existe");

            if (coche.IdUsuario == idUsuario)
            {
                return BadRequest(
                    "El conductor no puede apuntarse a su propio viaje");
            }

            bool existeUsuario = await _context.Usuarios
                .AnyAsync(
                    u => u.IdUsuario == idUsuario,
                    cancellationToken);

            if (!existeUsuario)
                return BadRequest("El usuario no existe");

            if (!int.TryParse(coche.Capacidad, out int capacidad) ||
                capacidad < 2 || capacidad > 5)
            {
                return BadRequest("La capacidad del coche no es válida");
            }

            int pasajeros = await _context.Pasajeros
                .CountAsync(
                    p => p.IdViaje == idViaje,
                    cancellationToken);

            int plazasLibres = Math.Max(0, capacidad - 1 - pasajeros);

            if (plazasLibres > 0)
            {
                return Conflict(
                    "El viaje todavía tiene plazas disponibles");
            }

            bool esPasajero = await _context.Pasajeros
                .AnyAsync(
                    p => p.IdViaje == idViaje &&
                         p.IdUsuario == idUsuario,
                    cancellationToken);

            if (esPasajero)
            {
                return Conflict(
                    "El usuario ya tiene una reserva");
            }

            bool existeSolicitudActiva = await _context.Solicitudes
                .AnyAsync(
                    s => s.IdViaje == idViaje &&
                         s.IdUsuario == idUsuario &&
                         s.EstadoSolicitud != "CANCELADA",
                    cancellationToken);

            if (existeSolicitudActiva)
            {
                return Conflict(
                    "Ya existe una solicitud o invitación activa");
            }

            bool yaEstuvoEnLista = await _context.ListasEspera
                .AnyAsync(
                    l => l.IdViaje == idViaje &&
                         l.IdUsuario == idUsuario,
                    cancellationToken);

            if (yaEstuvoEnLista)
            {
                return Conflict(
                    "El usuario ya tiene una entrada en la lista de espera");
            }

            var entrada = new ListaEsperaTajamar
            {
                IdViaje = idViaje,
                IdUsuario = idUsuario
            };

            _context.ListasEspera.Add(entrada);

            await _context.SaveChangesAsync(cancellationToken);
            await transaccion.CommitAsync(cancellationToken);

            return Ok(entrada);
        }

        private static bool ViajePasado(ViajeTajamar viaje)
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

        private async Task<ViajeTajamar?> BloquearViaje(
            int idViaje,
            CancellationToken cancellationToken)
        {
            return await _context.Viajes
                .FromSqlInterpolated($@"
                    SELECT *
                    FROM dbo.VIAJES WITH (UPDLOCK, HOLDLOCK)
                    WHERE idViaje = {idViaje}")
                .SingleOrDefaultAsync(cancellationToken);
        }
    }
}
