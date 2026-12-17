import { computed, Injectable, signal } from '@angular/core';
import type { Institucional } from './sesion-usuario.service';

type EstadoSesion = 'cargando' | 'autenticada' | 'anonima' | 'error';

@Injectable({ providedIn: 'root' })
export class ServiceSignal {
  private readonly perfil = signal<Institucional | null>(null);
  private token: string | null = null;
  readonly estado = signal<EstadoSesion>(sessionStorage.getItem('token') ? 'cargando' : 'anonima');
  readonly usuario = computed(() => {
    const persona = this.perfil();
    return persona ? [persona.nombre, persona.apellidos].filter(Boolean).join(' ') || 'Usuario' : '';
  });

  perfilActual(token: string): Institucional | null {
    return token === this.token ? this.perfil() : null;
  }

  autenticar(token: string, usuario: Institucional): void {
    this.token = token;
    this.perfil.set(usuario);
    this.estado.set('autenticada');
  }

  limpiar(estado: Exclude<EstadoSesion, 'autenticada'>): void {
    this.token = null;
    this.perfil.set(null);
    this.estado.set(estado);
  }
}
