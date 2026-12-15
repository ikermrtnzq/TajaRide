using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;
using TajaRide.Api.Models;

namespace TajaRide.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CochesController : ControllerBase
    {
        private readonly TajaRideContext _context;

        public CochesController(TajaRideContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetCoches()
        {
            var coches = await _context.Coches
                .AsNoTracking()
                .OrderBy(c => c.IdCoche)
                .ToListAsync();

            return Ok(coches);
        }

        [HttpGet("usuario/{idUsuario}")]
        public async Task<IActionResult> GetCochesUsuario(
            int idUsuario)
        {
            var coches = await _context.Coches
                .AsNoTracking()
                .Where(c => c.IdUsuario == idUsuario)
                .OrderBy(c => c.IdCoche)
                .ToListAsync();

            return Ok(coches);
        }

        [HttpPost]
        public async Task<IActionResult> CrearCoche(
            CocheTajamar coche)
        {
            if (coche.IdUsuario <= 0)
            {
                return BadRequest("Usuario no válido");
            }

            bool existeUsuario = await _context.Usuarios
                .AnyAsync(u => u.IdUsuario == coche.IdUsuario);

            if (!existeUsuario)
            {
                return BadRequest("El usuario no existe");
            }

            if (!int.TryParse(coche.Capacidad, out int capacidad)
                || capacidad < 2 || capacidad > 4)
            {
                return BadRequest(
                    "La capacidad debe estar entre 2 y 4 plazas");
            }

            string capacidadCoche = capacidad.ToString();

            using var transaccion =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            var cocheExistente = await _context.Coches
                .Where(c =>
                    c.IdUsuario == coche.IdUsuario &&
                    c.Capacidad == capacidadCoche)
                .OrderBy(c => c.IdCoche)
                .FirstOrDefaultAsync();

            if (cocheExistente != null)
            {
                await transaccion.CommitAsync();

                return Ok(cocheExistente);
            }

            coche.IdCoche = 0;
            coche.Capacidad = capacidadCoche;

            _context.Coches.Add(coche);

            await _context.SaveChangesAsync();

            await transaccion.CommitAsync();

            return Ok(coche);
        }
    }
}