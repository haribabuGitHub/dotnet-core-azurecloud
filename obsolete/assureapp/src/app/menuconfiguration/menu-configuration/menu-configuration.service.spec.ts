/* tslint:disable:no-unused-variable */

import { TestBed, async, inject } from '@angular/core/testing';
import { MenuConfigurationService } from './menu-configuration.service';

describe('Service: MenuConfiguration', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [MenuConfigurationService]
    });
  });

  it('should ...', inject([MenuConfigurationService], (service: MenuConfigurationService) => {
    expect(service).toBeTruthy();
  }));
});
