import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { EmployeeWorkShiftSectionComponent } from './employee-work-shift-section.component';

describe('EmployeeWorkShiftSectionComponent', () => {
  let component: EmployeeWorkShiftSectionComponent;
  let fixture: ComponentFixture<EmployeeWorkShiftSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ EmployeeWorkShiftSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(EmployeeWorkShiftSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
