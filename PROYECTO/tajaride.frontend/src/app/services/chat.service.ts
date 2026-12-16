import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { HubConnection, HubConnectionState } from '@microsoft/signalr';
import { firstValueFrom, Subject } from 'rxjs';
import { environment } from '../../environments/environment.development';

export interface Mensaje {
  idMensaje: number;
  idConversacion: number;
  idEmisor: number;
  contenido: string;
  fechaEnvio: string;
  fechaLectura: string | null;
}

export interface Hilo {
  idConversacion: number;
  pareja: { idViaje: number | null; idPasajero: number; idConductor: number };
  viaje: string;
  nombre: string;
  otro: number;
  activa: boolean;
  pendientes: number;
  ultimo: Mensaje | null;
}

@Injectable({ providedIn: 'root' })
export class ChatService {
  private http = inject(HttpClient);
  private hub?: HubConnection;
  private sala = 0;
  readonly estado = signal('Conectando…');
  readonly pendientes = signal(0);
  readonly cambios = new Subject<void>();
  readonly nuevos = new Subject<Mensaje>();
  readonly lecturas = new Subject<{id:number; actor:number; hasta:number; ahora:string}>();

  api<T>(ruta = '', method = 'GET', body?: unknown) {
    return firstValueFrom(this.http.request<T>(method, environment.url + 'api/chat' + ruta, {
      body, headers: { Authorization: 'Bearer ' + sessionStorage.getItem('token') }, timeout: 15000
    }));
  }

  vincular(hub: HubConnection) {
    this.hub = hub;
    hub.on('NuevoMensaje', m => this.nuevos.next(m));
    hub.on('MensajeLeido', e => this.lecturas.next(e));
    hub.on('ContadorChat', n => { this.pendientes.set(n); this.cambios.next(); });
    hub.on('Actualizar', () => this.cambios.next());
    hub.onreconnecting(() => this.estado.set('Reconectando…'));
    hub.onreconnected(() => this.conectado(hub));
    hub.onclose(() => { if (hub === this.hub) this.estado.set('Sin conexión · reintentando'); });
  }

  async conectado(hub: HubConnection) {
    if (hub !== this.hub) return;
    await this.entrar(this.sala);
    this.cambios.next();
    try {
      const n = await this.api<number>('/pendientes');
      if (hub === this.hub) this.pendientes.set(n);
    } catch { /* La lista informa del fallo si el chat no está instalado. */ }
  }

  async entrar(id: number) {
    const anterior = this.sala;
    this.sala = id;
    if (this.hub?.state !== HubConnectionState.Connected) return;
    try {
      if (anterior && anterior !== id) await this.hub.invoke('SalirChat', anterior);
      if (id && this.sala === id) await this.hub.invoke('EntrarChat', id);
      this.estado.set('En línea');
    } catch { this.estado.set('No se pudo conectar al chat'); }
  }

  cerrar() {
    this.sala = 0;
    this.hub = undefined;
    this.pendientes.set(0);
    this.estado.set('Conectando…');
  }
}
