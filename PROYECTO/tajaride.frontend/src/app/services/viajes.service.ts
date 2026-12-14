import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';

import { environment } from '../../environments/environment.development';

import {
  Viaje,
  Coche,
  Pasajero,
  Solicitud,
  NuevoViaje
} from '../models/Viaje';

@Injectable()
export class ServiceViajes {

  constructor(private _http: HttpClient) {}

  // Obtener todos los viajes
  getViajes(): Promise<Viaje[]> {

    let request = 'api/viajes';

    return firstValueFrom(
      this._http.get<Viaje[]>(environment.url + request)
    );
  }

  // Obtener un viaje por su ID
  findViaje(idViaje: number): Promise<Viaje> {

    let request = 'api/viajes/' + idViaje;

    return firstValueFrom(
      this._http.get<Viaje>(environment.url + request)
    );
  }

  // Buscar viajes por origen, destino y fecha
  buscarViajes(
    inicio: string,
    destino: string,
    fecha: string
  ): Promise<Viaje[]> {

    let request = 'api/viajes/buscar';

    let params = new HttpParams();

    if (inicio) {
      params = params.set('inicio', inicio);
    }

    if (destino) {
      params = params.set('destino', destino);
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

  // Viajes publicados por un usuario
  getMisViajes(idUsuario: number): Promise<Viaje[]> {

    let request = 'api/viajes/usuario/' + idUsuario;

    return firstValueFrom(
      this._http.get<Viaje[]>(environment.url + request)
    );
  }

  // Reservas confirmadas de un usuario
  getMisReservas(idUsuario: number): Promise<Viaje[]> {

    let request = 'api/viajes/reservas/' + idUsuario;

    return firstValueFrom(
      this._http.get<Viaje[]>(environment.url + request)
    );
  }

  // Obtener los coches de un usuario
  getCoches(idUsuario: number): Promise<Coche[]> {

    let request = 'api/coches/usuario/' + idUsuario;

    return firstValueFrom(
      this._http.get<Coche[]>(environment.url + request)
    );
  }

  // Registrar un coche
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

  // Publicar un viaje
  crearViaje(
    viaje: NuevoViaje,
    idUsuario: number
  ) {

    let request = 'api/viajes?idUsuario=' + idUsuario;

    return firstValueFrom(
      this._http.post(environment.url + request, viaje)
    );
  }

  // Obtener los pasajeros confirmados
  getPasajeros(idViaje: number): Promise<Pasajero[]> {

    let request = 'api/viajes/' + idViaje + '/pasajeros';

    return firstValueFrom(
      this._http.get<Pasajero[]>(environment.url + request)
    );
  }

  // Consultar solicitudes e invitaciones
  getSolicitudes(
    idViaje: number,
    idUsuario: number
  ): Promise<Solicitud[]> {

    let request = 'api/solicitudes/viaje/' + idViaje
      + '?idUsuario=' + idUsuario;

    return firstValueFrom(
      this._http.get<Solicitud[]>(environment.url + request)
    );
  }

  // Solicitar una plaza
  solicitarPlaza(
    idViaje: number,
    idUsuario: number,
    mensaje: string
  ) {

    let request = 'api/solicitudes/solicitar';

    let params = new HttpParams()
      .set('idViaje', idViaje)
      .set('idUsuario', idUsuario)
      .set('mensaje', mensaje);

    return firstValueFrom(
      this._http.post(
        environment.url + request,
        null,
        { params: params }
      )
    );
  }

  // Invitar a un compañero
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

  // Aceptar una invitación
  aceptarInvitacion(
    idViaje: number,
    idUsuario: number
  ) {

    let request = 'api/solicitudes/aceptar/' + idViaje
      + '?idUsuario=' + idUsuario;

    return firstValueFrom(
      this._http.put(environment.url + request, null)
    );
  }

  // Cancelar una reserva o solicitud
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