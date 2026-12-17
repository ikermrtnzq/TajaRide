import { provideHttpClient } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { FormsModule } from '@angular/forms';
import { Viajes } from './viajes';
import { MapaRecogidas } from '../mapa-recogidas/mapa-recogidas';
import { EditorRecogida } from '../editor-recogida/editor-recogida';
import { ServiceViajes } from '../../services/viajes.service';
import { provideRouter } from '@angular/router';
import { SesionUsuarioService } from '../../services/sesion-usuario.service';
import { Solicitud, Viaje } from '../../models/Viaje';

describe('Recogidas de viajes', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [FormsModule],
      declarations: [Viajes, MapaRecogidas, EditorRecogida],
      providers: [
        provideHttpClient(),
        provideRouter([]),
        { provide: SesionUsuarioService, useValue: {} },
        { provide: ServiceViajes, useValue: {} }
      ]
    });
  });

  it('solo añade paradas confirmadas y las ordena por hora, dejando las sin hora al final', () => {
    const viajes = TestBed.createComponent(Viajes).componentInstance;
    const parada = (latitud: number, horaRecogida: string | null, estadoSolicitud = 'ACEPTADA') =>
      ({ estadoSolicitud, punto: { latitud, longitud: -3, horaRecogida } } as Solicitud);
    viajes.solicitudes = [
      parada(41, null), parada(42, '10:00:00'), parada(43, '08:00:00', 'PENDIENTE'),
      parada(44, '09:00:00'), { estadoSolicitud: 'ACEPTADA', punto: null } as Solicitud
    ];
    const ruta = new URL(viajes.ruta({ destino: 'Tajamar & Madrid' } as Viaje));
    expect(ruta.searchParams.get('destination')).toBe('Tajamar & Madrid');
    expect(ruta.searchParams.get('waypoints')).toBe('44,-3|42,-3|41,-3');
  });

  it('permite pedir plaza con o sin mensaje para el conductor', () => {
    const editor = TestBed.createComponent(EditorRecogida).componentInstance;
    const mensajes: string[] = [];
    editor.guardar.subscribe(datos => mensajes.push(datos.mensaje));
    editor.coordenadas = { latitud: 40, longitud: -3 };
    editor.enviar();
    editor.mensaje = ' Llego cinco minutos antes ';
    editor.enviar();
    expect(mensajes).toEqual(['', 'Llego cinco minutos antes']);
  });

  it('exige un punto y envía la hora en el formato de la API', () => {
    const editor = TestBed.createComponent(EditorRecogida).componentInstance;
    const horas: (string | null)[] = [];
    editor.guardar.subscribe(datos => horas.push(datos.punto.horaRecogida));
    editor.enviar();
    expect(horas).toEqual([]);
    editor.coordenadas = { latitud: 0, longitud: 0 };
    editor.hora = '09:30';
    editor.enviar();
    expect(horas).toEqual(['09:30:00']);
  });
});
