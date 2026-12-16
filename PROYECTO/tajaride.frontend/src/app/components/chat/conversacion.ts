import { Component, ElementRef, ViewChild, input, model, output } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Hilo, Mensaje } from '../../services/chat.service';

@Component({
  selector: 'app-conversacion',
  standalone: true,
  imports: [DatePipe, FormsModule, RouterLink],
  templateUrl: './conversacion.html',
  styleUrl: './conversacion.css'
})
export class Conversacion {
  readonly hilo = input.required<Hilo>();
  readonly mensajes = input.required<Mensaje[]>();
  readonly buscando = input(false);
  readonly enviando = input(false);
  readonly mas = input(false);
  readonly texto = model('');
  readonly enviar = output<void>();
  readonly volver = output<void>();
  readonly anteriores = output<void>();
  @ViewChild('panel') panel?: ElementRef<HTMLElement>;

  utc(fecha: string) { return fecha.endsWith('Z') ? fecha : fecha + 'Z'; }
}
