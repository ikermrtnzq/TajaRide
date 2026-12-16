import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ComoFunciona } from './como-funciona';

describe('ComoFunciona', () => {
  let component: ComoFunciona;
  let fixture: ComponentFixture<ComoFunciona>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ComoFunciona],
    }).compileComponents();

    fixture = TestBed.createComponent(ComoFunciona);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
