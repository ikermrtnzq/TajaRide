namespace TajaRide.Api.Models.DTOs
{
    /// <summary>
    /// Datos que el frontend envía para CREAR un grupo nuevo.
    /// </summary>
    public class CrearGrupoDto
    {
        /// <summary>ID del evento al que se asocia el grupo.</summary>
        public string IdEvento { get; set; } = null!;

        /// <summary>Nombre descriptivo del grupo (ej. "Amigos de clase").</summary>
        public string NombreGrupo { get; set; } = null!;

        /// <summary>Límite máximo de integrantes (mínimo 2).</summary>
        public int TamanoGrupo { get; set; }

        /// <summary>ID del usuario que crea el grupo (quedará como primer miembro).</summary>
        public int IdUsuario { get; set; }
    }
}
