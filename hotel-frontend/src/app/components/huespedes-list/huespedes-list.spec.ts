import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HuespedesList } from './huespedes-list';

describe('HuespedesList', () => {
  let component: HuespedesList;
  let fixture: ComponentFixture<HuespedesList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HuespedesList],
    }).compileComponents();

    fixture = TestBed.createComponent(HuespedesList);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
