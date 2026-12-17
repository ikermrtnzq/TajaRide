import { Router } from '@angular/router';
import { ChatService } from '../../services/chat.service';
import { Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { HubConnection, HubConnectionBuilder, LogLevel } from '@microsoft/signalr';
import { environment } from '../../../environments/environment.development';

interface Aviso {
  idNotificacion: number;
  titulo: string;
  mensaje: string;
  tipo: string;
  fechaCreacion: string;
  leida: boolean;
  urlDestino: string;
}

@Component({
  selector: 'app-notificaciones',
  standalone: false,
  templateUrl: './notificaciones.html',
  styleUrl: './notificaciones.css'
})
export class Notificaciones implements OnInit, OnDestroy {
  readonly chat = inject(ChatService);
  private http = inject(HttpClient);
  private router = inject(Router);
  private token = sessionStorage.getItem('token') ?? '';
  private url = environment.url + 'api/notificaciones';
  private opciones = { headers: { Authorization: 'Bearer ' + this.token }, timeout: 18000 };
  private hub?: HubConnection;
  private cerrado = false;
  private reintento?: number;
  private revision = 0;
  private clave = '';
  private registro?: ServiceWorkerRegistration;
  private pushInicializado = false;
  private readonly renovacion = (e: MessageEvent) => {
    if (e.data === 'renovar-push' && !this.cerrado) void this.preparar();
  };
  readonly lista = signal<Aviso[]>([]);
  readonly pendientes = signal(0);
  readonly cargando = signal(true);
  readonly error = signal('');
  readonly pushError = signal('');
  readonly activo = signal(false);
  readonly ocupado = signal(false);
  readonly compatible = window.isSecureContext && 'serviceWorker' in navigator &&
    'PushManager' in window && 'Notification' in window;
  abierto = false;
  readonly iconos: Record<string, string> = {
    RETIRADA: 'arrow-counterclockwise',
    SOLICITUD: 'person-plus', ACEPTADA: 'check-circle', RECHAZADA: 'x-circle',
    CANCELADA: 'calendar-x', VIAJE: 'car-front', PUNTO: 'geo-alt',
    MENSAJE: 'chat-dots', INVITACION: 'envelope', PLAZA: 'person-check'
  };

  ngOnInit() {
    if (!this.token) return;
    this.hub = new HubConnectionBuilder()
      .withUrl(environment.url + 'hubs/notificaciones', {
        accessTokenFactory: () => this.token, withCredentials: false
      })
      .configureLogging(LogLevel.None)
      .withAutomaticReconnect().build();
    this.hub.on('Actualizar', () => this.cargar());
    this.chat.vincular(this.hub);
    this.hub.onreconnected(() => this.cargar());
    this.hub.onclose(() => this.reintentar());
    void this.conectar();
  }

  private async conectar() {
    try {
      await this.hub?.start();
      if (this.hub && !this.cerrado) void this.chat.conectado(this.hub);
    }
    catch { this.reintentar(); }
    if (!this.cerrado) await this.cargar();
  }

  private reintentar() {
    window.clearTimeout(this.reintento);
    if (!this.cerrado) this.reintento = window.setTimeout(() => this.conectar(), 15000);
  }

  async cargar() {
    const revision = ++this.revision;
    try {
      const datos = await firstValueFrom(this.http.get<{
        items: Aviso[]; pendientes: number; clave: string
      }>(this.url, this.opciones));
      if (this.cerrado || revision !== this.revision) return;
      this.lista.set(datos.items);
      this.pendientes.set(datos.pendientes);
      this.clave = datos.clave;
      this.error.set('');
      if (!this.pushInicializado && this.compatible && this.clave) {
        this.pushInicializado = true;
        navigator.serviceWorker.addEventListener('message', this.renovacion);
        await this.preparar();
      }
    } catch { this.error.set('No se pudieron cargar los avisos.'); }
    finally { this.cargando.set(false); }
  }

  async cambiar(id?: number, borrar = false, destino?: string) {
    try {
      await firstValueFrom(borrar
        ? this.http.delete(this.url + '/' + id, this.opciones)
        : this.http.put(this.url + '/leidas' + (id ? '/' + id : ''), null, this.opciones));
      if (destino && /^\/(viajes\?viaje|chat\?id)=\d+$/.test(destino)) {
        this.abierto = false;
        const aviso = this.lista().find(n => n.idNotificacion === id);
        if (aviso && !aviso.leida) {
          this.lista.update(lista => lista.map(n => n === aviso ? { ...n, leida: true } : n));
          this.pendientes.update(n => Math.max(0, n - 1));
        }
        await this.router.navigateByUrl(destino);
        return;
      }
      await this.cargar();
    } catch { this.error.set('No se pudo actualizar el aviso.'); }
  }

  private async preparar() {
    try {
      await navigator.serviceWorker.register('/push-sw.js');
      this.registro = await navigator.serviceWorker.ready;
      const s = await this.registro.pushManager.getSubscription();
      if (this.cerrado) return;
      if (s && Notification.permission === 'granted') {
        try { await this.guardar(s); }
        catch (err) {
          if ((err as {status?: number}).status !== 409) throw err;
          await s.unsubscribe();
          this.activo.set(false);
          this.pushError.set('Activa los avisos para esta cuenta.');
        }
      } else {
        this.activo.set(false);
        if (Notification.permission === 'denied') this.pushError.set('Permiso bloqueado en el navegador.');
      }
    } catch { this.pushError.set('No se pudo registrar el dispositivo.'); }
  }

  private async guardar(s: PushSubscription, baja = false) {
    const keys = s.toJSON().keys!;
    await firstValueFrom(this.http.post(this.url + (baja ? '/push/baja' : '/push'),
      { endpoint: s.endpoint, p256dh: keys['p256dh'], auth: keys['auth'] }, this.opciones));
    this.activo.set(!baja);
  }

  async desactivar() {
    const s = await this.registro?.pushManager.getSubscription();
    if (s) {
      await s.unsubscribe();
      this.activo.set(false);
      await this.guardar(s, true);
    }
  }

  async alternar() {
    this.ocupado.set(true);
    this.pushError.set('');
    try {
      if (this.activo()) return await this.desactivar();
      if (!this.clave || !this.registro) {
        this.pushError.set('Web Push aún no está configurado.'); return;
      }
      if (await Notification.requestPermission() !== 'granted') {
        this.pushError.set('Permiso denegado. Puedes cambiarlo en los ajustes del navegador.');
        return;
      }
      if (this.cerrado) return;
      const base = this.clave.replace(/-/g, '+').replace(/_/g, '/');
      const key = Uint8Array.from(atob(base), c => c.charCodeAt(0));
      const s = await this.registro.pushManager.subscribe({ userVisibleOnly: true, applicationServerKey: key });
      await this.guardar(s);
    } catch { this.pushError.set('No se pudo actualizar Web Push. Revisa los permisos.'); }
    finally { this.ocupado.set(false); }
  }

  ngOnDestroy() {
    this.cerrado = true;
    this.chat.cerrar();
    if (this.compatible) navigator.serviceWorker.removeEventListener('message', this.renovacion);
    window.clearTimeout(this.reintento);
    void this.hub?.stop();
  }
}
