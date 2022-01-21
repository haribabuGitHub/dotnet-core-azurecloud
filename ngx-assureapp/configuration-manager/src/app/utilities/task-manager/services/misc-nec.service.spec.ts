import { TestBed } from '@angular/core/testing';

import { MiscNecService } from './misc-nec.service';

describe('MiscNecService', () => {
  let service: MiscNecService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(MiscNecService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
