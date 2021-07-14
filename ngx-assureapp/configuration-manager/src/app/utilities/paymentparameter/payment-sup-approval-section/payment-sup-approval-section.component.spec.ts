import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { PaymentSupApprovalSectionComponent } from './payment-sup-approval-section.component';

describe('PaymentSupApprovalSectionComponent', () => {
  let component: PaymentSupApprovalSectionComponent;
  let fixture: ComponentFixture<PaymentSupApprovalSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ PaymentSupApprovalSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PaymentSupApprovalSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
