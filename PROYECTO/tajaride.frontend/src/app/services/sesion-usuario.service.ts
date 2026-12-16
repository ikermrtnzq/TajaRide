import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../environments/environment.development';

/// <summary>
/// Servicio de sesión para el módulo de Grupos.
///
/// Está adaptado al LOGIN REAL del proyecto (TajaRideAuth / Iker):
///   - El login guarda en sessionStorage la clave 'token' (JWT de la API de Tajamar/Azure)
///     junto con 'role' e 'idrole'.
///   - El idUsuario NO se guarda directamente: se resuelve pidiendo el perfil
///     (GET api/Usuarios/Perfil con el Bearer token) y leyendo 'usuario.idUsuario',
///     exactamente el mismo patrón que usa el módulo de Viajes.
///
/// Con esto el módulo de Grupos obtiene el idUsuario REAL del usuario logueado
/// y queda listo para el merge con la rama que incluye el login.
/// </summary>
@Injectable()
export class SesionUsuarioService {

    // Claves que el login real guarda en sessionStorage.
    private readonly CLAVE_TOKEN = 'token';
    private readonly CLAVE_ROLE = 'role';
    private readonly CLAVE_IDROLE = 'idrole';

    // Fallback por si tras el merge el environment no expone urlTajamar.
    private readonly URL_TAJAMAR_POR_DEFECTO =
        'https://apicharlasalumnostajamartesting2026.azurewebsites.net/';

    // Caché del perfil para no repetir la llamada a la API en cada componente.
    private _idUsuario: number | null = null;
    private _nombre: string = '';
    private _cargaPerfil: Promise<void> | null = null;

    constructor(private _http: HttpClient) { }

    private get _urlTajamar(): string {
        const env = environment as any;
        return (env && env.urlTajamar) || this.URL_TAJAMAR_POR_DEFECTO;
    }

    /// ¿Hay una sesión activa? (el login real deja un 'token' en sessionStorage).
    estaLogueado(): boolean {
        return sessionStorage.getItem(this.CLAVE_TOKEN) !== null;
    }

    /// Devuelve el idUsuario REAL del usuario logueado, o null si no hay sesión.
    /// Resuelve el perfil una sola vez y lo cachea.
    obtenerIdUsuario(): Promise<number | null> {
        return this._asegurarPerfil().then(() => this._idUsuario);
    }

    /// Devuelve el nombre del usuario actual (o 'Usuario' si no se pudo cargar).
    obtenerNombre(): string {
        return this._nombre || 'Usuario';
    }

    /// Borra la sesión (logout): limpia las claves que dejó el login real.
    cerrarSesion(): void {
        sessionStorage.removeItem(this.CLAVE_TOKEN);
        sessionStorage.removeItem(this.CLAVE_ROLE);
        sessionStorage.removeItem(this.CLAVE_IDROLE);
        this._idUsuario = null;
        this._nombre = '';
        this._cargaPerfil = null;
    }

    // Pide el perfil (si aún no se pidió) y extrae idUsuario y nombre.
    private _asegurarPerfil(): Promise<void> {
        if (this._cargaPerfil) {
            return this._cargaPerfil;
        }

        const token = sessionStorage.getItem(this.CLAVE_TOKEN);
        if (!token) {
            this._idUsuario = null;
            this._nombre = '';
            this._cargaPerfil = Promise.resolve();
            return this._cargaPerfil;
        }

        this._cargaPerfil = (async () => {
            const cabeceras = new HttpHeaders({ Authorization: 'Bearer ' + token });
            try {
                const perfil = await firstValueFrom(
                    this._http.get<any>(this._urlTajamar + 'api/Usuarios/Perfil', {
                        headers: cabeceras,
                        timeout: 15000
                    })
                );

                const id = Number(perfil?.usuario?.idUsuario);
                this._idUsuario = Number.isSafeInteger(id) && id > 0 ? id : null;

                const nombre = (perfil?.usuario?.nombre || '').trim();
                const apellidos = (perfil?.usuario?.apellidos || '').trim();
                this._nombre = [nombre, apellidos].filter(Boolean).join(' ');
            } catch {
                this._idUsuario = null;
                this._nombre = '';
            }
        })();

        return this._cargaPerfil;
    }
}
