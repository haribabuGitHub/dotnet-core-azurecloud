/* tslint:disable:no-unused-variable */

import { TestBed, async, inject } from '@angular/core/testing';
import { GlobalSearchService } from './globalSearch.service';

describe('Service: GlobalSearch', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [GlobalSearchService]
    });
  });

  it('should ...', inject([GlobalSearchService], (service: GlobalSearchService) => {
    expect(service).toBeTruthy();
  }));
});
