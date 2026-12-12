
import { Component, ElementRef, ViewChild } from '@angular/core';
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

    public error: string = '';

    constructor(
        private _service: AuthService,
        private _router: Router
    ) {}

    public async iniciarSesion(): Promise<void> {
        let email = this.cajaemail.nativeElement.value;
        let password = this.cajapwd.nativeElement.value;

        console.log(email);
        console.log(password);

        try {
            await this._service.iniciarSesionAsync(email, password);
            this._router.navigate(['/inicio']);
        }
        catch {
            this.error = 'Correo o contraseña incorrectos';
        }
    }
}
