/* tslint:disable:no-unused-variable */

import { TestBed, async, inject } from '@angular/core/testing';
import { CodeEditorService } from './code-editor.service';

describe('Service: CodeEditor', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [CodeEditorService]
    });
  });

  it('should ...', inject([CodeEditorService], (service: CodeEditorService) => {
    expect(service).toBeTruthy();
  }));
});
