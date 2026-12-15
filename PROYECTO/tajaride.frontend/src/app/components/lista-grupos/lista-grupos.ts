import { ChangeDetectorRef, Component, Input, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { GruposService } from '../../services/grupos.service';
import { SesionUsuarioService } from '../../services/sesion-usuario.service';
import { GrupoConIntegrantes, CrearGrupo } from '../../models/grupo.model';

/// <summary>
/// Componente que muestra la lista de grupos.
/// Se usa de tres formas:
///   1. Por @Input(): <app-lista-grupos [idEvento]="evento.idEvento" />
///   2. Por ruta /grupos-evento/{idEvento}  → solo grupos de ese evento
///   3. Por ruta /grupos                     → TODOS los grupos de la plataforma
/// </summary>
@Component({
    selector: 'app-lista-grupos',
    standalone: false,
    templateUrl: './lista-grupos.html',
    styleUrl: './lista-grupos.css'
})
export class ListaGrupos implements OnInit {

    // --- INPUT: puede recibir el idEvento desde el componente padre ---
    @Input() idEvento!: string;

    // --- Datos del componente ---
    public grupos: GrupoConIntegrantes[] = [];
    public cargando: boolean = true;
    public mensajeError: string = '';

    // --- Formulario de creación de grupo (solo visible cuando hay idEvento) ---
    public nombreGrupo: string = '';
    public tamanoGrupo: number = 4;
    public creacionOk: boolean = false;

    // --- Usuario actual (de la sesión) ---
    public idUsuarioActual: number | null = null;

    // Indica si estamos en vista global (todos los grupos) o vista por evento
    public esVistaGlobal: boolean = false;

    constructor(
        private _service: GruposService,
        private _sesion: SesionUsuarioService,
        private _router: Router,
        private _activatedRoute: ActivatedRoute,
        private _cdr: ChangeDetectorRef
    ) { }

    async ngOnInit(): Promise<void> {
        // El login real (TajaRideAuth) deja un 'token' en sessionStorage;
        // el servicio lo resuelve contra la API de Tajamar para dar el idUsuario real.
        this.idUsuarioActual = await this._sesion.obtenerIdUsuario();

        // Si no se recibió por @Input(), intentar leer el parámetro de la ruta
        // (ej: /grupos-evento/EVT2026 → :idEvento = 'EVT2026')
        if (!this.idEvento) {
            const param = this._activatedRoute.snapshot.paramMap.get('idEvento');
            if (param) {
                this.idEvento = param;
            }
        }

        // Si no hay idEvento → vista global (todos los grupos)
        this.esVistaGlobal = !this.idEvento;

        await this.cargarGrupos();
        this._cdr.detectChanges();
    }

    // Carga los grupos según el modo: global o por evento
    private async cargarGrupos(): Promise<void> {
        this.cargando = true;
        this.mensajeError = '';

        try {
            if (this.esVistaGlobal) {
                this.grupos = await this._service.obtenerTodosLosGrupos();
            } else {
                this.grupos = await this._service.obtenerGruposPorEvento(this.idEvento);
            }
        } catch {
            this.mensajeError = 'No se pudieron cargar los grupos. Revisa que el backend esté corriendo.';
        }

        this.cargando = false;
        this._cdr.detectChanges();
    }

    // --- ACCIONES ---

    // Crea un grupo nuevo (solo disponible en vista por evento)
    async crearGrupo(): Promise<void> {
        if (!this.idUsuarioActual) {
            this.mensajeError = 'Inicia sesión para poder crear un grupo.';
            return;
        }

        if (this.nombreGrupo.trim() === '') {
            this.mensajeError = 'Escribe un nombre para el grupo.';
            return;
        }

        try {
            const datos: CrearGrupo = {
                idEvento: this.idEvento,
                nombreGrupo: this.nombreGrupo.trim(),
                tamanoGrupo: this.tamanoGrupo,
                idUsuario: this.idUsuarioActual
            };

            await this._service.crearGrupo(datos);

            this.nombreGrupo = '';
            this.tamanoGrupo = 4;
            this.creacionOk = true;
            setTimeout(() => this.creacionOk = false, 3000);

            await this.cargarGrupos();
        } catch (err: any) {
            const body = err?.error;
            this.mensajeError = body?.mensaje || 'Error al crear el grupo.';
        }
    }

    // Envía una solicitud de unión al grupo
    async unirseAGrupo(idGrupo: number): Promise<void> {
        if (!this.idUsuarioActual) {
            this.mensajeError = 'Inicia sesión para poder solicitar la unión al grupo.';
            return;
        }

        try {
            await this._service.solicitarUnirse(idGrupo, { idUsuario: this.idUsuarioActual });
            await this.cargarGrupos();
        } catch (err: any) {
            const body = err?.error;
            this.mensajeError = body?.mensaje || 'Error al enviar la solicitud.';
        }
    }

    // Abandona el usuario actual el grupo
    async abandonarGrupo(idGrupo: number): Promise<void> {
        if (!this.idUsuarioActual) {
            this.mensajeError = 'Inicia sesión para poder abandonar el grupo.';
            return;
        }

        try {
            await this._service.abandonarGrupo(idGrupo, this.idUsuarioActual);
            await this.cargarGrupos();
        } catch (err: any) {
            const body = err?.error;
            this.mensajeError = body?.mensaje || 'Error al abandonar el grupo.';
        }
    }

    // Acepta una solicitud pendiente (solo creador)
    async aceptarSolicitud(idGrupo: number, idUsuarioSolicitud: number): Promise<void> {
        if (!this.idUsuarioActual) return;
        try {
            await this._service.responderSolicitud(idGrupo, idUsuarioSolicitud, {
                accion: 'aceptar',
                idUsuarioCreador: this.idUsuarioActual
            });
            await this.cargarGrupos();
        } catch (err: any) {
            const body = err?.error;
            this.mensajeError = body?.mensaje || 'Error al aceptar la solicitud.';
        }
    }

    // Rechaza una solicitud pendiente (solo creador)
    async rechazarSolicitud(idGrupo: number, idUsuarioSolicitud: number): Promise<void> {
        if (!this.idUsuarioActual) return;
        try {
            await this._service.responderSolicitud(idGrupo, idUsuarioSolicitud, {
                accion: 'rechazar',
                idUsuarioCreador: this.idUsuarioActual
            });
            await this.cargarGrupos();
        } catch (err: any) {
            const body = err?.error;
            this.mensajeError = body?.mensaje || 'Error al rechazar la solicitud.';
        }
    }

    // --- HELPERS PARA LA PLANTILLA ---

    public estaDentro(idGrupo: number): boolean {
        if (!this.idUsuarioActual) return false;
        const grupo = this.grupos.find(g => g.idGrupo === idGrupo);
        if (!grupo) return false;
        return grupo.integrantes.some(m => m.idUsuario === this.idUsuarioActual);
    }

    public estaLleno(grupo: GrupoConIntegrantes): boolean {
        return grupo.plazasLibres <= 0;
    }

    public esCreador(idGrupo: number): boolean {
        if (!this.idUsuarioActual) return false;
        const grupo = this.grupos.find(g => g.idGrupo === idGrupo);
        return grupo?.creador?.idUsuario === this.idUsuarioActual;
    }

    public tieneSolicitudesPendientes(grupo: GrupoConIntegrantes): boolean {
        return grupo.solicitudesPendientes?.length > 0;
    }

    // ¿El usuario ACTUAL tiene una solicitud de unión pendiente a este grupo?
    public tieneSolicitudPendiente(grupo: GrupoConIntegrantes): boolean {
        if (!this.idUsuarioActual) return false;
        return grupo.solicitudesPendientes?.some(s => s.idUsuario === this.idUsuarioActual) ?? false;
    }

    public irADetalle(idGrupo: number): void {
        this._router.navigate(['/detalle-grupo', idGrupo]);
    }
}