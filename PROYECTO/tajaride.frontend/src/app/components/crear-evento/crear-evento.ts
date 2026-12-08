import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { ServiceEventos } from '../../services/eventos.service';
import { Evento } from '../../models/Evento';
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

    constructor(
        private _router: Router,
        private _service: ServiceEventos
    ) {}

    public volverEventos(): void {
        this._router.navigate(['/eventos']);
    }

    public async crearEvento(): Promise<void> {
        let evento = new Evento(
            crypto.randomUUID(),
            this.nombreEvento,
            this.capacidadEvento.toString(),
            this.localizacionEvento,
            new Date(this.fechaEvento),
            this.organizadorEvento,
            this.costeEvento,
            this.grupoEvento
        );

        await this._service.crearEventoAsync(evento);
        this._router.navigate(['/eventos']);
    }
}