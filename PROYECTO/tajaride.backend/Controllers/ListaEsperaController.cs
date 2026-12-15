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

        [HttpGet("viaje/{idViaje}")]
        public async Task<IActionResult> GetListaEspera(
            int idViaje,
            CancellationToken cancellationToken)
        {
            bool existeViaje = await _context.Viajes
                .AnyAsync(v => v.IdViaje == idViaje, cancellationToken);

            if (!existeViaje)
                return NotFound("El viaje no existe");

            var listaEspera = await (
                from l in _context.ListasEspera
                join u in _context.Usuarios
                    on l.IdUsuario equals u.IdUsuario
                where l.IdViaje == idViaje &&
                      l.Estado == "EN_ESPERA"
                orderby l.FechaAlta, l.IdListaEspera
                select new
                {
                    l.IdListaEspera,
                    l.IdUsuario,
                    l.IdViaje,
                    Nombre = (u.Nombre ?? "") + " "
                        + (u.Apellidos ?? ""),
                    u.Imagen,
                    l.FechaAlta,
                    l.Estado
                }
            ).ToListAsync(cancellationToken);

            return Ok(listaEspera);
        }

        [HttpDelete("viaje/{idViaje}/usuario/{idUsuario}")]
        public async Task<IActionResult> QuitarUsuario(
            int idViaje,
            int idUsuario,
            int idConductor,
            CancellationToken cancellationToken)
        {
            await using var transaccion =
                await _context.Database.BeginTransactionAsync(cancellationToken);

            var viaje = await BloquearViaje(idViaje, cancellationToken);

            if (viaje == null)
                return NotFound("El viaje no existe");

            var coche = await _context.Coches
                .FirstOrDefaultAsync(
                    c => c.IdCoche == viaje.IdCoche,
                    cancellationToken);

            if (coche == null)
                return NotFound("El coche no existe");

            if (coche.IdUsuario != idConductor)
            {
                return StatusCode(
                    403,
                    "Solo el dueño del viaje puede modificar la lista de espera");
            }

            var entrada = await _context.ListasEspera
                .FirstOrDefaultAsync(
                    l => l.IdViaje == idViaje &&
                         l.IdUsuario == idUsuario &&
                         l.Estado == "EN_ESPERA",
                    cancellationToken);

            if (entrada == null)
                return NotFound("El usuario no está en la lista de espera");

            entrada.Estado = "CANCELADA";

            await _context.SaveChangesAsync(cancellationToken);
            await transaccion.CommitAsync(cancellationToken);

            return Ok(new
            {
                mensaje = "Usuario eliminado de la lista de espera"
            });
        }

        [HttpDelete("viaje/{idViaje}/usuario/{idUsuario}/salir")]
        public async Task<IActionResult> SalirListaEspera(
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

            var entrada = await _context.ListasEspera
                .FirstOrDefaultAsync(
                    l => l.IdViaje == idViaje &&
                         l.IdUsuario == idUsuario &&
                         l.Estado == "EN_ESPERA",
                    cancellationToken);

            if (entrada == null)
                return NotFound("El usuario no está en la lista de espera");

            entrada.Estado = "CANCELADA";

            await _context.SaveChangesAsync(cancellationToken);
            await transaccion.CommitAsync(cancellationToken);

            return Ok(new
            {
                mensaje = "Has salido de la lista de espera"
            });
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

            var entradaExistente = await _context.ListasEspera
                .FirstOrDefaultAsync(
                    l => l.IdViaje == idViaje &&
                         l.IdUsuario == idUsuario,
                    cancellationToken);

            if (entradaExistente != null &&
                entradaExistente.Estado != "CANCELADA")
            {
                return Conflict(
                    "El usuario ya tiene una entrada en la lista de espera");
            }

            var entrada = entradaExistente ?? new ListaEsperaTajamar
            {
                IdViaje = idViaje,
                IdUsuario = idUsuario
            };

            if (entradaExistente == null)
            {
                _context.ListasEspera.Add(entrada);
            }
            else
            {
                entrada.Estado = "EN_ESPERA";
                entrada.FechaAlta = DateTime.Now;
            }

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
