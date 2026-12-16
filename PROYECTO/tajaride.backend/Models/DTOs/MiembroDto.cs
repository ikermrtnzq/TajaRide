namespace TajaRide.Api.Models.DTOs
{
    /// <summary>
    /// Información básica de un usuario para mostrarlo como miembro de un grupo.
    /// </summary>
    public class MiembroDto
    {
        public int IdUsuario { get; set; }
        public string? Nombre { get; set; }
        public string? Apellidos { get; set; }
        public string? Imagen { get; set; }
    }
}
