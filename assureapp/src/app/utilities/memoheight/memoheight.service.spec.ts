import { TestBed } from '@angular/core/testing';

import { MemoHeightService } from './memoheight.service';

describe('MemoHeightService', () => {
  beforeEach(() => TestBed.configureTestingModule({}));

  it('should be created', () => {
    const service: MemoHeightService = TestBed.get(MemoHeightService);
    expect(service).toBeTruthy();
  });
});
