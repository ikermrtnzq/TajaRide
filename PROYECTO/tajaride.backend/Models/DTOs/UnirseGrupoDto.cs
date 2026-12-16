namespace TajaRide.Api.Models.DTOs
{
    /// <summary>
    /// Datos que el frontend envía para QUE UN USUARIO SE UNA a un grupo.
    /// </summary>
    public class UnirseGrupoDto
    {
        /// <summary>ID del usuario que quiere unirse al grupo.</summary>
        public int IdUsuario { get; set; }
    }
}
