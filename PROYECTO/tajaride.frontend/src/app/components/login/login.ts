
import { Component, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';

@Component({
    selector: 'app-login',
    standalone: false,
    templateUrl: './login.html',
    styleUrls: ['./login.css', './login-responsive.css']
})
export class Login {

    private readonly claveCorreo = 'tajaride.correo';
    readonly dominio = '@tajamar365.com';
    readonly error = signal('');
    readonly cargando = signal(false);
    correo = '';
    recordar = false;
    mostrarClave = false;

    constructor(
        private _service: AuthService,
        private _router: Router
    ) {
        try {
            this.correo = localStorage.getItem(this.claveCorreo) ?? '';
            this.recordar = !!this.correo;
        } catch {
            // Se puede iniciar sesión aunque el navegador bloquee el almacenamiento local.
        }
    }

    guardarCorreo(correo: string): void {
        try {
            if (correo) {
                localStorage.setItem(this.claveCorreo, correo);
            } else {
                localStorage.removeItem(this.claveCorreo);
            }
        } catch {
            this.recordar = false;
        }
    }

    public async iniciarSesion(password: string): Promise<void> {
        if (this.cargando()) return;
        const usuario = this.correo.trim().replace(/@tajamar365\.com$/i, '');
        if (!/^[^\s@]+$/.test(usuario)) {
            this.error.set('Escribe tu usuario o un correo que termine en ' + this.dominio + '.');
            return;
        }

        this.cargando.set(true);
        this.error.set('');

        try {
            await this._service.iniciarSesionAsync(usuario + this.dominio, password);
            if (this.recordar) this.guardarCorreo(usuario);
            const chat = Number(sessionStorage.getItem('chatPendiente'));
            sessionStorage.removeItem('chatPendiente');
            const viaje = Number(sessionStorage.getItem('viajePendiente'));
            sessionStorage.removeItem('viajePendiente');
            const navegacion = chat > 0 && Number.isSafeInteger(chat)
              ? this._router.navigate(['/chat'], {queryParams: {id: chat}})
              : viaje > 0 && Number.isSafeInteger(viaje)
              ? this._router.navigate(['/viajes'], { queryParams: { viaje } })
              : this._router.navigate(['/inicio']);
            if (!await navegacion) {
                this.error.set('No se pudo abrir la página de inicio.');
            }
        } catch (e) {
            if (e instanceof Error && e.message === 'Perfil no disponible') {
                this.error.set('Tajamar aceptó tus credenciales, pero no se pudo cargar tu perfil.');
            } else if (e instanceof HttpErrorResponse && e.status === 401) {
                this.error.set('Correo o contraseña incorrectos.');
            } else if (e instanceof HttpErrorResponse && e.status === 0) {
                this.error.set('No se pudo conectar con Tajamar. Vuelve a intentarlo.');
            } else {
                this.error.set('No se pudo completar el inicio de sesión. Inténtalo de nuevo.');
            }
        } finally {
            this.cargando.set(false);
        }
    }
}
