
import { Component, ElementRef, signal, ViewChild } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';

@Component({
    selector: 'app-login',
    standalone: false,
    templateUrl: './login.html',
    styleUrl: './login.css'
})
export class Login {

    @ViewChild("cajaemail") cajaemail!: ElementRef;
    @ViewChild("cajapwd") cajapwd!: ElementRef;

    readonly error = signal('');
    readonly cargando = signal(false);

    constructor(
        private _service: AuthService,
        private _router: Router
    ) {}

    public async iniciarSesion(): Promise<void> {
        if (this.cargando()) return;
        this.cargando.set(true);
        this.error.set('');
        const email = this.cajaemail.nativeElement.value.trim();
        const password = this.cajapwd.nativeElement.value;

        try {
            await this._service.iniciarSesionAsync(email, password);
            if (!await this._router.navigate(['/inicio'])) {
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
