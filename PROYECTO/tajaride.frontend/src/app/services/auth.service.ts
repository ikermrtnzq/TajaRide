import { Injectable } from "@angular/core";
import { HttpClient, HttpHeaders } from "@angular/common/http";
import { firstValueFrom } from "rxjs";
import { environment } from "../../environments/environment.development";
import { ServiceSignal } from './service.signal';

@Injectable()
export class AuthService {

    url = environment.urlTajamar;

    constructor(
        private _http: HttpClient,
        private _signal: ServiceSignal
    ) {}

    async iniciarSesionAsync(email: string, password: string): Promise<any> {
        let endpoint = "api/Auth/Login";

        let credenciales = {
            userName: email,
            password: password
        };

        let respuesta = await firstValueFrom(
            this._http.post<any>(this.url + endpoint, credenciales)
        );

        sessionStorage.setItem("token", respuesta.response);
        sessionStorage.setItem("role", respuesta.role);
        sessionStorage.setItem("idrole", respuesta.idrole.toString());

        let perfil = await this.obtenerPerfilAsync();
        this._signal.usuario.set(perfil.usuario.nombre + ' ' + perfil.usuario.apellidos);

        return respuesta;
    }

    async obtenerPerfilAsync(): Promise<any> {
        let endpoint = "api/Usuarios/Perfil";

        let token = sessionStorage.getItem("token");

        let cabeceras = new HttpHeaders({
            Authorization: "Bearer " + token
        });

        return firstValueFrom(
            this._http.get<any>(this.url + endpoint, { headers: cabeceras })
        );
    }
}