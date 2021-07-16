import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { EmployeegeneralSectionComponent } from './employeegeneral-section.component';

describe('EmployeegeneralSectionComponent', () => {
  let component: EmployeegeneralSectionComponent;
  let fixture: ComponentFixture<EmployeegeneralSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ EmployeegeneralSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(EmployeegeneralSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
