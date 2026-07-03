import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HabitacionesList } from './habitaciones-list';

describe('HabitacionesList', () => {
  let component: HabitacionesList;
  let fixture: ComponentFixture<HabitacionesList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HabitacionesList],
    }).compileComponents();

    fixture = TestBed.createComponent(HabitacionesList);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
