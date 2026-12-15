import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Router, RouterModule } from '@angular/router';
import { App } from './app';

@Component({ selector: 'app-menu, app-footer', template: '' })
class NavegacionStub {}

@Component({ template: '' })
class PaginaStub {}

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        NavegacionStub,
        RouterModule.forRoot([
          { path: '', component: PaginaStub },
          { path: 'inicio', component: PaginaStub },
        ]),
      ],
      declarations: [App],
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(App);
    const app = fixture.componentInstance;
    expect(app).toBeTruthy();
  });

  it('muestra el menú y el pie en la página de inicio y los oculta en el acceso', async () => {
    const fixture = TestBed.createComponent(App);
    const router = TestBed.inject(Router);
    const pagina: HTMLElement = fixture.nativeElement;

    await router.navigateByUrl('/inicio');
    await fixture.whenStable();
    expect(pagina.querySelector('app-menu')).not.toBeNull();
    expect(pagina.querySelector('app-footer')).not.toBeNull();

    await router.navigateByUrl('/');
    await fixture.whenStable();
    expect(pagina.querySelector('app-menu, app-footer')).toBeNull();
  });
});
