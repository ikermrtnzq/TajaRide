import { TestBed } from '@angular/core/testing';
import { FormsModule } from '@angular/forms';
import { PerfilService } from '../../services/perfil.service';
import { SesionUsuarioService } from '../../services/sesion-usuario.service';
import { Perfil } from './perfil';

describe('Perfil', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FormsModule],
      declarations: [Perfil],
      providers: [
        { provide: SesionUsuarioService, useValue: {
          obtenerPerfil: async () => ({ idUsuario: 1, nombre: 'Ana', apellidos: 'Prueba' })
        }},
        { provide: PerfilService, useValue: {
          obtener: async () => ({ perfil: { idUsuario: 1, preferencias: 0 }, total: 0, conductor: 0, pasajero: 0 })
        }}
      ]
    }).compileComponents();
  });

  it('muestra las iniciales y el estado vacío', async () => {
    const fixture = TestBed.createComponent(Perfil);
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('.avatar').textContent.trim()).toBe('AP');
    expect(fixture.nativeElement.textContent).toContain('Configurar preferencias');
  });

  it('conserva música al cambiar de conversación a silencio sin modificar los datos guardados', async () => {
    const fixture = TestBed.createComponent(Perfil);
    fixture.detectChanges();
    await fixture.whenStable();
    const perfil = fixture.componentInstance;
    perfil.borrador = { ...perfil.datos!.perfil };
    for (const valor of [1, 2, 4]) perfil.alternar('preferencias', valor);
    expect(perfil.borrador.preferencias).toBe(5);
    expect(perfil.datos!.perfil.preferencias).toBe(0);
  });
});
