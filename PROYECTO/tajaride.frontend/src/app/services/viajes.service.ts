import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../environments/environment.development';

import {
  Viaje,
  Coche,
  Pasajero,
  Solicitud,
  PersonaListaEspera,
  NuevoViaje
} from '../models/Viaje';

@Injectable()
export class ServiceViajes {

  constructor(private _http: HttpClient) {}

  getViajes(): Promise<Viaje[]> {

    let request = 'api/viajes';

    return firstValueFrom(
      this._http.get<Viaje[]>(environment.url + request)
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
      this._http.get<Viaje[]>(environment.url + request)
    );
  }

  getMisReservas(idUsuario: number): Promise<Viaje[]> {

    let request = 'api/viajes/reservas/' + idUsuario;

    return firstValueFrom(
      this._http.get<Viaje[]>(environment.url + request)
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
        { params: params }
      )
    );
  }

  getPasajeros(idViaje: number): Promise<Pasajero[]> {

    let request = 'api/viajes/' + idViaje + '/pasajeros';

    return firstValueFrom(
      this._http.get<Pasajero[]>(environment.url + request)
    );
  }

  getSolicitudes(
    idViaje: number,
    idUsuario: number
  ): Promise<Solicitud[]> {

    let request = 'api/solicitudes/viaje/' + idViaje;

    let params = new HttpParams()
      .set('idUsuario', idUsuario);

    return firstValueFrom(
      this._http.get<Solicitud[]>(
        environment.url + request,
        { params: params }
      )
    );
  }

  getListaEspera(idViaje: number): Promise<PersonaListaEspera[]> {

    let request = 'api/ListaEspera/viaje/' + idViaje;

    return firstValueFrom(
      this._http.get<PersonaListaEspera[]>(environment.url + request)
    );
  }

  solicitarPlaza(
    idViaje: number,
    idUsuario: number,
    mensaje: string
  ) {

    let request = 'api/solicitudes/solicitar';

    let params = new HttpParams()
      .set('idViaje', idViaje)
      .set('idUsuario', idUsuario)
      .set('mensaje', mensaje.trim());

    return firstValueFrom(
      this._http.post(
        environment.url + request,
        null,
        { params: params }
      )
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
        { params: params }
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
        { params: params }
      )
    );
  }

  salirListaEspera(idViaje: number, idUsuario: number) {

    let request =
      'api/ListaEspera/viaje/' + idViaje +
      '/usuario/' + idUsuario +
      '/salir';

    return firstValueFrom(
      this._http.delete(environment.url + request)
    );
  }

  aprobarSolicitud(
    idViaje: number,
    idConductor: number,
    idPasajero: number
  ) {

    let request = 'api/solicitudes/aprobar/' + idViaje;

    let params = new HttpParams()
      .set('idConductor', idConductor)
      .set('idPasajero', idPasajero);

    return firstValueFrom(
      this._http.put(
        environment.url + request,
        null,
        { params: params }
      )
    );
  }

  invitarUsuario(
    idViaje: number,
    idConductor: number,
    idInvitado: number
  ) {

    let request = 'api/solicitudes/invitar';

    let params = new HttpParams()
      .set('idViaje', idViaje)
      .set('idConductor', idConductor)
      .set('idInvitado', idInvitado);

    return firstValueFrom(
      this._http.post(
        environment.url + request,
        null,
        { params: params }
      )
    );
  }

  aceptarInvitacion(
    idViaje: number,
    idUsuario: number
  ) {

    let request = 'api/solicitudes/aceptar/' + idViaje;

    let params = new HttpParams()
      .set('idUsuario', idUsuario);

    return firstValueFrom(
      this._http.put(
        environment.url + request,
        null,
        { params: params }
      )
    );
  }

  cancelarReserva(
    idViaje: number,
    idUsuario: number,
    idPasajero: number
  ) {

    let request = 'api/solicitudes/cancelar/' + idViaje;

    let params = new HttpParams()
      .set('idUsuario', idUsuario)
      .set('idPasajero', idPasajero);

    return firstValueFrom(
      this._http.put(
        environment.url + request,
        null,
        { params: params }
      )
    );
  }
}