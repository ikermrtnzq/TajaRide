using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;
using TajaRide.Api.Models;
using TajaRide.Api.Notificaciones;

namespace TajaRide.Api.Controllers;

[ApiController, Authorize, Route("api/chat"), ResponseCache(NoStore = true)]
public class ChatController(TajaRideContext db, Conversaciones chats, Mensajes mensajes) : ControllerBase
{
    private int Actor => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private Task<Conversacion?> Buscar(int id) => chats.Propias(Actor).SingleOrDefaultAsync(c => c.IdConversacion == id);

    [HttpGet] public Task<IEnumerable<Hilo>> Lista() => chats.Lista(Actor);
    [HttpGet("pendientes")] public Task<int> Pendientes() => mensajes.Pendientes(Actor);

    [HttpPost("abrir")]
    public async Task<IActionResult> Abrir(Pareja pareja) =>
        await chats.Abrir(Actor, pareja) is int id ? Ok(id) : Forbid();

    [HttpGet("{id:int}/participantes")]
    public async Task<IActionResult> Participantes(int id)
    {
        var c = await Buscar(id);
        if (c == null) return Forbid();
        return Ok(await db.Usuarios.Where(u => u.IdUsuario == c.IdConductor || u.IdUsuario == c.IdPasajero)
            .Select(u => new { u.IdUsuario, u.Nombre, conductor = u.IdUsuario == c.IdConductor }).ToListAsync());
    }

    [HttpGet("{id:int}/mensajes")]
    public async Task<IActionResult> Historial(int id, int? antes = null)
    {
        if (await Buscar(id) == null) return Forbid();
        return Ok(await db.Mensajes.Where(m => m.IdConversacion == id && (!antes.HasValue || m.IdMensaje < antes))
            .OrderByDescending(m => m.IdMensaje).Take(40).ToListAsync());
    }

    [HttpPost("{id:int}/mensajes")]
    public async Task<IActionResult> Enviar(int id, EnviarMensaje entrada)
    {
        var (estado, m) = await mensajes.Enviar(Actor, id, entrada.Contenido);
        return m == null ? StatusCode(estado) : Ok(m);
    }

    [HttpPut("{id:int}/leidos/{hasta:int}")]
    public async Task<IActionResult> Leer(int id, int hasta)
    {
        var c = await Buscar(id);
        if (c == null) return Forbid();
        await mensajes.Leer(Actor, c, hasta);
        return NoContent();
    }
}
