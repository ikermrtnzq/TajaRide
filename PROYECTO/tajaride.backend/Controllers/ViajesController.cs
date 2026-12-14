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

        public ViajesController(TajaRideContext context)
        {
            _context = context;
        }

        // Obtener todos los viajes
        [HttpGet]
        public async Task<IActionResult> GetViajes()
        {
            var viajes = await ObtenerViajes(_context.Viajes);

            return Ok(viajes);
        }

        // Obtener un viaje concreto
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

        // Buscar viajes
        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarViajes(
            string? inicio, string? destino, DateTime? fecha)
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

        // Consultar los viajes publicados por un conductor
        [HttpGet("usuario/{idUsuario}")]
        public async Task<IActionResult> GetMisViajes(int idUsuario)
        {
            var consulta = _context.Viajes.Where(v =>
                _context.Coches.Any(c =>
                    c.IdCoche == v.IdCoche &&
                    c.IdUsuario == idUsuario));

            return Ok(await ObtenerViajes(consulta));
        }

        // Consultar los viajes reservados por un pasajero
        [HttpGet("reservas/{idUsuario}")]
        public async Task<IActionResult> GetMisReservas(int idUsuario)
        {
            var consulta = _context.Viajes.Where(v =>
                _context.Pasajeros.Any(p =>
                    p.IdViaje == v.IdViaje &&
                    p.IdUsuario == idUsuario));

            return Ok(await ObtenerViajes(consulta));
        }

        // Publicar un viaje
        [HttpPost]
        public async Task<IActionResult> CrearViaje(
            ViajeTajamar viaje, [FromQuery] int idUsuario)
        {
            var coche = await _context.Coches
                .FindAsync(viaje.IdCoche);

            if (coche == null)
                return BadRequest("El coche no existe");

            if (coche.IdUsuario != idUsuario)
                return BadRequest("El coche no pertenece al usuario");

            if (!int.TryParse(coche.Capacidad, out int capacidad)
                || capacidad < 2 || capacidad > 5)
            {
                return BadRequest("El coche no tiene una capacidad válida");
            }

            if (string.IsNullOrWhiteSpace(viaje.Inicio) ||
                string.IsNullOrWhiteSpace(viaje.Destino))
            {
                return BadRequest("Debes indicar el origen y el destino");
            }

            if (!viaje.FechaViaje.HasValue ||
                !viaje.HoraSalida.HasValue)
            {
                return BadRequest("Debes indicar la fecha y la hora");
            }

            if (viaje.HoraSalida.Value < TimeSpan.Zero ||
                viaje.HoraSalida.Value >= TimeSpan.FromDays(1))
            {
                return BadRequest("La hora de salida no es válida");
            }

            if (viaje.TipoViaje != "IDA" &&
                viaje.TipoViaje != "VUELTA")
            {
                return BadRequest("El tipo debe ser IDA o VUELTA");
            }

            viaje.IdViaje = 0;
            viaje.Inicio = viaje.Inicio.Trim();
            viaje.Destino = viaje.Destino.Trim();

            _context.Viajes.Add(viaje);
            await _context.SaveChangesAsync();

            return Ok(viaje);
        }

        // Consultar los pasajeros de un viaje
        [HttpGet("{idViaje:int}/pasajeros")]
        public async Task<IActionResult> GetPasajeros(int idViaje)
        {
            bool existeViaje = await _context.Viajes
                .AnyAsync(v => v.IdViaje == idViaje);

            if (!existeViaje)
                return NotFound("El viaje no existe");

            var pasajeros = await (
                from p in _context.Pasajeros
                join u in _context.Usuarios
                    on p.IdUsuario equals u.IdUsuario
                where p.IdViaje == idViaje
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

        // Obtener información completa de los viajes
        private async Task<List<ViajeDetalle>> ObtenerViajes(
            IQueryable<ViajeTajamar> consulta)
        {
            var datos = await (
                from v in consulta
                join c in _context.Coches
                    on v.IdCoche equals c.IdCoche
                join u in _context.Usuarios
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

            List<ViajeDetalle> viajes = new List<ViajeDetalle>();

            foreach (var dato in datos)
            {
                bool capacidadValida =
                    int.TryParse(dato.Coche.Capacidad, out int capacidad)
                    && capacidad >= 2 && capacidad <= 5;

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
                    PlazasDisponibles =
                        Math.Max(0, capacidad - 1 - dato.Pasajeros)
                };

                viajes.Add(viaje);
            }

            return viajes;
        }

        [HttpGet("prueba")]
        public IActionResult Prueba()
        {
            return Ok("El controlador de viajes funciona");
        }
    }
}