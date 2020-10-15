/* tslint:disable:no-unused-variable */

import { TestBed, async, inject } from '@angular/core/testing';
import { RouteNavigationService } from './route-navigation.service';

describe('Service: RouteNavigation', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [RouteNavigationService]
    });
  });

  it('should ...', inject([RouteNavigationService], (service: RouteNavigationService) => {
    expect(service).toBeTruthy();
  }));
});
