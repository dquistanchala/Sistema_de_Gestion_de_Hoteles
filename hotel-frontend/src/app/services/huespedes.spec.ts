import { TestBed } from '@angular/core/testing';

import { Huespedes } from './huespedes';

describe('Huespedes', () => {
  let service: Huespedes;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(Huespedes);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
