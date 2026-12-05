import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
    selector: 'app-crear-evento',
    standalone: false,
    templateUrl: './crear-evento.html',
    styleUrl: './crear-evento.css'
})
export class CrearEvento {

    public nombreEvento: string = '';
    public localizacionEvento: string = '';
    public fechaEvento: string = '';
    public capacidadEvento: number = 1;
    public organizadorEvento: string = '';
    public costeEvento: string = '';
    public grupoEvento: boolean = false;

    constructor(private _router: Router) {}

    public volverEventos(): void {
        this._router.navigate(['/eventos']);
    }

    public crearEvento(): void {
        // Aquí conectaremos el servicio para guardar el evento.
    }
}