
import { Component, ElementRef, ViewChild } from '@angular/core';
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

    @ViewChild("cajanombre") cajanombre!: ElementRef;
    @ViewChild("cajalocalizacion") cajalocalizacion!: ElementRef;
    @ViewChild("cajafecha") cajafecha!: ElementRef;
    @ViewChild("cajacapacidad") cajacapacidad!: ElementRef;
    @ViewChild("cajaorganizador") cajaorganizador!: ElementRef;
    @ViewChild("cajacoste") cajacoste!: ElementRef;
    @ViewChild("cajagrupo") cajagrupo!: ElementRef;

    constructor(
        private _service: ServiceEventos,
        private _router: Router
    ) {}

    public volverEventos(): void {
        this._router.navigate(['/eventos']);
    }

    public async crearEvento(): Promise<void> {
        let nombre = this.cajanombre.nativeElement.value;
        let localizacion = this.cajalocalizacion.nativeElement.value;
        let fecha = this.cajafecha.nativeElement.value;
        let capacidad = this.cajacapacidad.nativeElement.value;
        let organizador = this.cajaorganizador.nativeElement.value;
        let coste = this.cajacoste.nativeElement.value;
        let grupo = this.cajagrupo.nativeElement.checked;

        let evento = new Evento(
            '',
            nombre,
            capacidad.toString(),
            localizacion,
            new Date(fecha),
            organizador,
            coste,
            grupo
        );

        await this._service.crearEventoAsync(evento);
        this._router.navigate(['/eventos']);
    }
}
