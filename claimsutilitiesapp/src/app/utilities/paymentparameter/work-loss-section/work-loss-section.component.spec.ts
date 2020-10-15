import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { WorkLossSectionComponent } from './work-loss-section.component';

describe('WorkLossSectionComponent', () => {
  let component: WorkLossSectionComponent;
  let fixture: ComponentFixture<WorkLossSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ WorkLossSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(WorkLossSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
