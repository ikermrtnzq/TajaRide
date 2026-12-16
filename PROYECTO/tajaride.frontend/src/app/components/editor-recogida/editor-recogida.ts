import { Component, EventEmitter, Input, OnDestroy, OnInit, Output, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Subscription, switchMap, timer } from 'rxjs';
import { environment } from '../../../environments/environment.development';
import { TAJAMAR } from '../mapa-recogidas/mapa-recogidas';
import { Coordenadas, Punto } from '../../models/Viaje';

@Component({
  selector: 'app-editor-recogida',
  standalone: false,
  templateUrl: './editor-recogida.html'
})
export class EditorRecogida implements OnInit, OnDestroy {
  private http = inject(HttpClient);
  private consulta?: Subscription;
  readonly buscando = signal(false);
  readonly aviso = signal('');
  @Input() desdeEspera = false;
  @Input() alternativa = false;
  @Input() inicial: Punto | null = null;
  @Input() cargando = false;
  @Output() guardar = new EventEmitter<{ punto: Punto; mensaje: string }>();
  coordenadas: Coordenadas | null = null;
  nombre = '';
  hora = '';
  notas = '';
  mensaje = '';

  ngOnInit() {
    const punto = this.inicial ?? TAJAMAR;
    this.coordenadas = punto;
    this.nombre = punto.puntoEncuentro ?? '';
    this.hora = this.inicial?.horaRecogida?.slice(0, 5) ?? '';
  }

  get esReferencia() {
    return this.coordenadas === TAJAMAR;
  }

  seleccionar(p: Coordenadas) {
    if (this.coordenadas?.latitud === p.latitud && this.coordenadas.longitud === p.longitud) return;
    this.coordenadas = p;
    this.nombre = '';
    this.aviso.set('');
    this.buscando.set(true);
    this.consulta?.unsubscribe();
    this.consulta = timer(450).pipe(
      switchMap(() => this.http.post<{ direccion: string }>(
        environment.url + 'api/direcciones/inversa', p, {
          headers: { Authorization: 'Bearer ' + sessionStorage.getItem('token') },
          timeout: 15000
        }))
    ).subscribe({
      next: ({ direccion }) => {
        this.nombre = direccion.slice(0, 255);
        if (!direccion) this.aviso.set('No se encontró una dirección. Escríbela manualmente.');
        this.buscando.set(false);
      },
      error: () => {
        this.aviso.set('No se pudo consultar la dirección. Puedes escribirla manualmente.');
        this.buscando.set(false);
      }
    });
  }

  editarNombre(valor: string) {
    this.consulta?.unsubscribe();
    this.buscando.set(false);
    this.aviso.set('');
    this.nombre = valor;
  }

  ngOnDestroy() {
    this.consulta?.unsubscribe();
  }

  enviar() {
    if (!this.coordenadas || this.cargando) return;
    this.guardar.emit({
      punto: {
        latitud: this.coordenadas.latitud,
        longitud: this.coordenadas.longitud,
        puntoEncuentro: this.nombre.trim() || null,
        horaRecogida: this.hora ? this.hora + ':00' : null,
        observacionesRecogida: this.notas.trim() || null
      },
      mensaje: this.mensaje.trim()
    });
  }
}
