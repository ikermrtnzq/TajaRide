using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using TajaRide.Api.Data;
using TajaRide.Api.Models;
using TajaRide.Api.Notificaciones;

namespace TajaRide.Api.Controllers;

[ApiController, Authorize, Route("api/notificaciones")]
[ResponseCache(NoStore = true)]
public class NotificacionesController(TajaRideContext db, Avisos avisos, IConfiguration config) : ControllerBase
{
    private int Actor => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private IQueryable<Notificacion> Mias => db.Notificaciones.Where(n => n.IdUsuario == Actor && n.Tipo != "MENSAJE");

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var items = await Mias.OrderBy(n => n.Leida).ThenByDescending(n => n.IdNotificacion)
            .Take(100).Select(n => new { n.IdNotificacion, n.Titulo, n.Tipo, n.Mensaje,
                n.FechaCreacion, n.UrlDestino, n.Leida }).ToListAsync();
        return Ok(new { items, pendientes = await Mias.CountAsync(n => !n.Leida),
            clave = config["Vapid:PublicKey"] });
    }

    [HttpPut("leidas/{id:int?}")]
    public async Task<IActionResult> Leer(int? id)
    {
        var cambios = await Mias.Where(n => !n.Leida && (!id.HasValue || n.IdNotificacion == id))
            .ExecuteUpdateAsync(set => set.SetProperty(n => n.Leida, true));
        if (cambios > 0) await avisos.Actualizar(Actor);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        if (await Mias.Where(n => n.IdNotificacion == id).ExecuteDeleteAsync() > 0)
            await avisos.Actualizar(Actor);
        return NoContent();
    }

    public record Registro([MaxLength(1600)] string Endpoint, [MaxLength(100)] string P256dh,
        [MaxLength(32)] string Auth);

    [HttpPost("push")]
    public async Task<IActionResult> Registrar(Registro datos)
    {
        if (!EnviosPush.Permitido(datos.Endpoint)) return BadRequest();
        try
        {
            var key = WebEncoders.Base64UrlDecode(datos.P256dh);
            if (key.Length != 65 || key[0] != 4 || WebEncoders.Base64UrlDecode(datos.Auth).Length != 16)
                return BadRequest();
        }
        catch (FormatException) { return BadRequest(); }

        var s = await db.Suscripciones.SingleOrDefaultAsync(x => x.Endpoint == datos.Endpoint);
        if (s == null)
        {
            s = new SuscripcionPush { Endpoint = datos.Endpoint, Auth = datos.Auth, P256dh = datos.P256dh };
            db.Suscripciones.Add(s);
        }
        else if (s.IdUsuario != Actor || s.Auth != datos.Auth || s.P256dh != datos.P256dh)
            return Conflict();
        s.IdUsuario = Actor;
        s.Activa = true;
        s.FechaRegistro = DateTime.UtcNow;
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict(); }
        return NoContent();
    }

    [HttpPost("push/baja")]
    public async Task<IActionResult> Baja([FromBody] Registro datos)
    {
        await db.Suscripciones.Where(s => s.IdUsuario == Actor && s.Endpoint == datos.Endpoint
            && s.Auth == datos.Auth).ExecuteDeleteAsync();
        return NoContent();
    }
}
