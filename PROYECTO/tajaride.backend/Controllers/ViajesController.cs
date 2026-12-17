using TajaRide.Api.Notificaciones;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;
using TajaRide.Api.Models;

namespace TajaRide.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ViajesController : ControllerBase
    {
        private readonly TajaRideContext _context;

        private readonly TurnosEspera _turnos;
        public ViajesController(TajaRideContext context, TurnosEspera turnos)
        {
            _turnos = turnos;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetViajes()
        {
            var viajes = await ObtenerViajes(_context.Viajes);

            return Ok(viajes);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> FindViaje(int id)
        {
            var viajes = await ObtenerViajes(
                _context.Viajes.Where(v => v.IdViaje == id));

            var viaje = viajes.FirstOrDefault();

            if (viaje == null)
            {
                return NotFound("El viaje no existe");
            }

            return Ok(viaje);
        }

        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarViajes(
            string? inicio,
            string? destino,
            DateTime? fecha)
        {
            var consulta = _context.Viajes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(inicio))
            {
                consulta = consulta.Where(v =>
                    v.Inicio != null &&
                    v.Inicio.Contains(inicio.Trim()));
            }

            if (!string.IsNullOrWhiteSpace(destino))
            {
                consulta = consulta.Where(v =>
                    v.Destino != null &&
                    v.Destino.Contains(destino.Trim()));
            }

            if (fecha.HasValue)
            {
                consulta = consulta.Where(v =>
                    v.FechaViaje.HasValue &&
                    v.FechaViaje.Value.Date == fecha.Value.Date);
            }

            return Ok(await ObtenerViajes(consulta));
        }

        private int Actor => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [Authorize]
        [HttpGet("usuario/{idUsuario}")]
        public async Task<IActionResult> GetMisViajes(
            int idUsuario)
        {
            if (Actor != idUsuario) return Forbid();
            var consulta = _context.Viajes.Where(v =>
                _context.Coches.Any(c =>
                    c.IdCoche == v.IdCoche &&
                    c.IdUsuario == idUsuario));

            return Ok(await ObtenerViajes(consulta));
        }

        [Authorize]
        [ResponseCache(NoStore = true)]
        [HttpGet("reservas/{idUsuario}")]
        public async Task<IActionResult> GetMisReservas(
            int idUsuario, bool incluirPendientes = false)
        {
            if (Actor != idUsuario) return Forbid();

            var pendientes = await _context.Solicitudes
                .Where(s => incluirPendientes && s.IdUsuario == idUsuario &&
                    s.EstadoSolicitud == "PENDIENTE")
                .Select(s => new {
                    s.IdViaje,
                    Estado = s.Punto != null && s.Punto.PropuestoPor == "CONDUCTOR"
                        ? "ALTERNATIVA" : s.TipoSolicitud
                }).ToListAsync();

            var ids = pendientes.Select(s => s.IdViaje).ToArray();
            var viajes = await ObtenerViajes(_context.Viajes.Where(v =>
                ids.Contains(v.IdViaje) || _context.Pasajeros.Any(p =>
                    p.IdViaje == v.IdViaje && p.IdUsuario == idUsuario)));

            foreach (var viaje in viajes)
                viaje.EstadoReserva = pendientes.FirstOrDefault(s =>
                    s.IdViaje == viaje.IdViaje)?.Estado ?? "ACEPTADA";

            return Ok(viajes);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CrearViaje(
            ViajeTajamar viaje,
            [FromQuery] int idUsuario,
            [FromQuery] int? plazas = null)
        {
            if (idUsuario != Actor) return Forbid();
            if (idUsuario <= 0)
            {
                return BadRequest("Usuario no válido");
            }

            bool existeUsuario = await _context.Usuarios
                .AnyAsync(u => u.IdUsuario == idUsuario);

            if (!existeUsuario)
            {
                return BadRequest("El usuario no existe");
            }

            if (string.IsNullOrWhiteSpace(viaje.Inicio) ||
                string.IsNullOrWhiteSpace(viaje.Destino))
            {
                return BadRequest(
                    "Debes indicar el origen y el destino");
            }

            viaje.Inicio = viaje.Inicio.Trim();
            viaje.Destino = viaje.Destino.Trim();

            if (string.Equals(
                viaje.Inicio,
                viaje.Destino,
                StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(
                    "El origen y el destino deben ser diferentes");
            }

            if (!viaje.FechaViaje.HasValue ||
                !viaje.HoraSalida.HasValue)
            {
                return BadRequest(
                    "Debes indicar la fecha y la hora");
            }

            if (viaje.HoraSalida.Value < TimeSpan.Zero ||
                viaje.HoraSalida.Value >= TimeSpan.FromDays(1))
            {
                return BadRequest(
                    "La hora de salida no es válida");
            }

            DateTime salida = viaje.FechaViaje.Value.Date
                .Add(viaje.HoraSalida.Value);

            if (salida <= DateTime.Now)
            {
                return BadRequest(
                    "La fecha y la hora deben ser futuras");
            }

            if (viaje.TipoViaje != "IDA" &&
                viaje.TipoViaje != "VUELTA")
            {
                return BadRequest(
                    "El tipo de viaje debe ser IDA o VUELTA");
            }

            if (plazas.HasValue &&
                (plazas.Value < 2 || plazas.Value > 4))
            {
                return BadRequest(
                    "La capacidad debe estar entre 2 y 4 plazas");
            }

            using var transaccion =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            CocheTajamar? coche;

            if (plazas.HasValue)
            {
                string capacidad = plazas.Value.ToString();

                coche = await _context.Coches
                    .Where(c =>
                        c.IdUsuario == idUsuario &&
                        c.Capacidad == capacidad)
                    .OrderBy(c => c.IdCoche)
                    .FirstOrDefaultAsync();

                if (coche == null)
                {
                    coche = new CocheTajamar
                    {
                        IdUsuario = idUsuario,
                        Capacidad = capacidad
                    };

                    _context.Coches.Add(coche);

                    await _context.SaveChangesAsync();
                }

                viaje.IdCoche = coche.IdCoche;
            }
            else
            {
                coche = await _context.Coches
                    .FindAsync(viaje.IdCoche);

                if (coche == null)
                {
                    return BadRequest("El coche no existe");
                }

                if (coche.IdUsuario != idUsuario)
                {
                    return BadRequest(
                        "El coche no pertenece al usuario");
                }

                if (!int.TryParse(
                        coche.Capacidad, out int capacidad) ||
                    capacidad < 2 || capacidad > 4)
                {
                    return BadRequest(
                        "La capacidad debe estar entre 2 y 4 plazas");
                }
            }

            viaje.IdViaje = 0;
            viaje.FechaViaje = viaje.FechaViaje.Value.Date;

            viaje.ObservacionesViaje =
                viaje.ObservacionesViaje?.Trim();

            _context.Viajes.Add(viaje);

            await _context.SaveChangesAsync();

            await transaccion.CommitAsync();

            return Ok(viaje);
        }

        [Authorize]
        [ResponseCache(NoStore = true)]
        [HttpGet("{idViaje:int}/pasajeros")]
        public async Task<IActionResult> GetPasajeros(
            int idViaje)
        {
            bool existeViaje = await _context.Viajes
                .AnyAsync(v => v.IdViaje == idViaje);

            if (!existeViaje)
            {
                return NotFound("El viaje no existe");
            }

            var actor = Actor;
            var conductor = await _context.Viajes.AnyAsync(v => v.IdViaje == idViaje &&
                _context.Coches.Any(c => c.IdCoche == v.IdCoche && c.IdUsuario == actor));

            var pasajeros = await (
                from p in _context.Pasajeros
                join u in _context.Personas
                    on p.IdUsuario equals u.IdUsuario
                where p.IdViaje == idViaje && (conductor || p.IdUsuario == actor)
                select new
                {
                    p.IdPasajero,
                    p.IdUsuario,
                    p.IdViaje,
                    Nombre = (u.Nombre ?? "") + " "
                        + (u.Apellidos ?? ""),
                    u.Imagen
                }
            ).ToListAsync();

            return Ok(pasajeros);
        }

        private async Task<List<ViajeDetalle>> ObtenerViajes(
            IQueryable<ViajeTajamar> consulta)
        {
            var datos = await (
                from v in consulta
                join c in _context.Coches
                    on v.IdCoche equals c.IdCoche
                join u in _context.Personas
                    on c.IdUsuario equals u.IdUsuario
                select new
                {
                    Viaje = v,
                    Coche = c,

                    NombreConductor = (u.Nombre ?? "") + " "
                        + (u.Apellidos ?? ""),

                    ImagenConductor = u.Imagen,

                    Pasajeros = _context.Pasajeros.Count(p =>
                        p.IdViaje == v.IdViaje)
                }
            ).ToListAsync();

            List<ViajeDetalle> viajes =
                new List<ViajeDetalle>();

            var reservadas = await _turnos.Cupos();
            foreach (var dato in datos)
            {
                bool capacidadValida =
                    int.TryParse(
                        dato.Coche.Capacidad,
                        out int capacidad)
                    && capacidad >= 2
                    && capacidad <= 5;

                if (!capacidadValida)
                {
                    capacidad = 0;
                }

                ViajeDetalle viaje = new ViajeDetalle
                {
                    IdViaje = dato.Viaje.IdViaje,

                    IdCoche = dato.Viaje.IdCoche,

                    IdConductor = dato.Coche.IdUsuario,

                    NombreConductor = dato.NombreConductor,

                    ImagenConductor = dato.ImagenConductor,

                    Inicio = dato.Viaje.Inicio,

                    Destino = dato.Viaje.Destino,

                    FechaViaje = dato.Viaje.FechaViaje,

                    HoraSalida = dato.Viaje.HoraSalida,

                    TipoViaje = dato.Viaje.TipoViaje,

                    ObservacionesViaje =
                        dato.Viaje.ObservacionesViaje,

                    Capacidad = capacidad,

                    PasajerosConfirmados = dato.Pasajeros,

                    PlazasDisponibles = dato.Viaje.TipoViaje == "CANCELADO" ? 0 : Math.Max(
                        0,
                        capacidad - 1 - dato.Pasajeros - reservadas.GetValueOrDefault(dato.Viaje.IdViaje))
                };

                viajes.Add(viaje);
            }

            return viajes
                .OrderBy(v => v.FechaViaje)
                .ThenBy(v => v.HoraSalida)
                .ToList();
        }

        [HttpGet("prueba")]
        public IActionResult Prueba()
        {
            return Ok("El controlador de viajes funciona");
        }
    }
}
