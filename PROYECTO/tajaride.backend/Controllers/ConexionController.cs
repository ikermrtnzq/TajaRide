using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;

namespace TajaRide.Api.Controllers{
    [ApiController]
    [Route("api/[controller]")]
    public class ConexionController : ControllerBase{
        private readonly TajaRideContext _context;

        public ConexionController(TajaRideContext context){
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> ComprobarConexion(){
            try{
                bool conectado = await _context.Database.CanConnectAsync();
                if (conectado){
                    return Ok("Conexión con SQL DEVELOPER correcta");
                }
                return StatusCode(500, "No se ha podido conectar con la base de datos");
            }
            catch (Exception ex){
                return StatusCode(500, ex.Message);
            }
        }
    }
}