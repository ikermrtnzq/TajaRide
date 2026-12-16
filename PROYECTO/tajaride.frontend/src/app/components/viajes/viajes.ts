import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import {
  Viaje,
  Pasajero,
  Solicitud,
  PersonaListaEspera,
  NuevoViaje
} from '../../models/Viaje';
import { AuthService } from '../../services/auth.service';
import { ServiceViajes } from '../../services/viajes.service';

@Component({
  selector: 'app-viajes',
  standalone: false,
  templateUrl: './viajes.html',
  styleUrl: './viajes.css'
})
export class Viajes implements OnInit {

  idUsuario = 0;
  conductor = '';

  cargando = false;
  error = '';
  aviso = '';

  viajes: Viaje[] = [];
  pasajeros: Pasajero[] = [];
  pendientes: Solicitud[] = [];
  listaEsperaViaje: PersonaListaEspera[] = [];

  capacidad = 4;
  capacidades = [2, 3, 4];

  nuevo = this.formularioVacio();

  detalle: Viaje | null = null;

  mensaje = '';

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

  private reservas = new Set<number>();
  private viajesPorConductor = new Map<number, number>();
  listaEspera = new Set<number>();

  constructor(
    private api: ServiceViajes,
    private auth: AuthService,
    private cdr: ChangeDetectorRef
  ) {}

  async ngOnInit(): Promise<void> {

    if (!sessionStorage.getItem('token')) {
      return;
    }

    await this.ejecutar(async () => {

      const perfil = await this.auth.obtenerPerfilAsync();

      const id = Number(perfil?.usuario?.idUsuario);

      if (!Number.isSafeInteger(id) || id <= 0) {
        this.error = 'No se ha podido identificar al usuario.';
        return;
      }

      this.idUsuario = id;

      this.conductor = [
        perfil.usuario.nombre,
        perfil.usuario.apellidos
      ].filter(Boolean).join(' ');

      await this.cargarLista();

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

      await accion();

    } catch (e) {

      if (this.aviso) {

        this.error =
          'La operación se realizó, pero no se pudo actualizar la información.';

      } else if (e instanceof HttpErrorResponse) {

        if (e.status === 401) {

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
      this.cdr.markForCheck();

    }
  }

  private async cargarLista(): Promise<void> {

    const [viajes, reservas] = await Promise.all([
      this.api.getViajes(),
      this.api.getMisReservas(this.idUsuario)
    ]);

    this.reservas = new Set(
      reservas.map(v => v.idViaje)
    );

    this.viajesPorConductor = new Map<number, number>();

    for (const viaje of reservas) {
      if (this.pasado(viaje)) {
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

    if (!v.fechaViaje || !v.horaSalida) {
      return false;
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
    this.mensaje = '';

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

  private async cargarDetalle(id: number): Promise<void> {

    const [viaje, pasajeros, solicitudes, listaEsperaViaje] =
      await Promise.all([

        this.api.findViaje(id),

        this.api.getPasajeros(id),

        this.api.getSolicitudes(id, this.idUsuario),

        this.api.getListaEspera(id)

      ]);

    this.detalle = viaje;

    this.pasajeros = pasajeros;

    this.pendientes = solicitudes.filter(
      s => s.estadoSolicitud === 'PENDIENTE'
    );

    this.listaEsperaViaje = listaEsperaViaje;

    if (listaEsperaViaje.some(p => p.idUsuario === this.idUsuario)) {
      this.listaEspera.add(id);
    } else {
      this.listaEspera.delete(id);
    }

    this.viajes = this.viajes.map(v =>
      v.idViaje === id ? viaje : v
    );

  }

  verDetalle(
    id: number,
    ventana: HTMLDialogElement
  ) {

    return this.ejecutar(async () => {

      this.mensaje = '';

      await this.cargarDetalle(id);

      this.cdr.detectChanges();

      ventana.showModal();

    });

  }

  get miSolicitud(): Solicitud | undefined {

    return this.pendientes.find(
      s => s.idUsuario === this.idUsuario
    );

  }

  get confirmado(): boolean {

    return this.pasajeros.some(
      p => p.idUsuario === this.idUsuario
    );

  }

  get solicitudesPendientes(): Solicitud[] {

    return this.pendientes.filter(
      s => s.tipoSolicitud === 'SOLICITUD'
    );

  }

  get invitacionesPendientes(): Solicitud[] {

    return this.pendientes.filter(
      s => s.tipoSolicitud === 'INVITACION'
    );

  }

  private cambiarReserva(
    id: number,
    peticion: () => Promise<unknown>,
    aviso: string
  ) {

    return this.ejecutar(async () => {

      await peticion();

      this.aviso = aviso;

      this.mensaje = '';

      await this.cargarDetalle(id);

      await this.cargarLista();

    });

  }

  solicitar(id: number) {

    return this.cambiarReserva(

      id,

      () => this.api.solicitarPlaza(
        id,
        this.idUsuario,
        this.mensaje.trim()
      ),

      'Solicitud enviada al conductor.'

    );

  }

  apuntarseListaEspera(id: number) {

    return this.ejecutar(async () => {

      await this.api.apuntarseListaEspera(
        id,
        this.idUsuario
      );

      this.aviso = 'Te has apuntado a la lista de espera.';

      await this.cargarDetalle(id);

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

      await this.cargarDetalle(idViaje);

    });

  }

  salirListaEspera(idViaje: number) {

    if (!confirm('¿Quieres salir de la lista de espera de este viaje?')) {
      return;
    }

    return this.ejecutar(async () => {

      await this.api.salirListaEspera(
        idViaje,
        this.idUsuario
      );

      this.aviso = 'Has salido de la lista de espera.';

      await this.cargarDetalle(idViaje);

    });

  }

  aprobar(id: number, idPasajero: number) {

    return this.cambiarReserva(

      id,

      () => this.api.aprobarSolicitud(
        id,
        this.idUsuario,
        idPasajero
      ),

      'Solicitud aceptada. Plaza confirmada.'

    );

  }

  rechazar(id: number, idPasajero: number) {

    if (!confirm('¿Quieres rechazar esta solicitud?')) {
      return;
    }

    return this.cambiarReserva(

      id,

      () => this.api.cancelarReserva(
        id,
        this.idUsuario,
        idPasajero
      ),

      'Solicitud rechazada.'

    );

  }

  invitar(id: number, idInvitado: number) {

    return this.cambiarReserva(

      id,

      () => this.api.invitarUsuario(
        id,
        this.idUsuario,
        idInvitado
      ),

      'Invitación enviada correctamente.'

    );

  }

  aceptar(id: number) {

    return this.cambiarReserva(

      id,

      () => this.api.aceptarInvitacion(
        id,
        this.idUsuario
      ),

      'Reserva confirmada correctamente.'

    );

  }

  cancelar(id: number, idPasajero: number) {

    if (!confirm('¿Confirmas la cancelación?')) {
      return;
    }

    return this.cambiarReserva(

      id,

      () => this.api.cancelarReserva(
        id,
        this.idUsuario,
        idPasajero
      ),

      'Cancelación realizada correctamente.'

    );

  }

} 
