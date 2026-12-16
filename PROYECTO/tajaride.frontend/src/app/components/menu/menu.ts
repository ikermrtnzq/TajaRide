import { ChangeDetectorRef, Component, OnInit, Inject, inject } from '@angular/core';
import { ChatService } from '../../services/chat.service';
import { ViewChild } from '@angular/core';
import { Notificaciones } from '../notificaciones/notificaciones';
import { AuthService } from '../../services/auth.service';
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

  constructor(
    private _service: AuthService,
    private _router: Router,
    private _cdr: ChangeDetectorRef
  ) {}
  private _serviceSignal = inject(ServiceSignal);
  public usuario = this._serviceSignal.usuario;

  @ViewChild(Notificaciones) avisos?: Notificaciones;

  public async cerrarSesion(): Promise<void> {
    await this.avisos?.desactivar().catch(() => undefined);
    sessionStorage.clear();
    this.usuario.set('');
    this._cdr.detectChanges();
    this._router.navigate(['/']);
  }
  public async obtenerPerfil(): Promise<void>{
    if (sessionStorage.getItem('token')) {
            let perfil = await this._service.obtenerPerfilAsync();
            this.usuario.set(perfil.usuario.nombre + ' ' + perfil.usuario.apellidos);
    }
  }
  public irPerfil(): void {
    this._router.navigate(['/perfil']);
  }
  async ngOnInit(): Promise<void> {
    if (!this.usuario() && sessionStorage.getItem('token')) {
            await this.obtenerPerfil();
    }
  }


}
