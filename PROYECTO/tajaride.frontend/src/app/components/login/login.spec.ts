import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { Login } from './login';

describe('Login', () => {
  const iniciarSesionAsync = vi.fn<AuthService['iniciarSesionAsync']>();
  const navigate = vi.fn<Router['navigate']>();
  let fixture: ComponentFixture<Login>;
  let formulario: HTMLFormElement;

  beforeEach(async () => {
    iniciarSesionAsync.mockReset().mockResolvedValue({});
    navigate.mockReset().mockResolvedValue(true);
    await TestBed.configureTestingModule({
      declarations: [Login],
      imports: [FormsModule],
      providers: [
        { provide: AuthService, useValue: { iniciarSesionAsync } },
        { provide: Router, useValue: { navigate } },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(Login);
    await fixture.whenStable();
    formulario = fixture.nativeElement.querySelector('form');
  });

  async function enviar(correo: string) {
    const usuario = formulario.querySelector<HTMLInputElement>('[name="cajaemail"]')!;
    const clave = formulario.querySelector<HTMLInputElement>('[name="cajapwd"]')!;
    usuario.value = correo;
    clave.value = 'clave-de-prueba';
    usuario.dispatchEvent(new Event('input'));
    clave.dispatchEvent(new Event('input'));
    formulario.requestSubmit();
    await fixture.whenStable();
  }

  it.each(['ana.prueba', 'ana.prueba@tajamar365.com'])(
    'envía el correo institucional completo y abre el inicio al acceder con %s',
    async (correo) => {
      await enviar(correo);
      expect(iniciarSesionAsync).toHaveBeenCalledWith('ana.prueba@tajamar365.com', 'clave-de-prueba');
      expect(navigate).toHaveBeenCalledWith(['/inicio']);
    },
  );

  it('rechaza los correos de otro dominio antes de enviar las credenciales', async () => {
    await enviar('ana.prueba@example.com');
    expect(iniciarSesionAsync).not.toHaveBeenCalled();
    expect(formulario.querySelector('[role="alert"]')?.textContent).toContain('@tajamar365.com');
  });

  it('recuerda el usuario solo mientras esté marcada la casilla', async () => {
    const recordar = formulario.querySelector<HTMLInputElement>('[name="recordar"]')!;
    recordar.click();
    await enviar('ana.prueba');
    expect(localStorage.getItem('tajaride.correo')).toBe('ana.prueba');
    recordar.click();
    expect(localStorage.getItem('tajaride.correo')).toBeNull();
  });

  it('avisa de las credenciales incorrectas y permite reintentar tras un error 401', async () => {
    iniciarSesionAsync.mockRejectedValueOnce(new HttpErrorResponse({ status: 401 }));
    await enviar('ana.prueba');
    expect(formulario.querySelector('[role="alert"]')?.textContent).toContain(
      'Correo o contraseña incorrectos.',
    );
    expect(navigate).not.toHaveBeenCalled();
    expect(formulario.querySelector<HTMLButtonElement>('[type="submit"]')?.disabled).toBe(false);
  });
});
