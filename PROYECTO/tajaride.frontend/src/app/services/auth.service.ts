import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../environments/environment.development';
import { ServiceSignal } from './service.signal';

/*
Usuario: "Tú correo de tajamar"
Contraseña: "12345"
*/
@Injectable()
export class AuthService {
  url = environment.urlTajamar;

  constructor(
    private _http: HttpClient,
    private _signal: ServiceSignal,
  ) {}

  async iniciarSesionAsync(email: string, password: string): Promise<any> {
    let endpoint = 'api/Auth/Login';

    let credenciales = {
      userName: email,
      password: password,
    };

    let respuesta = await firstValueFrom(this._http.post<any>(this.url + endpoint, credenciales, { timeout: 15000 }));

    if (!respuesta?.response) throw new Error('Falta el token de sesión');

    const perfil = await this.obtenerPerfilAsync(respuesta.response).catch(() => null);
    if (!perfil?.usuario) throw new Error('Perfil no disponible');

    sessionStorage.setItem('token', respuesta.response);
    sessionStorage.setItem('role', respuesta.role ?? '');
    sessionStorage.setItem('idrole', String(respuesta.idrole ?? respuesta.idRole ?? ''));
    this._signal.usuario.set(perfil.usuario.nombre + ' ' + perfil.usuario.apellidos);

    return respuesta;
  }

  async obtenerPerfilAsync(token = sessionStorage.getItem('token')): Promise<any> {
    let endpoint = 'api/Usuarios/Perfil';



    let cabeceras = new HttpHeaders({
      Authorization: 'Bearer ' + token,
    });

    return firstValueFrom(this._http.get<any>(this.url + endpoint, { headers: cabeceras, timeout: 15000 }));
  }
}
