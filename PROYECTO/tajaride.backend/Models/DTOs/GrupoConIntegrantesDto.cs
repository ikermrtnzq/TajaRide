namespace TajaRide.Api.Models.DTOs
{
    /// <summary>
    /// Representación completa de un grupo con sus integrantes.
    /// Se devuelve en GET /api/grupos, GET /api/grupos/evento/{idEvento} y GET /api/grupos/{idGrupo}.
    /// </summary>
    public class GrupoConIntegrantesDto
    {
        public int IdGrupo { get; set; }
        public string IdEvento { get; set; } = null!;
        public string? NombreGrupo { get; set; }
        public int TamanoGrupo { get; set; }

        /// <summary>Nombre del evento al que pertenece el grupo.</summary>
        public string? NombreEvento { get; set; }

        /// <summary>Fecha del evento.</summary>
        public DateTime? FechaEvento { get; set; }

        /// <summary>Localización del evento.</summary>
        public string? LocalizacionEvento { get; set; }

        /// <summary>Datos del creador del grupo.</summary>
        public MiembroDto? Creador { get; set; }

        /// <summary>Lista de miembros ACEPTADOS (incluye al creador).</summary>
        public List<MiembroDto> Integrantes { get; set; } = new();

        /// <summary>Plazas libres = tamanoGrupo - número de ACEPTADOS.</summary>
        public int PlazasLibres { get; set; }

        /// <summary>Solicitudes pendientes de aceptación (estado = 'PENDIENTE').</summary>
        public List<MiembroDto> SolicitudesPendientes { get; set; } = new();
    }
}