import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { SupApprovalSectionComponent } from './sup-approval-section.component';

describe('SupApprovalSectionComponent', () => {
  let component: SupApprovalSectionComponent;
  let fixture: ComponentFixture<SupApprovalSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ SupApprovalSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SupApprovalSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
