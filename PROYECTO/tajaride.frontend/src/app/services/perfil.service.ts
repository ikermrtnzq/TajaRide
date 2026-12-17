import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../environments/environment.development';

export interface DatosPerfil {
  idUsuario: number;
  localidad: string | null;
  descripcion: string | null;
  foto: string | null;
  preferencias: number;
  avisos: number;
  visibilidad: number;
}

export interface Resumen {
  perfil: DatosPerfil;
  total: number;
  conductor: number;
  pasajero: number;
}

@Injectable({ providedIn: 'root' })
export class PerfilService {
  private http = inject(HttpClient);
  private url = environment.url + 'api/perfil';

  private get opciones() {
    return { headers: { Authorization: 'Bearer ' + sessionStorage.getItem('token') }, timeout: 25000 };
  }

  obtener() {
    return firstValueFrom(this.http.get<Resumen>(this.url, this.opciones));
  }

  guardar(datos: DatosPerfil, foto?: File, quitarFoto = false) {
    const form = new FormData();
    for (const campo of ['localidad', 'descripcion', 'preferencias', 'avisos', 'visibilidad'] as const) {
      form.set(campo, String(datos[campo] ?? ''));
    }
    if (foto) form.set('foto', foto);
    if (quitarFoto) form.set('quitarFoto', 'true');
    return firstValueFrom(this.http.put<DatosPerfil>(this.url, form, this.opciones));
  }
}
