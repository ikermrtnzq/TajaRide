namespace TajaRide.Api.Models.DTOs
{
    /// <summary>
    /// Body para PUT /api/grupos/{idGrupo}/solicitudes/{idUsuario}/responder
    /// accion: "aceptar" | "rechazar"
    /// </summary>
    public class ResponderSolicitudDto
    {
        public string Accion { get; set; } = null!;
        public int IdUsuarioCreador { get; set; }
    }
}