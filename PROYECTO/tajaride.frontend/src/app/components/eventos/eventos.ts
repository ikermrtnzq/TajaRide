
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Evento } from '../../models/Evento';
import { ServiceEventos } from '../../services/eventos.service';

@Component({
    selector: 'app-eventos',
    standalone: false,
    styleUrl: './eventos.css',
    templateUrl: './eventos.html',
})
export class Eventos implements OnInit {

    public eventos: Array<Evento> = [];

    public mes!: number;
    public anio!: number;

    public diasSemana: Array<string> = [
        'Lun', 'Mar', 'Mié', 'Jue', 'Vie', 'Sáb', 'Dom'
    ];

    public meses: Array<string> = [
        'Enero', 'Febrero', 'Marzo', 'Abril',
        'Mayo', 'Junio', 'Julio', 'Agosto',
        'Septiembre', 'Octubre', 'Noviembre', 'Diciembre'
    ];

    public diasCalendario: Array<number | null> = [];

    public eventoSeleccionado: Evento | null = null;

    constructor(
        private _cdr: ChangeDetectorRef,
        private _service: ServiceEventos,
        private _router: Router
    ) {}

    async ngOnInit(): Promise<void> {

        this.eventos = await this._service.obtenerEventosAsync();

        let hoy = new Date();

        this.mes = hoy.getMonth();
        this.anio = hoy.getFullYear();

        this.generarCalendario();

        this._cdr.detectChanges();
    }

    // Generamos los días del mes y sus huecos correspondientes
    public generarCalendario(): void {

        let primerDia = new Date(this.anio, this.mes, 1).getDay();

        let diasMes = new Date(this.anio, this.mes + 1, 0).getDate();

        if (primerDia == 0) {
            primerDia = 7;
        }

        this.diasCalendario = [];

        for (let i = 1; i < primerDia; i++) {
            this.diasCalendario.push(null);
        }

        for (let dia = 1; dia <= diasMes; dia++) {
            this.diasCalendario.push(dia);
        }
    }

    // Retrocedemos un mes
    public mesAnterior(): void {

        this.mes--;

        if (this.mes < 0) {
            this.mes = 11;
            this.anio--;
        }

        this.generarCalendario();
    }

    // Avanzamos un mes
    public mesSiguiente(): void {

        this.mes++;

        if (this.mes > 11) {
            this.mes = 0;
            this.anio++;
        }

        this.generarCalendario();
    }

    // Volvemos al mes actual
    public volverHoy(): void {

        let hoy = new Date();

        this.mes = hoy.getMonth();
        this.anio = hoy.getFullYear();

        this.generarCalendario();
    }

    // Comprobamos si la casilla corresponde al día actual
    public esHoy(dia: number | null): boolean {

        if (dia === null) {
            return false;
        }

        let hoy = new Date();

        return dia == hoy.getDate()
            && this.mes == hoy.getMonth()
            && this.anio == hoy.getFullYear();
    }

    // Comprobamos si un evento pertenece al día de la casilla
    public esMismoDia(fechaEvento: Date | string, dia: number): boolean {

        let fecha = new Date(fechaEvento);

        return fecha.getDate() == dia
            && fecha.getMonth() == this.mes
            && fecha.getFullYear() == this.anio;
    }

    // Seleccionamos un evento para mostrar sus detalles
    public seleccionarEvento(evento: Evento): void {
        this.eventoSeleccionado = evento;
    }

    // Cerramos el panel de detalles
    public cerrarDetalles(): void {
        this.eventoSeleccionado = null;
    }

    // Navegamos a la lista de grupos de un evento
    public verGruposEvento(): void {
        if (this.eventoSeleccionado) {
            this._router.navigate(['/grupos-evento', this.eventoSeleccionado.idEvento]);
        }
    }

    // Borramos un evento
    public async borrarEvento(evento: Evento): Promise<void> {
        await this._service.borrarEventoAsync(evento.idEvento);
        this.eventos = await this._service.obtenerEventosAsync();

        if (this.eventoSeleccionado?.idEvento == evento.idEvento) {
            this.cerrarDetalles();
        }
        this._cdr.detectChanges();
    }
    public busquedaEvento: string = '';

public get eventosFiltrados(): Array<Evento> {

    let busqueda = this.busquedaEvento.toLowerCase().trim();

    if (!busqueda) {
        return this.eventos;
    }

    return this.eventos.filter(evento =>
        evento.nombreEvento.toLowerCase().includes(busqueda) ||
        evento.localizacionEvento.toLowerCase().includes(busqueda)
    );
}

}
