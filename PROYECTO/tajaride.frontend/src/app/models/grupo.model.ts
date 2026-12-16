// ============================================================
// MODELOS DEL MÓDULO DE GRUPOS
// Estos interfaces representan los datos que el backend
// (GruposController) devuelve en formato JSON.
// ============================================================

/// Información básica de un usuario (miembro de un grupo).
export interface Miembro {
    idUsuario: number;
    nombre: string;
    apellidos: string;
    imagen: string;
}

/// Representación completa de un grupo con sus integrantes.
/// Se devuelve en:
///   GET /api/grupos                       (como array)
///   GET /api/grupos/evento/{idEvento}     (como array)
///   GET /api/grupos/{idGrupo}             (como objeto único)
export interface GrupoConIntegrantes {
    idGrupo: number;
    idEvento: string;
    nombreGrupo: string;
    tamanoGrupo: number;

    // Datos del evento al que pertenece
    nombreEvento: string;
    fechaEvento: string | null;
    localizacionEvento: string | null;

    // Puede llegar como null desde el backend; usar '?.' en las plantillas.
    creador: Miembro | null;
    integrantes: Miembro[];
    plazasLibres: number;

    // Solicitudes pendientes de aceptación (estado = 'PENDIENTE')
    solicitudesPendientes: Miembro[];
}

/// Datos para CREAR un grupo nuevo (se envía en POST /api/grupos).
export interface CrearGrupo {
    idEvento: string;
    nombreGrupo: string;
    tamanoGrupo: number;
    idUsuario: number;
}

/// Datos para UNIRSE a un grupo (se envía en POST /api/grupos/{id}/unirse).
export interface UnirseGrupo {
    idUsuario: number;
}

/// Body para responder a una solicitud (PUT /api/grupos/{id}/solicitudes/{idUsuario}/responder).
export interface ResponderSolicitud {
    accion: 'aceptar' | 'rechazar';
    idUsuarioCreador: number;
}