import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ScriptEditorSectionComponent } from './script-editor-section.component';

describe('ScriptEditorSectionComponent', () => {
  let component: ScriptEditorSectionComponent;
  let fixture: ComponentFixture<ScriptEditorSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ScriptEditorSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ScriptEditorSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
