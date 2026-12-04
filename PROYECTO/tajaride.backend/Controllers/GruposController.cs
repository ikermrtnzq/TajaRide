using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;
using TajaRide.Api.Models;

namespace TajaRide.Api.Controllers{
    [ApiController]
    [Route("api/[controller]")]
    public class GruposController : ControllerBase{
        private readonly TajaRideContext _context;

        public GruposController(TajaRideContext context){
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetGrupos(){
            List<GrupoTajamar> grupos = await _context.Grupos.ToListAsync();
            return Ok(grupos);
        }
        [HttpGet("prueba")]
        public IActionResult Prueba(){
            return Ok("El controlador de usuarios funciona");
        }
    }
}