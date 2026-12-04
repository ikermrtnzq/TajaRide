using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;
using TajaRide.Api.Models;

namespace TajaRide.Api.Controllers{
    [ApiController]
    [Route("api/[controller]")]
    public class EventosController : ControllerBase{
        private readonly TajaRideContext _context;

        public EventosController(TajaRideContext context){
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetEventos(){
            List<EventoTajamar> eventos = await _context.Eventos.ToListAsync();
            return Ok(eventos);
        }

        [HttpGet("prueba")]
        public IActionResult Prueba(){
            return Ok("El controlador de eventos funciona");
        }
    }
}