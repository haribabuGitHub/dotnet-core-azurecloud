import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { PolicyManagementSectionComponent } from './policy-management-section.component';

describe('PolicyManagementSectionComponent', () => {
  let component: PolicyManagementSectionComponent;
  let fixture: ComponentFixture<PolicyManagementSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ PolicyManagementSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PolicyManagementSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
