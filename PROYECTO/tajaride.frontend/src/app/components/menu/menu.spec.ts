import { Component } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { RouterLink, RouterModule } from '@angular/router';
import { By } from '@angular/platform-browser';
import { SesionUsuarioService } from '../../services/sesion-usuario.service';
import { AuthService } from '../../services/auth.service';
import { Menu } from './menu';

@Component({ selector: 'app-notificaciones', template: '' })
class AvisosStub {}

describe('Menu', () => {
  let http: HttpTestingController;
  let sesion: SesionUsuarioService;
  const usuario = { idUsuario: 1, nombre: 'Ana', apellidos: 'Prueba' };
  const perfil = () => http.expectOne(req => req.url.endsWith('/api/Usuarios/Perfil'));

  beforeEach(() => {
    sessionStorage.removeItem('token');
    TestBed.configureTestingModule({
      imports: [RouterModule.forRoot([]), AvisosStub],
      declarations: [Menu],
      providers: [provideHttpClient(), provideHttpClientTesting(), SesionUsuarioService, AuthService],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    TestBed.inject(SesionUsuarioService).cerrarSesion();
    http.verify();
  });

  it('usa RouterLink en todas las rutas del menú y muestra el acceso sin token', () => {
    const fixture = TestBed.createComponent(Menu);
    fixture.detectChanges();
    const enlaces = fixture.debugElement.queryAll(By.css('a'));
    expect(enlaces.every(a => a.providerTokens.includes(RouterLink))).toBe(true);
    expect(fixture.nativeElement.querySelector('.btn-login')).toBeTruthy();
  });

  it('comparte una sola consulta durante la recuperación sin mostrar el acceso', async () => {
    sessionStorage.setItem('token', 'primera');
    const fixture = TestBed.createComponent(Menu);
    fixture.detectChanges();
    sesion = TestBed.inject(SesionUsuarioService);
    const datos = sesion.obtenerPerfil();
    expect(fixture.componentInstance.estado()).toBe('cargando');
    expect(fixture.nativeElement.querySelector('.btn-login')).toBeNull();
    perfil().flush({ usuario });
    await datos;
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('.nombre-usuario').textContent.trim()).toBe('Ana Prueba');
    expect(await sesion.obtenerIdUsuario()).toBe(1);
    sesion.cerrarSesion();
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('.btn-login')).toBeTruthy();
  });

  it('descarta respuestas antiguas y distingue un fallo de red de una sesión rechazada', async () => {
    sessionStorage.setItem('token', 'primera');
    const fixture = TestBed.createComponent(Menu);
    fixture.detectChanges();
    sesion = TestBed.inject(SesionUsuarioService);
    const anterior = perfil();
    sessionStorage.setItem('token', 'segunda');
    const segunda = sesion.obtenerIdUsuario();
    anterior.flush({ usuario });
    perfil().flush(null, { status: 503, statusText: 'Sin conexión' });
    expect(await segunda).toBeNull();
    expect(fixture.componentInstance.estado()).toBe('error');
    expect(fixture.componentInstance.usuario()).toBe('');
    const reintento = sesion.obtenerIdUsuario();
    perfil().flush(null, { status: 401, statusText: 'Sin autorización' });
    expect(await reintento).toBeNull();
    expect(fixture.componentInstance.estado()).toBe('anonima');
    expect(sessionStorage.getItem('token')).toBeNull();
  });
});
