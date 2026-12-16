import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ServiceEventos } from '../../services/eventos.service';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CrearEvento } from './crear-evento';

describe('CrearEvento', () => {
  let component: CrearEvento;
  let fixture: ComponentFixture<CrearEvento>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FormsModule, RouterModule.forRoot([])],
      declarations: [CrearEvento],
      providers: [{ provide: ServiceEventos, useValue: { obtenerEventosAsync: async () => [] } }],
    }).compileComponents();

    fixture = TestBed.createComponent(CrearEvento);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
