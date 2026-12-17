import { Component, HostListener, OnDestroy, ViewChild, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { Conversacion } from './conversacion';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { ChatService, Hilo, Mensaje } from '../../services/chat.service';

@Component({
  selector: 'app-chat', standalone: true, imports: [DatePipe, Conversacion],
  templateUrl: './chat.html', styleUrl: './chat.css'
})
export class Chat implements OnDestroy {
  readonly chat = inject(ChatService);
  private router = inject(Router);
  private ruta = inject(ActivatedRoute);
  private inicio = 0;
  private viaje = 0;
  private participante = 0;
  readonly abriendo = signal(false);
  private subs = new Subscription();
  private revision = 0;
  private sesion = 0;
  private timer?: number;
  @ViewChild(Conversacion) vista?: Conversacion;
  readonly lista = signal<Hilo[]>([]);
  readonly actual = signal<Hilo | null>(null);
  readonly mensajes = signal<Mensaje[]>([]);
  readonly error = signal('');
  readonly cargando = signal(true);
  readonly enviando = signal(false);
  readonly mas = signal(false);
  readonly buscando = signal(false);
  texto = '';

  constructor() {
    if (!sessionStorage.getItem('token')) {
      this.inicio = Number(this.ruta.snapshot.queryParamMap.get('id'));
      if (this.inicio > 0) sessionStorage.setItem('chatPendiente', String(this.inicio));
      void this.router.navigate(['/']);
      return;
    }
    this.subs.add(this.chat.cambios.subscribe(() => void this.cargar()));
    this.subs.add(this.chat.nuevos.subscribe(m => {
      if (m.idConversacion === this.actual()?.idConversacion) {
        this.agregar([m]);
        this.final();
        void this.leer();
      }
      void this.cargar();
    }));
    this.subs.add(this.chat.lecturas.subscribe(e => {
      const h = this.actual();
      if (h?.idConversacion === e.id && e.actor === h.otro) {
        this.mensajes.update(ms => ms.map(m => m.idMensaje <= e.hasta && m.idEmisor !== e.actor
          ? {...m, fechaLectura: e.ahora} : m));
      }
    }));
    this.timer = window.setInterval(() => {
      if (!document.hidden && this.chat.estado() !== 'En línea') void this.cargar();
    }, 12000);
    this.subs.add(this.ruta.queryParamMap.subscribe(params => {
      this.inicio = Number(params.get('id'));
      this.viaje = Number(params.get('viaje'));
      this.participante = Number(params.get('participante'));
      if (!this.inicio && !this.viaje && this.actual()) this.volver();
      void this.cargar();
    }));
  }

  async cargar() {
    const rev = ++this.revision;
    try {
      const lista = await this.chat.api<Hilo[]>();
      if (rev !== this.revision) return;
      this.lista.set(lista);
      this.chat.pendientes.set(lista.reduce((n,h) => n + h.pendientes, 0));
      if (this.inicio || this.viaje) {
        const h = this.inicio ? lista.find(x => x.idConversacion === this.inicio)
          : lista.find(x => x.pareja.idViaje === this.viaje && x.otro === this.participante);
        this.inicio = 0;
        this.viaje = 0;
        if (h) void this.abrir(h);
        else this.error.set('No tienes acceso a esta conversación.');
      } else if (this.actual()) {
        const h = lista.find(x => x.idConversacion === this.actual()?.idConversacion);
        if (!h) return;
        this.actual.set(h);
        const ultimo = this.mensajes().at(-1);
        if (h.ultimo && (!ultimo || h.ultimo.idMensaje > ultimo.idMensaje ||
            h.ultimo.fechaLectura !== ultimo.fechaLectura)) void this.historial();
      }
    } catch { this.error.set('No se pudieron cargar las conversaciones.'); }
    finally { if (rev === this.revision) this.cargando.set(false); }
  }

  async abrir(h: Hilo) {
    const turno = ++this.sesion;
    this.abriendo.set(true);
    this.error.set('');
    this.texto = '';
    this.actual.set(null);
    this.mensajes.set([]);
    this.buscando.set(false);
    this.mas.set(false);
    this.enviando.set(false);
    try {
      const id = h.idConversacion || await this.chat.api<number>('/abrir', 'POST', h.pareja);
      if (turno !== this.sesion) return;
      this.actual.set({...h, idConversacion: id});
      await this.chat.entrar(id);
      if (turno === this.sesion) {
        await this.historial();
        if (!h.idConversacion) void this.cargar();
      }
    } catch { if (turno === this.sesion) this.error.set('No se pudo abrir la conversación.'); }
    finally { if (turno === this.sesion) this.abriendo.set(false); }
  }

  private agregar(nuevos: Mensaje[]) {
    const mapa = new Map(this.mensajes().map(m => [m.idMensaje, m]));
    for (const m of nuevos) {
      if (!mapa.get(m.idMensaje)?.fechaLectura) mapa.set(m.idMensaje, m);
    }
    this.mensajes.set([...mapa.values()].sort((a,b) => a.idMensaje - b.idMensaje));
  }

  async historial(anteriores = false) {
    const h = this.actual();
    if (!h || this.buscando()) return;
    const turno = this.sesion;
    this.buscando.set(true);
    try {
      const cursor = anteriores ? '?antes=' + this.mensajes()[0].idMensaje : '';
      const ms = await this.chat.api<Mensaje[]>('/' + h.idConversacion + '/mensajes' + cursor);
      if (turno !== this.sesion) return;
      const panel = this.vista?.panel?.nativeElement;
      const alto = panel?.scrollHeight ?? 0;
      if (anteriores || this.mensajes().length < 40) this.mas.set(ms.length === 40);
      this.agregar(ms);
      if (anteriores && panel) requestAnimationFrame(() => panel.scrollTop += panel.scrollHeight - alto);
      else this.final();
      void this.leer();
    } catch { this.error.set('No se pudo cargar el historial.'); }
    finally { if (turno === this.sesion) this.buscando.set(false); }
  }

  @HostListener('document:visibilitychange')
  async leer() {
    const h = this.actual();
    if (!h || document.hidden) return;
    const m = this.mensajes().filter(x => x.idEmisor === h.otro && !x.fechaLectura).at(-1);
    if (!m) return;
    try {
      await this.chat.api('/' + h.idConversacion + '/leidos/' + m.idMensaje, 'PUT');
      if (this.actual()?.idConversacion === h.idConversacion) {
        this.mensajes.update(ms => ms.map(x => x.idEmisor === h.otro && x.idMensaje <= m.idMensaje &&
          !x.fechaLectura ? {...x, fechaLectura: new Date().toISOString()} : x));
      }
      void this.cargar();
    } catch { this.error.set('No se pudo confirmar la lectura.'); }
  }

  async enviar() {
    const h = this.actual();
    const contenido = this.texto.trim();
    if (!h?.activa || !contenido || this.enviando()) return;
    const turno = this.sesion;
    this.enviando.set(true);
    this.error.set('');
    try {
      const m = await this.chat.api<Mensaje>('/' + h.idConversacion + '/mensajes', 'POST', {contenido});
      if (turno !== this.sesion) return;
      this.texto = '';
      this.agregar([m]);
      this.final();
      void this.cargar();
    } catch (e) {
      const status = (e as {status:number}).status;
      if (turno === this.sesion) this.error.set(status === 429 ? 'Espera unos segundos antes de enviar más mensajes.'
        : status === 409 ? 'Esta conversación está cerrada.' : 'No se pudo enviar el mensaje.');
      void this.cargar();
    } finally { if (turno === this.sesion) this.enviando.set(false); }
  }

  utc(fecha: string) { return fecha.endsWith('Z') ? fecha : fecha + 'Z'; }

  private final() {
    requestAnimationFrame(() => {
      const el = this.vista?.panel?.nativeElement;
      if (el) el.scrollTop = el.scrollHeight;
    });
  }

  volver() {
    if (!this.subs.closed && this.ruta.snapshot.queryParamMap.has('id')) {
      void this.router.navigate(['/chat'], { replaceUrl: true });
    }
    this.sesion++;
    this.abriendo.set(false);
    this.actual.set(null);
    void this.chat.entrar(0);
  }

  ngOnDestroy() {
    this.revision++;
    this.subs.unsubscribe();
    window.clearInterval(this.timer);
    this.volver();
  }
}
