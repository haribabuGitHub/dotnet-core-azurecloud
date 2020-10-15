import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { PaymentSupapprovalNotificationSectionComponent } from './payment-supapproval-notification-section.component';

describe('PaymentSupapprovalNotificationSectionComponent', () => {
  let component: PaymentSupapprovalNotificationSectionComponent;
  let fixture: ComponentFixture<PaymentSupapprovalNotificationSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ PaymentSupapprovalNotificationSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PaymentSupapprovalNotificationSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
