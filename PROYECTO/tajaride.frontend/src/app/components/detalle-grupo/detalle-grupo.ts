import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { GruposService } from '../../services/grupos.service';
import { SesionUsuarioService } from '../../services/sesion-usuario.service';
import { GrupoConIntegrantes } from '../../models/grupo.model';

/// <summary>
/// Componente que muestra el detalle de UN grupo concreto.
/// Se accede por ruta: /detalle-grupo/{idGrupo}
///
/// Muestra:
///   - Nombre del grupo
///   - Evento al que pertenece (nombre, fecha, localización)
///   - Quién lo creó
///   - Todos los integrantes aceptados
///   - Solicitudes pendientes (con botones Aceptar/Rechazar si soy creador)
///   - Plazas disponibles
///   - Botón para solicitar unirse o abandonar
/// </summary>
@Component({
    selector: 'app-detalle-grupo',
    standalone: false,
    templateUrl: './detalle-grupo.html',
    styleUrl: './detalle-grupo.css'
})
export class DetalleGrupo implements OnInit {

    public grupo: GrupoConIntegrantes | null = null;
    public cargando: boolean = true;
    public error: string = '';
    public mensajeExito: string = '';

    public idUsuarioActual: number | null = null;

    constructor(
        private _activatedRoute: ActivatedRoute,
        private _router: Router,
        private _service: GruposService,
        private _sesion: SesionUsuarioService,
        private _cdr: ChangeDetectorRef
    ) { }

    async ngOnInit(): Promise<void> {
        // El login real (TajaRideAuth) deja un 'token' en sessionStorage;
        // el servicio lo resuelve contra la API de Tajamar para dar el idUsuario real.
        this.idUsuarioActual = await this._sesion.obtenerIdUsuario();

        // Obtener el idGrupo de la URL: /detalle-grupo/5
        const idGrupo = this._activatedRoute.snapshot.paramMap.get('idGrupo');
        if (!idGrupo) {
            this.error = 'Falta el ID del grupo en la URL.';
            this.cargando = false;
            this._cdr.detectChanges();
            return;
        }

        try {
            this.grupo = await this._service.obtenerGrupoPorId(parseInt(idGrupo, 10));
        } catch {
            this.error = 'No se pudo cargar el grupo. Verifica que el backend esté corriendo.';
        }

        this.cargando = false;
        this._cdr.detectChanges();
    }

    // --- ACCIONES ---

    // Envía una solicitud de unión al grupo
    async solicitarUnirse(): Promise<void> {
        if (!this.grupo) return;
        if (!this.idUsuarioActual) {
            this.error = 'Inicia sesión para poder solicitar la unión al grupo.';
            this._cdr.detectChanges();
            return;
        }

        try {
            await this._service.solicitarUnirse(this.grupo.idGrupo, {
                idUsuario: this.idUsuarioActual
            });
            this.mensajeExito = 'Solicitud enviada al creador del grupo.';
            setTimeout(() => this.mensajeExito = '', 3000);
            await this.recargar();
        } catch (err: any) {
            this.error = err?.error?.mensaje || 'Error al enviar la solicitud.';
        }
    }

    // Abandona el grupo (solo miembros ACEPTADOS)
    async abandonar(): Promise<void> {
        if (!this.grupo) return;
        if (!this.idUsuarioActual) {
            this.error = 'Inicia sesión para poder abandonar el grupo.';
            this._cdr.detectChanges();
            return;
        }

        try {
            await this._service.abandonarGrupo(this.grupo.idGrupo, this.idUsuarioActual);

            // Si éramos el creador, el grupo ya no existe -> volver a la lista
            if (this.grupo.creador?.idUsuario === this.idUsuarioActual) {
                this._router.navigate(['/grupos']);
                return;
            }

            await this.recargar();
        } catch (err: any) {
            this.error = err?.error?.mensaje || 'Error al abandonar el grupo.';
        }
    }

    // El creador acepta una solicitud pendiente
    async aceptarSolicitud(idUsuarioSolicitud: number): Promise<void> {
        if (!this.grupo) return;
        if (!this.idUsuarioActual) {
            this.error = 'Inicia sesión para poder responder a la solicitud.';
            this._cdr.detectChanges();
            return;
        }

        try {
            await this._service.responderSolicitud(this.grupo.idGrupo, idUsuarioSolicitud, {
                accion: 'aceptar',
                idUsuarioCreador: this.idUsuarioActual
            });
            this.mensajeExito = 'Solicitud aceptada.';
            setTimeout(() => this.mensajeExito = '', 3000);
            await this.recargar();
        } catch (err: any) {
            this.error = err?.error?.mensaje || 'Error al aceptar la solicitud.';
        }
    }

    // El creador rechaza una solicitud pendiente
    async rechazarSolicitud(idUsuarioSolicitud: number): Promise<void> {
        if (!this.grupo) return;
        if (!this.idUsuarioActual) {
            this.error = 'Inicia sesión para poder responder a la solicitud.';
            this._cdr.detectChanges();
            return;
        }

        try {
            await this._service.responderSolicitud(this.grupo.idGrupo, idUsuarioSolicitud, {
                accion: 'rechazar',
                idUsuarioCreador: this.idUsuarioActual
            });
            this.mensajeExito = 'Solicitud rechazada.';
            setTimeout(() => this.mensajeExito = '', 3000);
            await this.recargar();
        } catch (err: any) {
            this.error = err?.error?.mensaje || 'Error al rechazar la solicitud.';
        }
    }

    // Recarga el grupo desde el backend
    private async recargar(): Promise<void> {
        if (!this.grupo) return;
        this.grupo = await this._service.obtenerGrupoPorId(this.grupo.idGrupo);
        this._cdr.detectChanges();
    }

    // --- HELPERS ---

    public estaDentro(): boolean {
        if (!this.grupo || !this.idUsuarioActual) return false;
        return this.grupo.integrantes.some(m => m.idUsuario === this.idUsuarioActual);
    }

    public esCreador(): boolean {
        if (!this.grupo || !this.idUsuarioActual) return false;
        return this.grupo.creador?.idUsuario === this.idUsuarioActual;
    }

    public tieneSolicitudesPendientes(): boolean {
        if (!this.grupo) return false;
        return this.grupo.solicitudesPendientes?.length > 0;
    }

    // ¿El usuario ACTUAL tiene una solicitud de unión pendiente a este grupo?
    public esSolicitudPendiente(): boolean {
        if (!this.grupo || !this.idUsuarioActual) return false;
        return this.grupo.solicitudesPendientes?.some(s => s.idUsuario === this.idUsuarioActual) ?? false;
    }

    public volver(): void {
        if (this.grupo) {
            // Volver a la lista del evento si hay uno, si no a la lista global
            if (this.grupo.idEvento) {
                this._router.navigate(['/grupos-evento', this.grupo.idEvento]);
            } else {
                this._router.navigate(['/grupos']);
            }
        } else {
            window.history.back();
        }
    }
}