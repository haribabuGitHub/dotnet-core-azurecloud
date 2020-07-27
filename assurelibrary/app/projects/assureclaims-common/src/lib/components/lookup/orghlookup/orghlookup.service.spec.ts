/* tslint:disable:no-unused-variable */

import { TestBed, async, inject } from '@angular/core/testing';
import { Orghlookup.serviceService } from './orghlookup.service';

describe('Service: Orghlookup.service', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [Orghlookup.serviceService]
    });
  });

  it('should ...', inject([Orghlookup.serviceService], (service: Orghlookup.serviceService) => {
    expect(service).toBeTruthy();
  }));
});
