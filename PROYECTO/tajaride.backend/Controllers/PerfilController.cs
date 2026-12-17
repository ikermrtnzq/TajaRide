using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;
using TajaRide.Api.Data;
using TajaRide.Api.Models;

namespace TajaRide.Api.Controllers;

[ApiController, Authorize, Route("api/perfil")]
[ResponseCache(NoStore = true)]
public class PerfilController(TajaRideContext db) : ControllerBase
{
    private int Actor => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Obtener()
    {
        var id = Actor;
        var perfil = await db.Perfiles.AsNoTracking().SingleOrDefaultAsync(p => p.IdUsuario == id)
            ?? new Perfil { IdUsuario = id };
        perfil.Avisos &= Categoria.Todas;
        var ahora = DateTime.Now;
        var hoy = ahora.Date;
        var hora = ahora.TimeOfDay;
        var viajes = from v in db.Viajes
                     join c in db.Coches on v.IdCoche equals c.IdCoche
                     where v.TipoViaje != "CANCELADO" && v.HoraSalida != null &&
                        (v.FechaViaje < hoy || v.FechaViaje == hoy && v.HoraSalida <= hora) &&
                        (c.IdUsuario == id || db.Pasajeros.Any(p => p.IdViaje == v.IdViaje && p.IdUsuario == id))
                     select c.IdUsuario;
        var datos = await viajes.GroupBy(_ => 1)
            .Select(g => new { Total = g.Count(), Conductor = g.Count(x => x == id) })
            .SingleOrDefaultAsync();
        int total = datos?.Total ?? 0, conductor = datos?.Conductor ?? 0;
        return Ok(new { perfil, total, conductor, pasajero = total - conductor });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Consultar(int id)
    {
        if (id == Actor) return await Obtener();
        var publico = await (
            from u in db.Personas
            join p in db.Perfiles on u.IdUsuario equals p.IdUsuario into perfiles
            from p in perfiles.DefaultIfEmpty()
            where u.IdUsuario == id
            select new
            {
                u.IdUsuario, u.Nombre, u.Apellidos, u.Imagen,
                Localidad = (p.Visibilidad & Visible.Localidad) != 0 ? p.Localidad : null,
                Descripcion = (p.Visibilidad & Visible.Descripcion) != 0 ? p.Descripcion : null,
                Preferencias = (p.Visibilidad & Visible.Preferencias) != 0 ? (int?)p.Preferencias : null
            }).SingleOrDefaultAsync();
        return publico == null ? NotFound() : Ok(publico);
    }

    public class Cambios
    {
        [MaxLength(80)] public string? Localidad { get; set; }
        [MaxLength(300)] public string? Descripcion { get; set; }
        [Required, Range(0, 63)] public int? Preferencias { get; set; }
        [Required, Range(0, 63)] public int? Avisos { get; set; }
        [Required, Range(0, 15)] public int? Visibilidad { get; set; }
        public IFormFile? Foto { get; set; }
        public bool QuitarFoto { get; set; }
    }

    [HttpPut, RequestSizeLimit(2_200_000)]
    public async Task<IActionResult> Guardar([FromForm] Cambios cambios)
    {
        if ((cambios.Preferencias & 6) == 6)
            return BadRequest("Elige entre conversar o viajar en silencio.");
        var id = Actor;
        string? foto = null;
        if (cambios.Foto != null)
        {
            foto = Procesar(cambios.Foto);
            if (foto == null) return BadRequest("Usa una foto JPG o PNG válida de hasta 2 MB y 12 megapíxeles.");
        }

        var perfil = await db.Perfiles.FindAsync(id);
        if (perfil == null)
        {
            perfil = new Perfil { IdUsuario = id };
            db.Perfiles.Add(perfil);
        }
        perfil.Localidad = cambios.Localidad?.Trim();
        perfil.Descripcion = cambios.Descripcion?.Trim();
        perfil.Preferencias = cambios.Preferencias!.Value;
        perfil.Avisos = (Categoria)cambios.Avisos!.Value & Categoria.Todas;
        perfil.Visibilidad = (Visible)cambios.Visibilidad!.Value;
        if (foto != null || cambios.QuitarFoto) perfil.Foto = foto;
        try
        {
            await db.SaveChangesAsync();
            return Ok(perfil);
        }
        catch (DbUpdateException)
        {
            return Conflict("No se pudo guardar el perfil. Actualiza la página y vuelve a intentarlo.");
        }
    }

    private static string? Procesar(IFormFile archivo)
    {
        if (archivo.Length is <= 0 or > 2097152) return null;
        using var entrada = archivo.OpenReadStream();
        using var codec = SKCodec.Create(entrada);
        if (codec == null || codec.EncodedFormat is not (SKEncodedImageFormat.Jpeg or SKEncodedImageFormat.Png)
            || (long)codec.Info.Width * codec.Info.Height > 12_000_000) return null;
        using var original = new SKBitmap(codec.Info.Width, codec.Info.Height);
        if (codec.GetPixels(original.Info, original.GetPixels()) != SKCodecResult.Success) return null;
        using var miniatura = new SKBitmap(256, 256);
        using var canvas = new SKCanvas(miniatura);
        canvas.Clear(SKColors.White);
        var lado = Math.Min(original.Width, original.Height);
        var x = (original.Width - lado) / 2;
        var y = (original.Height - lado) / 2;
        canvas.Translate(128, 128);
        canvas.RotateDegrees(codec.EncodedOrigin switch
        {
            SKEncodedOrigin.RightTop => 90, SKEncodedOrigin.LeftBottom => -90,
            SKEncodedOrigin.BottomRight => 180, _ => 0
        });
        using var imagen = SKImage.FromBitmap(original);
        canvas.DrawImage(imagen, SKRect.Create(x, y, lado, lado), SKRect.Create(-128, -128, 256, 256),
            new SKSamplingOptions(SKFilterMode.Linear));
        using var jpg = miniatura.Encode(SKEncodedImageFormat.Jpeg, 85);
        return "data:image/jpeg;base64," + Convert.ToBase64String(jpg.ToArray());
    }
}
