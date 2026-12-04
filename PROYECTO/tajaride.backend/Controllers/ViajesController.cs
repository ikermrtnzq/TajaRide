using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;
using TajaRide.Api.Models;

namespace TajaRide.Api.Controllers{

    [ApiController]
    [Route("api/[controller]")]
    public class ViajesController : ControllerBase{

        private readonly TajaRideContext _context;

        public ViajesController(TajaRideContext context){
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetViajes(){

            List<ViajeTajamar> viajes =
                await _context.Viajes.ToListAsync();

            return Ok(viajes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> FindViaje(int id){

            ViajeTajamar? viaje =
                await _context.Viajes.FindAsync(id);

            if(viaje == null){
                return NotFound("El viaje no existe");
            }

            return Ok(viaje);
        }

        [HttpGet("prueba")]
        public IActionResult Prueba(){
            return Ok("El controlador de viajes funciona");
        }
    }
}