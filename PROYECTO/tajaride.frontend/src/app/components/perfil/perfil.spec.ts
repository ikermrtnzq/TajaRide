import { RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Perfil } from './perfil';

describe('Perfil', () => {
  let component: Perfil;
  let fixture: ComponentFixture<Perfil>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RouterModule.forRoot([])],
      declarations: [Perfil],
      providers: [{ provide: AuthService, useValue: { obtenerPerfilAsync: async () => ({ usuario: { nombre: "Ana", apellidos: "Prueba" } }) } }],
    }).compileComponents();

    fixture = TestBed.createComponent(Perfil);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
