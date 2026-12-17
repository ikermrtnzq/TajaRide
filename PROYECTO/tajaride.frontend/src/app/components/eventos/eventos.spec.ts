import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ServiceEventos } from '../../services/eventos.service';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Eventos } from './eventos';

describe('Eventos', () => {
  let component: Eventos;
  let fixture: ComponentFixture<Eventos>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RouterModule.forRoot([]), FormsModule],
      declarations: [Eventos],
      providers: [{ provide: ServiceEventos, useValue: { obtenerEventosAsync: async () => [] } }],
    }).compileComponents();

    fixture = TestBed.createComponent(Eventos);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
