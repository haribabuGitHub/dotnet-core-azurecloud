import { TestBed } from '@angular/core/testing';

import { RenderEngineService } from './render-engine.service';

describe('RenderEngineService', () => {
  let service: RenderEngineService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(RenderEngineService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
