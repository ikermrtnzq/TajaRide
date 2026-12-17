import { Component, OnInit, inject } from '@angular/core';
import { ChatService } from '../../services/chat.service';
import { ViewChild } from '@angular/core';
import { Notificaciones } from '../notificaciones/notificaciones';
import { SesionUsuarioService } from '../../services/sesion-usuario.service';
import { Router } from '@angular/router';
import { ServiceSignal } from '../../services/service.signal';

@Component({
  selector: 'app-menu',
  standalone: false,
  styleUrl: './menu.css',
  templateUrl: './menu.html',
})
export class Menu implements OnInit {
  readonly chat = inject(ChatService);
  menuAbierto = false;

  private readonly router = inject(Router);
  private readonly sesion = inject(SesionUsuarioService);
  private readonly signals = inject(ServiceSignal);
  readonly usuario = this.signals.usuario;
  readonly estado = this.signals.estado;

  @ViewChild(Notificaciones) avisos?: Notificaciones;

  ngOnInit(): void {
    if (sessionStorage.getItem('token')) this.reintentar();
  }

  async cerrarSesion(): Promise<void> {
    await this.avisos?.desactivar().catch(() => undefined);
    this.sesion.cerrarSesion();
    sessionStorage.clear();
    await this.router.navigate(['/']);
  }

  irPerfil(): void {
    void this.router.navigate(['/perfil']);
  }

  reintentar(): void {
    void this.sesion.obtenerIdUsuario();
  }
}
