import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { MedicalManagementSectionComponent } from './medical-management-section.component';

describe('MedicalManagementSectionComponent', () => {
  let component: MedicalManagementSectionComponent;
  let fixture: ComponentFixture<MedicalManagementSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ MedicalManagementSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(MedicalManagementSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
