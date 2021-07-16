import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { Global360TemplateMappingStepsComponent } from './global360-template-mapping-steps.component';

describe('Global360TemplateMappingStepsComponent', () => {
  let component: Global360TemplateMappingStepsComponent;
  let fixture: ComponentFixture<Global360TemplateMappingStepsComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ Global360TemplateMappingStepsComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(Global360TemplateMappingStepsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
