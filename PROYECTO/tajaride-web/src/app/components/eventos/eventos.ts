
import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-eventos',
  standalone: false,
  styleUrl: './eventos.css',
  templateUrl: './eventos.html',
})
export class Eventos implements OnInit {

  public mes!: number;
  public anio!: number;
  public diasSemana: Array<string> = ['Lun', 'Mar', 'Mié', 'Jue', 'Vie', 'Sáb', 'Dom'];
  public meses: Array<string> = ['Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio', 'Julio', 'Agosto', 'Septiembre', 'Octubre', 'Noviembre', 'Diciembre'];
  public diasCalendario: Array<number | null> = [];

  // Inicializamos el calendario con el mes actual
  ngOnInit(): void {
    let hoy = new Date();
    this.mes = hoy.getMonth();
    this.anio = hoy.getFullYear();
    this.generarCalendario();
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
    let hoy = new Date();

    return dia == hoy.getDate()
      && this.mes == hoy.getMonth()
      && this.anio == hoy.getFullYear();
  }
}
