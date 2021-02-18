import { TestBed } from '@angular/core/testing';

import { ActivationcodeService } from './activationcode.service';

describe('ActivationcodeService', () => {
  beforeEach(() => TestBed.configureTestingModule({}));

  it('should be created', () => {
    const service: ActivationcodeService = TestBed.get(ActivationcodeService);
    expect(service).toBeTruthy();
  });
});
