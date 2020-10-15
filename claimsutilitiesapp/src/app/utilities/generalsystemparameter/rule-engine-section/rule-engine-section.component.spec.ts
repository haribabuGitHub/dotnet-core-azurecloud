import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { RuleEngineSectionComponent } from './rule-engine-section.component';

describe('RuleEngineSectionComponent', () => {
  let component: RuleEngineSectionComponent;
  let fixture: ComponentFixture<RuleEngineSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ RuleEngineSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(RuleEngineSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
