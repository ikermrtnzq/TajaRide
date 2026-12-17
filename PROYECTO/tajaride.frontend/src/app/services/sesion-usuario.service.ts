import { Injectable } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { ServiceSignal } from './service.signal';
import { AuthService } from './auth.service';

export interface Institucional {
  idUsuario: number;
  nombre: string;
  apellidos: string;
  imagen?: string;
  email?: string;
  curso?: string;
  role?: string;
  estadoUsuario?: boolean;
  estado?: boolean;
}

@Injectable()
export class SesionUsuarioService {
  constructor(private auth: AuthService, private sesion: ServiceSignal) {}

  estaLogueado(): boolean {
    return this.sesion.estado() === 'autenticada';
  }

  async obtenerPerfil(): Promise<Institucional> {
    const token = sessionStorage.getItem('token');
    if (!token) {
      this.sesion.limpiar('anonima');
      throw new Error('Sesión no disponible');
    }
    const actual = this.sesion.perfilActual(token);
    if (actual && Number.isSafeInteger(Number(actual.idUsuario)) && Number(actual.idUsuario) > 0) return actual;

    this.sesion.limpiar('cargando');
    try {
      const { usuario } = await this.auth.obtenerPerfilAsync(token);
      const id = Number(usuario?.idUsuario);
      if (token !== sessionStorage.getItem('token') || !Number.isSafeInteger(id) || id <= 0) {
        throw new Error('Perfil no disponible');
      }
      this.sesion.autenticar(token, usuario);
      return usuario;
    } catch (error) {
      if (token === sessionStorage.getItem('token')) {
        if (error instanceof HttpErrorResponse && [401, 403].includes(error.status)) {
          this.cerrarSesion();
        } else {
          this.sesion.limpiar('error');
        }
      }
      throw error;
    }
  }

  async obtenerIdUsuario(): Promise<number | null> {
    try { return Number((await this.obtenerPerfil()).idUsuario); }
    catch { return null; }
  }

  obtenerNombre(): string {
    return this.sesion.usuario() || 'Usuario';
  }

  cerrarSesion(): void {
    for (const clave of ['token', 'role', 'idrole']) sessionStorage.removeItem(clave);
    this.sesion.limpiar('anonima');
  }
}
