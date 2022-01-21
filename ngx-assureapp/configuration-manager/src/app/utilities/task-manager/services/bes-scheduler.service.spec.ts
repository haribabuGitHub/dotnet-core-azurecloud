import { TestBed } from '@angular/core/testing';

import { BesSchedulerService } from './bes-scheduler.service';

describe('BesSchedulerService', () => {
  let service: BesSchedulerService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(BesSchedulerService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
