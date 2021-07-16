import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { AutomatedWorkDistSectionComponent } from './automated-work-dist-section.component';

describe('AutomatedWorkDistSectionComponent', () => {
  let component: AutomatedWorkDistSectionComponent;
  let fixture: ComponentFixture<AutomatedWorkDistSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ AutomatedWorkDistSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AutomatedWorkDistSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
