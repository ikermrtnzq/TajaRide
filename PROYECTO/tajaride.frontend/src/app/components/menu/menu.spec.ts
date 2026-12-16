import { RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { Notificaciones } from '../notificaciones/notificaciones';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Menu } from './menu';

describe('Menu', () => {
  let component: Menu;
  let fixture: ComponentFixture<Menu>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RouterModule.forRoot([])],
      declarations: [Menu, Notificaciones],
      providers: [{ provide: AuthService, useValue: { obtenerPerfilAsync: async () => ({ usuario: { nombre: "Ana", apellidos: "Prueba" } }) } }],
    }).compileComponents();

    fixture = TestBed.createComponent(Menu);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
