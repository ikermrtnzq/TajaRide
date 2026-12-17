using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;
using TajaRide.Api.Models;
using TajaRide.Api.Models.DTOs;

namespace TajaRide.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GruposController : ControllerBase
    {
        private readonly TajaRideContext _context;

        public GruposController(TajaRideContext context)
        {
            _context = context;
        }

        // ============================================================
        // GET /api/grupos
        // Devuelve TODOS los grupos de TODOS los eventos.
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> GetTodosLosGrupos()
        {
            var grupos = await _context.Grupos.ToListAsync();

            var idsEventos = grupos.Select(g => g.IdEvento).Where(e => e != null).Distinct().ToList();
            var eventos = await _context.Eventos
                .Where(e => idsEventos.Contains(e.IdEvento))
                .ToDictionaryAsync(e => e.IdEvento);

            List<GrupoConIntegrantesDto> resultado = new();
            foreach (var grupo in grupos)
            {
                resultado.Add(await ConstruirDtoGrupo(grupo, eventos));
            }

            return Ok(resultado);
        }

        // ============================================================
        // GET /api/grupos/evento/{idEvento}
        // Devuelve TODOS los grupos de UN evento concreto.
        // ============================================================
        [HttpGet("evento/{idEvento}")]
        public async Task<IActionResult> GetGruposPorEvento(string idEvento)
        {
            var evento = await _context.Eventos.FindAsync(idEvento);
            if (evento == null)
            {
                return NotFound(new { mensaje = $"El evento '{idEvento}' no existe." });
            }

            var grupos = await _context.Grupos
                .Where(g => g.IdEvento == idEvento)
                .ToListAsync();

            var eventos = new Dictionary<string, EventoTajamar> { [idEvento] = evento };

            List<GrupoConIntegrantesDto> resultado = new();
            foreach (var grupo in grupos)
            {
                resultado.Add(await ConstruirDtoGrupo(grupo, eventos));
            }

            return Ok(resultado);
        }

        // ============================================================
        // GET /api/grupos/{idGrupo}
        // Devuelve el detalle de UN grupo concreto.
        // ============================================================
        [HttpGet("{idGrupo}")]
        public async Task<IActionResult> GetGrupoPorId(int idGrupo)
        {
            var grupo = await _context.Grupos.FindAsync(idGrupo);
            if (grupo == null)
            {
                return NotFound(new { mensaje = $"El grupo con id {idGrupo} no existe." });
            }

            var eventos = await _context.Eventos
                .Where(e => e.IdEvento == grupo.IdEvento)
                .ToDictionaryAsync(e => e.IdEvento);

            var dto = await ConstruirDtoGrupo(grupo, eventos);
            return Ok(dto);
        }

        // ============================================================
        // POST /api/grupos
        // Crea un grupo nuevo. El creador queda como ACEPTADO.
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> CrearGrupo(CrearGrupoDto dto)
        {
            var evento = await _context.Eventos.FindAsync(dto.IdEvento);
            if (evento == null)
                return BadRequest(new { mensaje = "El evento no existe." });

            if (evento.GrupoEvento != true)
                return BadRequest(new { mensaje = "Este evento no admite grupos." });

            if (dto.TamanoGrupo < 2)
                return BadRequest(new { mensaje = "El grupo debe tener al menos 2 plazas." });

            var usuario = await _context.Usuarios.FindAsync(dto.IdUsuario);
            if (usuario == null)
                return BadRequest(new { mensaje = "El usuario creador no existe." });

            var nuevoGrupo = new GrupoTajamar
            {
                IdEvento = dto.IdEvento,
                NombreGrupo = dto.NombreGrupo,
                TamanoGrupo = dto.TamanoGrupo,
                IdUsuario = dto.IdUsuario
            };

            _context.Grupos.Add(nuevoGrupo);
            await _context.SaveChangesAsync();

            var primerMiembro = new MiembroGrupo
            {
                IdGrupo = nuevoGrupo.IdGrupo,
                IdUsuario = dto.IdUsuario,
                Estado = "ACEPTADO"
            };

            _context.MiembrosGrupo.Add(primerMiembro);
            await _context.SaveChangesAsync();

            var eventos = new Dictionary<string, EventoTajamar> { [dto.IdEvento] = evento };
            var dtoRespuesta = await ConstruirDtoGrupo(nuevoGrupo, eventos);

            return CreatedAtAction(nameof(GetGrupoPorId), new { idGrupo = nuevoGrupo.IdGrupo }, dtoRespuesta);
        }

        // ============================================================
        // POST /api/grupos/{idGrupo}/unirse
        // Crea una solicitud PENDIENTE de unión al grupo.
        // Solo el creador puede aceptarla.
        // ============================================================
        [HttpPost("{idGrupo}/unirse")]
        public async Task<IActionResult> UnirseAGrupo(int idGrupo, [FromBody] UnirseGrupoDto dto)
        {
            var grupo = await _context.Grupos.FindAsync(idGrupo);
            if (grupo == null)
                return NotFound(new { mensaje = "El grupo no existe." });

            var usuario = await _context.Usuarios.FindAsync(dto.IdUsuario);
            if (usuario == null)
                return BadRequest(new { mensaje = "El usuario no existe." });

            if (grupo.IdUsuario == dto.IdUsuario)
                return BadRequest(new { mensaje = "Ya eres el creador del grupo." });

            bool yaPendiente = await _context.MiembrosGrupo
                .AnyAsync(m => m.IdGrupo == idGrupo && m.IdUsuario == dto.IdUsuario && m.Estado == "PENDIENTE");
            if (yaPendiente)
                return BadRequest(new { mensaje = "Ya tienes una solicitud pendiente en este grupo." });

            bool yaAceptado = await _context.MiembrosGrupo
                .AnyAsync(m => m.IdGrupo == idGrupo && m.IdUsuario == dto.IdUsuario && m.Estado == "ACEPTADO");
            if (yaAceptado)
                return BadRequest(new { mensaje = "Ya eres miembro del grupo." });

            int aceptados = await _context.MiembrosGrupo
                .CountAsync(m => m.IdGrupo == idGrupo && m.Estado == "ACEPTADO");
            if (aceptados >= grupo.TamanoGrupo)
                return BadRequest(new { mensaje = "El grupo está lleno." });

            var nuevaSolicitud = new MiembroGrupo
            {
                IdGrupo = idGrupo,
                IdUsuario = dto.IdUsuario,
                Estado = "PENDIENTE"
            };

            _context.MiembrosGrupo.Add(nuevaSolicitud);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Solicitud enviada al creador del grupo." });
        }

        // ============================================================
        // PUT /api/grupos/{idGrupo}/solicitudes/{idUsuario}/responder
        // El creador acepta o rechaza una solicitud pendiente.
        // Body: { "accion": "aceptar" | "rechazar", "idUsuarioCreador": 123 }
        // ============================================================
        [HttpPut("{idGrupo}/solicitudes/{idUsuario}/responder")]
        public async Task<IActionResult> ResponderSolicitud(int idGrupo, int idUsuario, [FromBody] ResponderSolicitudDto dto)
        {
            var grupo = await _context.Grupos.FindAsync(idGrupo);
            if (grupo == null)
                return NotFound(new { mensaje = "El grupo no existe." });

            if (grupo.IdUsuario != dto.IdUsuarioCreador)
                return StatusCode(403, new { mensaje = "Solo el creador del grupo puede responder a las solicitudes." });

            var solicitud = await _context.MiembrosGrupo
                .FirstOrDefaultAsync(m => m.IdGrupo == idGrupo && m.IdUsuario == idUsuario && m.Estado == "PENDIENTE");
            if (solicitud == null)
                return BadRequest(new { mensaje = "No hay una solicitud pendiente de ese usuario." });

            if (dto.Accion == "aceptar")
            {
                int aceptados = await _context.MiembrosGrupo
                    .CountAsync(m => m.IdGrupo == idGrupo && m.Estado == "ACEPTADO");
                if (aceptados >= grupo.TamanoGrupo)
                    return BadRequest(new { mensaje = "El grupo está lleno. No se puede aceptar esta solicitud." });

                solicitud.Estado = "ACEPTADO";
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Solicitud aceptada. El usuario ya es miembro del grupo." });
            }
            else if (dto.Accion == "rechazar")
            {
                _context.MiembrosGrupo.Remove(solicitud);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Solicitud rechazada." });
            }

            return BadRequest(new { mensaje = "Acción inválida. Usa 'aceptar' o 'rechazar'." });
        }

        // ============================================================
        // DELETE /api/grupos/{idGrupo}/abandonar/{idUsuario}
        // Un miembro ACEPTADO abandona el grupo.
        // Si es el creador -> se elimina el grupo y todos sus miembros.
        // ============================================================
        [HttpDelete("{idGrupo}/abandonar/{idUsuario}")]
        public async Task<IActionResult> AbandonarGrupo(int idGrupo, int idUsuario)
        {
            var grupo = await _context.Grupos.FindAsync(idGrupo);
            if (grupo == null)
                return NotFound(new { mensaje = "El grupo no existe." });

            var miembro = await _context.MiembrosGrupo
                .FirstOrDefaultAsync(m => m.IdGrupo == idGrupo && m.IdUsuario == idUsuario);
            if (miembro == null)
                return BadRequest(new { mensaje = "Ese usuario no es miembro del grupo." });

            if (miembro.Estado != "ACEPTADO")
                return BadRequest(new { mensaje = "Solo los miembros aceptados pueden abandonar el grupo." });

            if (grupo.IdUsuario == idUsuario)
            {
                // CREADOR ABANDONA -> eliminar todos los miembros y el grupo.
                // Primero se persiste el borrado de MIEMBROSGRUPO (hijos) y
                // después el de GRUPOS (padre) para no violar la FK.
                var todosLosMiembros = await _context.MiembrosGrupo
                    .Where(m => m.IdGrupo == idGrupo)
                    .ToListAsync();

                _context.MiembrosGrupo.RemoveRange(todosLosMiembros);
                await _context.SaveChangesAsync();

                _context.Grupos.Remove(grupo);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Eras el creador: el grupo se ha eliminado junto con todos sus miembros." });
            }
            else
            {
                _context.MiembrosGrupo.Remove(miembro);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Has abandonado el grupo." });
            }
        }

        // ============================================================
        // MÉTODO PRIVADO: construye el DTO de un grupo
        // ============================================================
        private async Task<GrupoConIntegrantesDto> ConstruirDtoGrupo(
            GrupoTajamar grupo,
            Dictionary<string, EventoTajamar> eventos)
        {
            var miembros = await _context.MiembrosGrupo
                .Where(m => m.IdGrupo == grupo.IdGrupo)
                .ToListAsync();

            var idsUsuarios = miembros.Select(m => m.IdUsuario).Distinct().ToList();
            // El creador debe aparecer aunque no tenga fila en MIEMBROSGRUPO,
            // para que 'creador' nunca sea null en el DTO.
            if (!idsUsuarios.Contains(grupo.IdUsuario))
                idsUsuarios.Add(grupo.IdUsuario);
            var usuarios = await _context.Personas
                .Where(u => idsUsuarios.Contains(u.IdUsuario))
                .ToDictionaryAsync(u => u.IdUsuario);

            var aceptados = miembros.Where(m => m.Estado == "ACEPTADO").ToList();
            var pendientes = miembros.Where(m => m.Estado == "PENDIENTE").ToList();

            var integrantesDto = aceptados
                .Where(m => usuarios.ContainsKey(m.IdUsuario))
                .Select(m => new MiembroDto
                {
                    IdUsuario = m.IdUsuario,
                    Nombre = usuarios[m.IdUsuario].Nombre,
                    Apellidos = usuarios[m.IdUsuario].Apellidos,
                    Imagen = usuarios[m.IdUsuario].Imagen
                }).ToList();

            var pendientesDto = pendientes
                .Where(m => usuarios.ContainsKey(m.IdUsuario))
                .Select(m => new MiembroDto
                {
                    IdUsuario = m.IdUsuario,
                    Nombre = usuarios[m.IdUsuario].Nombre,
                    Apellidos = usuarios[m.IdUsuario].Apellidos,
                    Imagen = usuarios[m.IdUsuario].Imagen
                }).ToList();

            var creador = usuarios.ContainsKey(grupo.IdUsuario)
                ? new MiembroDto
                {
                    IdUsuario = grupo.IdUsuario,
                    Nombre = usuarios[grupo.IdUsuario].Nombre,
                    Apellidos = usuarios[grupo.IdUsuario].Apellidos,
                    Imagen = usuarios[grupo.IdUsuario].Imagen
                }
                : null;

            var evento = eventos.TryGetValue(grupo.IdEvento, out var ev) ? ev : null;

            return new GrupoConIntegrantesDto
            {
                IdGrupo = grupo.IdGrupo,
                IdEvento = grupo.IdEvento,
                NombreGrupo = grupo.NombreGrupo,
                TamanoGrupo = grupo.TamanoGrupo,
                NombreEvento = evento?.NombreEvento,
                FechaEvento = evento?.FechaEvento,
                LocalizacionEvento = evento?.LocalizacionEvento,
                Creador = creador,
                Integrantes = integrantesDto,
                PlazasLibres = grupo.TamanoGrupo - integrantesDto.Count,
                SolicitudesPendientes = pendientesDto
            };
        }
    }
}
