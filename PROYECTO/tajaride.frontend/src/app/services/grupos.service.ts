import { Injectable } from '@angular/core';
import { environment } from '../../environments/environment.development';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import {
    GrupoConIntegrantes,
    CrearGrupo,
    UnirseGrupo,
    ResponderSolicitud
} from '../models/grupo.model';

/// <summary>
/// Servicio que se comunica con el backend /api/grupos.
/// Sigue el mismo patrón que ServiceEventos:
///   - URL base desde environment
///   - HttpClient inyectado
///   - firstValueFrom + async/await (sin subscribes complejos)
/// </summary>
@Injectable()
export class GruposService {

    private url = environment.url; // "http://localhost:5163/"

    constructor(private _http: HttpClient) { }

    // ============================================================
    // GET /api/grupos
    // Devuelve TODOS los grupos de TODOS los eventos.
    // ============================================================
    async obtenerTodosLosGrupos(): Promise<GrupoConIntegrantes[]> {
        const endpoint = 'api/grupos';
        return firstValueFrom(
            this._http.get<GrupoConIntegrantes[]>(this.url + endpoint)
        );
    }

    // ============================================================
    // GET /api/grupos/evento/{idEvento}
    // Devuelve todos los grupos de un evento con sus integrantes.
    // ============================================================
    async obtenerGruposPorEvento(idEvento: string): Promise<GrupoConIntegrantes[]> {
        const endpoint = `api/grupos/evento/${idEvento}`;
        return firstValueFrom(
            this._http.get<GrupoConIntegrantes[]>(this.url + endpoint)
        );
    }

    // ============================================================
    // GET /api/grupos/{idGrupo}
    // Devuelve el detalle de un grupo concreto.
    // ============================================================
    async obtenerGrupoPorId(idGrupo: number): Promise<GrupoConIntegrantes> {
        const endpoint = `api/grupos/${idGrupo}`;
        return firstValueFrom(
            this._http.get<GrupoConIntegrantes>(this.url + endpoint)
        );
    }

    // ============================================================
    // POST /api/grupos
    // Crea un grupo nuevo. El creador queda como primer miembro.
    // ============================================================
    async crearGrupo(datos: CrearGrupo): Promise<GrupoConIntegrantes> {
        const endpoint = 'api/grupos';
        return firstValueFrom(
            this._http.post<GrupoConIntegrantes>(this.url + endpoint, datos)
        );
    }

    // ============================================================
    // POST /api/grupos/{idGrupo}/unirse
    // Envía una solicitud PENDIENTE de unión al grupo.
    // ============================================================
    async solicitarUnirse(idGrupo: number, datos: UnirseGrupo): Promise<void> {
        const endpoint = `api/grupos/${idGrupo}/unirse`;
        return firstValueFrom(
            this._http.post<void>(this.url + endpoint, datos)
        );
    }

    // ============================================================
    // PUT /api/grupos/{idGrupo}/solicitudes/{idUsuario}/responder
    // El creador acepta o rechaza una solicitud.
    // ============================================================
    async responderSolicitud(idGrupo: number, idUsuario: number, datos: ResponderSolicitud): Promise<void> {
        const endpoint = `api/grupos/${idGrupo}/solicitudes/${idUsuario}/responder`;
        return firstValueFrom(
            this._http.put<void>(this.url + endpoint, datos)
        );
    }

    // ============================================================
    // DELETE /api/grupos/{idGrupo}/abandonar/{idUsuario}
    // Un usuario abandona el grupo.
    // ============================================================
    async abandonarGrupo(idGrupo: number, idUsuario: number): Promise<void> {
        const endpoint = `api/grupos/${idGrupo}/abandonar/${idUsuario}`;
        return firstValueFrom(
            this._http.delete<void>(this.url + endpoint)
        );
    }
}