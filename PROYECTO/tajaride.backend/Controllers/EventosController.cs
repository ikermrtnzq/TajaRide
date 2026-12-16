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

        [HttpPost]
        public async Task<IActionResult> CrearEvento(EventoTajamar evento){
            //con esto obtengo los IDs de la bbdd
            List<string> ids = await _context.Eventos
                                .Select(e => e.IdEvento)
                                .ToListAsync();
            
            //obtengo el ultimo
            int ultimoId = ids
                .Select(id => int.Parse(id.Substring(3)))
                .DefaultIfEmpty(0)
                .Max();
                
            //incremento 1 el ID
            evento.IdEvento = "ev-" + (ultimoId + 1);

            _context.Eventos.Add(evento);
            await _context.SaveChangesAsync();

            return Ok(evento);
        }

        [HttpDelete("{idEvento}")]
        public async Task<IActionResult> BorrarEvento(string idEvento){
            EventoTajamar? evento = await _context.Eventos.FindAsync(idEvento);

            if(evento == null){
                return NotFound();
            }

            _context.Eventos.Remove(evento);
            await _context.SaveChangesAsync();
            
            return Ok();
        }

        [HttpGet("prueba")]
        public IActionResult Prueba(){
            return Ok("El controlador de eventos funciona");
        }
    }
}