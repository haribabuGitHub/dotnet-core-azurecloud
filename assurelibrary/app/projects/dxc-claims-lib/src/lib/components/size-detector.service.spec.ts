import { TestBed } from '@angular/core/testing';

import { SizeDetectorService } from './size-detector.service';

describe('SizeDetectorService', () => {
  beforeEach(() => TestBed.configureTestingModule({}));

  it('should be created', () => {
    const service: SizeDetectorService = TestBed.get(SizeDetectorService);
    expect(service).toBeTruthy();
  });
});
