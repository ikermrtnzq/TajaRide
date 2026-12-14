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
            return Ok(await _context.Coches.ToListAsync());
        }

        [HttpGet("usuario/{idUsuario}")]
        public async Task<IActionResult> GetCochesUsuario(int idUsuario)
        {
            var coches = await _context.Coches
                .Where(c => c.IdUsuario == idUsuario)
                .ToListAsync();

            return Ok(coches);
        }

        [HttpPost]
        public async Task<IActionResult> CrearCoche(CocheTajamar coche)
        {
            bool existeUsuario = await _context.Usuarios
                .AnyAsync(u => u.IdUsuario == coche.IdUsuario);

            if (!existeUsuario)
            {
                return BadRequest("El usuario no existe");
            }

            if (!int.TryParse(coche.Capacidad, out int capacidad)
                || capacidad < 2 || capacidad > 5)
            {
                return BadRequest("La capacidad debe estar entre 2 y 5 plazas");
            }

            coche.IdCoche = 0;
            coche.Capacidad = capacidad.ToString();

            _context.Coches.Add(coche);
            await _context.SaveChangesAsync();

            return Ok(coche);
        }
    }
}