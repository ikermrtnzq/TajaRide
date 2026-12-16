import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../environments/environment.development';

import {
  Viaje,
  Coche,
  Pasajero,
  Solicitud,
  Punto,
  PersonaListaEspera,
  NuevoViaje
} from '../models/Viaje';

@Injectable()
export class ServiceViajes {

  constructor(private _http: HttpClient) {}

  private get sesion() {
    return {
      headers: { Authorization: 'Bearer ' + sessionStorage.getItem('token') },
      timeout: 20000
    };
  }

  getViajes(): Promise<Viaje[]> {

    let request = 'api/viajes';

    return firstValueFrom(
      this._http.get<Viaje[]>(environment.url + request, { timeout: 8000 })
    );
  }

  findViaje(idViaje: number): Promise<Viaje> {

    let request = 'api/viajes/' + idViaje;

    return firstValueFrom(
      this._http.get<Viaje>(environment.url + request)
    );
  }

  buscarViajes(
    inicio: string,
    destino: string,
    fecha: string
  ): Promise<Viaje[]> {

    let request = 'api/viajes/buscar';

    let params = new HttpParams();

    if (inicio.trim()) {
      params = params.set('inicio', inicio.trim());
    }

    if (destino.trim()) {
      params = params.set('destino', destino.trim());
    }

    if (fecha) {
      params = params.set('fecha', fecha);
    }

    return firstValueFrom(
      this._http.get<Viaje[]>(environment.url + request, {
        params: params
      })
    );
  }

  getMisViajes(idUsuario: number): Promise<Viaje[]> {

    let request = 'api/viajes/usuario/' + idUsuario;

    return firstValueFrom(
      this._http.get<Viaje[]>(environment.url + request, this.sesion)
    );
  }

  getMisReservas(idUsuario: number): Promise<Viaje[]> {

    let request = 'api/viajes/reservas/' + idUsuario + '?incluirPendientes=true';

    return firstValueFrom(
      this._http.get<Viaje[]>(environment.url + request, this.sesion)
    );
  }

  getCoches(idUsuario: number): Promise<Coche[]> {

    let request = 'api/coches/usuario/' + idUsuario;

    return firstValueFrom(
      this._http.get<Coche[]>(environment.url + request)
    );
  }

  crearCoche(
    idUsuario: number,
    capacidad: number
  ): Promise<Coche> {

    let request = 'api/coches';

    let coche = {
      idUsuario: idUsuario,
      capacidad: String(capacidad)
    };

    return firstValueFrom(
      this._http.post<Coche>(
        environment.url + request,
        coche
      )
    );
  }

  crearViaje(
    viaje: NuevoViaje,
    idUsuario: number,
    capacidad?: number
  ) {

    let request = 'api/viajes';

    let params = new HttpParams()
      .set('idUsuario', idUsuario);

    if (capacidad !== undefined) {
      params = params.set('plazas', capacidad);
    }

    return firstValueFrom(
      this._http.post(
        environment.url + request,
        viaje,
        { ...this.sesion, params }
      )
    );
  }

  getPasajeros(idViaje: number): Promise<Pasajero[]> {

    let request = 'api/viajes/' + idViaje + '/pasajeros';

    return firstValueFrom(
      this._http.get<Pasajero[]>(environment.url + request, this.sesion)
    );
  }

  accionViaje(id: number, accion: string, mensaje?: string) {
    return firstValueFrom(this._http.post(
      environment.url + 'api/solicitudes/viaje/' + id + '/' + accion,
      mensaje ? JSON.stringify(mensaje) : null,
      { ...this.sesion, headers: { ...this.sesion.headers, 'Content-Type': 'application/json' } }
    ));
  }

  cancelarViaje(id: number) {
    return firstValueFrom(this._http.put(
      environment.url + 'api/solicitudes/viaje/' + id + '/cancelar', null, this.sesion
    ));
  }

  getSolicitudes(idViaje: number): Promise<Solicitud[]> {
    return firstValueFrom(this._http.get<Solicitud[]>(
      environment.url + 'api/solicitudes/viaje/' + idViaje, this.sesion
    ));
  }

  getListaEspera(idViaje: number): Promise<PersonaListaEspera[]> {

    let request = 'api/ListaEspera/viaje/' + idViaje;

    return firstValueFrom(
      this._http.get<PersonaListaEspera[]>(environment.url + request, this.sesion)
    );
  }

  apuntarseListaEspera(
    idViaje: number,
    idUsuario: number
  ) {

    let request = 'api/ListaEspera/alta';

    let params = new HttpParams()
      .set('idViaje', idViaje)
      .set('idUsuario', idUsuario);

    return firstValueFrom(
      this._http.post(
        environment.url + request,
        null,
        { ...this.sesion, params }
      )
    );
  }

  eliminarDeListaEspera(
    idViaje: number,
    idConductor: number,
    idUsuario: number
  ) {

    let request =
      'api/ListaEspera/viaje/' + idViaje +
      '/usuario/' + idUsuario;

    let params = new HttpParams()
      .set('idConductor', idConductor);

    return firstValueFrom(
      this._http.delete(
        environment.url + request,
        { ...this.sesion, params }
      )
    );
  }

  solicitarPlaza(idViaje: number, punto: Punto, mensaje: string) {
    return firstValueFrom(this._http.post(
      environment.url + 'api/solicitudes/solicitar',
      { ...punto, mensaje }, { ...this.sesion, params: { idViaje } }
    ));
  }

  proponer(idSolicitud: number, punto: Punto) {
    return firstValueFrom(this._http.put(
      environment.url + 'api/solicitudes/' + idSolicitud + '/alternativa',
      punto, this.sesion
    ));
  }

  private responder(accion: string, idViaje: number, params: Record<string, number | boolean>) {
    return firstValueFrom(this._http.put(
      environment.url + 'api/solicitudes/' + accion + '/' + idViaje,
      null, { ...this.sesion, params }
    ));
  }

  indicarRecogida(s: Solicitud, datos: { punto: Punto; mensaje: string }) {
    return firstValueFrom(this._http.put(
      environment.url + 'api/solicitudes/viaje/' + s.idViaje + '/recogida/' + s.idSolicitud,
      { ...datos.punto, mensaje: datos.mensaje }, this.sesion
    ));
  }

  aprobarSolicitud(s: Solicitud) {
    return this.responder('aprobar', s.idViaje, {
      idPasajero: s.idUsuario, idSolicitud: s.idSolicitud
    });
  }

  aceptarAlternativa(s: Solicitud) {
    return this.responder('aceptar-alternativa', s.idViaje, { idSolicitud: s.idSolicitud });
  }

  invitarUsuario(idViaje: number, idInvitado: number) {
    return firstValueFrom(this._http.post(
      environment.url + 'api/solicitudes/invitar', null,
      { ...this.sesion, params: { idViaje, idInvitado } }
    ));
  }

  aceptarInvitacion(idViaje: number, idSolicitud: number) {
    return this.responder('aceptar', idViaje, { idSolicitud });
  }

  cancelarReserva(idViaje: number, idPasajero: number, solicitud?: Solicitud) {
    return this.responder('cancelar', idViaje, {
      idPasajero, ...(solicitud ? {
        idSolicitud: solicitud.idSolicitud, soloPendiente: solicitud.estadoSolicitud === 'PENDIENTE'
      } : {})
    });
  }
}
