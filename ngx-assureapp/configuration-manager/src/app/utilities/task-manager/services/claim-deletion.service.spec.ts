import { TestBed } from '@angular/core/testing';

import { ClaimDeletionService } from './claim-deletion.service';

describe('ClaimDeletionService', () => {
  let service: ClaimDeletionService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ClaimDeletionService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
