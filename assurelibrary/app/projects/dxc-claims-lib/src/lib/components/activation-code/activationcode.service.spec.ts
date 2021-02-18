/* tslint:disable:no-unused-variable */

import { TestBed, async, inject } from '@angular/core/testing';
import { ActivationcodeService } from './activationcode.service';

describe('Service: Activationcode', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [ActivationcodeService]
    });
  });

  it('should ...', inject([ActivationcodeService], (service: ActivationcodeService) => {
    expect(service).toBeTruthy();
  }));
});
