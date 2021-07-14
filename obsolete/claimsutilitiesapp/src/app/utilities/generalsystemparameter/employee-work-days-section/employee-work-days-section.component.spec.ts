import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { EmployeeWorkDaysSectionComponent } from './employee-work-days-section.component';

describe('EmployeeWorkDaysSectionComponent', () => {
  let component: EmployeeWorkDaysSectionComponent;
  let fixture: ComponentFixture<EmployeeWorkDaysSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ EmployeeWorkDaysSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(EmployeeWorkDaysSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
