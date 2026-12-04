import { Injectable } from "@angular/core";
import { environment } from "../../environments/environment.development";
import { HttpClient } from "@angular/common/http";
import { firstValueFrom } from "rxjs";
import { Evento } from "../models/Evento";

@Injectable()
export class ServiceEventos {
    url = environment.url;

    constructor(
        private _http: HttpClient
    ) {}

    async obtenerEventosAsync(): Promise<Evento[]> {
        let endpoint = "api/eventos";
        return firstValueFrom(
            this._http.get<Evento[]>(this.url + endpoint)
        );
    }
}