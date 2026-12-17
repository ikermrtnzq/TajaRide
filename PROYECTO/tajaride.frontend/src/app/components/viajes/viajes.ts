import { ChangeDetectorRef, Component, HostListener, OnDestroy, OnInit } from '@angular/core';
import { ViewChild, ElementRef } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { Viaje, Pasajero, Solicitud, NuevoViaje, Punto, PersonaListaEspera } from '../../models/Viaje';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { SesionUsuarioService } from '../../services/sesion-usuario.service';
import { ServiceViajes } from '../../services/viajes.service';

@Component({
  selector: 'app-viajes',
  standalone: false,
  templateUrl: './viajes.html',
  styleUrl: './viajes.css'
})
export class Viajes implements OnInit, OnDestroy {

  private readonly falloCarga = 'No se pudieron cargar los viajes. Comprueba la API y su conexión con SQL Server y pulsa Actualizar.';

  idUsuario = 0;
  conductor = '';

  cargando = false;
  error = '';
  aviso = '';

  viajes: Viaje[] = [];
  pasajeros: Pasajero[] = [];
  solicitudes: Solicitud[] = [];
  editando: number | null = null;
  private intervalo?: number;
  private parametros?: Subscription;
  private destruido = false;
  private refrescando?: Promise<void>;
  listaEsperaViaje: PersonaListaEspera[] = [];

  capacidad = 4;
  capacidades = [2, 3, 4];

  nuevo = this.formularioVacio();

  detalle: Viaje | null = null;

  origen = '';
  destino = '';
  fecha = '';

  filtro = 'Todos';

  filtros = [
    'Todos',
    'Trayectos recurrentes',
    'Con plazas',
    'Completos',
    'Mis viajes',
    'Mis reservas',
    'Finalizados'
  ];

  paginaActual = 1;
  viajesPorPagina = 6;

  private reservas = new Map<number, string>();
  private viajesPorConductor = new Map<number, number>();
  listaEspera = new Set<number>();

  constructor(
    private api: ServiceViajes,
    private sesion: SesionUsuarioService,
    private rutaActiva: ActivatedRoute,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  @ViewChild('ficha', { static: true }) ficha!: ElementRef<HTMLDialogElement>;

  async ngOnInit(): Promise<void> {
    if (!sessionStorage.getItem('token')) {
      const destino = Number(this.rutaActiva.snapshot.queryParamMap.get('viaje'));
      if (destino > 0 && Number.isSafeInteger(destino)) {
        sessionStorage.setItem('viajePendiente', String(destino));
        await this.router.navigateByUrl('/', { replaceUrl: true });
      }
      return;
    }

    await this.ejecutar(async () => {

      const usuario = await this.sesion.obtenerPerfil();
      if (this.destruido) return;
      this.idUsuario = Number(usuario.idUsuario);
      this.conductor = this.sesion.obtenerNombre();
      await this.cargarLista();
    });
    if (this.idUsuario && !this.destruido) {
      this.intervalo = window.setInterval(() => this.refrescar(), 30000);
      this.parametros = this.rutaActiva.queryParamMap.subscribe(params => {
        const destino = Number(params.get('viaje'));
        if (destino > 0 && Number.isSafeInteger(destino)) {
          void this.verDetalle(destino, this.ficha.nativeElement);
        } else if (this.ficha.nativeElement.open) {
          this.ficha.nativeElement.close();
        }
      });
    }
  }

  ngOnDestroy() {
    this.destruido = true;
    this.parametros?.unsubscribe();
    window.clearInterval(this.intervalo);
  }

  @HostListener('document:visibilitychange')
  refrescar() {
    if (document.hidden || !this.idUsuario || this.cargando || this.refrescando) return;
    const fallo = this.falloCarga;
    this.refrescando = this.cargarLista()
      .then(() => { if (this.error === fallo) this.error = ''; })
      .catch(() => { this.error = fallo; })
      .finally(() => {
        this.refrescando = undefined;
        if (!this.destruido) this.cdr.markForCheck();
      });
  }

  private async ejecutar(
    accion: () => Promise<void>
  ): Promise<void> {

    if (this.cargando) {
      return;
    }

    this.cargando = true;
    this.error = '';
    this.aviso = '';

    try {

      if (this.refrescando) await this.refrescando;
      if (!this.destruido) await accion();

    } catch (e) {

      if (this.aviso) {

        this.error =
          'La operación se realizó, pero no se pudo actualizar la información.';

      } else if (e instanceof HttpErrorResponse) {

        if (e.url?.endsWith('/api/viajes') && (e.status === 0 || e.status >= 500)) {
          this.error = this.falloCarga;
        } else if (e.status === 401) {

          this.error =
            'Tu sesión ha caducado. Vuelve a iniciar sesión.';

        } else if (e.status === 0) {

          this.error =
            'No se ha podido conectar con el servidor.';

        } else if (
          typeof e.error === 'string' &&
          e.status >= 400 &&
          e.status < 500
        ) {

          this.error = e.error;

        } else if (e.error?.mensaje) {

          this.error = e.error.mensaje;

        } else {

          this.error =
            'No se ha podido completar la operación.';

        }

      } else {

        this.error = 'Se ha producido un error inesperado.';

      }

    } finally {

      this.cargando = false;
      if (!this.destruido) this.cdr.markForCheck();

    }
  }

  private async cargarLista(): Promise<void> {

    const [viajes, reservas] = await Promise.all([
      this.api.getViajes(),
      this.api.getMisReservas(this.idUsuario)
    ]);

    this.reservas = new Map(reservas.map(v => [v.idViaje, v.estadoReserva ?? 'ACEPTADA']));
    if (this.detalle && !this.destruido) {
      const actual = viajes.find(v => v.idViaje === this.detalle?.idViaje);
      if (actual) await this.cargarDetalle(actual, true);
      else this.cerrarDetalle();
    }

    this.viajesPorConductor = new Map<number, number>();

    for (const viaje of reservas) {
      if (viaje.estadoReserva === 'ACEPTADA' && viaje.tipoViaje !== 'CANCELADO' && this.pasado(viaje)) {
        const viajesCompartidos =
          this.viajesPorConductor.get(viaje.idConductor) ?? 0;

        this.viajesPorConductor.set(
          viaje.idConductor,
          viajesCompartidos + 1
        );
      }
    }

    this.viajes = viajes.sort((a, b) => {

      const pasadoA = this.pasado(a);
      const pasadoB = this.pasado(b);

      if (pasadoA !== pasadoB) {
        return pasadoA ? 1 : -1;
      }

      const fechaA =
        (a.fechaViaje || '9999') + (a.horaSalida || '');

      const fechaB =
        (b.fechaViaje || '9999') + (b.horaSalida || '');

      return pasadoA
        ? fechaB.localeCompare(fechaA)
        : fechaA.localeCompare(fechaB);

    });

    this.paginaActual = Math.min(
      this.paginaActual,
      this.totalPaginas
    );
  }

  actualizar() {

    return this.ejecutar(async () => {
      await this.cargarLista();
    });
  }

  limpiar() {

    this.origen = '';
    this.destino = '';
    this.fecha = '';
    this.filtro = 'Todos';
    this.paginaActual = 1;

  }

  cambiarFiltro(filtro: string) {

    this.filtro = filtro;
    this.paginaActual = 1;

  }

  buscar() {

    this.paginaActual = 1;

  }

  private normalizar(texto: string | null): string {

    return (texto ?? '')
      .trim()
      .toLowerCase()
      .normalize('NFD')
      .replace(/[\u0300-\u036f]/g, '')
      .replace(/\s+/g, ' ');

  }

  formatearTexto(texto: string | null): string {

    if (!texto?.trim()) {
      return '';
    }

    const valor = texto.trim();

    return valor.charAt(0).toUpperCase() + valor.slice(1);

  }

  get resultados(): Viaje[] {

    const origen = this.normalizar(this.origen);
    const destino = this.normalizar(this.destino);

    const resultados = this.viajes.filter(v => {

      if (!this.normalizar(v.inicio).includes(origen)) {
        return false;
      }

      if (!this.normalizar(v.destino).includes(destino)) {
        return false;
      }

      if (
        this.fecha &&
        v.fechaViaje?.slice(0, 10) !== this.fecha
      ) {
        return false;
      }

      switch (this.filtro) {

        case 'Mis viajes':
          return v.idConductor === this.idUsuario;

        case 'Mis reservas':
          return this.reservas.has(v.idViaje);

        case 'Trayectos recurrentes':
          return !this.pasado(v);

        case 'Con plazas':
          return v.plazasDisponibles > 0 &&
            !this.pasado(v);

        case 'Completos':
          return v.plazasDisponibles === 0 &&
            !this.pasado(v);

        case 'Finalizados':
          return this.pasado(v);

        default:
          return !this.pasado(v);

      }

    });

    if (this.filtro === 'Trayectos recurrentes') {
      return resultados.sort((a, b) =>
        (this.viajesPorConductor.get(b.idConductor) ?? 0) -
        (this.viajesPorConductor.get(a.idConductor) ?? 0)
      );
    }

    return resultados;
  }

  get viajesPaginados(): Viaje[] {

    const inicio =
      (this.paginaActual - 1) * this.viajesPorPagina;

    return this.resultados.slice(
      inicio,
      inicio + this.viajesPorPagina
    );

  }

  get totalPaginas(): number {

    return Math.max(
      1,
      Math.ceil(
        this.resultados.length / this.viajesPorPagina
      )
    );

  }

  get paginas(): number[] {

    return Array.from(
      { length: this.totalPaginas },
      (_, i) => i + 1
    );

  }

  cambiarPagina(pagina: number) {

    if (pagina < 1 || pagina > this.totalPaginas) {
      return;
    }

    this.paginaActual = pagina;

    window.scrollTo({
      top: 0,
      behavior: 'smooth'
    });

  }

  pasado(v: Viaje): boolean {
    if (v.tipoViaje === 'CANCELADO') return true;

    if (!v.fechaViaje || !v.horaSalida) {
      return true;
    }

    const fechaHora =
      v.fechaViaje.slice(0, 10) +
      'T' +
      v.horaSalida.slice(0, 8);

    return Date.parse(fechaHora) <= Date.now();

  }

  fechaTexto(v: Viaje): string {

    if (!v.fechaViaje) {
      return 'Sin fecha';
    }

    const fecha = new Date(
      v.fechaViaje.slice(0, 10) + 'T12:00'
    );

    return fecha.toLocaleDateString('es-ES', {
      weekday: 'short',
      day: 'numeric',
      month: 'short',
      year: 'numeric'
    });

  }

  get fechaMinima(): string {

    const hoy = new Date();

    const anio = hoy.getFullYear();

    const mes = String(
      hoy.getMonth() + 1
    ).padStart(2, '0');

    const dia = String(
      hoy.getDate()
    ).padStart(2, '0');

    return `${anio}-${mes}-${dia}`;

  }

  get plazasPasajeros(): number {

    return this.capacidad - 1;

  }

  esMiViaje(viaje: Viaje): boolean {

    return viaje.idConductor === this.idUsuario;

  }

  estado(viaje: Viaje): string {
    switch (this.reservas.get(viaje.idViaje)) {
      case 'ALTERNATIVA': return 'Propuesta por responder';
      case 'INVITACION': return 'Invitación pendiente';
      case 'SOLICITUD': return 'Solicitud pendiente';
      default: return 'Reserva confirmada';
    }
  }

  tieneReserva(viaje: Viaje): boolean {

    return this.reservas.has(viaje.idViaje);

  }

  private formularioVacio(): NuevoViaje {

    return {
      idCoche: 0,
      inicio: '',
      destino: '',
      fechaViaje: '',
      horaSalida: '',
      tipoViaje: 'IDA',
      observacionesViaje: ''
    };

  }

  abrirPublicacion(ventana: HTMLDialogElement) {

    this.error = '';
    this.aviso = '';

    this.nuevo = this.formularioVacio();

    this.capacidad = 4;

    ventana.showModal();

  }

  cerrarVentana(ventana: HTMLDialogElement) {

    if (this.cargando) {
      return;
    }

    ventana.close();

    this.error = '';
    this.aviso = '';


  }

  publicar(ventana: HTMLDialogElement) {

    return this.ejecutar(async () => {

      const v = this.nuevo;

      if (!this.idUsuario) {

        this.error = 'Debes iniciar sesión.';

        return;

      }

      if (!v.inicio.trim() || !v.destino.trim()) {

        this.error = 'Indica el origen y el destino.';

        return;

      }

      if (
        this.normalizar(v.inicio) ===
        this.normalizar(v.destino)
      ) {

        this.error =
          'El origen y el destino deben ser diferentes.';

        return;

      }

      if (!this.capacidades.includes(this.capacidad)) {

        this.error =
          'Selecciona una capacidad entre 2 y 4 plazas.';

        return;

      }

      if (!v.fechaViaje || !v.horaSalida) {

        this.error =
          'Selecciona la fecha y la hora del viaje.';

        return;

      }

      const salida = Date.parse(
        v.fechaViaje + 'T' + v.horaSalida
      );

      if (!Number.isFinite(salida) || salida <= Date.now()) {

        this.error =
          'Selecciona una fecha y una hora futuras.';

        return;

      }

      const horaSalida = v.horaSalida.length === 5
        ? v.horaSalida + ':00'
        : v.horaSalida;

      const viaje: NuevoViaje = {

        idCoche: 0,

        inicio: this.formatearTexto(v.inicio),

        destino: this.formatearTexto(v.destino),

        fechaViaje: v.fechaViaje,

        horaSalida: horaSalida,

        tipoViaje: v.tipoViaje,

        observacionesViaje: v.observacionesViaje.trim()

      };

      await this.api.crearViaje(
        viaje,
        this.idUsuario,
        this.capacidad
      );

      ventana.close();

      this.limpiar();

      this.filtro = 'Mis viajes';

      this.aviso = 'Viaje publicado correctamente.';

      await this.cargarLista();

    });

  }

  private async cargarDetalle(viaje: Viaje, refresco = false) {
    const id = viaje.idViaje;
    const [pasajeros, solicitudes, listaEsperaViaje] = await Promise.all([
      this.api.getPasajeros(id), this.api.getSolicitudes(id), this.api.getListaEspera(id)
    ]);
    if (this.destruido || (refresco && this.detalle?.idViaje !== id)) return;
    this.detalle = viaje;
    this.pasajeros = pasajeros;
    this.solicitudes = solicitudes;
    if (!this.solicitudesPendientes.some(s => s.idSolicitud === this.editando &&
        s.punto?.propuestoPor !== 'CONDUCTOR')) this.editando = null;
    this.listaEsperaViaje = listaEsperaViaje;
    if (listaEsperaViaje.some(p => p.idUsuario === this.idUsuario)) this.listaEspera.add(id);
    else this.listaEspera.delete(id);
  }

  cerrarDetalle() {
    if (!this.destruido && this.rutaActiva.snapshot.queryParamMap.has('viaje')) {
      void this.router.navigate([], { relativeTo: this.rutaActiva, queryParams: { viaje: null },
        queryParamsHandling: 'merge', replaceUrl: true });
    }
    this.detalle = null;
    this.pasajeros = [];
    this.solicitudes = [];
    this.editando = null;
  }

  verDetalle(id: number, ventana: HTMLDialogElement) {
    return this.ejecutar(async () => {
      const viaje = await this.api.findViaje(id);
      await this.cargarDetalle(viaje);
      if (this.destruido) return;
      this.viajes = this.viajes.map(v => v.idViaje === id ? viaje : v);
      this.cdr.detectChanges();
      ventana.showModal();
    });
  }

  solicitudDe(id: number) {
    return this.solicitudes.find(s => s.idUsuario === id);
  }

  get miSolicitud() {
    return this.solicitudDe(this.idUsuario);
  }

  get confirmado() {
    return this.pasajeros.some(p => p.idUsuario === this.idUsuario);
  }

  get solicitudesPendientes() {
    return this.solicitudes.filter(s => s.estadoSolicitud === 'PENDIENTE' &&
      s.tipoSolicitud === 'SOLICITUD');
  }

  get invitacionesPendientes() {
    return this.solicitudes.filter(s => s.estadoSolicitud === 'PENDIENTE' &&
      s.tipoSolicitud === 'INVITACION');
  }

  get hayPuntos() {
    return this.solicitudes.some(s => s.punto);
  }

  comoLlegar(p: Punto) {
    return 'https://www.google.com/maps/dir/?api=1&destination=' + p.latitud + ',' + p.longitud;
  }

  ruta(v: Viaje) {
    const paradas = this.solicitudes
      .filter(s => s.estadoSolicitud === 'ACEPTADA' && s.punto)
      .sort((a, b) => (a.punto!.horaRecogida ?? '99').localeCompare(b.punto!.horaRecogida ?? '99'))
      .map(s => s.punto!.latitud + ',' + s.punto!.longitud);
    const params = new URLSearchParams({ api: '1', destination: v.destino, travelmode: 'driving' });
    if (paradas.length) params.set('waypoints', paradas.join('|'));
    return 'https://www.google.com/maps/dir/?' + params;
  }

  private cambiarReserva(peticion: () => Promise<unknown>, aviso: string) {
    return this.ejecutar(async () => {
      await peticion();
      this.aviso = aviso;
      this.editando = null;
      await this.cargarLista();
    });
  }

  solicitar(id: number, datos: { punto: Punto; mensaje: string }) {
    return this.cambiarReserva(
      () => this.api.solicitarPlaza(id, datos.punto, datos.mensaje),
      'Solicitud enviada al conductor.'
    );
  }

  apuntarseListaEspera(id: number) {

    return this.ejecutar(async () => {

      await this.api.apuntarseListaEspera(
        id,
        this.idUsuario
      );

      this.listaEspera.add(id);
      this.aviso = 'Te has apuntado a la lista de espera.';

    });

  }

  sacarListaEspera(idViaje: number, idUsuario: number) {

    if (!confirm('¿Quieres sacar a esta persona de la lista de espera?')) {
      return;
    }

    return this.ejecutar(async () => {

      await this.api.eliminarDeListaEspera(
        idViaje,
        this.idUsuario,
        idUsuario
      );

      this.aviso =
        'Persona eliminada de la lista de espera.';

      await this.cargarLista();

    });

  }

  cancelarViaje(id: number) {
    if (!confirm('¿Cancelar el viaje completo y avisar a los pasajeros confirmados?')) return;
    return this.cambiarReserva(() => this.api.cancelarViaje(id), 'Viaje cancelado.');
  }

  esperar(id: number) {
    return this.cambiarReserva(() => this.api.accionViaje(id, 'espera'), 'Estás en la lista de espera.');
  }

  indicarRecogida(s: Solicitud, datos: { punto: Punto; mensaje: string }) {
    return this.cambiarReserva(() => this.api.indicarRecogida(s, datos),
      s.venceUtc ? 'Punto guardado. Acepta la invitación para confirmar la plaza.'
        : 'Punto enviado. Pendiente de aprobación del conductor.');
  }

  aprobar(s: Solicitud) {
    return this.cambiarReserva(() => this.api.aprobarSolicitud(s), 'Plaza confirmada.');
  }

  proponer(s: Solicitud, punto: Punto) {
    return this.cambiarReserva(() => this.api.proponer(s.idSolicitud, punto),
      'Propuesta enviada. El pasajero debe responder.');
  }

  aceptarAlternativa(s: Solicitud) {
    return this.cambiarReserva(() => this.api.aceptarAlternativa(s), 'Plaza confirmada.');
  }

  invitar(id: number, idInvitado: number) {
    return this.cambiarReserva(() => this.api.invitarUsuario(id, idInvitado), 'Invitación enviada.');
  }

  turnoVigente(s: Solicitud) {
    return !!s.venceUtc && Date.parse(s.venceUtc) > Date.now();
  }

  aceptar(s: Solicitud) {
    return this.cambiarReserva(() => this.api.aceptarInvitacion(s.idViaje, s.idSolicitud), 'Reserva confirmada.');
  }

  cancelar(id: number, idPasajero: number, rechazo = false) {
    if (!confirm(rechazo ? '¿Confirmas el rechazo?' : '¿Confirmas la cancelación?')) return;
    const solicitud = this.solicitudDe(idPasajero);
    return this.cambiarReserva(() => this.api.cancelarReserva(id, idPasajero, solicitud),
      rechazo ? 'Solicitud rechazada.' : 'Cancelación realizada correctamente.');
  }
}
