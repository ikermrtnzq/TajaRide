using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;
using TajaRide.Api.Models;

namespace TajaRide.Api.Controllers{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase{
        private readonly TajaRideContext _context;

        public UsuariosController(TajaRideContext context){
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsuarios(){
            List<UsuarioTajamar> usuarios = await _context.Usuarios.ToListAsync();
            return Ok(usuarios);
        }
        [HttpGet("prueba")]
        public IActionResult Prueba(){
            return Ok("El controlador de usuarios funciona");
        }
    }
}